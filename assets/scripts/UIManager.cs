using Godot;
using System;

public partial class UIManager : CanvasLayer
{
	public static UIManager Instance { get; private set;}

	// Reference to UI menus
	[Export] public PauseMenu pauseMenu;
	[Export] public SettingsMenu settingsMenu;
	[Export] public QuitMenu quitMenu;

	[Export] public HSlider musicSlider;
	[Export] public HSlider sfxSlider;

	private bool isPaused = false;
	private AudioManager audioManager;


	// Track current menu state
	private enum MenuState { None, PauseMenu, SettingsMenu, QuitMenu }
	private MenuState menuState;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;

		audioManager = GetNode<AudioManager>("/root/AudioManager");

		// Hide all menus at start
		pauseMenu.Hide();
		settingsMenu.Hide();
		quitMenu.Hide();

		// Connect signals
		pauseMenu.ResumeButtonPressed += OnResumeButtonPressed;
		pauseMenu.SettingsButtonPressed += OnSettingsButtonPressed;
		pauseMenu.QuitButtonPressed += OnQuitButtonPressed;
		settingsMenu.SettingsBackButtonPressed += OnSettingsBackButtonPressed;
		quitMenu.YesButtonPressed += OnYesButtonPressed;
		quitMenu.NoButtonPressed += OnNoButtonPressed;
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	// Displays different menus based on input and button signals
	public override void _UnhandledInput(InputEvent @event)
	{

		if (Input.IsActionJustPressed("pause"))
		{
			if (menuState == MenuState.None)
			{
				OnPauseButtonPressed();
			}

			else if (menuState == MenuState.PauseMenu)
			{
				OnResumeButtonPressed();
			}

			else if (menuState == MenuState.SettingsMenu)
			{
				OnSettingsBackButtonPressed();
			}

			else if (menuState == MenuState.QuitMenu)
			{
				OnNoButtonPressed();
			}
		}

	}

	// Pause Menu

	private void OnPauseButtonPressed()
	{
		audioManager.musicPlayer.StreamPaused = true;
		audioManager.PlaySFX("ui_pause");
		menuState = MenuState.PauseMenu;
		isPaused = !isPaused;
		pauseMenu.Visible = isPaused;
		GetTree().Paused = isPaused;
		//GD.Print(menuState);
	}
	private void OnResumeButtonPressed()
	{
		audioManager.musicPlayer.StreamPaused = false;
		audioManager.PlaySFX("ui_unpause");
		menuState = MenuState.None;
		isPaused = !isPaused;
		pauseMenu.Visible = false;
		GetTree().Paused = isPaused;
		//GD.Print(menuState);
	}

	private void OnSettingsButtonPressed()
	{
		if (!isPaused) return;

		audioManager.PlaySFX("ui_click");
		menuState = MenuState.SettingsMenu;
		pauseMenu.Visible = false;
		settingsMenu.Visible = true;
		//GD.Print(menuState);
	}

	private void OnQuitButtonPressed()
	{
		if (!isPaused) return;

		audioManager.PlaySFX("ui_click");
		menuState = MenuState.QuitMenu;
		pauseMenu.Visible = false;
		quitMenu.Visible = true;
		//GD.Print(menuState);
	}


	// Settings Menu
	private void OnSettingsBackButtonPressed()
	{
		audioManager.PlaySFX("ui_click");
		menuState = MenuState.PauseMenu;
		settingsMenu.Visible = false;
		pauseMenu.Visible = true;
		//GD.Print(menuState);
	}


	// Quit Menu
	private void OnYesButtonPressed()
	{
		audioManager.PlaySFX("ui_click");
		GetTree().Quit();
	}

	private void OnNoButtonPressed()
	{
		audioManager.PlaySFX("ui_click");
		menuState = MenuState.PauseMenu;
		quitMenu.Visible = false;
		pauseMenu.Visible = true;
		//GD.Print(menuState);
	}

	
}
