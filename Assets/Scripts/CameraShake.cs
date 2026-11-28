using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake I;

    Vector3 origin;
    Coroutine running;

    void Awake()
    {
        I = this;
        origin = transform.localPosition;
    }

    public void Shake(float duration = 0.25f, float magnitude = 0.22f)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(DoShake(duration, magnitude));
    }

    IEnumerator DoShake(float dur, float mag)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = 1f - (t / dur);
            transform.localPosition = origin + (Vector3)(Random.insideUnitCircle * mag * k);
            yield return null;
        }
        transform.localPosition = origin;
        running = null;
    }
}