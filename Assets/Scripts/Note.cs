using UnityEngine;

public class Note : MonoBehaviour
{
    double timeInstant;
    public float givenTime;

    void Start()
    {
        timeInstant = TrackManager.GetAudioSource(); 
    }

    // Update is called once per frame
    void Update()
    {
        double timeSinceInstant = TrackManager.GetAudioSource() - timeInstant;
        float t = (float)(timeSinceInstant / (TrackManager.Instance.pReactionTiming * 2));

        if (t > 1)
        {
            Destroy(gameObject);
        }
        transform.localPosition = Vector3.Lerp(Vector3.up * TrackManager.Instance.noteSpawnY, Vector3.up * TrackManager.Instance.noteDespawn, t);
    }
}
