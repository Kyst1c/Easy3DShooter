using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] private Transform TargetPoint;
    private Camera _camera;

    [SerializeField] private int damage;

    private void Awake()
    {
        _camera = Camera.main;
    }
    void Start()
    {
        
    }
    void Update()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            TargetPoint.position = hit.point;
            if (Input.GetKeyDown(KeyCode.Mouse0) && hit.collider.TryGetComponent(out IDamage damageable))
            {
                damageable.ApplyDamage(damage);
            }
        }
    }
}
