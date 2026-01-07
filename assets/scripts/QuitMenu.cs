using Godot;
using System;

public partial class QuitMenu : Control
{
[Signal] public delegate void YesButtonPressedEventHandler();
[Signal] public delegate void NoButtonPressedEventHandler();

public void OnYesButtonPressed()
{
	EmitSignal(SignalName.YesButtonPressed);
}

public void OnNoButtonPressed()
{
	EmitSignal(SignalName.NoButtonPressed);
}
}
