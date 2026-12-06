using Godot;
using System;

public partial class RoundGauge : StaticBody3D , IInteractable
{   
    
    [Export]public Node3D needlePivot;

    public virtual void OnInteractStart(Player player) { }
    public virtual void OnInteractEnd() { }
    public virtual void OnMouseDrag(Vector2 mouseDelta) { }

    [Export] protected MeshInstance3D tmesh;
    private Material highlight;

    public override void _Ready()
    {
        if (tmesh == null) tmesh = GetChild<MeshInstance3D>(0);
        highlight = GD.Load<Material>("res://Assets/Shaders/Outline.tres");
    }

    public void SetHighlight(bool state)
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

    public void UpdateValue(float currentValue, float minVal, float maxVal, float dt)
    {
        float t = Mathf.InverseLerp(minVal, maxVal, currentValue);
        float targetY = Mathf.Clamp(Mathf.Lerp(90f, -90f, t), -95f, 90f);

        // Mekanik ibre hissi için anlık zıplamak yerine yumuşak geçiş:
        Vector3 rot = needlePivot.RotationDegrees;
        rot.Y = Mathf.Lerp(rot.Y, targetY, dt * 12f);
        needlePivot.RotationDegrees = rot;
    }
}
