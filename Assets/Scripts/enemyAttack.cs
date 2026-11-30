using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class enemyAttack : MonoBehaviour
{
    public enum EnemyState
    {
        Approach,
        Telegraph,
        Attack,
        Retreat
    }

    [Header("References")]
    public Transform player;
    public GameObject projectilePrefab;
    public Renderer enemyRenderer;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float stoppingDistance = 5f;
    public float retreatSpeed = 4f;
    public float retreatDistance = 3f;
    public float rotationSpeed = 8f;

    [Header("Attack")]
    public float attackInterval = 2f;
    public float warningTime = 0.7f;

    [Header("Projectile")]
    public float projectileSpeed = 8f;
    public float spawnDistance = 0.8f;
    public float damage = 1f;

    [Header("Colors")]
    public Color normalColor = Color.red;
    public Color warningColor = Color.yellow;
    public Color retreatColor = Color.magenta;

    private Rigidbody rb;

    private EnemyState currentState =
        EnemyState.Approach;

    private float nextAttackTime;
    private float retreatTimer;
    private float retreatDuration = 0.8f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;

        rb.constraints =
            RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;

        if (enemyRenderer == null)
            enemyRenderer = GetComponentInChildren<Renderer>();

        nextAttackTime = Time.time + attackInterval;

        SetState(EnemyState.Approach);

        Debug.Log("ENEMY AI READY!");
    }

    void Update()
    {
        if (player == null)
            return;

        FacePlayer();

        switch (currentState)
        {
            case EnemyState.Approach:
                if (Time.time >= nextAttackTime)
                {
                    SetState(EnemyState.Telegraph);
                }
                break;

            case EnemyState.Telegraph:
                break;

            case EnemyState.Attack:
                break;

            case EnemyState.Retreat:
                if (Time.time >= retreatTimer)
                {
                    nextAttackTime =
                        Time.time + attackInterval;

                    SetState(EnemyState.Approach);
                }
                break;
        }
    }

    void FixedUpdate()
    {
        if (player == null)
            return;

        switch (currentState)
        {
            case EnemyState.Approach:
                ApproachPlayer();
                break;

            case EnemyState.Telegraph:
            case EnemyState.Attack:
                rb.velocity = Vector3.zero;
                break;

            case EnemyState.Retreat:
                RetreatFromPlayer();
                break;
        }
    }

    void FacePlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void ApproachPlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > stoppingDistance)
        {
            rb.velocity =
                direction.normalized * moveSpeed;
        }
        else
        {
            rb.velocity = Vector3.zero;
        }
    }

    void RetreatFromPlayer()
    {
        Vector3 direction =
            transform.position - player.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            rb.velocity =
                direction.normalized * retreatSpeed;
        }
        else
        {
            rb.velocity = Vector3.zero;
        }
    }

    void SetState(EnemyState newState)
    {
        currentState = newState;

        if (enemyRenderer != null)
        {
            switch (newState)
            {
                case EnemyState.Approach:
                    enemyRenderer.material.color =
                        normalColor;
                    break;

                case EnemyState.Telegraph:
                    enemyRenderer.material.color =
                        warningColor;
                    break;

                case EnemyState.Attack:
                    enemyRenderer.material.color =
                        Color.white;
                    break;

                case EnemyState.Retreat:
                    enemyRenderer.material.color =
                        retreatColor;
                    break;
            }
        }

        Debug.Log("ENEMY STATE: " + newState);

        if (newState == EnemyState.Telegraph)
        {
            StartCoroutine(AttackSequence());
        }
    }

    IEnumerator AttackSequence()
    {
        yield return new WaitForSeconds(warningTime);

        if (currentState != EnemyState.Telegraph)
            yield break;

        SetState(EnemyState.Attack);

        ShootProjectile();

        // Brief recovery after firing
        yield return new WaitForSeconds(0.4f);

        if (currentState == EnemyState.Attack)
        {
            nextAttackTime =
                Time.time + attackInterval;

            SetState(EnemyState.Approach);
        }
    }

    void ShootProjectile()
    {
        if (player == null || projectilePrefab == null)
            return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;
        direction.Normalize();

        Vector3 spawnPosition =
            transform.position +
            direction * spawnDistance;

        // Keep projectile at player's collider height
        spawnPosition.y = player.position.y;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        projectile projectileScript =
            projectile.GetComponent<projectile>();

        if (projectileScript != null)
        {
            projectileScript.speed = projectileSpeed;
            projectileScript.damage = damage;

            projectileScript.Launch(
                direction,
                transform
            );
        }

        Debug.Log("ENEMY FIRED PROJECTILE!");
    }

    public void NotifyParried()
    {
        if (currentState == EnemyState.Retreat)
            return;

        Debug.Log("ENEMY PROJECTILE PARRIED!");

        StopAllCoroutines();

        retreatTimer = Time.time + retreatDuration;

        SetState(EnemyState.Retreat);
    }
}