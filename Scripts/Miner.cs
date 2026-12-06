using Godot;
using System;
using System.Net.NetworkInformation;

public partial class Miner : Node3D
{
    [ExportGroup("Objects")]
    [Export] public ThrottleLever ThrottleLever;
    [Export] public WaterValve WaterValve;
    [Export] public SteamRope SteamRope;

    [ExportGroup("CheckObject")]
    [Export] private int currentThrottle = 0;
    [Export] private bool isWaterOpen = false;
    [Export] private bool isSteamPulling = false;

    [ExportGroup("GameVaribles")]
    [Export] public float Hp { get; private set; } = 100f; //0-100
    [Export] public float Temperature { get; private set; } = 45f; //45-120 C
    [Export] public float Humidity { get; private set; } = 100f; //5-100
    [Export] public float Pressure { get; private set; } = 10f;
    [Export] public float CurrentSpeed { get; private set; } = 10f; //10-100

    [ExportGroup("Biomes")]
    [Export] private float ambientHeat = 5f;

    [ExportGroup("Speed")]
    [Export] private float[] speedPerLevel = { 0f, 2f, 5f, 9f };

    [ExportGroup("Heat")]
    [Export] private float heatPerSpeed = 1.5f;
    [Export] private float waterCoolRate = 20f;


    [ExportGroup("Water")]
    [Export] private float pressureDropPerSpeed = 20f;
    [Export] private float waterHumidityRate = 20f;

    [ExportGroup("Steam")]
    [Export] private float steamHeatRate = 20f;
    [Export] private float steamHumidityRate = 20f;

    [Export] private float steamPressureRate = 20f;


    [ExportGroup("Others")]
    [Export] private bool isGameOver = false;

    public override void _Ready()
    {
        WaterValve.OnWaterStateChanged += UseWater;
        SteamRope.OnPullStateChanged += UseSteam;
        ThrottleLever.OnThrotleChanged += UseThrottle;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (isGameOver) return;

        //biome changes


        CurrentSpeed = speedPerLevel[currentThrottle];
        Temperature += CurrentSpeed * heatPerSpeed * dt;
        Pressure -= CurrentSpeed * pressureDropPerSpeed * dt;

        if (isWaterOpen)
        {
            Temperature -= waterCoolRate * dt;
            Humidity += waterHumidityRate * dt;
        }

        if (isSteamPulling)
        {

            Temperature += steamHeatRate * dt;

            Humidity += steamHumidityRate * dt;

            Pressure += steamPressureRate * dt;

            //damage to worms
        }

        if(Pressure >= 100) isGameOver = true;
        
        if(Temperature >= 100f){} //take damage

        GD.Print("Temp: " + Temperature + "  Hum: " + Humidity + "  Pres: " + Pressure);
    }


    public void UseThrottle(int newLevel)
    {
        currentThrottle = newLevel;
    }
    public void UseWater(bool newWater)
    {
        isWaterOpen = newWater;
    }
    public void UseSteam(int newSteam)
    {
        isSteamPulling = Convert.ToBoolean(newSteam);
    }

    public override void _ExitTree()
    {
        if (ThrottleLever != null) ThrottleLever.OnThrotleChanged -= UseThrottle;
        if (WaterValve != null) WaterValve.OnWaterStateChanged -= UseWater;
        if (SteamRope != null) SteamRope.OnPullStateChanged -= UseSteam;
    }
}
