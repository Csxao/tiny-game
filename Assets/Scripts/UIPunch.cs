using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UIPunch
{
    class Runner : MonoBehaviour { }

    static Runner runner;
    static readonly Dictionary<Transform, Coroutine> running = new Dictionary<Transform, Coroutine>();

    public static void Play(Transform t, float amount = 0.16f, float duration = 0.16f)
    {
        if (t == null) return;

        if (runner == null)
        {
            var go = new GameObject("~UIPunch");
            Object.DontDestroyOnLoad(go);
            runner = go.AddComponent<Runner>();
        }

        var memo = t.GetComponent<PunchMemo>();
        if (memo == null) memo = t.gameObject.AddComponent<PunchMemo>();
        if (!memo.ready)
        {
            memo.baseScale = t.localScale;
            memo.ready = true;
        }

        if (running.TryGetValue(t, out var old) && old != null)
            runner.StopCoroutine(old);

        running[t] = runner.StartCoroutine(Animate(t, memo, amount, duration));
    }

    static IEnumerator Animate(Transform t, PunchMemo memo, float amount, float duration)
    {
        float e = 0f;
        while (e < duration)
        {
            e += Time.unscaledDeltaTime;
            if (t == null) yield break;
            float k = Mathf.Clamp01(e / duration);
            float s = 1f + amount * Mathf.Sin(k * Mathf.PI);
            t.localScale = memo.baseScale * s;
            yield return null;
        }
        if (t != null) t.localScale = memo.baseScale;
    }
}

public class PunchMemo : MonoBehaviour
{
    public Vector3 baseScale = Vector3.one;
    public bool ready;
}
