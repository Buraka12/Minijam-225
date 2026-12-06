using Godot;
using System;
using System.Collections.Generic;

public partial class SonarSystem : Node2D
{
    [Export] public Miner MinerRef;

    [ExportGroup("Radar Boyutları (256x256 Viewport İçin)")]
    [Export] private float attackRange = 36f;      // Kırmızı saldırı çemberi yarıçapı
    [Export] private float biteRadius = 10f;       // Solucanın araca hasar vereceği dip mesafe
    [Export] private float safeSpawnRadius = 85f;  // Beyaz alan (doğma yasağı) yarıçapı
    [Export] private float maxSpawnRadius = 118f;  // En dış doğma yarıçapı
    [Export] private float sweepSpeed = 1.6f;      // Tarama çubuğu dönüş hızı (rad/sn, ~4 sn tam tur)

    [ExportGroup("Solucan Dengesi")]
    [Export] private float wormSpeed = 14f;        // Piksel/saniye yaklaşma hızı
    [Export] private float wormMaxHp = 100f;       // Solucan canı
    [Export] private float steamDamagePerSec = 70f;// Buhar ipi saniyelik hasar (~1.4 sn'de öldürür)
    [Export] private float wormDamage = 8f;        // Dibine gelince vuracağı hasar
    [Export] private float wormAttackCooldown = 1.5f;
    [Export] private float minSpawnTime = 4f;      // Yüksek nemde doğma aralığı
    [Export] private float maxSpawnTime = 9f;      // Düşük nemde doğma aralığı

    [ExportGroup("Kıvrımlı Hareket")]
    [Export] private float wanderFrequency = 0.6f; // Kıvrılma hızı
    [Export] private float maxWanderDegrees = 70f; // Merkeze gidişten maks sapma açısı

    // --- İLERİDE SES VE IŞIK BAĞLAYACAĞIN KANCALAR (EVENTS) ---
    public event Action<bool> OnWormScanned;       // Tarama çubuğu solucan görünce (true = kırmızı alanda)
    public event Action OnWormKilled;              // Buharla solucan ölünce
    public event Action OnWormAttackedMiner;       // Solucan dibe gelip vurunca (hasar sesi/ışığı için)

    private class Worm
    {
        public int Id;
        public Vector2 Position;
        public float Hp;
        public float NoiseSeed;
        public float LifeTime;
        public float AttackTimer;
    }

    private class RadarBlip
    {
        public int WormId;
        public Vector2 Position;
        public float Angle;
        public bool InAttackRange;
    }

    private readonly List<Worm> worms = new();
    private readonly List<RadarBlip> blips = new();
    private FastNoiseLite wanderNoise = new();

    private Vector2 center;
    private float sweepAngle = 0f;
    private float spawnTimer = 3f;
    private int nextWormId = 1;

    public override void _Ready()
    {
        center = GetViewportRect().Size * 0.5f;

        wanderNoise.Seed = (int)GD.Randi();
        wanderNoise.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;
    }

    public override void _Process(double delta)
    {
        if (MinerRef == null) return;
        float dt = (float)delta;

        HandleSpawning(dt);
        UpdateWorms(dt);
        UpdateRadarSweep(dt);

        QueueRedraw();
    }

    private int GetMaxWormsByHumidity(float humidity)
    {
        if (humidity < 10f) return 1;
        if (humidity < 30f) return 2;
        if (humidity < 50f) return 3;
        if (humidity < 70f) return 4;
        return 5;
    }

    private void HandleSpawning(float dt)
    {
        if (!MinerRef.HasStartedMoving) return;
        int cap = GetMaxWormsByHumidity(MinerRef.Humidity);
        if (worms.Count >= cap) return;

        spawnTimer -= dt;
        if (spawnTimer <= 0f)
        {
            SpawnWormPolar();
            // Nem arttıkça doğma süresi kısalır
            float humRatio = Mathf.InverseLerp(5f, 100f, MinerRef.Humidity);
            float baseInterval = Mathf.Lerp(maxSpawnTime, minSpawnTime, humRatio);
            spawnTimer = baseInterval * (float)GD.RandRange(0.8, 1.2);
        }
    }

    private void SpawnWormPolar()
    {
        // Yöntem A: Rastgele açı ve güvenli halka dışı mesafe
        float angle = (float)GD.RandRange(0.0, Mathf.Tau);
        float dist = (float)GD.RandRange(safeSpawnRadius, maxSpawnRadius);
        Vector2 spawnPos = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;

        worms.Add(new Worm
        {
            Id = nextWormId++,
            Position = spawnPos,
            Hp = wormMaxHp,
            NoiseSeed = (float)GD.RandRange(0.0, 1000.0),
            LifeTime = 0f,
            AttackTimer = 0.5f // Dibe ulaşınca kısa süre içinde ilk darbeyi vursun
        });
    }

