using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float speed = 10f;

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        LifeController target = other.GetComponent<LifeController>();

        if (target)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
// ---------------------------------------------- UPDATE
// Muove il proiettile in avanti (asse Z locale) ogni frame.
// Vector3.forward = direzione "in avanti" rispetto alla rotazione del proiettile.
// speed controlla la velocità del movimento.
// Time.deltaTime rende il movimento fluido e indipendente dal frame rate.


