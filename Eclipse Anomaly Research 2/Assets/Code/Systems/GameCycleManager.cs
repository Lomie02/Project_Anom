using UnityEngine;
using UnityEngine.Events;

public class GameCycleManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Start / End")]
    public UnityEvent mOnGameStart;
    public UnityEvent mOnGameOver;
    [Header("Extra Life")]
    public UnityEvent mOnLifeStart;
    [Header("Winning")]
    public UnityEvent mOnNightCompleted;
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
        if (mHasGameStarted && mHasGameFinished) return;

        mHasGameFinished = true;
        mOnGameOver.Invoke();
    }

    public bool GameRunning()
    {
        bool state = false;

        if (mHasGameStarted && !mHasGameFinished)
        {
            state = true;
        }

        return state;
    }

    public void LifeRestart()
    {
        mOnLifeStart.Invoke();
        mHasGameFinished = false;
    }

    public void WinGame()
    {
        if (mHasGameStarted && mHasGameFinished) return;
        mHasGameFinished = true;
        mOnNightCompleted.Invoke();
    }
}
