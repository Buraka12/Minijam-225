using Godot;
using System;

public partial class SteamRope : InteractableBase
{
    public override bool LocksCamera => true;
    public event Action<bool> OnPullStateChanged;
    public bool IsPulling { get; private set; }

    private Vector3 basePos;
    public override void _Ready()
    {
        base._Ready();

        basePos = tmesh.Position;
    }

    public override void OnInteractStart(Player player)
    {
        IsPulling = true;
        OnPullStateChanged?.Invoke(IsPulling);
        Tween tween = GetTree().CreateTween();
        tween.TweenProperty(tmesh,"position",new Vector3(basePos.X,basePos.Y-0.2f,basePos.Z),0.1);
        GD.Print("started");
    }

    public override void OnInteractEnd()
    {
        IsPulling = false;
        OnPullStateChanged?.Invoke(IsPulling);
        Tween tween = GetTree().CreateTween();
        tween.TweenProperty(tmesh,"position",basePos,0.1);
        GD.Print("ended");
    }

}
