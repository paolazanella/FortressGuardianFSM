using UnityEngine;

public class RetreatState : BaseState<FortressGuardianFSM.GuardianState>
{
    public RetreatState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        Debug.Log("Guardião recua para dentro da fortaleza para se recuperar!");
    }

    public override void UpdateState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Move para interior da fortaleza
        if (guardian.fortressInterior != null)
        {
            guardian.MoveTowards(guardian.fortressInterior.position, guardian.retreatSpeed);
            
            // Regeneração lenta enquanto recua
            guardian.currentHealth += 5f * Time.deltaTime;
            guardian.currentHealth = Mathf.Clamp(guardian.currentHealth, 0, guardian.maxHealth);
        }
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Se recuperou vida suficiente (acima de 60%), volta ao combate
        if (guardian.currentHealth >= guardian.maxHealth * 0.6f)
        {
            if (guardian.currentTarget != null)
            {
                return FortressGuardianFSM.GuardianState.Chase;
            }
            return FortressGuardianFSM.GuardianState.Patrol;
        }

        return StateKey;
    }
}

