using UnityEngine;

public enum UnitState { Marching, Combat, Dead }

[RequireComponent(typeof(Animator))]
public class UnitController : MonoBehaviour
{
    public UnitData data;
    public UnitTeam team;
    public int lane;

    public UnitState State { get; private set; } = UnitState.Marching;

    private int _currentHp;
    private float _attackTimer;
    private UnitController _target;
    private Animator _animator;
    private float _zigzagTimer;
    private float _baseY;

    static readonly int AnimIdle    = Animator.StringToHash("Idle");
    static readonly int AnimRun     = Animator.StringToHash("Run");
    static readonly int AnimAttack  = Animator.StringToHash("Attack");
    static readonly int AnimDead    = Animator.StringToHash("Dead");

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _currentHp = data.maxHp;
        _baseY = transform.position.y;
    }

    void Update()
    {
        if (!GameStateManager.Instance.IsPlaying()) return;

        switch (State)
        {
            case UnitState.Marching: UpdateMarch(); break;
            case UnitState.Combat:   UpdateCombat(); break;
        }
    }

    void UpdateMarch()
    {
        _target = FindNearestEnemy();
        if (_target != null && Vector2.Distance(transform.position, _target.transform.position) <= data.attackRange)
        {
            EnterCombat();
            return;
        }

        float dir = team == UnitTeam.Player ? 1f : -1f;
        Vector3 move = Vector3.right * dir * data.moveSpeed * Time.deltaTime;

        if (data.movementType == MovementType.Zigzag)
        {
            _zigzagTimer += Time.deltaTime * 3f;
            move.y = Mathf.Sin(_zigzagTimer) * 0.5f * Time.deltaTime * data.moveSpeed * 3f;
        }

        transform.position += move;
        _animator.SetTrigger(AnimRun);
    }

    void UpdateCombat()
    {
        if (_target == null || _target.State == UnitState.Dead)
        {
            State = UnitState.Marching;
            return;
        }

        float dist = Vector2.Distance(transform.position, _target.transform.position);
        if (dist > data.attackRange * 1.2f)
        {
            State = UnitState.Marching;
            return;
        }

        _attackTimer += Time.deltaTime;
        if (_attackTimer >= data.attackCooldown)
        {
            _attackTimer = 0f;
            _animator.SetTrigger(AnimAttack);

            if (data.movementType == MovementType.AdvanceAndShoot)
                ShootProjectile();
            else
                _target.TakeDamage(data.attackDamage);
        }
    }

    void EnterCombat()
    {
        State = UnitState.Combat;
        _attackTimer = data.attackCooldown;
    }

    public void TakeDamage(int amount)
    {
        if (State == UnitState.Dead) return;
        _currentHp -= amount;
        if (_currentHp <= 0) Die();
    }

    void Die()
    {
        State = UnitState.Dead;
        _animator.SetTrigger(AnimDead);
        Destroy(gameObject, 1.5f);
    }

    void ShootProjectile()
    {
        if (_target != null)
            _target.TakeDamage(data.attackDamage);
    }

    UnitController FindNearestEnemy()
    {
        UnitController nearest = null;
        float bestDist = data.attackRange;
        foreach (var u in FindObjectsByType<UnitController>())
        {
            if (u.team == team || u.State == UnitState.Dead || u.lane != lane) continue;
            float d = Vector2.Distance(transform.position, u.transform.position);
            if (d < bestDist) { bestDist = d; nearest = u; }
        }
        return nearest;
    }
}
