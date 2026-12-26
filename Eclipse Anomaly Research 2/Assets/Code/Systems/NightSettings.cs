using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct NightData
{
    public int mNight;
    public float mBeaconDecay;
    public int mMaxPoints;
    public int mMaxFalseReports;
    public int mObjective;
    public bool mUseUpgrades;
}

[System.Serializable]
public struct NightMode
{
    public GameModes mMode;
    public NightData[] mNightData;
    public UnityEvent mOnModeCompleted;
}

public class NightSettings : MonoBehaviour
{

    public NightMode[] mNightModes;

    NightMode mCurrentNightMode;

    NightData mCurrentNight;

    GameDataManager mGameData;
    GameModes mActiveGamemode;

    int mNightCount = 1;

    private void Awake()
    {
        mActiveGamemode = (GameModes)PlayerPrefs.GetInt("game_mode");
    }
    private void Start()
    {

        mGameData = FindAnyObjectByType<GameDataManager>();

        if (!mGameData) return; // If the game data manager is absent for some reason, exit.

        mNightCount = mGameData.GetNightData(mActiveGamemode).CurrentNight;


        int currentNight = mGameData.GetNightData(mActiveGamemode).CurrentNight;

        for(int i = 0; i < mNightModes.Length; i++)
        {
            if (mNightModes[i].mMode != mActiveGamemode) continue;

            mCurrentNightMode = mNightModes[i];
            for (int j = 0; j < mNightModes[i].mNightData.Length; j++)
            {
                if (mNightModes[i].mNightData[j].mNight != currentNight) continue;

                mCurrentNight = mNightModes[i].mNightData[j]; // Found the current night
                break;
            }
        }
    }


    public NightData GetNight()
    {
        return mCurrentNight;
    }

    public void CompletedNight()
    {
        mNightCount++;
        bool hasCompleted = false;

        if (mNightCount > mCurrentNightMode.mNightData.Length) // Final Night
        {
            hasCompleted = true;
            mCurrentNightMode.mOnModeCompleted.Invoke();
        }

        if (mGameData)
            mGameData.SaveNight(mActiveGamemode, mNightCount, hasCompleted);
    }
}