using Godot;
using System;
using System.Collections.Generic;

public partial class CharacterSelectVBox : VBoxContainer
{
	[ExportGroup("Instance variables")]
	[Export] public int DeviceId = 0;

	[ExportGroup("Data")]
	[Export] public CharacterData[] CharacterList;
	
	[ExportGroup("Scene assets")]
	[Export] private Label _labelLeft;
	[Export] private Label _labelName;
	[Export] private Label _labelRight;
	[Export] private TextureRect _textureRectPortrait;
	[Export] private PackedScene _gameScene;

	private int _selectedIndex;
	private bool _joyInMotion = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		UpdateDisplay();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		// Handle input from this controller
		if (@event is InputEventJoypadButton joyButton && joyButton.Device == DeviceId)
		{
			if (!joyButton.IsPressed()) return;

			if (joyButton.ButtonIndex == JoyButton.DpadLeft)
			{
				Navigate(-1);
				GetViewport().SetInputAsHandled();
			}
			else if (joyButton.ButtonIndex == JoyButton.DpadRight)
			{
				Navigate(1);
				GetViewport().SetInputAsHandled();
			}
			else if (joyButton.ButtonIndex == JoyButton.A || joyButton.ButtonIndex == JoyButton.Start)
			{
				if (_gameScene != null)
					GetTree().ChangeSceneToPacked(_gameScene);
			}
		}
		else if (@event is InputEventJoypadMotion joyMotion && joyMotion.Device == DeviceId)
		{
			// Handle Analog Stick vertical navigation (with deadzone)
			if (Mathf.Abs(joyMotion.AxisValue) > 0.5f && !_joyInMotion)
			{
				if (joyMotion.Axis == JoyAxis.LeftX)
				{
					int direction = joyMotion.AxisValue > 0 ? 1 : -1;
					Navigate(direction);
					GetViewport().SetInputAsHandled();

					_joyInMotion = true;
				}
			}
			else if (Mathf.Abs(joyMotion.AxisValue) <= 0.1f && joyMotion.Axis == JoyAxis.LeftX)
			{
				_joyInMotion = false;
			}
		}
	}

	private void Navigate(int dir)
	{
		_selectedIndex = Mathf.PosMod(_selectedIndex + dir, CharacterList.Length);
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/NavigateButton.mp3"));
		UpdateDisplay();
	}

	private void UpdateDisplay()
	{
		_labelName.Text = CharacterList[_selectedIndex].Name;

		_textureRectPortrait.Texture = GD.Load<Texture2D>(CharacterList[_selectedIndex].PortraitLink);

		// Update DataManager.Instance with selected character
		if (DeviceId == 0)
			DataManager.Instance.CharacterDataP1 = CharacterList[_selectedIndex];
		else if (DeviceId == 1)
			DataManager.Instance.CharacterDataP2 = CharacterList[_selectedIndex];
	}
}
