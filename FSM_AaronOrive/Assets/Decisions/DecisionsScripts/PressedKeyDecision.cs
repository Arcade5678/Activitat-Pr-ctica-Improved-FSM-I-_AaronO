using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "PressedKeyDecision", menuName = "FSM/Decisions/PressedKey")]
public class PressedKeyDecision : Decision
{
    public override bool Decide(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        return door != null && door.WasToggleButtonPressed();
    }
}
