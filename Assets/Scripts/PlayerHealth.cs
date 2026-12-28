using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Review;
using System;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 110;
    [SerializeField, Min(0)] private int maxShield = 100;
    [SerializeField, Min(0)] private int initialShield = 20;
    private Player player;

    public event Action<int, int> HealthChanged;
    public event Action Died;
    public event Action Initialized;

    private void Awake()
    {
        player = new Player(maxHealth, maxShield, initialShield);
        Initialized?.Invoke();
    }

    private void OnEnable()
    {
        player.HealthChanged += Player_HealthChanged;
        player.Died += Player_Died;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            player.TakeDamage(50);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            player.TakeDamage(10);
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            player.Heal(20);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            player.AddShield(20);
        }
    }

    private void OnDisable()
    {
        player.HealthChanged -= Player_HealthChanged;
        player.Died -= Player_Died;
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        maxShield = Mathf.Max(0, maxShield);
        initialShield = Mathf.Clamp(initialShield,0,maxShield);
    }

    public int GetHealth()
    {
        return player.GetHealth();
    }

    public bool TryGetHealth(out int health)
    {
        if (player == null)
        {
            health = 0;
            return false;
        }
        health = GetHealth();
        return true;
    }

    private void Player_Died()
    {
        Died?.Invoke();
    }

    private void Player_HealthChanged(int oldHealth, int newHealth)
    {
        HealthChanged?.Invoke(oldHealth, newHealth);
    }
}
