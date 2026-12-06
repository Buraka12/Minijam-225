using Godot;
using System;

public partial class Miner : Node3D
{
    [Export] private Player player;
    [ExportGroup("Objects")]
    [Export] public ThrottleLever ThrottleLever;
    [Export] public WaterValve WaterValve;
    [Export] public SteamRope SteamRope;
    [Export] public RoundGauge TemperatureGauge;
    [Export] public RoundGauge HumidityGauge;
    [Export] public Label3D LeftLength;

    [Export] public Node3D HealthNode;
    [Export] public Node3D PressureNode;

    [ExportGroup("CheckObject")]
    [Export] private int currentThrottle = 0;
    [Export] private bool isWaterOpen = false;
    [Export] private bool isSteamPulling = false;
    public bool IsSteamPulling => isSteamPulling;

    [ExportGroup("Distance")]
    [Export] private float TotalDistance;
    [Export] private float TargetDistance = 20f;
    [Export] private float BiomeDistance;
    [Export] private float NextBiomeLength;

    [ExportGroup("GameVaribles")]
    [Export] public float Hp { get; private set; } = 100f; //0-100
    [Export] public float Temperature { get; private set; } = 35f; //35-120 C
    [Export] public float Humidity { get; private set; } = 5; //5-100
    [Export] public float Pressure { get; private set; } = 10f;
    [Export] public float CurrentSpeed { get; private set; } = 0f;

    [ExportGroup("Biomes")]
    [Export] private float ambientHeat = 0.2f;

    [ExportGroup("Speed")]
    [Export] private float[] speedPerLevel = { 0f, 0.025f, 0.055f, 0.11f };

    [ExportGroup("Heat")]
    [Export] private float heatPerSpeed = 20f;
    [Export] private float waterCoolRate = 12f;


    [ExportGroup("Water")]
    [Export] private float pressureDropPerSpeed = 25f;
    [Export] private float waterHumidityRate = 5f;

    [ExportGroup("Steam")]
    [Export] private float steamHeatRate = 3f;
    [Export] private float steamHumidityRate = 3f;

    [Export] private float steamPressureRate = 12f;

    [ExportGroup("Others")]
    [Export] private bool isGameOver = false;

    [Export] private float burnDamagePerSec = 4f;

    [Export] private AnimationPlayer _animPlayer;
    [Export] private Control startUI;

    public bool HasStartedMoving { get; private set; } = false;

    //shake and sound maybe
    public event Action<float> OnDrillImpact;

    public event Action<float, bool> OnDamageTaken;

    private float bumpTimer = 0f;
    private readonly float[] minBumpInterval = { 0f, 2.5f, 1.0f, 0.3f };
    private readonly float[] maxBumpInterval = { 0f, 4.5f, 2.2f, 0.8f };
    private readonly float[] bumpIntensity = { 0f, 0.15f, 0.30f, 0.50f };

    [ExportGroup("Warning")]
    [Export] public SonarSystem SonarSystem;
    [Export] public Node3D AlertSound;
    [Export] public OmniLight3D WarningLight;
    [Export] private float alertPulseSpeed = 8f; // Yanıp sönme hızı


    [ExportGroup("GameOver UI")]
    [Export] private Control gameOverScreen;
    [Export] private Label gameOverTitle;
    [Export] private Label gameOverReason;

    private bool hasGameStarted = false;
    public bool IsGameOver => isGameOver;

    private bool isAlertActive = false;
    private float alertPulseTime = 0f;
    public override void _Ready()
    {
        if (gameOverScreen != null) gameOverScreen.Hide();
        LeftLength.Text = (TargetDistance - TotalDistance).ToString("F2") + "KM\nLeft";
        WaterValve.OnWaterStateChanged += UseWater;
        SteamRope.OnPullStateChanged += UseSteam;
        ThrottleLever.OnThrotleChanged += UseThrottle;

        Humidity = (float)GD.RandRange(5f, 25f);
        NextBiomeLength = (float)GD.RandRange(5f, 7f);

        if (WarningLight != null) WarningLight.LightEnergy = 0f;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (!hasGameStarted) return;

        if (isGameOver)
        {
            StopWarning();
            return;
        }

        if (currentThrottle > 0) HandleDrillImpacts(dt);

        float stepDistance = CurrentSpeed * dt;
        TotalDistance += stepDistance;
        BiomeDistance += stepDistance;

        if (TotalDistance >= TargetDistance)
        {
            TriggerGameOver("YOU ESCAPED", "Target distance reached. Restarting...");
            return;
        }

        if (BiomeDistance >= NextBiomeLength)
        {
            BiomeDistance = 0f;
            NextBiomeLength = (float)GD.RandRange(5f, 7f);
            Humidity = (float)GD.RandRange(5f, 25f);
        }

        Temperature += ambientHeat * dt;

        CurrentSpeed = speedPerLevel[currentThrottle];
        Temperature += CurrentSpeed * heatPerSpeed * dt;
        Pressure -= CurrentSpeed * pressureDropPerSpeed * dt;

        HandleWarning(dt);

        if (isWaterOpen)
        {
            Temperature -= waterCoolRate * dt;
            Humidity += waterHumidityRate * dt;
        }

        if (isSteamPulling)
        {

            Temperature += steamHeatRate * dt;

            Humidity += steamHumidityRate * dt;

            Pressure += steamPressureRate * dt;
        }

        if (Pressure >= 100f)
        {
            TriggerGameOver("GAME OVER", "Boiler exploded from extreme pressure.");
            return;
        }

        Temperature = Mathf.Clamp(Temperature, 35f, 120f);
        Humidity = Mathf.Clamp(Humidity, 5f, 100f);
        Pressure = Mathf.Clamp(Pressure, 1f, 100f);

        TemperatureGauge.UpdateValue(Temperature, 35f, 120f, dt);
        HumidityGauge.UpdateValue(Humidity, 5f, 100f, dt);

        float ratioHp = Mathf.Clamp(Hp / 100f, 0f, 1f);
        float ratioPressure = Mathf.Clamp(Pressure / 100f, 0f, 1f);

        Vector3 pressScale = PressureNode.Scale;
        pressScale.Z = ratioPressure;
        PressureNode.Scale = pressScale;

        Vector3 hpScale = HealthNode.Scale;
        hpScale.Z = ratioHp;
        HealthNode.Scale = hpScale;

        LeftLength.Text = (TargetDistance - TotalDistance).ToString("F2") + "KM\nLeft";

        if (Temperature >= 100f) TakeDamage(burnDamagePerSec * dt);

        GD.Print("HP: " + Hp + "  Temp: " + Temperature + "  Hum: " + Humidity + "  Pres: " + Pressure);
    }

