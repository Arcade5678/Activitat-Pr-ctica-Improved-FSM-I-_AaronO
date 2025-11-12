using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Decision.asset", menuName = "FSM/Decisions")]
public abstract class Decision : ScriptableObject {
    public abstract bool Decide(Controller controller);
}
