using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DoorOpenAction", menuName = "FSM/Actions/DoorOpen")]
public class DoorOpenAction : Action
{
    public override void Act(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        if (door != null)
        {
            door.CompleteOpening();
            if (door.puertaGameObject != null)
            {
                door.MoverHaciaApertura();
            }
        }
    }
}