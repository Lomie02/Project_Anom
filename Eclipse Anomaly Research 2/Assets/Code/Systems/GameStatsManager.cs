using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework;

public class GameStatsManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameModes mActiveGamemode = GameModes.story;
    public TextMeshProUGUI mNightText;
    public int mCurrentNight = 1;
    PlayerManager mPlayerManager;
    public Button mExtraLifeButton;
    int mTime = 12;

    public TextMeshProUGUI mQuotaAnom;
    public TextMeshProUGUI mQuotaReport;
    TaskManager mTaskManager;

    GameDataManager mDataManager;
    AnomalyManager mAnomalyManager;

    public GameObject mMissedAnomParent;
    public GameObject mAnomalyLogPrefab;
    private void Awake()
    {
        mActiveGamemode = (GameModes)PlayerPrefs.GetInt("game_mode"); // Active game mode
    }
    void Start()
    {
        mTaskManager = FindAnyObjectByType<TaskManager>();

        mAnomalyManager = FindAnyObjectByType<AnomalyManager>();
        mDataManager = FindAnyObjectByType<GameDataManager>();
        mPlayerManager = FindAnyObjectByType<PlayerManager>();


        if (mDataManager)
           mCurrentNight = mDataManager.GetNightData(mActiveGamemode).CurrentNight;

        UpdateNightStat();
        UpdateQuotaInterface();
    }

    void UpdateNightStat()
    {
        if (!mNightText) return;
        mNightText.text = ""; // Clear Text before

        mNightText.text += "Night: " + mCurrentNight.ToString() + "\n";
        mNightText.text += "Location: " + "Research Zone 24 [Little Oak Forrest]" + "\n";
        mNightText.text += "Time: " + "7:05-PM" + "\n";
    }

    public void UpdateQuotaInterface()
    {
        if (!mTaskManager || !mQuotaAnom || !mQuotaReport || !mAnomalyManager) return; // if none of these are set then do not proceed

        mQuotaReport.text = mAnomalyManager.GetCurrentFalseReports().ToString() + "/" + mAnomalyManager.GetMaxFalseReports().ToString();

        PlayerTask task = mTaskManager.GetMaxofTask("anom_report");

        mQuotaAnom.text = task.CurrentPoint.ToString() + "/" + task.MaxPoints.ToString();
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

    public void DisplayMissedAnomalies()
    {
        if (!mMissedAnomParent || !mAnomalyLogPrefab  || !mAnomalyManager) return;
        
        for (int i = 0; i < mAnomalyManager.GetAllActiveAnomalies().Count; i++)
        {
            GameObject Log = GameObject.Instantiate(mAnomalyLogPrefab, mMissedAnomParent.transform);
            Log.SetActive(true);

            TextMeshProUGUI ObjectText = Log.GetComponent<TextMeshProUGUI>();

            if (ObjectText)
            {
                string typeStrin = System.Enum.GetName(typeof(AnomalyType),mAnomalyManager.GetAllActiveAnomalies()[i].Anomaly.GetAnomalyType());
                typeStrin.Replace('_', ' ');

                string locationName = mAnomalyManager.GetAllActiveAnomalies()[i].Zone.GetZoneName();

                ObjectText.text = "<color=yellow>" + typeStrin + "</color>" + " anomaly in " + "<color=yellow>" + locationName + "</color>";
            }
        }
    }

    public void UpdateSaves()
    {

    }
}
