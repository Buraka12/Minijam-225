using Godot;
using System;

public enum ObjectType
{
    MineScreen,
    WaterPipe,
    SteamPipe,
}
public partial class UseableObjects : StaticBody3D , IInteractable
{
    private MeshInstance3D tmesh;
    private Material highlight;

    [Export] private ObjectType Type;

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
            case ObjectType.MineScreen:
            GD.Print("ÇookBüyükPornoDönüyorBurda");
            break;

            case ObjectType.SteamPipe:
            //
            break;

            case ObjectType.WaterPipe:
            //
            break;
        
        }
    }
}
