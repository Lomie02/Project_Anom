using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct PlayerTask
{
    public string Name;
    public int CurrentPoint;
    public int MaxPoints;
    public UnityEvent mOnTaskCompleted;
    public bool TaskCompleted;

}

[System.Serializable]
public struct GameModeTask
{
    public GameModes Mode;
    public PlayerTask[] mTasks;

}

public class TaskManager : MonoBehaviour
{
    public GameModeTask[] mGameModeTasks;

    public UnityEvent mOnTaskAllTaskCompleted;

    GameModeTask mCurrentModeTask;

    bool mCurrentGameModeTaskSet = false;

    NightSettings mNightSettings;
    private void Awake()
    {
        SetGameModeTask((GameModes)PlayerPrefs.GetInt("game_mode")); // Active game mode
    }

    public void Start()
    {
        mNightSettings = FindAnyObjectByType<NightSettings>();

        StartCoroutine(ValidateStats());
    }

    IEnumerator ValidateStats()
    {
        yield return new WaitForSeconds(0.2f);

        if (mNightSettings) //Set the max points for reports
            SetMaxPoint("anom_report", mNightSettings.GetNight().mMaxPoints);
    }

    public void SetGameModeTask(GameModes mode)
    {
        for (int i = 0; i < mGameModeTasks.Length; i++)
        {
            if (mGameModeTasks[i].Mode != mode) continue;

            mCurrentModeTask = mGameModeTasks[i];
            mCurrentGameModeTaskSet = true;
            break;
        }
    }

    public void AddPoint(string _name)
    {
        if (!mCurrentGameModeTaskSet) return;

        for (int i = 0; i < mCurrentModeTask.mTasks.Length; i++)
        {
            if (mCurrentModeTask.mTasks[i].Name.ToLower() != _name.ToLower()) continue;

            if (mCurrentModeTask.mTasks[i].TaskCompleted) continue;

            mCurrentModeTask.mTasks[i].CurrentPoint++;

            if (mCurrentModeTask.mTasks[i].CurrentPoint >= mCurrentModeTask.mTasks[i].MaxPoints)
            {
                mCurrentModeTask.mTasks[i].TaskCompleted = true;
                mCurrentModeTask.mTasks[i].mOnTaskCompleted.Invoke();

                if (CheckAllTaskCompletion())
                {
                    mOnTaskAllTaskCompleted.Invoke();
                }
            }
        }
    }

    bool CheckAllTaskCompletion()
    {
        for (int i = 0; i < mCurrentModeTask.mTasks.Length; i++)
        {
            if (!mCurrentModeTask.mTasks[i].TaskCompleted) return false;
        }

        return false;
    }

    public void SetMaxPoint(string _name, int _newMax)
    {
        if (!mCurrentGameModeTaskSet) return;

        for (int i = 0; i < mCurrentModeTask.mTasks.Length; i++)
        {
            if (mCurrentModeTask.mTasks[i].Name.ToLower() != _name.ToLower()) continue;

            mCurrentModeTask.mTasks[i].MaxPoints = _newMax;
            break;
        }
    }

    public PlayerTask GetMaxofTask(string _name)
    {
        if (!mCurrentGameModeTaskSet) return new PlayerTask();

        for (int i = 0; i < mCurrentModeTask.mTasks.Length; i++)
        {
            if (mCurrentModeTask.mTasks[i].Name.ToLower() != _name.ToLower()) continue;

            return mCurrentModeTask.mTasks[i];
        }

        return new PlayerTask();
    }
}