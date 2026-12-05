using Godot;
using System;

public partial class ThrotleLever : InteractableBase
{
    public override bool LocksCamera => true;
    public event Action<int> OnThrotleChanged;
    public float drag = 0.0f;

    public int currLevel = 0;

    public override void _Ready()
    {
        base._Ready();
    }

    public override void OnMouseDrag(Vector2 mouseDelta)
    {
        drag -= mouseDelta.Y;
        int step = Mathf.Sign(drag);
        int nextLevel = Mathf.Clamp(currLevel+step,0,3);
    }   

    public override void OnInteractEnd()
    {
        GD.Print(drag);
        drag = 0.0f;
    }

}
