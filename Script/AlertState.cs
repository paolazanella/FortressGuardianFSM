using UnityEngine;

public class AlertState : BaseState<FortressGuardianFSM.GuardianState>
{
    private float alertTimer = 0f;
    private const float ALERT_DURATION = 2f;

    public AlertState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        alertTimer = 0f;
        Debug.Log("Guardião detectou invasor! Entrando em estado de alerta!");
    }

    public override void UpdateState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        alertTimer += Time.deltaTime;

        // Observa o invasor (pode girar para olhar)
        if (guardian.currentTarget != null)
        {
            Vector3 direction = guardian.currentTarget.position - guardian.transform.position;
            // Aqui poderia rotacionar o guardião para olhar o invasor
        }
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Se inimigo se aproximou demais (< 10 unidades)
        if (guardian.currentTarget != null && guardian.GetDistanceToTarget() <= guardian.chaseRange)
        {
            return FortressGuardianFSM.GuardianState.Chase;
        }
        
        // Se perdeu o inimigo de vista ou passou tempo suficiente
        if (guardian.currentTarget == null || alertTimer > ALERT_DURATION)
        {
            return FortressGuardianFSM.GuardianState.Patrol;
        }

        return StateKey;
    }
}

