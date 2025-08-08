using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
   [SerializeField] private int damage;
   public GameObject Player;
   private Rigidbody rb;
   [SerializeField] private float speed;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }
    void Update()
    {
       Launch(Vector3.right);
        
    }

    public void Launch(Vector3 direction)
    {
        rb.AddForce(direction.normalized * speed, ForceMode.VelocityChange);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player.TryGetComponent(out IDamage damageable);
            damageable.ApplyDamage(damage);
        }
    }
}

