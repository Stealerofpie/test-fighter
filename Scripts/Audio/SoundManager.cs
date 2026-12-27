using System.Collections.Generic;
using Godot;

public partial class SoundManager : Node
{
	public static SoundManager Instance { get; private set; }

	private AudioStreamPlayer _musicPlayer;
	private AudioStreamPlayer _soundPlayer;

	private readonly Dictionary<string, AudioStreamPlayer> _taggedDict = [];

	public override void _Ready()
	{
		Instance = this;
		_musicPlayer = GetNode<AudioStreamPlayer>("MusicPlayer");
		_soundPlayer = GetNode<AudioStreamPlayer>("SoundPlayer");
	}

	public void PlayMusic(AudioStream stream)
	{
		if (_musicPlayer.Stream == stream && _musicPlayer.Playing) return;

		_musicPlayer.Stream = stream;
		_musicPlayer.Play();
	}

	public void PauseMusic()
	{
		_musicPlayer.Stop();
	}

	public void PlaySound(AudioStream stream, bool overlap = true, bool randomisePitch = false)
	{
		// Randomise pitch slightly for variety
		if (randomisePitch)
			_soundPlayer.PitchScale = (float)GD.RandRange(0.9, 1.1);

		// Play sound through a temporary stream player that will be removed on completion
		if (overlap)
		{
			var tempStream = new AudioStreamPlayer()
			{
				Stream = stream
			};

			// Randomise pitch slightly for variety
			if (randomisePitch)
				tempStream.PitchScale = (float)GD.RandRange(0.9, 1.1);

			AddChild(tempStream);

			tempStream.Finished += tempStream.QueueFree;

			tempStream.Play();
		}
		// Otherwise just play on the main stream, stopping any other sound on the main stream
		else
		{
			_soundPlayer.Stream = stream;
			_soundPlayer.Play();
		}
	}

	public void PlaySoundWithTag(AudioStream stream, string tag)
	{
		// Exit if sound with this tag is already playing
		if (_taggedDict.TryGetValue(tag, out AudioStreamPlayer value) && value != null) return;

		// Create the temporary stream
		var tempStream = new AudioStreamPlayer()
		{
			Stream = stream
		};

		AddChild(tempStream);

		tempStream.Finished += () => 
		{
			tempStream.QueueFree();
			_taggedDict[tag] = null;
		};

		_taggedDict[tag] = tempStream;

		tempStream.Play();
	}

	public void StopSoundWithTag(string tag)
	{
		if (_taggedDict.TryGetValue(tag, out AudioStreamPlayer stream))
		{
			stream.Stop();
			stream.QueueFree();
			_taggedDict[tag] = null;
		}
		else
		{
			GD.Print("Tag not found");
		}
	}
}
