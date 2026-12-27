using Godot;
using System;

public partial class ControllerContainer : MarginContainer
{	
	public int DeviceID { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (EventBus.Instance != null)
		{
			EventBus.Instance.AbilityChanged += OnAbilityChanged;
		}
	}

	public override void _ExitTree()
	{
		EventBus.Instance.AbilityChanged -= OnAbilityChanged;
		base._ExitTree();
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnAbilityChanged()
	{
		UpdateDisplay();
	}

	public void UpdateDisplay()
	{
		if (DataManager.Instance == null) return;

		switch (DeviceID)
		{
			case 0:
				GetNode<Sprite2D>("ControllerBottom").Visible = DataManager.Instance.CurrentAbilitiesP1.AssignedA is not AttackNull;
				GetNode<Sprite2D>("ControllerLeft").Visible = DataManager.Instance.CurrentAbilitiesP1.AssignedX is not AttackNull;
				GetNode<Sprite2D>("ControllerTop").Visible = DataManager.Instance.CurrentAbilitiesP1.AssignedY is not AttackNull;
				GetNode<Sprite2D>("ControllerRight").Visible = DataManager.Instance.CurrentAbilitiesP1.AssignedB is not AttackNull;
				break;
			
			case 1:
				GetNode<Sprite2D>("ControllerBottom").Visible = DataManager.Instance.CurrentAbilitiesP2.AssignedA is not AttackNull;
				GetNode<Sprite2D>("ControllerLeft").Visible = DataManager.Instance.CurrentAbilitiesP2.AssignedX is not AttackNull;
				GetNode<Sprite2D>("ControllerTop").Visible = DataManager.Instance.CurrentAbilitiesP2.AssignedY is not AttackNull;
				GetNode<Sprite2D>("ControllerRight").Visible = DataManager.Instance.CurrentAbilitiesP2.AssignedB is not AttackNull;
				break;
		}
	}
}
