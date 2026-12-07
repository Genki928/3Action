
using UnityEngine;

public class Skeleton : EnemyBase
{
    [Header("▼ Magic Attack")]
    [SerializeField] GameObject magicProjectilePrefab;
    [SerializeField] Transform magicSpawnPoint;

    [SerializeField] float ATTACK_RANGE = 6.0f;
    [SerializeField] float ATTACK_INTERVAL = 2.0f;
    [SerializeField] float PROJECTILE_SPEED = 8.0f;

    float _attackTimer;

    protected override void Start()
    {
        base.Start();

        // 最初の攻撃は接近後すぐに撃てる
        _attackTimer = ATTACK_INTERVAL;
    }

    protected override void FixedUpdate()
    {
        if (_isPaused) return;

        // 逃走中はEnemyBaseの通常処理
        if (IsFleeing)
        {
            base.FixedUpdate();
            return;
        }

        // ターゲットがいない場合
        if (_target == null)
        {
            base.FixedUpdate();
            return;
        }

        // ノックバック中
        if (_isKnockBack)
        {
            base.FixedUpdate();
            return;
        }

        // プレイヤーとの方向
        Vector3 direction =
            _target.transform.position - transform.position;

        direction.y = 0.0f;

        float distance = direction.magnitude;

        // 攻撃範囲外なら追跡
        if (distance > ATTACK_RANGE)
        {
            base.FixedUpdate();
            return;
        }

        // 攻撃範囲内なら停止
        StopMoving();

        // プレイヤーの方向を向く
        if (direction.sqrMagnitude > 0.001f)
        {
            direction.Normalize();

            _facingDirection = direction;

            FaceMoveDirection(Time.fixedDeltaTime);
        }

        // 攻撃タイマー
        _attackTimer += Time.fixedDeltaTime;

        if (_attackTimer >= ATTACK_INTERVAL)
        {
            Attack(direction);
            _attackTimer = 0.0f;
        }
    }

    // --- 移動停止 ---
    void StopMoving()
    {
        Vector3 velocity = _rigidbody.linearVelocity;

        _rigidbody.linearVelocity =
            new Vector3(0.0f, velocity.y, 0.0f);
    }

    // --- 魔法攻撃 ---
    void Attack(Vector3 direction)
    {
        if (magicProjectilePrefab == null)
        {
            Debug.LogWarning(
                "Skeleton: Magic Projectile Prefab が設定されていません。",
                this
            );

            return;
        }

        if (direction.sqrMagnitude < 0.001f)
            return;

        // 発射位置
        Vector3 spawnPosition =
            magicSpawnPoint != null
                ? magicSpawnPoint.position
                : transform.position + Vector3.up;

        // 魔法弾を生成
        GameObject projectile = Instantiate(
            magicProjectilePrefab,
            spawnPosition,
            Quaternion.LookRotation(direction)
        );

        // MagicProjectileを取得
        MagicProjectile magic =
            projectile.GetComponent<MagicProjectile>();

        if (magic != null)
        {
            magic.Initialize(
                direction,
                PROJECTILE_SPEED,
                AttackPower,
                transform
            );
        }
        else
        {
            Debug.LogWarning(
                "Skeleton: 生成したPrefabに MagicProjectile.cs がありません。",
                projectile
            );

            Destroy(projectile);
        }
    }
}
