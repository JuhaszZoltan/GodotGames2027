using System;
using Godot;

/// <summary>Gombok egymás alatt: a könyv választásai és a csata mozdulatai is ilyenek.</summary>
public partial class ChoiceList : VBoxContainer
{
    public void Clear()
    {
        foreach (Node oldButton in GetChildren())
        {
            oldButton.QueueFree();
        }
    }

    public Button Add(string text, Action onPressed)
    {
        Button button = new()
        {
            Text = text,
            Alignment = HorizontalAlignment.Left
        };

        button.Pressed += onPressed;
        AddChild(button);
        return button;
    }
}
