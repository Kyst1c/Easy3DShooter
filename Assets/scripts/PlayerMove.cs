using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour, IMoveable, IDamage
{
    public float moveSpeed = 5f;
    private Rigidbody rb;

    [SerializeField] private float maxHealth;

    private float currentHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0, vertical);
        if (direction.magnitude > 0.1f)
        {
            Move(direction);
        }
    }

    public void Move(Vector3 direction)
    {
        Vector3 move = direction.normalized * moveSpeed * Time.deltaTime;
        rb.MovePosition(rb.position + move);
    }

    public void ApplyDamage(int damageValue)
    {
        currentHealth -= damageValue;
        Debug.Log("У вас осталось" + currentHealth + "XP");

        if (currentHealth <= 0)
        {
            Debug.Log("!Вы проиграли!");
            Destroy(gameObject);
        }
    }
}
