using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    public bool mEnabled = false;

    public float mDuration;
    bool mTimerInProgress = false;

    public UnityEvent mOnCall;
    private void Start()
    {
        if (mEnabled) StartCoroutine(TimeUpdate());
    }

    public void StartTimer()
    {
        if (mTimerInProgress) return;

        StartCoroutine(TimeUpdate());
    }
    public IEnumerator TimeUpdate()
    {
        mTimerInProgress = true;
        yield return new WaitForSeconds(mDuration);

        mOnCall.Invoke();
        mTimerInProgress = false;
    }
}
