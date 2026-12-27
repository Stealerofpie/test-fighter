using Godot;
using System;
using System.Collections.Generic;

public partial class AbilityVbox : VBoxContainer
{
	[Export] public string PlayerName;
	[Export] private int _deviceID = 0;

	[Export] private Label _playerLabel;
	[Export] private CenterContainer _centreContainer;
	[Export] private PanelContainer _panelContainer;
	[Export] private ControllerContainer _controllerContainer;
	[Export] private PackedScene _addAbilityScene;
	[Export] private Label _categoryLabel;

	public bool InputDisabled { get; private set; } = false;
	public void SetInputDisabled(bool value)
	{
		InputDisabled = value;
		_boxList[_typeListIndex].InputDisabled = value;
	}

	private int _typeListIndex = 0;
	private List<VBoxLeft> _boxList = [];

	private bool _leftStickInAction = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_playerLabel.Text = PlayerName;

		foreach (Node child in _centreContainer.GetChildren())
		{
			if (child is VBoxLeft vBox)
			{
				_boxList.Add(vBox);
				vBox.DeviceId = _deviceID;
			}
		}

		_controllerContainer.DeviceID = _deviceID;
		_controllerContainer.UpdateDisplay();

		AddAbilityContainer addAbilityContainer = _addAbilityScene.Instantiate<AddAbilityContainer>();
		addAbilityContainer.Initialise(_deviceID, this, _panelContainer);
		_panelContainer.CallDeferred(MethodName.AddChild,addAbilityContainer);

		UpdateBoxDisplay();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (InputDisabled) return;

		// Switch categories with bumpers, dpad or left and right on stick
		if (@event is InputEventJoypadButton joyButton && joyButton.Device == _deviceID)
		{
			if (!joyButton.IsPressed()) return;

			// Switch between attack categories (melee, ranged, movement, ability)
			if (joyButton.ButtonIndex == JoyButton.LeftShoulder || joyButton.ButtonIndex == JoyButton.DpadLeft)
			{
				NavigateTypeList(-1);
				GetViewport().SetInputAsHandled();
			}
			else if (joyButton.ButtonIndex == JoyButton.RightShoulder || joyButton.ButtonIndex == JoyButton.DpadRight)
			{
				NavigateTypeList(1);
				GetViewport().SetInputAsHandled();
			}
		}
		else if (@event is InputEventJoypadMotion joypadMotion && joypadMotion.Device == _deviceID)
		{
			if (joypadMotion.Axis == JoyAxis.LeftX)
			{
				// Check for deadzone and not already pressed
				if (Mathf.Abs(joypadMotion.AxisValue) >= 0.5)
				{
					if (!_leftStickInAction)
					{
						if (joypadMotion.AxisValue > 0)
						{
							NavigateTypeList(1);
							GetViewport().SetInputAsHandled();
						}
						else
						{
							NavigateTypeList(-1);
							GetViewport().SetInputAsHandled();
						}
						
						_leftStickInAction = true;
					}
				}
				else
				{
					// Reset if under deadzone
					_leftStickInAction = false;
				}
			}
		}
	}

	private void NavigateTypeList(int dir)
	{
		if (_boxList.Count == 0) return;

		_typeListIndex = Mathf.PosMod(_typeListIndex + dir, _boxList.Count);

		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/NavigateButton.mp3"));

		UpdateBoxDisplay();
	}

	private void UpdateBoxDisplay()
	{
		for (int i = 0; i < _boxList.Count; i++)
		{
			if (i == _typeListIndex)
			{
				_boxList[i].Visible = true;
				_categoryLabel.Text = $"< {_boxList[i].CategoryName} >";
			}
			else
			{
				_boxList[i].Visible = false;
			}
		}
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void RepopulateBoxes()
	{
		foreach (var box in _boxList)
		{
			box.PopulateButtons();
		}
	}
}
