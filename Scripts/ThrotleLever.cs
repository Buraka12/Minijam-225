using Godot;
using System;

public partial class ThrotleLever : InteractableBase
{
    public override bool LocksCamera => false;
    public event Action<int> OnThrotleChanged;
    public float drag = 0.0f;
    [Export] private float stepThreshold = 40f;
    public int currLevel = 0;

    Tween activeTween;

    private readonly float[] levelAngles = { -60f, -20f, 10f, 30f };

    public override void _Ready()
    {
        base._Ready();
    }

    public override void OnMouseDrag(Vector2 mouseDelta)
    {
        drag -= mouseDelta.Y;
        if(Mathf.Abs(drag) >= stepThreshold)
        {
            int step = Mathf.Sign(drag);
            int nextLevel = Mathf.Clamp(currLevel+step,0,3);    
            drag = 0f;

            if(nextLevel != currLevel)
            {
                currLevel = nextLevel;
                OnThrotleChanged?.Invoke(currLevel);
                activeTween?.Kill();
                activeTween = GetTree().CreateTween();
                activeTween.TweenProperty(this, "rotation:x", Mathf.DegToRad(levelAngles[currLevel]), 0.15f);
            }
        }
    }   

    public override void OnInteractEnd()
    {
        drag = 0.0f;
    }

}
