using UnityEngine;

[DisallowMultipleComponent]
public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField] private int currentHealth;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private bool returnToPoolOnDeath;

    [Header("Death Effect")]
    [SerializeField] private ParticleSystem explosionPrefab;

    [Header("Explosion Audio")]
    [SerializeField] private AudioClip explosionClip;
    [SerializeField, Range(0f, 1f)] private float explosionVolume = 0.8f;

    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;
    public int MaxHealth => Mathf.Max(1, enemyData != null ? enemyData.health : maxHealth);

    private void Awake()
    {
        currentHealth = MaxHealth;
    }

    private void OnEnable()
    {
        if (returnToPoolOnDeath) currentHealth = MaxHealth;
    }

    public bool TakeDamage(int damage)
    {
        if (!isActiveAndEnabled || IsDead || damage <= 0)
            return false;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        if (IsDead)
            Die();

        return true;
    }

    private void Die()
    {
        // The audio manager survives the mine, so its sound can finish playing.
        GameAudio.Instance?.PlaySfx(explosionClip, explosionVolume);

        // Assign and configure the particle prefab in the Unity Inspector.
        if (explosionPrefab != null)
        {
            ParticleSystem explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.Play();
        }

        // Disable contacts immediately; Destroy removes the object at the end of the frame.
        gameObject.SetActive(false);
        if (!returnToPoolOnDeath) Destroy(gameObject);
    }
}
