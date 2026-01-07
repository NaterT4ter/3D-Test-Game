using Godot;
using System;

public partial class SettingsMenu : Control
{
	[Export] public HSlider musicSlider;
	[Export] public HSlider sfxSlider;


	// Signals
	[Signal] public delegate void SettingsBackButtonPressedEventHandler();
	
	public override void _Ready()
	{
		// Connect slider signals
		musicSlider.ValueChanged += OnMusicSliderValueChanged;
		sfxSlider.ValueChanged += OnSFXSliderValueChanged;
	}
	public void OnSettingsBackButtonPressed()
	{
		EmitSignal(SignalName.SettingsBackButtonPressed);
	}

	// Audio Settings
	public void OnMusicSliderValueChanged(double value)
	{
		AudioManager.Instance.SetMusicVolume((float)value);
	}

	public void OnSFXSliderValueChanged(double value)
	{
		AudioManager.Instance.SetSFXVolume((float)value);
	}
}