    private void HandleDrillImpacts(float dt)
    {
        if (currentThrottle == 0) return;

        bumpTimer -= dt;
        if (bumpTimer <= 0f)
        {
            float intensity = bumpIntensity[currentThrottle];
            intensity = intensity * (float)GD.RandRange(0.5, 1.5);

            player?.AddShake(intensity);
            OnDrillImpact?.Invoke(intensity);

            bumpTimer = (float)GD.RandRange(minBumpInterval[currentThrottle], maxBumpInterval[currentThrottle]);
        }
    }
    private void HandleWarning(float dt)
    {
        bool isOverheating = Temperature >= 100f;
        bool isWormBiting = SonarSystem != null && SonarSystem.HasWormAttacking;
        bool shouldAlert = isOverheating || isWormBiting;

        // Ses sadece durum değiştiğinde tetiklenir (her karede Call yapılmaz)
        if (shouldAlert && !isAlertActive)
        {
            isAlertActive = true;
            alertPulseTime = 0f;
            AlertSound?.Call("play_loop", new Variant(), 1.0f, 0.08f);
        }
        else if (!shouldAlert && isAlertActive)
        {
            StopWarning();
        }

        // Işık enerjisi: aktifken 0 ile 2 arasında yumuşak salınım, değilken 0'a sönme
        if (WarningLight != null)
        {
            if (isAlertActive)
            {
                alertPulseTime += dt * alertPulseSpeed;
                // 1 - Cos(t) formülü tam olarak 0'dan başlar, 2'ye çıkar ve 0'a iner
                WarningLight.LightEnergy = 1f - Mathf.Cos(alertPulseTime);
            }
            else if (WarningLight.LightEnergy > 0.01f)
            {
                WarningLight.LightEnergy = Mathf.Lerp(WarningLight.LightEnergy, 0f, dt * 10f);
            }
            else
            {
                WarningLight.LightEnergy = 0f;
            }
        }
    }

    private void StopWarning()
    {
        if (isAlertActive)
        {
            isAlertActive = false;
            AlertSound?.Call("stop_loop", 0.25f);
        }

        if (WarningLight != null && isGameOver)
        {
            WarningLight.LightEnergy = 0f;
        }
    }
    public void TakeDamage(float damage, bool isWormHit = false)
    {
        if (isGameOver) return;

        Hp = Mathf.Max(0f, Hp - damage);
        OnDamageTaken?.Invoke(damage, isWormHit); //Ses kısmına ekle

        if (isWormHit)
        {
            player?.AddShake(0.65f); // Solucan Srsıntısı
        }

        if (Hp <= 0f)
        {
            string reason = isWormHit
                ? "The drill was destroyed by worms."
                : "The drill melted from overheating.";
            TriggerGameOver("GAME OVER", reason);
        }
    }

    public void UseThrottle(int newLevel)
    {
        currentThrottle = newLevel;
        bumpTimer = 0.2f;

        if (newLevel > 0)
        {
            HasStartedMoving = true;
        }
    }
    public void UseWater(bool newWater)
    {
        isWaterOpen = newWater;
    }
    public void UseSteam(int newSteam)
    {
        isSteamPulling = Convert.ToBoolean(newSteam);
    }

    public override void _ExitTree()
    {
        if (ThrottleLever != null) ThrottleLever.OnThrotleChanged -= UseThrottle;
        if (WaterValve != null) WaterValve.OnWaterStateChanged -= UseWater;
        if (SteamRope != null) SteamRope.OnPullStateChanged -= UseSteam;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo && !hasGameStarted)
        {
            hasGameStarted = true;
            _animPlayer.Play("Start_Game");
            startUI.Hide();
            player.start = true;
        }
    }

    private async void TriggerGameOver(string title, string reason)
    {
        if (isGameOver) return;
        isGameOver = true;

        StopWarning();
        currentThrottle = 0;
        isWaterOpen = false;
        isSteamPulling = false;
        player?.Freeze();

        if (gameOverTitle != null) gameOverTitle.Text = title;
        if (gameOverReason != null) gameOverReason.Text = reason;

        if (gameOverScreen != null)
        {
            gameOverScreen.Modulate = new Color(1f, 1f, 1f, 0f);
            gameOverScreen.Show();

            Tween fadeTween = GetTree().CreateTween();
            fadeTween.TweenProperty(gameOverScreen, "modulate:a", 1f, 0.8f);
        }

        await ToSignal(GetTree().CreateTimer(5.0f), SceneTreeTimer.SignalName.Timeout);

        if (IsInsideTree())
        {
            GetTree().ReloadCurrentScene();
        }
    }
}
