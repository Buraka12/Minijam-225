using Godot;
using System;

public partial class WaterValve : InteractableBase
{
    public event Action<bool> OnWaterStateChanged;

    public bool IsOpen { get; private set; }

    public override void _Ready()
    {
        base._Ready();
    }

    public override void OnMouseDrag(Vector2 mouseDelta)
    {
        drag += mouseDelta.X;
        if (Mathf.Abs(drag) >= stepThreshold)
        {
            bool targetState = drag > 0f; // Sağa: açık (true), Sola: kapalı (false)
            drag = 0f;

            if (targetState != IsOpen)
            {
                IsOpen = targetState;
                OnWaterStateChanged?.Invoke(IsOpen);
                activeTween?.Kill();
                activeTween = GetTree().CreateTween();

                var condition = IsOpen ? 90.0f : 0.0f;
                activeTween.TweenProperty(tmesh, "rotation:x", Mathf.DegToRad(condition), 0.5);


            }
            if (IsOpen)
                sound?.Call("play_loop", new Variant(), 1.0f, 0.15f);
            else
                sound?.Call("stop_loop", 0.25f);
        }
    }

    public override void OnInteractEnd()
    {
        drag = 0.0f;
    }

}
