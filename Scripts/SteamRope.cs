using Godot;
using System;

public partial class SteamRope : InteractableBase
{
    public event Action<int> OnPullStateChanged;
    public int IsPulling { get; private set; }

    [ExportGroup("Steam Sounds")]
    [Export] private AudioStream startStream;
    [Export] private AudioStream loopStream;
    [Export] private AudioStream releaseStream;

    private Vector3[] levelPos;
    private Vector3 basePos;

    public override void _Ready()
    {
        base._Ready();

        IsPulling = 0;
        basePos = this.Position;
        levelPos = new Vector3[2];
        levelPos[0] = this.Position;
        levelPos[1] = new Vector3(basePos.X, basePos.Y - 0.2f, basePos.Z);
    }

    public override void OnMouseDrag(Vector2 mouseDelta)
    {
        drag += mouseDelta.Y;
        if (Mathf.Abs(drag) >= stepThreshold)
        {
            int step = Mathf.Sign(drag);
            int nextLevel = Mathf.Clamp(IsPulling + step, 0, 1);
            drag = 0f;

            if (nextLevel != IsPulling)
            {
                IsPulling = nextLevel;
                OnPullStateChanged?.Invoke(IsPulling);
                activeTween?.Kill();
                activeTween = GetTree().CreateTween();
                activeTween.TweenProperty(this, "position", levelPos[IsPulling], 0.15);

                if (IsPulling == 1)
                {
                    sound?.Call("play_sequence", startStream, loopStream, true);
                }
                else
                {
                    StopSteamAudio();
                }
            }
        }
    }

    public override void OnInteractEnd()
    {
        if (IsPulling != 0)
        {
            IsPulling = 0;
            OnPullStateChanged?.Invoke(IsPulling);
            StopSteamAudio();
        }

        activeTween?.Kill();
        activeTween = GetTree().CreateTween();
        activeTween.TweenProperty(this, "position", basePos, 0.1);

        drag = 0.0f;
    }

    private void StopSteamAudio()
    {
        if (releaseStream != null)
            sound?.Call("play_one_shot", releaseStream, 0.95f, 1.05f);
        else
            sound?.Call("stop_loop", 0.25f);
    }
}