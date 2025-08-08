using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crate : MonoBehaviour, IDamage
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
        Debug.Log("У ящика осталось" + currentHealth + "XP");

        if (currentHealth <= 0)
        {
            Debug.Log("Ящик уничтожен");
            Destroy(gameObject);
        }
    }
}
