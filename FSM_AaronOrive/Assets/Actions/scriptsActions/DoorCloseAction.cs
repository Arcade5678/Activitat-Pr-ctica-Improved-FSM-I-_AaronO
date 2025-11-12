using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DoorCloseAction", menuName = "FSM/Actions/DoorClose")]
public class DoorCloseAction : Action
{
    public override void Act(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        if (door != null)
        {
            door.CompleteClosing();
            if (door.puertaGameObject != null)
            {
                door.MoverHaciaCierre();
            }
        }
    }
}