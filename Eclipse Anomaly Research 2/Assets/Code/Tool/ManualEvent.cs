using UnityEngine;
using UnityEngine.Events;

public class ManualEvent : MonoBehaviour
{
    public UnityEvent mOnCall;
    public void Call()
    {
        mOnCall.Invoke();
    }
}
