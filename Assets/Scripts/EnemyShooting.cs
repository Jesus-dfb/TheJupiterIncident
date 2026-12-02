using UnityEngine;

[DisallowMultipleComponent]
public class EnemyShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private Transform bulletSpawnPoint2;
    [SerializeField] private ObjectPool bulletPool;

    [Header("Shooting Settings")]
    [SerializeField, Min(0.01f)] private float bulletSpeed = 12f;
    [SerializeField, Min(1)] private int bulletDamage = 1;
    [SerializeField, Min(0.01f)] private float fireInterval = 1f;
    [SerializeField, Min(0f)] private float initialDelay = 1f;

    [Header("Bullet Appearance")]
    [SerializeField] private Vector3 bulletRotationOffset = new Vector3(90f, 0f, 0f);

    private float nextShotTime;
    private Collider[] shooterColliders;

    private void Awake()
    {
        shooterColliders = GetComponentsInChildren<Collider>(true);
        if (bulletPool == null)
            bulletPool = GetComponent<ObjectPool>();

        if (bulletSpawnPoint == null)
            bulletSpawnPoint = transform.Find("ShootPoint");

        if (bulletSpawnPoint2 == null)
            bulletSpawnPoint2 = transform.Find("ShootPoint2");
    }

    private void OnEnable()
    {
        nextShotTime = Time.time + initialDelay;
    }

    private void Start()
    {
        if (bulletSpawnPoint == null || bulletPool == null)
        {
            Debug.LogWarning("EnemyShooting needs a ShootPoint and an ObjectPool assigned in the Inspector.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        Shoot();
    }

    public bool CanShoot()
    {
        return isActiveAndEnabled && Time.timeScale > 0f
            && bulletSpawnPoint != null && bulletPool != null
            && Time.time >= nextShotTime;
    }

    public void Shoot()
    {
        if (!CanShoot()) return;

        ShootFromPoint(bulletSpawnPoint);
        if (enabled && bulletSpawnPoint2 != null && bulletSpawnPoint2 != bulletSpawnPoint)
            ShootFromPoint(bulletSpawnPoint2);

        // Both shots belong to the same burst and share its cooldown.
        nextShotTime = Time.time + Mathf.Max(0.01f, fireInterval);
    }

    private void ShootFromPoint(Transform spawnPoint)
    {
        // Position pooled bullets before enabling their effects and collision controller.
        GameObject bullet = bulletPool.GetObjectFromPool(false);
        BulletController controller = bullet.GetComponent<BulletController>();
        Rigidbody body = controller != null ? controller.Body : null;
        if (body == null || body.isKinematic || controller == null)
        {
            Debug.LogError("EnemyShooting needs a projectile with a non-kinematic Rigidbody and BulletController on its root.", this);
            enabled = false;
            return;
        }

        Vector3 shootDirection = spawnPoint.forward;

        Quaternion bulletRotation =
            spawnPoint.rotation * Quaternion.Euler(bulletRotationOffset);

        bullet.transform.SetPositionAndRotation(
            spawnPoint.position,
            bulletRotation
        );

        // Reset ownership and damage on every reuse, before collision callbacks can run.
        controller.Initialize(bulletDamage, transform, targetPlayer: true);
        bullet.SetActive(true);
        // Prevent a projectile spawned near the hull from hitting its own shooter.
        foreach (Collider projectileCollider in controller.Colliders)
        {
            foreach (Collider shooterCollider in shooterColliders)
                Physics.IgnoreCollision(projectileCollider, shooterCollider);
        }

        body.useGravity = false;
        body.angularVelocity = Vector3.zero;
        // The blue Z axis of ShootPoint defines the straight firing direction.
        body.linearVelocity = shootDirection * bulletSpeed;
    }
}
