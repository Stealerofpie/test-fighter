using System.Collections.Generic;
using Godot;

public partial class AddAbilityContainer : PanelContainer
{
	[Export] private VBoxContainer _vBox;
	[Export] private PackedScene _attackButton;
	
	private int _deviceID;
	private bool _joyInMotion = false;
	private AbilityVbox _mainBox;
	private List<AttackSelectionButton> _buttons = [];
	private int _focusedIndex = 0;
	private bool _buttonPressed = false;
	private ColorRect _overlay;

	public void Initialise(int deviceID, AbilityVbox mainBox, PanelContainer panelContainer)
	{
		_deviceID = deviceID;
		
		_mainBox = mainBox;
		_mainBox.SetInputDisabled(true);

		_overlay = panelContainer.GetNode<ColorRect>("Overlay");
		_overlay.Visible = true;

		InitialiseAbilities();

		UpdateVisualFocus();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		base._UnhandledInput(@event);

		if (!Visible) return;

		if (@event is InputEventJoypadButton joyButton && joyButton.Device == _deviceID)
		{
			if (joyButton.IsReleased())
			{
				_buttonPressed = false;
				return;
			}

			if (_buttonPressed) return;

			if (joyButton.ButtonIndex == JoyButton.A)
			{
				string attackName = _buttons[_focusedIndex].Text;

				// Add attack to player's chosen attacks
				DataManager.Instance.AddToAttackChosenList(_deviceID, attackName);
				DataManager.Instance.NewAttackAdded(_deviceID, attackName);

				// Generate another 3 if there are selections remaining or close window
				if (DataManager.Instance.GetNewAttacksRemaining(_deviceID) > 0)
				{
					// Clear current buttons
					foreach (var button in _buttons)
					{
						button.QueueFree();
					}

					// Create 3 more random buttons
					InitialiseAbilities();
					UpdateVisualFocus();
				}
				else
				{
					Visible = false;
					_overlay.Visible = false;
					_mainBox.SetInputDisabled(false);
					_mainBox.RepopulateBoxes();
				}

			}
			
			_buttonPressed = true;
			SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/PressButton.mp3"));
			GetViewport().SetInputAsHandled();
		}
		else if (@event is InputEventJoypadMotion joyMotion && joyMotion.Device == _deviceID)
		{
			// Handle Analog Stick vertical navigation (with deadzone)
			if (Mathf.Abs(joyMotion.AxisValue) > 0.5f && !_joyInMotion)
			{
				if (joyMotion.Axis == JoyAxis.LeftY)
				{
					int direction = joyMotion.AxisValue > 0 ? 1 : -1;
					Navigate(direction);
					GetViewport().SetInputAsHandled();

					_joyInMotion = true;
				}
			}
			else if (Mathf.Abs(joyMotion.AxisValue) <= 0.1f && joyMotion.Axis == JoyAxis.LeftY)
			{
				_joyInMotion = false;
			}
		}
	}

	private void Navigate(int direction)
	{
		if (_buttons.Count == 0) return;

		_focusedIndex = Mathf.PosMod(_focusedIndex + direction, _buttons.Count);

		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/NavigateButton.mp3"));

		UpdateVisualFocus();
	}

	private void UpdateVisualFocus()
	{
		for (int i = 0; i < _buttons.Count; i++)
		{
			if (i == _focusedIndex)
			{
				// Set button visual state to "Hover" or draw custom focus highlight
				_buttons[i].SetFocused();
			}
			else
			{
				_buttons[i].SetUnfocused();
			}
		}
	}

	private void InitialiseAbilities()
	{
		// Reset
		_buttons.Clear();
		_focusedIndex = 0;

		// Select three random attacks from the player's full attack list
		List<string> newAttacks = [];
		RandomNumberGenerator rng = new();
		var fullAttackList = DataManager.Instance.GetRemainingAttackList(_deviceID);
		
		// Generate three random numbers and ensure they are unique
		HashSet<int> uniqueRands = [];
		
		while (uniqueRands.Count < DataManager.Instance.NewAttacksPerRound)
		{
			uniqueRands.Add(rng.RandiRange(0, fullAttackList.Count-1));
		}
		
		// Add each to new attacks
		foreach (int index in uniqueRands)
		{
			newAttacks.Add(fullAttackList[index]);
		}

		// Add the three attacks to menu
		foreach (string attackName in newAttacks)
		{
			AttackSelectionButton attackBtn = _attackButton.Instantiate<AttackSelectionButton>();
			attackBtn.Text = attackName;
			_vBox.AddChild(attackBtn);
			_buttons.Add(attackBtn);
		}
	}
}
