using UnityEngine;

public class PatrolState : BaseState<FortressGuardianFSM.GuardianState>
{
    public PatrolState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        Debug.Log("🚶 Guardião iniciou patrulhamento próximo ao portão");
    }

    public override void UpdateState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Patrulha entre os pontos próximos ao portão
        if (guardian.patrolPoints.Count > 0)
        {
            Transform target = guardian.patrolPoints[guardian.currentPatrolIndex];
            guardian.MoveTowards(target.position, guardian.moveSpeed);

            if (Vector3.Distance(guardian.transform.position, target.position) < 0.5f)
            {
                guardian.currentPatrolIndex = (guardian.currentPatrolIndex + 1) % guardian.patrolPoints.Count;
            }
        }
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Se detectou inimigo no raio de alerta
        if (guardian.currentTarget != null)
        {
            return FortressGuardianFSM.GuardianState.Alert;
        }

        return StateKey;
    }
}

