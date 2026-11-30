using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class projectile : MonoBehaviour
{
    public float speed = 8f;
    public float damage = 1f;
    public float lifetime = 8f;

    private Rigidbody rb;
    private Transform shooter;
    private bool reflected;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        GetComponent<SphereCollider>().isTrigger = true;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector3 direction, Transform owner)
    {
        shooter = owner;

        direction.y = 0f;
        direction.Normalize();

        rb.velocity = direction * speed;

        Debug.Log("PROJECTILE LAUNCHED: " + rb.velocity);
    }

    void OnTriggerEnter(Collider other)
    {
        // Player collision
        playerParry parry =
            other.GetComponentInParent<playerParry>();

        if (parry != null && !reflected)
        {
            if (parry.TryParry())
            {
                Reflect();
                return;
            }

            Debug.Log("PLAYER HIT BY PROJECTILE!");
            Destroy(gameObject);
            return;
        }

        // Enemy collision after reflection
        enemyHealth enemy =
            other.GetComponentInParent<enemyHealth>();

        if (enemy != null && reflected)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    void Reflect()
    {
        reflected = true;

        if (shooter == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction =
            shooter.position - transform.position;

        direction.y = 0f;
        direction.Normalize();

        rb.velocity = direction * speed;

        // Notify enemy that its projectile was parried
        enemyAttack enemy =
            shooter.GetComponent<enemyAttack>();

        if (enemy != null)
        {
            enemy.NotifyParried();
        }

        shooter = null;

        Debug.Log("PROJECTILE REFLECTED!");
    }
}