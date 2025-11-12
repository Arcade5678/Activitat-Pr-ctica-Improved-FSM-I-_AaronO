using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DoorOpenDecision", menuName = "FSM/Decisions/DoorOpen")]
public class DoorOpenDecision : Decision
{
    public override bool Decide(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        return door != null && door.IsOpen;
    }
}




