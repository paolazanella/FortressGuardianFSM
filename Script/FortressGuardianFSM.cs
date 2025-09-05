// a) Definição dos Estados em Enum
using UnityEngine;
using System.Collections.Generic;

public class FortressGuardianFSM : StateMachineManager<FortressGuardianFSM.GuardianState>
{
    public enum GuardianState
    {
        Patrol,             // Patrulhando próximo ao portão
        Alert,              // Em alerta observando invasor
        Chase,              // Perseguindo o inimigo
        Attack,             // Atacando (corpo a corpo ou à distância)
        CallReinforcements, // Chamando reforços
        Retreat,            // Recuando para dentro da fortaleza
        Dead                // Morto
    }

    protected override GuardianState StartingStateKey { get; } = GuardianState.Patrol;

    [Header("Configurações de Detecção")]
    public float alertRange = 20f;      // Raio de alerta
    public float chaseRange = 10f;      // Raio para começar a perseguir
    public float meleeRange = 3f;       // Alcance corpo a corpo
    public float rangedRange = 10f;     // Alcance à distância

    [Header("Configurações de Movimento")]
    public float moveSpeed = 3f;
    public float chaseSpeed = 5f;
    public float retreatSpeed = 4f;

    [Header("Configurações de Vida")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    private const float ReinforcementsThreshold = 0.4f; // 40%
    private const float RetreatThreshold = 0.2f;        // 20%

    [Header("Referências")]
    public Transform gatePosition;          // Posição do portão
    public Transform fortressInterior;     // Interior da fortaleza para retreat
    public List<Transform> patrolPoints;   // Pontos de patrulha
    public GameObject reinforcementPrefab; // Prefab dos reforços

    [Header("Estado Atual")]
    public Transform currentTarget;
    public int currentPatrolIndex = 0;
    public bool hasCalledReinforcements = false;
    public float lastAttackTime = 0f;
    public float attackCooldown = 1.5f;

    // c) Implementação da lógica de estados
    protected override Dictionary<GuardianState, BaseState<GuardianState>> States { get; set; } =
        new Dictionary<GuardianState, BaseState<GuardianState>>()
        {
            { GuardianState.Patrol, new PatrolState(GuardianState.Patrol) },
            { GuardianState.Alert, new AlertState(GuardianState.Alert) },
            { GuardianState.Chase, new ChaseState(GuardianState.Chase) },
            { GuardianState.Attack, new AttackState(GuardianState.Attack) },
            { GuardianState.CallReinforcements, new CallReinforcementsState(GuardianState.CallReinforcements) },
            { GuardianState.Retreat, new RetreatState(GuardianState.Retreat) },
            { GuardianState.Dead, new DeadState(GuardianState.Dead) }
        };

    protected override void Update()
    {
        // Verifica morte
        if (currentHealth <= 0 && CurrentState.StateKey != GuardianState.Dead)
        {
            ForceTransition(GuardianState.Dead);
            return;
        }

        // Detecta inimigos próximos
        currentTarget = DetectNearestEnemy();
        
        base.Update();
    }

    public void ForceTransition(GuardianState newState)
    {
        CurrentState.ExitState();
        CurrentState = States[newState];
        CurrentState.EnterState();
    }

    #region Métodos Auxiliares

    public Transform DetectNearestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, alertRange);
        Transform nearest = null;
        float nearestDistance = alertRange + 1;

        foreach (var enemy in enemies)
        {
            if (enemy.CompareTag("Player") || enemy.CompareTag("Enemy"))
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < nearestDistance)
                {
                    nearest = enemy.transform;
                    nearestDistance = distance;
                }
            }
        }

        return nearest;
    }

    public void MoveTowards(Vector3 target, float speed)
    {
        Vector3 direction = (target - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }

    public float GetDistanceToTarget()
    {
        if (currentTarget == null) return float.MaxValue;
        return Vector3.Distance(transform.position, currentTarget.position);
    }

    public bool IsHealthBelow(float percentage)
    {
        return currentHealth <= maxHealth * percentage;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        Debug.Log($"Guardião recebeu {damage} dano. Vida: {currentHealth}/{maxHealth}");
    }

    public void SpawnReinforcements()
    {
        if (reinforcementPrefab != null && gatePosition != null)
        {
            for (int i = 0; i < 2; i++)
            {
                Vector3 spawnPos = gatePosition.position + new Vector3(
                    Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0);
                Instantiate(reinforcementPrefab, spawnPos, Quaternion.identity);
            }
            Debug.Log("🛡️ REFORÇOS CHAMADOS! Dois guardas estão a caminho!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Raio de alerta
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, alertRange);
        
        // Raio de perseguição
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        
        // Alcance corpo a corpo
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }

    #endregion
}

