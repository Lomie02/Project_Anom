using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public struct Upgrade
{
    public string mName;
    public bool Purchased;
    public Sprite mBackground;

    public bool mChosenForCard;
    public UnityEvent mOnPurchased;

}

[System.Serializable]
public struct UpgradeData
{
    public string mName;
    public bool mPurchased;
}


[System.Serializable]
public class UpgradeSaveContainer
{
    public UpgradeData[] mUpgradeData;
}

public class UpgradeManager : MonoBehaviour
{
    public bool mUpgradeOnStart = true;
    public Upgrade[] mUpgrades;
    public GameObject mUpgradeButtonPrefab;
    public int mMaxUpgradeCards = 3;

    public Transform mParent;
    public List<GameObject> mUpgradeButtons = new List<GameObject>();

    List<Upgrade> mAvailableUpgrades = new List<Upgrade>();
    public UnityEvent mOnUpgradePicked;

    [Header("Upgrade Collection")]
    public Transform mUpgradeContainer;
    public GameObject mTarotPrefab;

    public GameObject mUpgradeUI;
    UpgradeSaveContainer mUpgradeSave = new UpgradeSaveContainer();

    bool mHasCompleteSetup = false;
    bool mHasLoadedSave = false;
    private void Start()
    {
        if (!PlayerPrefs.HasKey("new_game_load"))
        {
            LoadUpgrades();
            FetehUpgradeData();
        }
        else
            PlayerPrefs.DeleteKey("new_game_load");

        // Create Tarots
        if (mUpgradeOnStart)
            SetUpUpgradeCards();
    }

    public void SetUpUpgradeCards()
    {
        if (mHasCompleteSetup) return;

        bool allowedToUpgrade = false;
        for (int i = 0; i < mUpgrades.Length; i++)
        {
            if (mUpgrades[i].Purchased) continue; // Dont add purchased upgrades

            allowedToUpgrade = true;
            mAvailableUpgrades.Add(mUpgrades[i]);
        }

        mHasCompleteSetup = true;

        if (allowedToUpgrade)
        {
            if (mUpgradeUI)
                mUpgradeUI.SetActive(true);
            CreateUpgradeCards();
        }
        else
            mOnUpgradePicked.Invoke();
    }

    void CreateUpgradeCards()
    {
        int currentUpgrades = 0;
        bool hasAllUpgrades = false;

        int fallbackMax = 50;
        int fallbackCurrent = 0;

        int MaxUpgrade = 0;
        MaxUpgrade = mAvailableUpgrades.Count;
        MaxUpgrade = Mathf.Clamp(MaxUpgrade, 0, mMaxUpgradeCards);

        while (!hasAllUpgrades)
        {
            if (fallbackCurrent > fallbackMax) break;
            if (currentUpgrades >= MaxUpgrade) break;

            int rand = Random.Range(0, mAvailableUpgrades.Count);

            var upgradePicked = mAvailableUpgrades[rand];

            if (upgradePicked.mChosenForCard) continue;

            GameObject upgradeButton = GameObject.Instantiate(mUpgradeButtonPrefab, mParent);
            upgradeButton.SetActive(true);

            if (upgradePicked.mBackground)
                upgradeButton.GetComponentInChildren<Image>().sprite = upgradePicked.mBackground;

            string id = upgradePicked.mName;

            Button btn = upgradeButton.GetComponentInChildren<Button>();

            TextMeshProUGUI UpgradeCardText = upgradeButton.GetComponentInChildren<TextMeshProUGUI>();

            if (UpgradeCardText)
                UpgradeCardText.text = upgradePicked.mName;

            btn.onClick.AddListener(() => PurchasedUpgrade(id)); // May not work, test first

            mAvailableUpgrades.RemoveAt(rand);
            mUpgradeButtons.Add(upgradeButton);

            upgradeButton.name = upgradePicked.mName + " Upgrade Card";

            currentUpgrades++;
            fallbackCurrent++;

        }
    }

