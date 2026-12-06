using System.Collections.Generic;
using UnityEngine;

public class DamageCollisionBase : ObjectBase
{
    [SerializeField] protected int _damage;
    [SerializeField] protected float _duration;
    [SerializeField] protected float _speed;
    protected Rigidbody _rigidbody;
    protected GameObject _owner;
    protected Vector3 _vector;
    [SerializeField] protected List<ItemAbility> _ability;

    protected virtual void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    protected virtual void Update()
    {
        if (_isPaused) return;

        _rigidbody.linearVelocity = _vector * _speed;

        _duration -= Time.deltaTime;
        if (_duration < 0.0f)
        {
            Destroy(gameObject);
        }
    }

    public void Init(Vector3 vector, List<ItemAbility> ability)
    {
        _vector = vector;
        _ability = ability;
    }
}