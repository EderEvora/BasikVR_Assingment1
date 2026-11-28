using UnityEngine;
using UnityEngine.Events;

public class GazeTarget : MonoBehaviour
{
    public Balloon balloon;
    public bool needsLanded, onlyInBalloon, onlyOnGround;
    public UnityEvent onGazeComplete;

    public bool CanUse()
    {
        if (needsLanded && !balloon.Landed) return false;
        if (onlyInBalloon && !balloon.inBalloon) return false;
        if (onlyOnGround && balloon.inBalloon) return false;
        return true;
    }
}