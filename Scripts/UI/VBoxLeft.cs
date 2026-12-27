using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class VBoxLeft : VBoxContainer
{
	public enum BoxType { Melee, Ranged, Movement, Ability }

	[Export] private BoxType _boxType;
	[Export] private PackedScene _gameScene;
	[Export] private ScrollContainer _scrollContainer;
	[Export] private PackedScene _attackButton;

	public int DeviceId { get; set; } = 0;
	public bool InputDisabled { get; set; } = false;

	private List<AttackSelectionButton> _buttons = [];
	private int _focusedIndex = 0;
	private bool _joyInMotion = false;

	public string CategoryName => _boxType.ToString();

	public override void _Ready()
	{
		PopulateButtons();

		UpdateVisualFocus(ensureVis: false);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Visible || InputDisabled) return;

		// Handle input from this controller
		if (@event is InputEventJoypadButton joyButton && joyButton.Device == DeviceId)
		{
			if (!joyButton.IsPressed()) return;

			if (joyButton.ButtonIndex == JoyButton.DpadUp)
			{
				Navigate(-1);
				GetViewport().SetInputAsHandled();
			}
			else if (joyButton.ButtonIndex == JoyButton.DpadDown)
			{
				Navigate(1);
				GetViewport().SetInputAsHandled();
			}
			else if (joyButton.ButtonIndex == JoyButton.A ||
					 joyButton.ButtonIndex == JoyButton.X ||
					 joyButton.ButtonIndex == JoyButton.Y ||
					 joyButton.ButtonIndex == JoyButton.B)
			{
				SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/AttackAssigned.wav"));
				AssignButton(joyButton.ButtonIndex);
				GetViewport().SetInputAsHandled();
			}
			else if (joyButton.ButtonIndex == JoyButton.Start)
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

	private void UpdateVisualFocus(bool ensureVis = true)
	{
		for (int i = 0; i < _buttons.Count; i++)
		{
			if (i == _focusedIndex)
			{
				// Set button visual state to "Hover" or draw custom focus highlight
				_buttons[i].SetFocused();

				if (ensureVis) _scrollContainer.EnsureControlVisible(_buttons[i]);
			}
			else
			{
				_buttons[i].SetUnfocused();
			}
		}
	}

	private void AssignButton(JoyButton joyButton)
	{
		PlayerAbilities abilities = DeviceId == 0 ? DataManager.Instance.CurrentAbilitiesP1 : DataManager.Instance.CurrentAbilitiesP2;

		if (_buttons.Count > 0 && _focusedIndex < _buttons.Count)
		{
			Attack attack = AbilityData.GetAttack(_buttons[_focusedIndex].Text);

			if (abilities.CheckAndUnassign(attack, out JoyButton btn))
				EventBus.Instance.EmitAbilityChanged();

			abilities.Assign(joyButton, attack);
			EventBus.Instance.EmitAbilityChanged();
		}
	}

	public void PopulateButtons()
	{
		// Clear children and reset button list
		_focusedIndex = 0;
		
		foreach (var child in GetChildren())
		{
			child.QueueFree();
		}

		_buttons.Clear();

		// Get lists for roguemode or all depending on setting
		List<string> meleeAttacks;
		List<string> rangedAttacks;
		List<string> movementAttacks;
		List<string> abilityAttacks;

		if (DataManager.Instance.GameSettings.RogueMode)
		{
			meleeAttacks = DataManager.Instance.GetChosenAttacks(DeviceId, "melee");
			rangedAttacks = DataManager.Instance.GetChosenAttacks(DeviceId, "ranged");
			movementAttacks = DataManager.Instance.GetChosenAttacks(DeviceId, "movement");
			abilityAttacks = DataManager.Instance.GetChosenAttacks(DeviceId, "ability");
		}
		else
		{
			meleeAttacks = [.. AbilityData.Melee.AttackList.Keys];
			rangedAttacks = [.. AbilityData.Ranged.AttackList.Keys];
			movementAttacks = [.. AbilityData.Movement.AttackList.Keys];
			abilityAttacks = [.. AbilityData.Ability.AttackList.Keys];
		}


		// Populate buttons
		switch (_boxType)
		{
			case BoxType.Melee:
				foreach (string attackName in meleeAttacks)
				{
					AttackSelectionButton attackBtn = _attackButton.Instantiate<AttackSelectionButton>();
					attackBtn.Text = attackName;
					AddChild(attackBtn);
					_buttons.Add(attackBtn);
				}
			break;
			case BoxType.Ranged:
				foreach (string attackName in rangedAttacks)
				{
					AttackSelectionButton attackBtn = _attackButton.Instantiate<AttackSelectionButton>();
					attackBtn.Text = attackName;
					AddChild(attackBtn);
					_buttons.Add(attackBtn);
				}
			break;
			case BoxType.Movement:
				foreach (string attackName in movementAttacks)
				{
					AttackSelectionButton attackBtn = _attackButton.Instantiate<AttackSelectionButton>();
					attackBtn.Text = attackName;
					AddChild(attackBtn);
					_buttons.Add(attackBtn);
				}
			break;
			case BoxType.Ability:
				foreach (string attackName in abilityAttacks)
				{
					AttackSelectionButton attackBtn = _attackButton.Instantiate<AttackSelectionButton>();
					attackBtn.Text = attackName.ToString();
					AddChild(attackBtn);
					_buttons.Add(attackBtn);
				}
			break;
		}

		UpdateVisualFocus(ensureVis: false);
	}	
}
