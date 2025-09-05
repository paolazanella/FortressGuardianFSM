using UnityEngine;

public class AttackState : BaseState<FortressGuardianFSM.GuardianState>
{
    public AttackState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        Debug.Log(" Guardião entrou em modo de combate!");
    }

    public override void UpdateState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        if (guardian.currentTarget == null) return;

        float distance = guardian.GetDistanceToTarget();

        // Ataque corpo a corpo (< 3 unidades)
        if (distance <= guardian.meleeRange)
        {
            if (Time.time - guardian.lastAttackTime >= guardian.attackCooldown)
            {
                PerformMeleeAttack(guardian);
                guardian.lastAttackTime = Time.time;
            }
        }
        // Ataque à distância (3-10 unidades)
        else if (distance <= guardian.rangedRange)
        {
            if (Time.time - guardian.lastAttackTime >= guardian.attackCooldown)
            {
                PerformRangedAttack(guardian);
                guardian.lastAttackTime = Time.time;
            }
        }
    }

    private void PerformMeleeAttack(FortressGuardianFSM guardian)
    {
        Debug.Log("Guardião executa ataque corpo a corpo!");
        // Aqui implementaria dano, animação, etc.
    }

    private void PerformRangedAttack(FortressGuardianFSM guardian)
    {
        Debug.Log(" Guardião lança lança/flecha!");
        // Aqui implementaria projétil, animação, etc.
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Verificações de vida crítica
        if (guardian.IsHealthBelow(0.2f))
        {
            return FortressGuardianFSM.GuardianState.Retreat;
        }
        
        if (guardian.IsHealthBelow(0.4f) && !guardian.hasCalledReinforcements)
        {
            return FortressGuardianFSM.GuardianState.CallReinforcements;
        }

        // Se perdeu o alvo
        if (guardian.currentTarget == null)
        {
            return FortressGuardianFSM.GuardianState.Chase;
        }

        // Se alvo saiu do alcance
        float distance = guardian.GetDistanceToTarget();
        if (distance > guardian.rangedRange)
        {
            return FortressGuardianFSM.GuardianState.Chase;
        }

        return StateKey;
    }
}

