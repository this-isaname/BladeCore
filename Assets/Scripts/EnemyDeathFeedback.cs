using System.Collections;
using UnityEngine;

public class EnemyDeathFeedback : MonoBehaviour
{
    [SerializeField, Min(0.01f)] float fallDuration = 0.4f;
    [SerializeField] float fallAngle = 90f;
    EnemyHealth enemyHealth;
    Transform pivot;
    Coroutine currentCoroutine;
    Quaternion originRotation;

    private void Awake()
    {
        if (!TryGetComponent<EnemyHealth>(out enemyHealth))
        {
            throw new MissingComponentException($"{gameObject.name}缺少enemyHealth");
        }
        if(transform.parent != null)
        {
            pivot = transform.parent;
            originRotation = pivot.localRotation;
        }else
        {
            throw new MissingReferenceException($"{gameObject.name}缺少旋转轴心");
        }
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.Died += Died_Handler;
        }
        if (enemyHealth.IsDead())
        {
            ApplyDeathState();
        }
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.Died -= Died_Handler;
        }
        StopValidCoroutine();
    }

    private void Died_Handler()
    {
        DisableColliders();
        PlayDeathFeedback();
    }

    private void PlayDeathFeedback()
    {
        currentCoroutine = StartCoroutine(DeathKnockdown());
    }

    private IEnumerator DeathKnockdown()
    {
        Quaternion startRotation = originRotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(-fallAngle, 0, 0);
        float elapsedTime = 0;
        while (elapsedTime < fallDuration)
        {
            elapsedTime += Time.deltaTime;
            pivot.localRotation = Quaternion.Slerp(startRotation,
                targetRotation,
                elapsedTime / fallDuration);
            yield return null;
        }
        pivot.localRotation = targetRotation;
        currentCoroutine = null;
    }

    private void ApplyDeathState()
    {
        StopValidCoroutine();
        DisableColliders();
        pivot.localRotation = originRotation * Quaternion.Euler(-fallAngle, 0, 0);
    }

    private void StopValidCoroutine()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }
    }

    private void DisableColliders()
    {
        foreach (Collider item in GetComponents<Collider>())
        {
            item.enabled = false;
        }
    }
}
