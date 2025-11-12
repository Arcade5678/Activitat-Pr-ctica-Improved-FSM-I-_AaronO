using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DoorClosedDecision", menuName = "FSM/Decisions/DoorClosed")]
public class DoorClosedDecision : Decision
{
    public override bool Decide(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        return door != null && !door.IsOpen && !door.IsOpening && !door.IsClosing;
    }
}



