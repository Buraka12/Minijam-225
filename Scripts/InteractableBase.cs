using Godot;
using System;

public partial class InteractableBase : StaticBody3D , IInteractable
{
    [Export] protected MeshInstance3D tmesh;
    private Material highlight;
    public override void _Ready()
    {
        
        if (tmesh == null) tmesh = GetChild<MeshInstance3D>(0);
        highlight = GD.Load<Material>("res://Assets/Shaders/Outline.tres");
    }

    public virtual bool LocksCamera => false;
    public virtual void OnInteractStart(Player player) { }
    public virtual void OnInteractEnd() { }
    public virtual void OnMouseDrag(Vector2 mouseDelta) { }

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

}
