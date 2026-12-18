using UnityEngine;
using TMPro;

public class GameStatsManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI mNightText;
    public int mCurrentNight = 1;

    int mTime = 12;
    void Start()
    {
        UpdateNightStat();
    }

    void UpdateNightStat()
    {
        if (!mNightText) return;
        mNightText.text = ""; // Clear Text before

        mNightText.text += "Night: " + mCurrentNight.ToString() + "\n";
        mNightText.text += "Location: " + "Research Zone 24 [Little Oak Forrest]" + "\n";
        mNightText.text += "Time: " + "12:05-AM" + "\n";
    }
}
