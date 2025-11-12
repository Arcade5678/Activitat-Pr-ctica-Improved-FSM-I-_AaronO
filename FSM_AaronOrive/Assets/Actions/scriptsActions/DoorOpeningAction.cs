using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DoorOpeningAction", menuName = "FSM/Actions/DoorOpening")]
public class DoorOpeningAction : Action
{
    public override void Act(Controller controller)
    {
        ControladorPuerta door = controller as ControladorPuerta;
        if (door != null)
        {
            door.StartOpening();
            door.MoverHaciaApertura();
        }
    }
}