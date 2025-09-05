using UnityEngine;

public class ChaseState : BaseState<FortressGuardianFSM.GuardianState>
{
    public ChaseState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        Debug.Log("Guardião iniciou perseguição ao invasor!");
    }

    public override void UpdateState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        if (guardian.currentTarget != null)
        {
            guardian.MoveTowards(guardian.currentTarget.position, guardian.chaseSpeed);
        }
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Verificações de vida crítica primeiro
        if (guardian.IsHealthBelow(0.2f)) // 20%
        {
            return FortressGuardianFSM.GuardianState.Retreat;
        }
        
        if (guardian.IsHealthBelow(0.4f) && !guardian.hasCalledReinforcements) // 40%
        {
            return FortressGuardianFSM.GuardianState.CallReinforcements;
        }

        // Se perdeu o alvo
        if (guardian.currentTarget == null)
        {
            return FortressGuardianFSM.GuardianState.Patrol;
        }

        // Se chegou na distância de ataque
        float distance = guardian.GetDistanceToTarget();
        if (distance <= guardian.rangedRange)
        {
            return FortressGuardianFSM.GuardianState.Attack;
        }

        return StateKey;
    }
}


