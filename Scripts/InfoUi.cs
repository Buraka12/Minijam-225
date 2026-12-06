using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;

public partial class InfoUi : Control
{
	[Export] private Label _titleLabel;
	[Export] private RichTextLabel _contextLabel;

	[Export] private Player _player;

	private Dictionary<string, ItemData> _items = new();

	private class ItemData
	{
		public string Name { get; set; } = "";
		public string Context { get; set; } = "";
	}

	public override void _Ready()
	{
		Hide();
		LoadInfo("res://Info.json");
	}

	public override void _Process(double delta)
	{
		if (_player == null) return;
		var ray = _player.InteractionRay;
		if (Visible && Input.IsActionJustPressed("Inspect")){
			HideInfo();
		}
		else if (ray != null && ray.IsColliding() && Input.IsActionJustPressed("Inspect"))
		{
			var item = ray.GetCollider() as Node;
			if (item != null)
			{
				ShowInfo(item.Name);
			}
		}
	}

	public void ShowInfo(string itemID){
		if(!_items.TryGetValue(itemID,out var data)){
			GD.PushWarning($"ID didn't match! {itemID}");
			return;
		}

		_titleLabel.Text = data.Name;
		_contextLabel.Text = data.Context;
		Show();
	}

	public void HideInfo(){
		Hide();
	}

	public void LoadInfo(string path)
	{
		if (!FileAccess.FileExists(path))
		{
			GD.PushError($"JSON Couldn't Found! : {path}");
			return;
		}

		using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
		string jsonText = file.GetAsText();

		var parsed = JsonSerializer.Deserialize<Dictionary<string, ItemData>>(jsonText);
		if (parsed != null)
		{
			_items = parsed;
		}
	}
}