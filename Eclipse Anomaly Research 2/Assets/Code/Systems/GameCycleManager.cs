using UnityEngine;
using UnityEngine.Events;

public class GameCycleManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public UnityEvent mOnGameStart;
    public UnityEvent mOnGameOver;
    public bool mHasGameStarted;
    public bool mHasGameFinished;
    public void StartGame()
    {
        if (mHasGameStarted) return;

        mHasGameStarted = true;
        mOnGameStart.Invoke();
    }

    public void EndGame()
    {
        if (mHasGameStarted && !mHasGameFinished) return;

        mHasGameFinished = true;
        mOnGameOver.Invoke();
    }

    public bool GameRunning()
    {
        bool state = false;

        if(mHasGameStarted && !mHasGameFinished)
        {
            state = true;
        }

        return state;
    }
}
