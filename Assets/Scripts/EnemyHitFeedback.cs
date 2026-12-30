using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHitFeedback : MonoBehaviour
{
    [SerializeField] Color hitColor = Color.red;
    [SerializeField] Color deathColor = Color.gray;
    [SerializeField, Min(0.1f)] float hitDuration = 0.15f;
    EnemyHealth enemyHealth;
    Renderer targetRenderer;
    Color originalColor;
    Material targetMaterial;
    Coroutine currentCoroutine;

    private void Awake()
    {
        if(!TryGetComponent<EnemyHealth>(out enemyHealth))
        {
            throw new MissingComponentException("缺少enemyHealth组件");
        }
        if (!TryGetComponent<Renderer>(out targetRenderer))
        {
            throw new MissingComponentException("缺少renderer组件");
        }
        targetMaterial = targetRenderer.material;
        originalColor = targetMaterial.color;
    }

    private void OnEnable()
    {
        if(enemyHealth != null)
        {
            enemyHealth.HealthChanged += HealthChanged_Handler;
            enemyHealth.Died += Died_Handler;
            if (enemyHealth.IsDead())
            {
                targetMaterial.color = deathColor;
            }
        }
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.HealthChanged -= HealthChanged_Handler;
            enemyHealth.Died -= Died_Handler;
        }
        StopHitFeedback();
    }

    private void OnDestroy()
    {
        if(targetMaterial != null)
        {
            Destroy(targetMaterial);
            targetMaterial = null;
        }
    }

    private void HealthChanged_Handler(int arg1, int arg2)
    {
        PlayHitFeedback();
    }

    private void Died_Handler()
    {
        StopHitFeedback();
        targetMaterial.color = deathColor;
    }

    private void PlayHitFeedback()
    {
        StopHitFeedback();
        currentCoroutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        targetMaterial.color = hitColor;
        yield return new WaitForSeconds(hitDuration);
        targetMaterial.color = originalColor;
        currentCoroutine = null;
    }

    private void StopHitFeedback()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
            targetMaterial.color = originalColor;
        }
    }
}
