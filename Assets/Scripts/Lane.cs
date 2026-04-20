using Melanchall.DryWetMidi.Interaction;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lane : MonoBehaviour
{
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    public KeyCode input;
    public GameObject notePrefab;
    public List<double> timeStamps = new List<double>();
    List<Note> notes = new List<Note>();

    int spawnInd = 0;
    int inputInd = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public void SetTimeStamps(Melanchall.DryWetMidi.Interaction.Note[] array)
    {
        foreach (var note in array)
        {
            if (note.NoteName == noteRestriction)
            {
                var metricTimeSpan = TimeConverter.ConvertTo<MetricTimeSpan>(note.Time, TrackManager.midiFile.GetTempoMap());
                timeStamps.Add((double)metricTimeSpan.Minutes * 60f + metricTimeSpan.Seconds + (double)metricTimeSpan.Milliseconds / 1000f);

            }
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (spawnInd < timeStamps.Count)
        {
            if (TrackManager.GetAudioSource() >= timeStamps[spawnInd] - TrackManager.Instance.pReactionTiming)
            {
                var note = Instantiate(notePrefab, transform);
                note.Add(note.GetComponent<Note>());
                note.GetComponent<Note>().givenTime = (float)timeStamps[spawnInd];
                spawnInd++;
            }
        }

        if (inputInd < timeStamps.Count)
        {
            double timeStamp = timeStamps[inputInd];
            double ifError = TrackManager.Instance.ifError;
            double audioTime = TrackManager.GetAudioSource() - (TrackManager.Instance.inputDelay / 1000.0);

            if (Input.GetKeyDown (input))
            {
                if (Math.Abs(audioTime - timeStamp) < ifError)
                {
                    Hit();
                    Destroy(notes[inputInd].gameObject);
                    inputInd++;
                }
            }
        }

    }
}
