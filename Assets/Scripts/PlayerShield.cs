using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerHealth))]
[DefaultExecutionOrder(-100)]
public class PlayerShield : MonoBehaviour
{
    [Header("Shield Energy")]
    [SerializeField, Min(0.1f)] private float maxDuration = 5f;
    [SerializeField, Min(0f)] private float rechargePerSecond = 1f;
    [SerializeField, Min(0f)] private float rechargeDelay = 2f;

    [Header("Visual (configured in the prefab)")]
    [SerializeField] private GameObject shieldVisual;

    public float CurrentCharge { get; private set; }
    public float MaxCharge => maxDuration;
    public bool IsActive { get; private set; }
    public event Action<float, float, bool> ShieldChanged;

    private PlayerHealth health;
    private PlayerMovement movement;
    private bool needsRelease;
    private float rechargeWait;
    private bool Held => Mouse.current != null && Mouse.current.rightButton.isPressed;
    private bool CanUse => isActiveAndEnabled && !health.IsDead && (movement == null || movement.enabled);

    // FixedUpdate may process shooting before this frame's Update. Reserve the shield
    // immediately when right-click is held, so simultaneous left/right clicks cannot fire.
    public bool BlocksShooting => CanUse && (IsActive || (Held && !needsRelease && CurrentCharge > 0f));

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        movement = GetComponent<PlayerMovement>();
        maxDuration = Mathf.Max(0.1f, maxDuration);
        CurrentCharge = maxDuration;
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    private void OnEnable() => health.Died += OnDeath;

    private void Update()
    {
        // Pause freezes both consumption and recharge, preserving the captured frame.
        if (Time.timeScale <= 0f) return;
        if (!CanUse)
        {
            SetActive(false);
            return;
        }

        bool held = Held;
        if (!held) needsRelease = false;
        bool active = held && !needsRelease && CurrentCharge > 0f;
        if (active)
        {
            CurrentCharge = Mathf.Max(0f, CurrentCharge - Time.deltaTime);
            rechargeWait = rechargeDelay;
            if (CurrentCharge <= 0f)
            {
                active = false;
                needsRelease = true;
            }
        }
        else if (!held)
        {
            // Only the part of this frame after the recharge delay restores energy.
            float rechargeTime = Mathf.Max(0f, Time.deltaTime - rechargeWait);
            rechargeWait = Mathf.Max(0f, rechargeWait - Time.deltaTime);
            CurrentCharge = Mathf.Min(maxDuration, CurrentCharge + rechargeTime * rechargePerSecond);
        }

        SetActive(active);
        ShieldChanged?.Invoke(CurrentCharge, maxDuration, IsActive);
    }

    public bool TryBlockProjectile() => BlocksShooting;

    private void SetActive(bool active)
    {
        IsActive = active;
        if (shieldVisual != null && shieldVisual.activeSelf != active)
            shieldVisual.SetActive(active);
    }

    private void OnDeath()
    {
        SetActive(false);
        ShieldChanged?.Invoke(CurrentCharge, maxDuration, false);
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused) return;
        needsRelease = true;
        SetActive(false);
    }

    private void OnDisable()
    {
        health.Died -= OnDeath;
        SetActive(false);
        ShieldChanged?.Invoke(CurrentCharge, maxDuration, false);
    }
}
