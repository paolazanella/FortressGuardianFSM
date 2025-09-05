using UnityEngine;

public class CallReinforcementsState : BaseState<FortressGuardianFSM.GuardianState>
{
    private float callDuration = 2f;
    private float callTimer = 0f;

    public CallReinforcementsState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        callTimer = 0f;
        
        Debug.Log(" GUARDIÃO CHAMA REFORÇOS! Vida crítica detectada!");
        guardian.SpawnReinforcements();
        guardian.hasCalledReinforcements = true;
    }

    public override void UpdateState()
    {
        callTimer += Time.deltaTime;
        // Guardião fica parado chamando reforços
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        
        // Se vida caiu ainda mais
        if (guardian.IsHealthBelow(0.2f))
        {
            return FortressGuardianFSM.GuardianState.Retreat;
        }

        // Após chamar reforços, volta para Chase
        if (callTimer >= callDuration)
        {
            return FortressGuardianFSM.GuardianState.Chase;
        }

        return StateKey;
    }
}
