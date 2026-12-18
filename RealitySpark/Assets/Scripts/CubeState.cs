using UnityEngine;
using static CubeState;

public class CubeState : MonoBehaviour
{
    public TriggerStates triggerStates;
    public enum TriggerStates
    {
        None,
        Asteroid,
        Hound,
        Viper,
        Meteor
    }

}
