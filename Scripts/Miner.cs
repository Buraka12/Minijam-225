using Godot;
using System;

public partial class Miner : Node3D
{
    [Export] public UseableObjects ThrotleLever;
    [Export] public UseableObjects WaterValve;
    [Export] public UseableObjects SteamValve;
    public override void _Ready()
    {
        WaterValve.OnWaterValveUsed += UseWater;
        SteamValve.OnSteamValveUsed += UseSteam;
        ThrotleLever.OnThrotleLeverUsed += UseThrotle;
    }

    public void UseThrotle()
    {
        GD.Print("Throtle");
    }
    public void UseWater()
    {
        GD.Print("Water");
    }
    public void UseSteam()
    {
        GD.Print("Steam");
    }

    public override void _ExitTree()
    {
        if(ThrotleLever != null) ThrotleLever.OnThrotleLeverUsed -= UseThrotle;
        if(WaterValve != null) WaterValve.OnWaterValveUsed -= UseWater;
        if(SteamValve != null) SteamValve.OnSteamValveUsed -= UseSteam;
        
    }


}
