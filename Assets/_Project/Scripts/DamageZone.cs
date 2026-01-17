using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private float damage;

    private void OnTriggerEnter(Collider other)
    {
        other.gameObject.GetComponent<LifeController>().TakeDamage(damage);
    }
}
// Cerco il componente LifeController sull'oggetto che è entrato nel trigger
// (other è il collider dell'oggetto che ha toccato la DamageZone).
// Se l'oggetto ha un LifeController, allora posso applicargli il danno.
// Chiamo la funzione TakeDamage passando il valore di damage.

