using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private Rigidbody _rb;
    private Vector3 _inputDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        AxisInput(); // Muovo il player
    }

    private void FixedUpdate()
    {
        Vector3 dir = _inputDirection ;
        _rb.MovePosition(_rb.position + dir * (_speed * Time.fixedDeltaTime));
    }

    private void AxisInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        _inputDirection = new Vector3(h, 0, v).normalized;
    }
}
