using Godot;
using System;

public interface IInteractable
{
    void interact(Player player);
    void setHighlight(bool state);
}