using UnityEngine;

public class DeadState : BaseState<FortressGuardianFSM.GuardianState>
{
    public DeadState(FortressGuardianFSM.GuardianState key) : base(key) { }

    public override void EnterState()
    {
        var guardian = (FortressGuardianFSM)MyFsm;
        Debug.Log("O Guardião da Fortaleza foi derrotado! O portão está desprotegido!");
        
        // Desabilita componentes, mostra animação de morte, etc.
        // guardian.GetComponent<Collider2D>().enabled = false;
    }

    public override void UpdateState()
    {
        // Não faz nada quando morto
    }

    public override FortressGuardianFSM.GuardianState GetNextState()
    {
        return StateKey; // Permanece morto
    }
}
