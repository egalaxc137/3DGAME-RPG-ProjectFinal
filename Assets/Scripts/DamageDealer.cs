using System.Collections.Generic;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private Transform hitOrigin;
    [SerializeField] private float hitRadius = 0.6f;
    [SerializeField] private LayerMask targetLayers;

    private readonly HashSet<Collider> _alreadyHit = new HashSet<Collider>();
    private readonly Collider[] _buffer = new Collider[16];
    private float _defaultHitRadius;
    private bool _isActive;
    private int _damage;

    private void Awake()
    {
        _defaultHitRadius = hitRadius;
    }

    public void SetHitRadius(float radius)
    {
        hitRadius = Mathf.Max(0.05f, radius);
    }

    public void ResetHitRadius()
    {
        hitRadius = _defaultHitRadius;
    }

    public void BeginSwing(int damage)
    {
        _damage = damage;
        _alreadyHit.Clear();
        _isActive = true;
    }

    public void EndSwing()
    {
        _isActive = false;
    }

    private void FixedUpdate()
    {
        if (!_isActive)
        {
            return;
        }

        int count = Physics.OverlapSphereNonAlloc(
            hitOrigin.position, hitRadius, _buffer, targetLayers);

        for (int i = 0; i < count; i++)
        {
            Collider target = _buffer[i];

            if (!_alreadyHit.Add(target))
            {
                continue;
            }

            if (target.TryGetComponent(out IDamageable damageable)
                && !damageable.IsDead)
            {
                damageable.TakeDamage(_damage, hitOrigin.position);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (hitOrigin == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitOrigin.position, hitRadius);
    }
}