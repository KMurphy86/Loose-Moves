using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.IO;
using UnityEngine.Networking;

public class TrackManager : MonoBehaviour
{
    public static TrackManager Instance;
    public AudioSource audioSource;
    public double ifError;
    public float delayInSec;
    public float pReactionTiming;
    public float noteSpawnY;
    public float noteTouchY;
    public float noteDespawn
    {
        get
        {
            return noteTouchY - (noteSpawnY - noteTouchY);
        }
    }
    public static MidiFile midiFile;

    public int inputDelay;

    public string fileLocation;

    void Start()
    {
        Instance = this;
        { 
            ReadFromFile();
        }
    }

    private void ReadFromFile()
    {
        midiFile = MidiFile.Read(Application.streamingAssetsPath + "/" + fileLocation);
        DataFromMidi(); 
    }

    public void DataFromMidi ()
    {
        var notes = midiFile.GetNotes();
        var array = new Melanchall.DryWetMidi.Interaction.Note[notes.Count]; 
        notes.CopyTo(array, 0);

        Invoke(nameof(StartSong), delayInSec);
    }

    public void StartSong()
    {
        audioSource.Play();
    }
    public static double GetAudioSource()
    {
        return (double)Instance.audioSource.timeSamples / Instance.audioSource.clip.frequency;
    }
}
    



