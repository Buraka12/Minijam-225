using Godot;
using System;

public partial class WaterValve : InteractableBase
{

    public event Action OnWaterUsed;

    public override void _Ready()
    {
        base._Ready();
    }


    public override void OnInteractStart(Player player)
    {
        Tween tween = GetTree().CreateTween();
        GD.Print(tmesh.Rotation.X);
        tween.TweenProperty(tmesh,"rotation:x",Mathf.DegToRad(40f) ,0.5).AsRelative();
        tween.TweenCallback(Callable.From(() =>GD.Print(tmesh.Rotation.X)));

        tween.TweenProperty(tmesh,"rotation:x",Mathf.DegToRad(5f) ,0.5).AsRelative();
        tween.TweenCallback(Callable.From(() =>GD.Print(tmesh.Rotation.X)));

        tween.TweenProperty(tmesh,"rotation:x",Mathf.DegToRad(180f) ,1).AsRelative();
        tween.TweenCallback(Callable.From(() =>GD.Print(tmesh.Rotation.X)));

        OnWaterUsed?.Invoke();
    }



}
