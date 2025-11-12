using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DoorClosingAction", menuName = "FSM/Actions/DoorClosing")]
public class DoorClosingAction : Action
{
    public override void Act(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        if (door != null)
        {
            door.StartClosing();
            door.MoverHaciaCierre();
        }
    }
}