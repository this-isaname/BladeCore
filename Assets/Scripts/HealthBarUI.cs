using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    private bool hasStarted;

    private void OnEnable()
    {
        if (playerHealth == null)
        {
            Debug.LogError($"{gameObject.name}缺少playerHealth引用");
            enabled = false;
            return;
        }
        playerHealth.HealthChanged += HandleHealthChanged;
        playerHealth.Initialized += HandleInitialized;
        if (hasStarted)
        {
            RefreshHealthUI();
        }
    }

    private void Start()
    {
        RefreshHealthUI();
        hasStarted = true;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.HealthChanged -= HandleHealthChanged;
            playerHealth.Initialized -= HandleInitialized;
        }
    }

    private void HandleHealthChanged(int oldHealth, int newHealth)
    {
        Debug.Log($"[事件刷新] 生命值从{oldHealth}变为{newHealth}");
    }

    private void RefreshHealthUI()
    {
        if (playerHealth.TryGetHealth(out int health))
        {
            Debug.Log($"[主动刷新] 当前生命值：{health}");
        }
    }

    private void HandleInitialized()
    {
        if (hasStarted)
        {
            RefreshHealthUI();
        }
    }


}