    public void PurchasedUpgrade(string id)
    {
        for (int i = 0; i < mUpgrades.Length; i++)
        {
            if (mUpgrades[i].mName.ToLower() != id.ToLower()) continue;

            mUpgrades[i].mOnPurchased.Invoke();
            mUpgrades[i].Purchased = true;


            UpgradeChosen();
            AddTarotToCollection(mUpgrades[i]);
            break;
        }
    }

    void SilentPurchase(string id)
    {
        for (int i = 0; i < mUpgrades.Length; i++)
        {
            if (mUpgrades[i].mName.ToLower() != id.ToLower()) continue;

            mUpgrades[i].mOnPurchased.Invoke();
            mUpgrades[i].Purchased = true;

            AddTarotToCollection(mUpgrades[i]);
            break;
        }
    }

    public void UpgradeChosen()
    {
        for (int i = 0; i < mUpgradeButtons.Count; i++)
        {
            mUpgradeButtons[i].GetComponentInChildren<Animator>().SetTrigger("Used");
        }

        if (mUpgradeUI)
            mUpgradeUI.SetActive(false);

        mOnUpgradePicked.Invoke();
    }

    public void AddTarotToCollection(Upgrade _upgrade)
    {
        GameObject tarot = GameObject.Instantiate(mTarotPrefab, mUpgradeContainer);

        tarot.SetActive(true);

        tarot.GetComponent<Image>().sprite = _upgrade.mBackground;
        TextMeshProUGUI text = tarot.GetComponentInChildren<TextMeshProUGUI>();

        if (text)
            text.text = _upgrade.mName;
    }

    public void SaveUpgrades()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif
        string path;
        int mode = PlayerPrefs.GetInt("game_mode");

        path = Application.persistentDataPath + "/tarot_upgrade_" + mode.ToString() + ".bin";

        BinaryFormatter format = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);
        format.Serialize(stream, mUpgradeSave);
        stream.Close();
    }

    UpgradeSaveContainer LoadUpgrades()
    {
        string path;
        int mode = PlayerPrefs.GetInt("game_mode");
        path = Application.persistentDataPath + "/tarot_upgrade_" + mode.ToString() + ".bin";

        if (File.Exists(path))
        {
            try
            {
                BinaryFormatter format = new BinaryFormatter();

                using (FileStream stream = new FileStream(path, FileMode.Open))
                {
                    mUpgradeSave = format.Deserialize(stream) as UpgradeSaveContainer;
                }

                if (mUpgradeSave != null && mUpgradeSave.mUpgradeData != null)
                {
                    mHasLoadedSave = true;
                    return mUpgradeSave;
                }

                Debug.LogWarning("Upgrade save is invalid. Creating new save.");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load upgrade save: " + e.Message);
            }
        }

        // Create fresh upgrade save
        mUpgradeSave = new UpgradeSaveContainer
        {
            mUpgradeData = new UpgradeData[mUpgrades.Length]
        };

        UpdateUpgradeData();
        SaveUpgrades();

        return mUpgradeSave;
    }

    public void SaveAllStats()
    {
        UpdateUpgradeData();
        SaveUpgrades();
    }

    void UpdateUpgradeData()
    {
        mUpgradeSave.mUpgradeData = new UpgradeData[mUpgrades.Length];

        for (int i = 0; i < mUpgrades.Length; i++)
        {
            mUpgradeSave.mUpgradeData[i].mName = mUpgrades[i].mName;
            mUpgradeSave.mUpgradeData[i].mPurchased = mUpgrades[i].Purchased;
        }
    }

    void FetehUpgradeData()
    {
        if (!mHasLoadedSave)
        {
            mUpgradeSave = new UpgradeSaveContainer
            {
                mUpgradeData = new UpgradeData[mUpgrades.Length]
            };
        }

        for (int i = 0; i < mUpgradeSave.mUpgradeData.Length; i++)
        {
            mUpgrades[i].Purchased = mUpgradeSave.mUpgradeData[i].mPurchased;

            if (mUpgrades[i].Purchased)
                SilentPurchase(mUpgradeSave.mUpgradeData[i].mName);
        }
    }
}