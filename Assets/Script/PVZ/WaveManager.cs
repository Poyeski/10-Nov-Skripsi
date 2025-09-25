using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PVZ
{
    [System.Serializable]
    public class ZombieSpawnData
    {
        public ZombieType zombieType;
        public int count = 5;
        public float spawnInterval = 2f;
    }

    [System.Serializable]
    public class WaveConfig
    {
        public ZombieType firstZombie;
        public List<ZombieSpawnData> zombies;
        public bool spawnAllLanes = false;
    }

    public class WaveManager : MonoBehaviour
    {
        [Header("Spawn Points per Lane")]
        public Transform[] spawnPoints;

        [Header("Wave Settings")]
        public List<WaveConfig> waveConfigs;

        [Header("UI Settings")]
        public Slider progressBar;
        public GameObject flagPrefab;
        public Transform flagParent;

        [Header("Progress Anim Settings")]
        public bool smoothProgress = true;
        [Range(0.01f, 2f)] public float minFillDuration = 0.15f;
        [Range(0.01f, 3f)] public float maxFillDuration = 0.60f;
        public bool dynamicDuration = true;
        [Range(0f, 1f)] public float dynamicWeightGlobal = 0.5f;
        [Range(0f, 1f)] public float dynamicWeightWave = 0.5f;
        public AnimationCurve fillEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private int currentWave = 0;
        private int totalZombiesInWave = 0;
        private int zombiesKilled = 0;

        private int globalTotalZombies = 0;
        private int globalZombiesKilled = 0;

        private Coroutine fillCoroutine;

        private bool spawningWave = false;

        private void Start()
        {
            // Hitung total zombie global
            globalTotalZombies = 0;
            foreach (var wave in waveConfigs)
            {
                if (wave.firstZombie != null) globalTotalZombies++;
                foreach (var data in wave.zombies)
                    globalTotalZombies += data.count;
            }

            progressBar.value = 0f;
            SetupFlags();
            StartNextWave();
        }

        private void SetupFlags()
        {
            if (flagPrefab == null || flagParent == null) return;

            foreach (Transform child in flagParent)
                Destroy(child.gameObject);

            int cumulative = 0;
            foreach (var wave in waveConfigs)
            {
                if (wave.firstZombie != null) cumulative++;
                foreach (var data in wave.zombies)
                    cumulative += data.count;

                float normalizedPos = (float)cumulative / globalTotalZombies;

                GameObject flag = Instantiate(flagPrefab, flagParent);
                RectTransform rt = flag.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(normalizedPos, rt.anchorMin.y);
                    rt.anchorMax = new Vector2(normalizedPos, rt.anchorMax.y);
                    rt.anchoredPosition = Vector2.zero;
                }
            }
        }

        public void OnZombieKilled()
        {
            zombiesKilled++;
            globalZombiesKilled++;
            Debug.Log($"[WaveManager] Zombie killed. Wave progress: {zombiesKilled}/{totalZombiesInWave}, Global: {globalZombiesKilled}/{globalTotalZombies}");

            UpdateProgressBar();

            if (zombiesKilled >= totalZombiesInWave && !spawningWave)
            {
                Debug.Log("[WaveManager] Semua zombie wave ini mati, mulai wave berikutnya.");
                StartNextWave();
            }
        }

        private void StartNextWave()
        {
            if (currentWave >= waveConfigs.Count)
            {
                Debug.Log("[WaveManager] Semua wave selesai. Tidak ada wave baru.");
                return;
            }

            Debug.Log($"[WaveManager] Mulai wave {currentWave + 1}/{waveConfigs.Count}");

            WaveConfig wave = waveConfigs[currentWave];
            totalZombiesInWave = 0;
            if (wave.firstZombie != null) totalZombiesInWave++;
            foreach (var data in wave.zombies)
                totalZombiesInWave += data.count;

            Debug.Log($"[WaveManager] Wave {currentWave + 1} punya {totalZombiesInWave} zombie.");

            zombiesKilled = 0;
            StartCoroutine(SpawnWaveRoutine(wave));
            currentWave++;
        }

        private IEnumerator SpawnWaveRoutine(WaveConfig wave)
        {
            spawningWave = true;

            // 1. Spawn firstZombie (gatekeeper)
            GameObject gatekeeper = null;
            if (wave.firstZombie != null)
            {
                yield return SpawnZombie(wave.firstZombie, RandomLane(), obj => gatekeeper = obj);
                if (gatekeeper != null)
                    yield return new WaitUntil(() => gatekeeper == null);
            }

            // 2. Spawn zombie lain
            foreach (var data in wave.zombies)
            {
                for (int i = 0; i < data.count; i++)
                {
                    int lane = wave.spawnAllLanes ? i % spawnPoints.Length : RandomLane();
                    yield return SpawnZombie(data.zombieType, lane);
                    yield return new WaitForSeconds(data.spawnInterval);
                }
            }

            spawningWave = false;
            Debug.Log("[WaveManager] Wave spawn selesai.");
        }

        private int RandomLane()
        {
            return Random.Range(0, spawnPoints.Length);
        }

        private IEnumerator SpawnZombie(ZombieType type, int lane, System.Action<GameObject> onSpawned = null)
        {
            if (type != null && type.prefab != null && lane < spawnPoints.Length)
            {
                GameObject zombieObj = Instantiate(type.prefab, spawnPoints[lane].position, Quaternion.identity);

                Zombie zombieComp = zombieObj.GetComponent<Zombie>();
                if (zombieComp != null)
                    zombieComp.type = type;

                if (zombieObj.tag != "Zombie")
                    zombieObj.tag = "Zombie";

                onSpawned?.Invoke(zombieObj);
            }
            else
            {
                Debug.LogWarning("[WaveManager] ZombieType / Prefab null atau lane invalid.");
            }

            yield return null;
        }

        private void UpdateProgressBar()
        {
            float progress = (float)globalZombiesKilled / globalTotalZombies;
            if (fillCoroutine != null) StopCoroutine(fillCoroutine);
            fillCoroutine = StartCoroutine(SmoothFill(progress));
        }

        private IEnumerator SmoothFill(float targetValue)
        {
            float startValue = progressBar.value;
            if (Mathf.Approximately(startValue, targetValue)) yield break;

            float duration;
            if (!smoothProgress) duration = 0f;
            else if (!dynamicDuration) duration = minFillDuration;
            else
            {
                float globalFactor = Mathf.Clamp01((float)globalZombiesKilled / Mathf.Max(1, globalTotalZombies));
                float waveFactor = Mathf.Clamp01((float)zombiesKilled / Mathf.Max(1, totalZombiesInWave));
                float mix = globalFactor * dynamicWeightGlobal + waveFactor * dynamicWeightWave;
                duration = Mathf.Lerp(minFillDuration, maxFillDuration, mix);
            }

            float t = 0f;
            while (t < 1f && duration > 0f)
            {
                t += Time.deltaTime / duration;
                float eased = fillEase.Evaluate(Mathf.Clamp01(t));
                progressBar.value = Mathf.Lerp(startValue, targetValue, eased);
                yield return null;
            }

            progressBar.value = targetValue;
        }
    }
}
