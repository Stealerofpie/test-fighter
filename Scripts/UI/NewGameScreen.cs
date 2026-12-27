using Godot;
using System;
using System.Collections.Generic;

public partial class NewGameScreen : Control
{
	[Export] PackedScene _levelSetupScene;

	private List<SelectionHBox> _optionList = [];
	private int _selectedIndex = 0;
	private bool _joyYInMotion = false;
	private bool _joyXInMotion = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Populate option list from child nodes
		var mainContainer = GetNode<MarginContainer>("MarginContainer").GetNode<VBoxContainer>("MainContainer");

		foreach (Node child in mainContainer.GetChildren())
		{
			if (child is VBoxContainer box)
			{
				foreach (Node boxChild in box.GetChildren())
				{
					if (boxChild is SelectionHBox sBox)
					{
						_optionList.Add(sBox);
					}
				}
			}
		}

		UpdateDisplay();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		base._UnhandledInput(@event);

		// Handle joymotion with deadzone
		if (@event is InputEventJoypadMotion joyMotion)
		{
			// Handle Y Axis
			if (Mathf.Abs(joyMotion.AxisValue) > 0.5f && joyMotion.Axis == JoyAxis.LeftY && !_joyYInMotion)
			{
				int dir = joyMotion.AxisValue > 0 ? 1 : -1;
				Navigate(dir);
				GetViewport().SetInputAsHandled();
				_joyYInMotion = true;
			}
			else if (Mathf.Abs(joyMotion.AxisValue) < 0.3f && joyMotion.Axis == JoyAxis.LeftY)
			{
				_joyYInMotion = false;
			}

			// Handle X axis
			if (Mathf.Abs(joyMotion.AxisValue) > 0.5f && joyMotion.Axis == JoyAxis.LeftX && !_joyXInMotion)
			{
				int dir = joyMotion.AxisValue > 0 ? 1 : -1;
				_optionList[_selectedIndex].NavigateSelection(dir);
				GetViewport().SetInputAsHandled();
				_joyXInMotion = true;
			}
			else if (Mathf.Abs(joyMotion.AxisValue) < 0.3f && joyMotion.Axis == JoyAxis.LeftX)
			{
				_joyXInMotion = false;
			}
		}

		// Handle joypad buttons
		if (@event is InputEventJoypadButton btn)
		{
			if (!btn.IsPressed()) return;

			if (btn.ButtonIndex == JoyButton.DpadUp)
			{
				Navigate(-1);
				GetViewport().SetInputAsHandled();
			}
			else if (btn.ButtonIndex == JoyButton.DpadDown)
			{
				Navigate(1);
				GetViewport().SetInputAsHandled();
			}
			else if (btn.ButtonIndex == JoyButton.DpadLeft)
			{
				_optionList[_selectedIndex].NavigateSelection(-1);
				GetViewport().SetInputAsHandled();
			}
			else if (btn.ButtonIndex == JoyButton.DpadRight)
			{
				_optionList[_selectedIndex].NavigateSelection(1);
				GetViewport().SetInputAsHandled();
			}
			else if (btn.ButtonIndex == JoyButton.Start || btn.ButtonIndex == JoyButton.A)
			{
				foreach (var option in _optionList)
				{
					switch (option.Name)
					{
						case "WinsSelectionHBox":
							
							if (int.TryParse(option.ChoiceLabel.Text, out int result))
							{
								DataManager.Instance.TotalWinsRequired = result;
							}
							
						break;

						case "LevelSelectionHBox":
							
							if (Enum.TryParse(option.ChoiceLabel.Text, true, out LevelType level))
							{
								DataManager.Instance.SetLevel(level);
							}
							else
							{
								DataManager.Instance.SetLevel(LevelType.Forest);
							}
							
							break;
					}
				}
				
				SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/PressButton.mp3"));
			
				BeginGame();
			}
		}
	}

	private void Navigate(int dir)
	{
		_selectedIndex = Mathf.PosMod(_selectedIndex + dir, _optionList.Count);
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/NavigateButton.mp3"));
		UpdateDisplay();
	}

	private void UpdateDisplay()
	{
		for (int i = 0; i < _optionList.Count; i++)
		{
			if (i == _selectedIndex)
				_optionList[i].BoxSelected();
			else
				_optionList[i].BoxDeselected();
		}
	}

	private void BeginGame()
	{
		GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToPacked, _levelSetupScene);
	}
}
