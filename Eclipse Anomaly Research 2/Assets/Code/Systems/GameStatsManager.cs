using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameStatsManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameModes mActiveGamemode = GameModes.story;
    public TextMeshProUGUI mNightText;
    public int mCurrentNight = 1;
    PlayerManager mPlayerManager;
    public Button mExtraLifeButton;
    int mTime = 12;

    GameDataManager mDataManager;
    void Start()
    {
        mDataManager = FindAnyObjectByType<GameDataManager>();
        mPlayerManager = FindAnyObjectByType<PlayerManager>();

        mActiveGamemode = (GameModes)PlayerPrefs.GetInt("game_mode"); // Active game mode

        if (mDataManager)
           mCurrentNight = mDataManager.GetNightData(mActiveGamemode).CurrentNight;


        UpdateNightStat();
    }

    void UpdateNightStat()
    {
        if (!mNightText) return;
        mNightText.text = ""; // Clear Text before

        mNightText.text += "Night: " + mCurrentNight.ToString() + "\n";
        mNightText.text += "Location: " + "Research Zone 24 [Little Oak Forrest]" + "\n";
        mNightText.text += "Time: " + "7:05-PM" + "\n";
    }

    public void RefreshPlayerStats()
    {
        if (mExtraLifeButton)
        {
            mExtraLifeButton.gameObject.SetActive(mPlayerManager.GetPlayerLives() > 0);
            TextMeshProUGUI text = mExtraLifeButton.gameObject.GetComponentInChildren<TextMeshProUGUI>();

            if (text)
                text.text = "USE LIFE [" + mPlayerManager.GetPlayerLives().ToString() + " left]";
        }
    }
}
