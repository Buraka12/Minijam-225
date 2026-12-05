using Godot;
using System;

public interface IInteractable
{
    void OnInteractStart(Player player);
    void OnInteractEnd();
    void OnMouseDrag(Vector2 mouseDelta);
    bool LocksCamera{get;}
    void SetHighlight(bool state);
}