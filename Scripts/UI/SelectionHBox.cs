using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class SelectionHBox : HBoxContainer
{
	[Export] private Label _leftArrow;
	[Export] private Label _rightArrow;
	[Export] public Label ChoiceLabel;
	[Export] public string[] ChoiceList { get; set; }

	private int _choiceIndex = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		UpdateDisplay();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void BoxSelected()
	{
		_leftArrow.Visible = true;
		_rightArrow.Visible = true;
	}

	public void BoxDeselected()
	{
		_leftArrow.Visible = false;
		_rightArrow.Visible = false;
	}

	public void NavigateSelection(int dir)
	{
		_choiceIndex = Mathf.PosMod(_choiceIndex + dir, ChoiceList.Length);
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/NavigateButton.mp3"));
		UpdateDisplay();
	}

	private void UpdateDisplay()
	{
		if (ChoiceList.Length > _choiceIndex-1)
			ChoiceLabel.Text = ChoiceList[_choiceIndex];
	}
}
