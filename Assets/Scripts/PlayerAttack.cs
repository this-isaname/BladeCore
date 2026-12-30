using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Min(1)] int attackDamage = 25;
    [SerializeField, Min(0.1f)] float attackRange = 2f;
    [SerializeField] float attackAngle = 120f;
    [SerializeField, Min(3)] int gizmoSegments = 30;
    [SerializeField, Min(0f)] float attackInterval = 0.6f;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] CursorController cursorController;

    float lastAttackTime;

    private void Awake()
    {
        lastAttackTime = -attackInterval;
        if (cursorController == null)
        {
            enabled = false;
            throw new MissingReferenceException("缺少鼠标控制器");
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && CanAttack())
        {
            Attack();
        }
    }

    private void OnValidate()
    {
        attackAngle = Mathf.Clamp(attackAngle, 0f, 360f);
        gizmoSegments = Mathf.Clamp(gizmoSegments, 3, 300);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * attackRange);
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.AngleAxis(-attackAngle * 0.5f, transform.up) * transform.forward;
        Vector3 right = Quaternion.AngleAxis(attackAngle * 0.5f, transform.up) * transform.forward;
        Gizmos.DrawRay(transform.position, left * attackRange);
        Gizmos.DrawRay(transform.position, right * attackRange);
        Gizmos.color = Color.red;
        DrawAttackArc();
    }

    private bool CanAttack()
    {
        return !cursorController.LockedThisFrame 
            && Cursor.lockState == CursorLockMode.Locked
            && Time.time - lastAttackTime >= attackInterval;
        
    }

    private void Attack()
    {
        lastAttackTime = Time.time;
        Debug.Log($"发动普通攻击，当前时间：{Time.time:F3}");
        DetectTargets();
    }

    private void DetectTargets()
    {
        float threshold = Mathf.Cos(attackAngle * 0.5f * Mathf.Deg2Rad);

        Collider[] targets = Physics.OverlapSphere(
            transform.position,
            attackRange,
            enemyLayer,
            QueryTriggerInteraction.Ignore
            );
        foreach (IDamageable targetHealth in FindValidTargets(targets, threshold))
        {
            targetHealth.TakeDamage(attackDamage);
        }

    }

    private HashSet<IDamageable> FindValidTargets(Collider[] targets, float threshold)
    {
        HashSet<IDamageable> damageablesHealth = new HashSet<IDamageable>();
        foreach (Collider target in targets)
        {
            IDamageable damageableTarget = target.GetComponentInParent<IDamageable>();
            if (damageableTarget != null && IsTargetInAttackRange(target.transform, threshold))
            {
                damageablesHealth.Add(damageableTarget);
            }
        }
        return damageablesHealth;
    }

    private bool IsTargetInAttackRange(Transform targetTransform, float threshold)
    {
        Vector3 direction = targetTransform.position - transform.position;
        direction = Vector3.ProjectOnPlane(direction, transform.up);
        if (direction == Vector3.zero)
        {
            return true;
        }
        return direction.sqrMagnitude <= attackRange * attackRange
            && Vector3.Dot(direction.normalized, transform.forward) >= threshold;
    }

    private void DrawAttackArc()
    {
        float halfAngle = attackAngle * 0.5f;
        float stepAngle = attackAngle / gizmoSegments;

        Vector3 direction = Quaternion.AngleAxis(-halfAngle, transform.up) * transform.forward;
        Vector3 previousPoint = transform.position + direction * attackRange;

        for (int i = 1; i <= gizmoSegments; i++)
        {
            float currentAngle = -halfAngle + i * stepAngle;
            direction = Quaternion.AngleAxis(currentAngle, transform.up) * transform.forward;
            Vector3 currentPoint = transform.position + direction * attackRange;
            Gizmos.DrawLine(previousPoint, currentPoint);
            previousPoint = currentPoint;
        }
    }
}
