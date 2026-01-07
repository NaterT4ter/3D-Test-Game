using Godot;
using System;
using System.Collections.Generic;
using System.Data.Common;

public partial class AudioManager : Node
{
	public static AudioManager Instance { get; private set; }
	[Export] public AudioStreamPlayer musicPlayer;
	[Export] public AudioStreamPlayer sfxPlayer;


	public Dictionary<string, AudioStream> musicLibrary = new Dictionary<string, AudioStream>();
	public Dictionary<string, AudioStream> sfxLibrary = new Dictionary<string, AudioStream>();

	private int musicBusIndex;
	private int sfxBusIndex;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;

		// Assign audio buses and retrieve their indexes
		musicPlayer.Bus = "Music";
		sfxPlayer.Bus = "SFX";

		musicBusIndex = AudioServer.GetBusIndex("Music");
		sfxBusIndex = AudioServer.GetBusIndex("SFX");

		// Initialize music library
		musicLibrary["game_theme"] = GD.Load<AudioStream>("res://assets/audio/music/game_theme.wav");


		// Initialize SFX library
		sfxLibrary["ui_pause"] = GD.Load<AudioStream>("res://assets/audio/sfx/ui_pause.wav");
		sfxLibrary["ui_unpause"] = GD.Load<AudioStream>("res://assets/audio/sfx/ui_unpause.wav");
		sfxLibrary["ui_click"] = GD.Load<AudioStream>("res://assets/audio/sfx/ui_click.wav");

		PlayMusic("game_theme");
	}

	public override void _Process(double delta)
	{
		//GD.Print("Music Volume DB: " + AudioServer.GetBusVolumeDb(musicBusIndex));
		//GD.Print("SFX Volume DB: " + AudioServer.GetBusVolumeDb(sfxBusIndex));
	}
	public void PlayMusic(String name)
	{
		if (musicLibrary.ContainsKey(name))
		{
			musicPlayer.Stream = musicLibrary[name];
			musicPlayer.Play();
		}
	}
	public void PlaySFX(String name)
	{
		if (sfxLibrary.ContainsKey(name))
		{
			sfxPlayer.Stream = sfxLibrary[name];
			sfxPlayer.Play();
		}
	}


	public void SetMusicVolume(float value)
	{
		if (value <= 0)
		{
			AudioServer.SetBusMute(musicBusIndex, true);
			return;
		}

		AudioServer.SetBusMute(musicBusIndex, false);
		float db = Mathf.Lerp(-50, -49, value);
		AudioServer.SetBusVolumeDb(musicBusIndex, db);
	}

	public void SetSFXVolume(float value)
	{
		if (value <= 0)
		{
			AudioServer.SetBusMute(sfxBusIndex, true);
			return;
		}

		AudioServer.SetBusMute(sfxBusIndex, false);
		float db = Mathf.Lerp(-50, -49, value);
		AudioServer.SetBusVolumeDb(sfxBusIndex, db);
	}
}
