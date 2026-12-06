using Godot;
using System;

public partial class RoundGauge : InteractableBase
{   
    
    [Export]public Node3D needlePivot;

    public override void _Ready()
    {
        
    }


    public void UpdateValue(float currentValue, float minVal, float maxVal, float dt)
    {
        float t = Mathf.InverseLerp(minVal, maxVal, currentValue);
        float targetY = Mathf.Clamp(Mathf.Lerp(90f, -45f, t), -95f, 90f);

        // Mekanik ibre hissi için anlık zıplamak yerine yumuşak geçiş:
        Vector3 rot = needlePivot.RotationDegrees;
        rot.Y = Mathf.Lerp(rot.Y, targetY, dt * 12f);
        needlePivot.RotationDegrees = rot;
    }
}
