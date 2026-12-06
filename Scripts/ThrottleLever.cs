using Godot;
using System;

public partial class ThrottleLever : InteractableBase
{
    [Export] private Node3D sound2;
    public event Action<int> OnThrotleChanged;
    public int currLevel = 0;

    private readonly float[] levelAngles = { -60f, -30f, 0f, 30f };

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

            if(currLevel!=0) sound.Call("play_sequence",sound.Get("default_stream"),sound2.Get("default_stream"),true);
            else sound.Call("stop_loop");
        }
    }   

    public override void OnInteractEnd()
    {
        drag = 0.0f;
    }

}
