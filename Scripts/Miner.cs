using Godot;
using System;

public partial class Miner : Node3D
{
    
    [Export] public ThrotleLever ThrotleLever;
    [Export] public WaterValve WaterValve;
    [Export] public SteamRope SteamRope;
   
    public override void _Ready()
    {
        WaterValve.OnWaterUsed += UseWater;
        SteamRope.OnPullStateChanged += UseSteam;
        ThrotleLever.OnThrotleChanged += UseThrotle; 
       
    }

    public void UseThrotle(int newLevel)
    {
        GD.Print("Throtle:" + newLevel);
    }
    public void UseWater()
    {
        GD.Print("Water");
    }
    public void UseSteam(bool newSteam)
    {
        GD.Print("steamstate:" + newSteam);
    }

    public override void _ExitTree()
    {
        if(ThrotleLever != null) ThrotleLever.OnThrotleChanged -= UseThrotle;
        if(WaterValve != null) WaterValve.OnWaterUsed -= UseWater;
        if(SteamRope != null) SteamRope.OnPullStateChanged -= UseSteam;

    }


}
