using System.Collections;
using UnityEngine;

public class PillarSink : MonoBehaviour
{
    public float sinkDistance = 5f;
    public float duration = 0.6f;

    public void Sink()
    {
        StartCoroutine(SinkRoutine());
    }

    IEnumerator SinkRoutine()
    {
        Vector3 start = transform.position;
        Vector3 end = start + Vector3.down * sinkDistance;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            transform.position = Vector3.Lerp(start, end, t / duration);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}