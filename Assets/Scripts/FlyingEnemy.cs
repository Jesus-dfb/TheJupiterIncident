using UnityEngine;

// Adapted from the reference project's idle/chase/return behavior for 2.5D physics.
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class FlyingEnemy : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField, Min(0.1f)] private float detectionRange = 5f;
    [SerializeField, Min(0.1f)] private float loseRange = 7f;
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 2f;
    [SerializeField, Min(0f)] private float floatingHeight = 1f;
    [SerializeField, Min(0.1f)] private float floatingDuration = 1f;
    [SerializeField, Min(0f)] private float turnSpeed = 360f;

    private enum State { Idle, Chasing, Returning }
    private State state;
    private Rigidbody body;
    private PlayerHealth player;
    private Vector3 origin;
    private float elapsed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        body.constraints = RigidbodyConstraints.FreezePositionZ;
    }

    private void OnEnable()
    {
        // Pool positioning happens before activation; Awake/Start do not repeat on reuse.
        origin = transform.position;
        body.position = origin;
        elapsed = 0f;
        state = State.Idle;
        if (player == null) player = FindAnyObjectByType<PlayerHealth>();
        FacePlayer(true);
    }

    private void FixedUpdate()
    {
        if (player == null || player.IsDead) return;
        Vector3 target = player.transform.position;
        target.z = origin.z;
        float distance = Vector3.Distance(body.position, target);
        if (distance <= detectionRange) state = State.Chasing;
        else if (state == State.Chasing && distance > Mathf.Max(detectionRange, loseRange))
            state = State.Returning;

        if (state == State.Chasing)
            body.MovePosition(Vector3.MoveTowards(body.position, target, moveSpeed * Time.fixedDeltaTime));
        else if (state == State.Returning)
        {
            Vector3 next = Vector3.MoveTowards(body.position, origin, moveSpeed * Time.fixedDeltaTime);
            body.MovePosition(next);
            if ((next - origin).sqrMagnitude < 0.001f) { state = State.Idle; elapsed = 0f; }
        }
        else
        {
            elapsed += Time.fixedDeltaTime;
            float height = (1f - Mathf.Cos(elapsed * Mathf.PI / Mathf.Max(0.1f, floatingDuration))) * .5f;
            body.MovePosition(origin + Vector3.up * (height * floatingHeight));
        }
        FacePlayer(false);
    }

    private void FacePlayer(bool snap)
    {
        if (player == null) return;
        Vector3 direction = player.transform.position - body.position;
        direction.z = 0f;
        if (direction.sqrMagnitude < .0001f) return;
        direction.Normalize();
        Vector3 up = Mathf.Abs(direction.y) > .95f ? Vector3.right : Vector3.up;
        Quaternion rotation = Quaternion.LookRotation(direction, up);
        if (snap) body.rotation = rotation;
        else body.MoveRotation(Quaternion.RotateTowards(body.rotation, rotation, turnSpeed * Time.fixedDeltaTime));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, Mathf.Max(detectionRange, loseRange));
    }
}
