using Review;
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] int maxHealth = 100;
    int maxShield = 0;
    int initialShield = 0;
    Player enemy;
    public event Action<int, int> HealthChanged;
    public event Action Died;

    private void Awake()
    {
        enemy = new Player(maxHealth, maxShield, initialShield);
    }

    private void OnEnable()
    {
        enemy.HealthChanged += Enemy_HealthChanged;
        enemy.Died += Enemy_Died;
    }

    private void OnDisable()
    {
        enemy.HealthChanged -= Enemy_HealthChanged;
        enemy.Died -= Enemy_Died;
    }


    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        maxShield = Mathf.Max(0, maxShield);
        initialShield = Mathf.Clamp(initialShield, 0, maxShield);
    }

    public void TakeDamage(int damage)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }
        enemy.TakeDamage(damage);
    }

    private void Enemy_HealthChanged(int oldHealth, int newHealth)
    {
        HealthChanged?.Invoke(oldHealth, newHealth);
        Debug.Log($"{gameObject.name}：生命值从{oldHealth}变为{newHealth}");
    }

    private void Enemy_Died()
    {
        Died?.Invoke();
        Debug.Log($"{gameObject.name}：角色死亡");
    }

    public bool IsDead()
    {
        if(enemy != null)
        {
            return enemy.GetState() == EPlayerState.Dead;
        }
        return false;
    }

}
