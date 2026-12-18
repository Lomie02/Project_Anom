using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct ObjectiveObj
{
    public string mName;
    public bool mHasCompleted;
    public string mDescription;
    public UnityEvent mOnComplete;
}

public class ObjectiveManager : MonoBehaviour
{

    void Start()
    {
        
    }

}