    private void UpdateWorms(float dt)
    {
        for (int i = worms.Count - 1; i >= 0; i--)
        {
            Worm w = worms[i];
            w.LifeTime += dt;

            Vector2 toCenter = center - w.Position;
            float dist = toCenter.Length();

            // 1. Buhar saldırısı kontrolü (Kırmızı çember içindeyse hasar yer)
            if (MinerRef.IsSteamPulling && dist <= attackRange)
            {
                w.Hp -= steamDamagePerSec * dt;
                if (w.Hp <= 0f)
                {
                    OnWormKilled?.Invoke(); // İLERİDE: Solucan ölüm sesi
                    worms.RemoveAt(i);
                    // Not: Eski noktası çubuk üzerinden geçince silinir (anında silinsin istersen blips.RemoveAll ekle)
                    continue;
                }
            }

            // 2. Hareket veya saldırı
            if (dist > biteRadius)
            {
                Vector2 baseDir = toCenter / dist;
                float noiseVal = wanderNoise.GetNoise1D(w.LifeTime * wanderFrequency + w.NoiseSeed);

                // Merkeze çok yaklaşınca sapmayı azalt ki dibine tam oturabilsin
                float closeFactor = Mathf.Clamp(Mathf.InverseLerp(biteRadius, attackRange, dist), 0.25f, 1f);
                float angleOffset = noiseVal * Mathf.DegToRad(maxWanderDegrees) * closeFactor;

                Vector2 moveDir = baseDir.Rotated(angleOffset);
                w.Position += moveDir * wormSpeed * dt;

                // Ekranın dışına kaçmasını engelle
                w.Position.X = Mathf.Clamp(w.Position.X, 8f, center.X * 2f - 8f);
                w.Position.Y = Mathf.Clamp(w.Position.Y, 8f, center.Y * 2f - 8f);
            }
            else
            {
                // Solucan Miner'ın dibinde: periyodik hasar ver
                w.AttackTimer -= dt;
                if (w.AttackTimer <= 0f)
                {
                    w.AttackTimer = wormAttackCooldown;
                    MinerRef.TakeDamage(wormDamage, isWormHit: true);
                    OnWormAttackedMiner?.Invoke(); // İLERİDE: Hasar sesi ve kırmızı uyarı ışığı
                }
            }
        }
    }

    private void UpdateRadarSweep(float dt)
    {
        float prevAngle = sweepAngle;
        float rawNext = sweepAngle + sweepSpeed * dt;

        // 1. Önce tarama çubuğunun üzerinden geçtiği ESKİ noktaları temizle
        blips.RemoveAll(b => IsAnglePassed(b.Angle, prevAngle, rawNext));

        // 2. Çubuğun üzerinden geçtiği GÜNCEL solucanlar için yeni nokta bırak
        foreach (Worm w in worms)
        {
            Vector2 rel = w.Position - center;
            float wormAngle = Mathf.PosMod(Mathf.Atan2(rel.Y, rel.X), Mathf.Tau);

            if (IsAnglePassed(wormAngle, prevAngle, rawNext))
            {
                // Aynı solucanın başka açıda kalmış eski noktası varsa çift görünmesin diye sil
                blips.RemoveAll(b => b.WormId == w.Id);

                bool inRange = rel.Length() <= attackRange;
                blips.Add(new RadarBlip
                {
                    WormId = w.Id,
                    Position = w.Position,
                    Angle = wormAngle,
                    InAttackRange = inRange
                });

                OnWormScanned?.Invoke(inRange); // İLERİDE: Sonar bip sesi (inRange true ise daha tiz/acil bip)
            }
        }

        sweepAngle = Mathf.PosMod(rawNext, Mathf.Tau);
    }

    // 360° -> 0° geçişinde açı atlaması yaşamamak için güvenli aralık kontrolü
    private bool IsAnglePassed(float targetAngle, float prevAngle, float rawNext)
    {
        if (rawNext < Mathf.Tau)
        {
            return targetAngle > prevAngle && targetAngle <= rawNext;
        }
        return targetAngle > prevAngle || targetAngle <= (rawNext - Mathf.Tau);
    }

    public override void _Draw()
    {
        Vector2 size = GetViewportRect().Size;

        // Arka plan (koyu radar ekranı)
        DrawRect(new Rect2(Vector2.Zero, size), new Color(0.03f, 0.06f, 0.04f));

        // Kırmızı saldırı menzili çemberi
        DrawArc(center, attackRange, 0f, Mathf.Tau, 48, new Color(0.75f, 0.1f, 0.1f), 2f);

        // Tarama çubuğunun bıraktığı solucan noktaları
        foreach (RadarBlip b in blips)
        {
            Color dotColor = b.InAttackRange ? new Color(1f, 0.2f, 0.2f) : new Color(0.7f, 0.25f, 0.85f);
            DrawCircle(b.Position, 3.5f, dotColor);
        }

        // Yeşil tarama çubuğu
        float lineLength = size.Length();
        Vector2 sweepEnd = center + new Vector2(Mathf.Cos(sweepAngle), Mathf.Sin(sweepAngle)) * lineLength;
        DrawLine(center, sweepEnd, new Color(0.15f, 0.9f, 0.3f), 2f);

        // Merkezdeki Miner noktası
        DrawCircle(center, 4f, new Color(0.1f, 0.75f, 1f));
    }
}