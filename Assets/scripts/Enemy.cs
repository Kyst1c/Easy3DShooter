using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamage
{
    [SerializeField] private float maxHealth;

    private float currentHealth;

    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void ApplyDamage(int damageValue)
    {
        currentHealth -= damageValue;
        Debug.Log("У врага осталось" + currentHealth + "XP");

        if (currentHealth <= 0)
        {
            Debug.Log("Враг умер");
            Destroy(gameObject);
        }
    }

    
}
