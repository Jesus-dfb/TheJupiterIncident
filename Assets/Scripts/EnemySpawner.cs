using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Same group/threshold/coroutine approach as the reference project's EnemySpawner.
public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnGroup
    {
        public ObjectPool enemyPool;
        public Transform spawnCenter;
        public Color tint = Color.white;
        public float startX;
        [Min(0)] public int enemyCount = 4;
        [Min(.1f)] public float spawnInterval = 3f;
        [System.NonSerialized] public bool hasStarted;
        [System.NonSerialized] public int spawnedCount;
        [System.NonSerialized] public bool running;
        [System.NonSerialized] public bool placementWarning;
    }

    [SerializeField] private PlayerHealth player;
    [Header("Spawn Area (XY)")]
    [SerializeField, Min(.1f)] private float radius = 6f;
    [SerializeField, Min(.1f)] private float verticalRadius = 3.5f;
    [SerializeField] private float minSpawnHeight = 3f;
    [SerializeField, Min(0f)] private float minSeparation = 3f;
    [SerializeField, Min(0f)] private float minPlayerDistance = 4f;
    [SerializeField, Min(.01f)] private float clearanceRadius = .75f;
    [SerializeField] private LayerMask obstacleLayers = ~0;
    [SerializeField, Min(1)] private int maxAlive = 6;
    [SerializeField] private List<SpawnGroup> spawnGroups = new List<SpawnGroup>();

    private readonly List<Transform> spawnedEnemies = new List<Transform>();
    public int TotalSpawned { get; private set; }
    public int ActiveEnemyCount
    {
        get
        {
            int count = 0;
            foreach (Transform enemy in spawnedEnemies)
                if (enemy != null && enemy.gameObject.activeInHierarchy) count++;
            return count;
        }
    }

    private void Start()
    {
        if (player == null) player = FindAnyObjectByType<PlayerHealth>();
        if (player == null) { Debug.LogError("EnemySpawner needs a player.", this); enabled = false; }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || player == null || player.IsDead) return;
        foreach (SpawnGroup group in spawnGroups)
        {
            if (group == null || group.enemyPool == null || group.spawnCenter == null ||
                group.running || group.spawnedCount >= group.enemyCount) continue;
            if (group.hasStarted || player.transform.position.x >= group.startX)
            {
                group.hasStarted = true;
                group.running = true;
                StartCoroutine(SpawnEnemies(group));
            }
        }
    }

    private IEnumerator SpawnEnemies(SpawnGroup group)
    {
        while (group.spawnedCount < group.enemyCount && player != null && !player.IsDead)
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
            if (ActiveEnemyCount < maxAlive)
            {
                if (PickSpawnPosition(group, out Vector3 position))
                {
                    GameObject enemy = group.enemyPool.GetObjectFromPool(position);
                    ApplyTint(enemy, group.tint);
                    spawnedEnemies.Add(enemy.transform);
                    group.spawnedCount++;
                    TotalSpawned++;
                    group.placementWarning = false;
                }
                else if (!group.placementWarning)
                {
                    Debug.LogWarning("No clear spawn position in '" + group.spawnCenter.name + "'. Waiting for space; adjust its area if needed.", this);
                    group.placementWarning = true;
                }
            }
            yield return new WaitForSeconds(Mathf.Max(.1f, group.spawnInterval));
        }
        group.running = false;
    }

    private bool PickSpawnPosition(SpawnGroup group, out Vector3 position)
    {
        Vector3 center = group.spawnCenter.position;
        center.z = player.transform.position.z;
        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle;
            position = center + new Vector3(offset.x * radius, offset.y * verticalRadius, 0f);
            position.y = Mathf.Max(minSpawnHeight, position.y);
            if (Vector3.Distance(position, player.transform.position) < minPlayerDistance) continue;
            bool separated = true;
            foreach (Transform enemy in spawnedEnemies)
            {
                if (enemy != null && enemy.gameObject.activeInHierarchy &&
                    Vector3.Distance(position, enemy.position) < minSeparation) { separated = false; break; }
            }
            if (!separated || Physics.CheckSphere(position, clearanceRadius, obstacleLayers, QueryTriggerInteraction.Ignore)) continue;
            return true;
        }
        // Unlike the reference fallback, never force a spawn into a wall or another enemy.
        position = default;
        return false;
    }

    private static void ApplyTint(GameObject enemy, Color tint)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        foreach (Renderer renderer in enemy.GetComponentsInChildren<Renderer>(true))
        {
            if (!(renderer is MeshRenderer) && !(renderer is SkinnedMeshRenderer)) continue;
            renderer.GetPropertyBlock(block);
            block.SetColor("_BaseColor", tint);
            block.SetColor("_Color", tint);
            renderer.SetPropertyBlock(block);
            block.Clear();
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        foreach (SpawnGroup group in spawnGroups) if (group != null) group.running = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnGroups == null) return;
        foreach (SpawnGroup group in spawnGroups)
        {
            if (group == null || group.spawnCenter == null) continue;
            Gizmos.color = group.tint;
            Vector3 center = group.spawnCenter.position;
            if (player != null) center.z = player.transform.position.z;
            Vector3 previous = center + Vector3.right * radius;
            for (int i = 1; i <= 48; i++)
            {
                float angle = i * Mathf.PI * 2f / 48;
                Vector3 next = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * verticalRadius, 0f);
                Gizmos.DrawLine(previous, next); previous = next;
            }
            Gizmos.DrawLine(new Vector3(group.startX, minSpawnHeight, center.z), new Vector3(group.startX, center.y + verticalRadius, center.z));
        }
    }
}
