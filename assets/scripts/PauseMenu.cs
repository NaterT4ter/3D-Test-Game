using Godot;
using System;

public partial class PauseMenu : Control
{
	[Signal] public delegate void ResumeButtonPressedEventHandler();
	[Signal] public delegate void SettingsButtonPressedEventHandler();

	[Signal] public delegate void QuitButtonPressedEventHandler();

	public void OnResumeButtonPressed()
	{
		EmitSignal(SignalName.ResumeButtonPressed);
	}

	public void OnSettingsButtonPressed()
	{
		EmitSignal(SignalName.SettingsButtonPressed);
	}

	public void OnQuitButtonPressed()
	{
		EmitSignal(SignalName.QuitButtonPressed);
	}
}
