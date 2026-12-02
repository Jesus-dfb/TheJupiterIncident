using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField, Min(0.01f)] private float bulletLifeTime = 3f;

    [Header("Impact Effect")]
    [SerializeField] private ParticleSystem impactPrefab;

    private int damage = 1;
    private Transform owner;
    private bool targetsPlayer;
    private bool hasHit;
    private ParticleSystem[] effects;
    public Rigidbody Body { get; private set; }
    public Collider[] Colliders { get; private set; }

    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
        Colliders = GetComponentsInChildren<Collider>(true);
        effects = GetComponentsInChildren<ParticleSystem>();
    }

    public void Initialize(int bulletDamage, Transform bulletOwner, bool targetPlayer = false)
    {
        damage = Mathf.Max(1, bulletDamage);
        owner = bulletOwner;
        targetsPlayer = targetPlayer;
    }

    void OnEnable()
    {
        hasHit = false;
        CancelInvoke(nameof(DeactivateBullet));
        Invoke(nameof(DeactivateBullet), bulletLifeTime);
        foreach (ParticleSystem effect in effects)
        {
            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            effect.Play(true);
        }
    }

    void OnDisable()
    {
        // An old shot's timer must not affect the next reuse of this bullet.
        CancelInvoke(nameof(DeactivateBullet));
        foreach (ParticleSystem effect in effects)
            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    /// <summary>
    /// Deactivates the bullet
    /// </summary>
    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHit || !isActiveAndEnabled)
            return;

        // Ignore the shooter and other bullets.
        if (owner != null && (other.transform == owner || other.transform.IsChildOf(owner)))
            return;
        if (other.GetComponentInParent<BulletController>() != null)
            return;

        EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        bool isDamageableTarget = targetsPlayer ? playerHealth != null : enemyHealth != null;
        // Future pickups and other trigger zones should not stop a shot.
        if (other.isTrigger && !isDamageableTarget)
            return;

        hasHit = true;
        PlayImpact(other);
        if (targetsPlayer && playerHealth != null)
        {
            PlayerShield shield = playerHealth.GetComponent<PlayerShield>();
            if (shield == null || !shield.TryBlockProjectile())
                playerHealth.TakeDamage(damage);
        }
        else if (!targetsPlayer && enemyHealth != null)
            enemyHealth.TakeDamage(damage);

        DeactivateBullet();
    }

    private void PlayImpact(Collider other)
    {
        if (impactPrefab == null)
            return;

        Vector3 velocity = Body.linearVelocity;
        Vector3 incomingDirection = velocity.sqrMagnitude > 0.001f ? velocity.normalized : transform.up;
        // Triggers have no contact normal: approximate it from the surface nearest the previous position.
        Vector3 previousPosition = transform.position - velocity * Time.fixedDeltaTime;
        Vector3 impactPosition = other.ClosestPoint(previousPosition);
        Vector3 normal = previousPosition - impactPosition;
        if (normal.sqrMagnitude < 0.001f)
            normal = -incomingDirection;

        ParticleSystem impact = Instantiate(impactPrefab, impactPosition, Quaternion.LookRotation(normal));
        impact.Play();
    }


}
