using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LifeController : MonoBehaviour
{
    [SerializeField] private float hp;
    [SerializeField] private float maxHp;
    [SerializeField] private UnityEvent <float,float> onHealthChanged;


    private void Start()
    {
        // All'inizio del gioco, imposto la vita al valore massimo.
        hp = maxHp;

        // Invoco l'evento per aggiornare subito la UI con i valori iniziali.
        onHealthChanged.Invoke(hp, maxHp);
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Destroy(gameObject);
        }
        // Ogni volta che la vita cambia, aggiorno la UI tramite l'evento.
        onHealthChanged.Invoke(hp, maxHp);
    }
}
