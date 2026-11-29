using System.Collections;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] ObjectPool pool;
    [SerializeField] DifficultyConfig config;
    [SerializeField] GameManager gm;
    [SerializeField] Transform player;

    void Start() => StartCoroutine(SpawnLoop());

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (!gm.IsPlaying)
            {
                yield return null;
                continue;
            }

            GameObject go = pool.Get();
            PipePair pipe = go.GetComponent<PipePair>();
            pipe.Init(pool, gm, player);

            float gapY = Random.Range(config.gapCenterRange.x, config.gapCenterRange.y);
            pipe.Setup(gapY, config.gapSize, config.CurrentSpeed(gm.Score));

            yield return new WaitForSeconds(config.CurrentInterval(gm.Score));
        }
    }

    public void ClearAll()
    {
        StopAllCoroutines();
        foreach (var p in FindObjectsOfType<PipePair>())
            p.Recycle();
        StartCoroutine(SpawnLoop());
    }
}
