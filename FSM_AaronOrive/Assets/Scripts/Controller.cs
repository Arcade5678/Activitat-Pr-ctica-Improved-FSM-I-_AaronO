using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Controller : MonoBehaviour
{
    public abstract void UpdateStateActions();
    public abstract void EvaluateStateTransitions();
}