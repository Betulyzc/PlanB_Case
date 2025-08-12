using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public sealed class WaveRunner : MonoBehaviour
{
    [System.Serializable] public class Lane { public Transform[] waypoints; }

    [Header("Data")]
    [SerializeField] WaveDefinitionSO wave;
    [SerializeField] Lane[] lanes;
    [SerializeField] CurrencySystem currency;
    [SerializeField] PoolService pool;

    [Header("Run")]
    [SerializeField] bool autoLoop = true;
    [SerializeField] bool entriesAsWaves = true;
    [SerializeField] bool waitClearBeforeNextWave = false;

    [Header("Win/Lose Check")]
    [SerializeField] TowerHealth baseTower;
    [SerializeField, Min(0f)] float winCheckDelay = 0.5f;

    public UnityEvent<int> OnWaveChanged = new();
    public int CurrentWave => currentWave;

    int currentWave;
    int aliveEnemies;
    int spawnedThisCycle, killedThisCycle, escapedThisCycle;
    int laneCursor;

    void Start()
    {
        if (pool && wave?.entries != null)
        {
            var uniq = new HashSet<GameObject>();
            foreach (var entry in wave.entries)
            {
                var ed = entry.enemy;
                if (ed && ed.prefab && uniq.Add(ed.prefab))
                    pool.Prewarm(ed.prefab, 30);
            }
        }

        StopAllCoroutines();
        StartCoroutine(WaveLoop());
    }

    IEnumerator WaveLoop()
    {
        if (wave == null || wave.entries == null || wave.entries.Length == 0)
            yield break;

        do
        {
            spawnedThisCycle = killedThisCycle = escapedThisCycle = 0;
            laneCursor = 0;

            if (entriesAsWaves)
            {
                for (int ei = 0; ei < wave.entries.Length; ei++)
                {
                    currentWave++;
                    OnWaveChanged.Invoke(currentWave);

                    yield return SpawnEntry(wave.entries[ei]);

                    if (waitClearBeforeNextWave)
                        yield return WaitUntilCleared();

                    if (wave.waveDelay > 0f)
                        yield return new WaitForSeconds(wave.waveDelay);
                }
            }
            else
            {
                currentWave++;
                OnWaveChanged.Invoke(currentWave);

                for (int ei = 0; ei < wave.entries.Length; ei++)
                    yield return SpawnEntry(wave.entries[ei]);

                if (waitClearBeforeNextWave)
                    yield return WaitUntilCleared();

                if (wave.waveDelay > 0f)
                    yield return new WaitForSeconds(wave.waveDelay);
            }

            yield return CheckWinAfterAllWaves();

        } while (autoLoop);
    }

    IEnumerator SpawnEntry(WaveDefinitionSO.Entry e)
    {
        if (pool == null || e.enemy == null || e.enemy.prefab == null)
            yield break;

        for (int n = 0; n < e.count; n++)
        {
            int laneIdx = (wave.useLanes && lanes != null && lanes.Length > 0)
                ? (laneCursor++ % lanes.Length)
                : 0;

            var pts = (lanes != null && laneIdx < lanes.Length) ? lanes[laneIdx].waypoints : null;
            if (pts == null || pts.Length < 2) yield break;

            Vector3 dir = (pts[1].position - pts[0].position).normalized;
            Vector3 spawnPos = pts[0].position + dir * 0.35f;

            var go = pool.Spawn(e.enemy.prefab, spawnPos, Quaternion.identity);

            if (go.TryGetComponent<EnemyMover>(out var mover))
            {
                mover.Escaped -= OnEnemyEscaped;
                mover.ResetState();
                mover.SetSpeed(e.enemy.moveSpeed);
                mover.Init(pts);
                mover.Escaped += OnEnemyEscaped;
            }

            if (go.TryGetComponent<Health>(out var hp))
            {
                hp.Died -= OnEnemyDied;
                hp.Configure(e.enemy.maxHealth, e.enemy.rewardGold, currency);
                hp.Died += OnEnemyDied;
            }

            spawnedThisCycle++;
            aliveEnemies++;

            if (e.interval > 0f)
                yield return new WaitForSeconds(e.interval);
        }
    }

    void OnEnemyDied(Health h)
    {
        killedThisCycle++;
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);

        if (!h) return;

        h.Died -= OnEnemyDied;
        var m = h.GetComponent<EnemyMover>();
        if (m) m.Escaped -= OnEnemyEscaped;
    }

    void OnEnemyEscaped(EnemyMover m)
    {
        escapedThisCycle++;
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);

        if (!m) return;

        m.Escaped -= OnEnemyEscaped;
        if (m.TryGetComponent<Health>(out var h))
            h.Died -= OnEnemyDied;

        pool?.Return(m.gameObject);
    }

    IEnumerator WaitUntilCleared()
    {
        while (aliveEnemies > 0) yield return null;
    }

    IEnumerator CheckWinAfterAllWaves()
    {
        if (winCheckDelay > 0f)
            yield return new WaitForSeconds(winCheckDelay);

        yield return WaitUntilCleared();

        bool baseAlive = (baseTower != null && baseTower.Current > 0);

        bool flawless = (spawnedThisCycle > 0 &&
                         killedThisCycle == spawnedThisCycle &&
                         escapedThisCycle == 0);

        if (baseAlive)
        {
            string msg = flawless
                ? "Tüm düþmanlar mermiyle yok edildi!"
                : "Tüm dalgalar bitti, base hayatta!";
            GameOverUI.Instance?.Win(msg);
            Time.timeScale = 0f;
        }
    }

    public void RestartWaves(bool loop)
    {
        autoLoop = loop;
        StopAllCoroutines();
        currentWave = 0;
        aliveEnemies = 0;
        spawnedThisCycle = killedThisCycle = escapedThisCycle = 0;
        laneCursor = 0;
        StartCoroutine(WaveLoop());
    }
}
