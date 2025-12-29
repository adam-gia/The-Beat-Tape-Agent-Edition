using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private int bulletDamage;

    private float timeTODestroy = 3f;

    private void OnEnable()
    {
        Destroy(gameObject, timeTODestroy);
    }
    
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            FindObjectOfType<AudioManager>().Play("Hit");

            collider.GetComponent<PlayerLogic>().TakeDamage(bulletDamage);
        }

        if (collider.CompareTag("Enemy"))
        {
            FindObjectOfType<AudioManager>().Play("Hit");
            collider.GetComponent<EnemyAI>().TakeDamage(bulletDamage);
        }
        if (collider.CompareTag("Interactable"))
        {
            var interactable = collider.GetComponent<Lever>();

            if (interactable != null)
            {
                interactable.Interact();
            }
        }
        Destroy(gameObject);

    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.collider.tag.ToString());
        Destroy(gameObject);
    }
}
