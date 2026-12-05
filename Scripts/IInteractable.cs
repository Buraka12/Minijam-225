using Godot;
using System;

public interface IInteractable
{
    void OnInteractStart(Player player);
    void OnInteractEnd();
    void OnMouseDrag(Vector2 mouseDelta);
    void SetHighlight(bool state);
}