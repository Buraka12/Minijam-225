using Godot;
using System;

public enum ObjectType
{
    ThrothleLever,
    WaterValve,
    SteamValve,
}
public partial class UseableObjects : StaticBody3D , IInteractable
{
    private MeshInstance3D tmesh;
    private Material highlight;

    [Export] private ObjectType Type;

    public event Action OnWaterValveUsed;
    public event Action OnSteamValveUsed;
    public event Action OnThrotleLeverUsed;

    public override void _Ready()
    {
        
        if (tmesh == null)
        {
            tmesh = GetChild<MeshInstance3D>(0);
            highlight = GD.Load<Material>("res://Assets/Shaders/Outline.tres");
        }
    }

    public void setHighlight(bool state)
    {
        if (tmesh != null)
        {
            if (state)
            {
                tmesh.MaterialOverlay = highlight;
            }
            else
            {
                tmesh.MaterialOverlay = null;
            }
        }
    }

    public void interact(Player player)
    {
        switch (Type)
        {
            case ObjectType.ThrothleLever:
            OnThrotleLeverUsed?.Invoke();
            break;

            case ObjectType.SteamValve:
            OnSteamValveUsed?.Invoke();
            break;

            case ObjectType.WaterValve:
            Tween tween = GetTree().CreateTween();
            //tween.TweenProperty(tmesh,"rotation",new Vector3(Mathf.DegToRad(30.0f),0.0f,0.0f),1.0);
            tween.TweenProperty(tmesh,"rotation:x",Mathf.DegToRad(Mathf.RadToDeg(tmesh.Rotation.X) + 360.0f),1.5);
            OnWaterValveUsed?.Invoke();
            break;
        
        }
    }
}
