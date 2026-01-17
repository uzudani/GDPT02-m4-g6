using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShootController : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private float _fireRate = 0.5f;
    [SerializeField] private float _raycastRange = 1000;
    [SerializeField] private LayerMask _raycastMask; // Escludo layer inutili

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            // Creo un Ray che parte dalla camera e passa per la posizione del mouse
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // Lancio un Raycast per vedere se il raggio colpisce qualcosa entro un certo range
            if (Physics.Raycast(ray, out RaycastHit hit, _raycastRange))
            {
                Debug.Log($"Hai colpito {hit.collider.name}");

                // Calcolo la direzione dal punto di sparo verso il punto colpito dal Raycast
                Vector3 direction = (hit.point - _shootPoint.position).normalized;

                Shoot(direction);

                // Imposto il prossimo momento in cui sarà possibile sparare
                nextFireTime = Time.time + _fireRate;
            }
            else
            {
                Debug.Log("MISS");
            }
        }
    }

    private void Shoot(Vector3 direction)
    {
        // Istanzio il bullet
        GameObject projectile = Instantiate(_bulletPrefab, _shootPoint.position, Quaternion.LookRotation(direction));

        // Ignoro il collider del Player
        Collider myCollider = GetComponent<Collider>();
        Collider projectileCollider = projectile.GetComponent<Collider>();

        if (myCollider != null && projectileCollider != null)
        {
            Physics.IgnoreCollision(projectileCollider, myCollider);
        }
    }

}
