using Godot;
using System;
using System.Collections.Generic;

public partial class SteamRope : InteractableBase
{
    public override bool LocksCamera => true;
    public event Action<int> OnPullStateChanged;
    public int IsPulling { get; private set; }
    [Export] private float stepThreshold = 40f;
    Tween activeTween;

    private Vector3[] levelPos;
    public float drag = 0.0f;
    private Vector3 basePos;
    public override void _Ready()
    {
        base._Ready();

        IsPulling = 0;

        basePos = this.Position;
        levelPos = new Vector3[2];

        levelPos[0] = this.Position;
        levelPos[1] = new Vector3(basePos.X,basePos.Y-0.2f,basePos.Z);
    }

    public override void OnMouseDrag(Vector2 mouseDelta)
    {
        drag += mouseDelta.Y;
        if(Mathf.Abs(drag) >= stepThreshold)
        {
            int step = Mathf.Sign(drag);
            int nextLevel = Mathf.Clamp(IsPulling+step,0,1);    
            drag = 0f;

            if(nextLevel != IsPulling)
            {
                IsPulling = nextLevel;
                OnPullStateChanged?.Invoke(IsPulling);
                activeTween?.Kill();
                activeTween = GetTree().CreateTween();
                activeTween.TweenProperty(this, "position", levelPos[IsPulling], 0.15);
            }
        }
    }

    public override void OnInteractEnd()
    {
        drag = 0f;
        if (IsPulling != 0)
        {
            IsPulling = 0;
            OnPullStateChanged?.Invoke(IsPulling);
        }
        activeTween?.Kill();
        activeTween = GetTree().CreateTween();
        activeTween.TweenProperty(this, "position", basePos, 0.1);
    }

}
