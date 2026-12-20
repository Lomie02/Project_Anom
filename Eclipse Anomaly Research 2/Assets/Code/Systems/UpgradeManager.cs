using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using TMPro;

[System.Serializable]
public struct Upgrade
{
    public string mName;
    public bool Purchased;
    public Sprite mBackground;

    public bool mChosenForCard;
    public UnityEvent mOnPurchased;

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

    bool mHasCompleteSetup = false;
    private void Start()
    {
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
            CreateUpgradeCards();
    }

    void CreateUpgradeCards()
    {
        int currentUpgrades = 0;
        bool hasAllUpgrades = false;
        while (!hasAllUpgrades)
        {
            if (currentUpgrades >= mMaxUpgradeCards) break;

            int rand = Random.Range(0, mAvailableUpgrades.Count);

            var upgradePicked = mAvailableUpgrades[rand];

            if (upgradePicked.mChosenForCard) continue;

            upgradePicked.mOnPurchased = new UnityEvent();

            GameObject upgradeButton = GameObject.Instantiate(mUpgradeButtonPrefab, mParent);
            upgradeButton.SetActive(true);

            if (upgradePicked.mBackground)
                upgradeButton.GetComponentInChildren<Image>().sprite = upgradePicked.mBackground;

            int id = rand;

            Button btn = upgradeButton.GetComponentInChildren<Button>();

            TextMeshProUGUI UpgradeCardText = upgradeButton.GetComponentInChildren<TextMeshProUGUI>();

            if (UpgradeCardText)
                UpgradeCardText.text = upgradePicked.mName;

            btn.onClick.AddListener(() => PurchasedUpgrade(id)); // May not work, test first

            mAvailableUpgrades.RemoveAt(rand);
            mUpgradeButtons.Add(upgradeButton);

            upgradeButton.name = upgradePicked.mName + " Upgrade Card";

            currentUpgrades++;

        }
    }

    public void PurchasedUpgrade(int id)
    {
        mUpgrades[id].mOnPurchased.Invoke();
        mUpgrades[id].Purchased = true;
     
        UpgradeChosen();
        AddTarotToCollection(mUpgrades[id]);
    }

    public void UpgradeChosen()
    {
        for (int i = 0; i < mUpgradeButtons.Count; i++)
        {
            mUpgradeButtons[i].GetComponentInChildren<Animator>().SetTrigger("Used");
        }

        mOnUpgradePicked.Invoke();
    }

    public void AddTarotToCollection(Upgrade _upgrade)
    {
        GameObject tarot = GameObject.Instantiate(mTarotPrefab, mUpgradeContainer);

        tarot.SetActive(true);

        tarot.GetComponent<Image>().sprite = _upgrade.mBackground;
        TextMeshProUGUI text = tarot.GetComponentInChildren<TextMeshProUGUI>();

        if(text)
            text.text = _upgrade.mName;
    }
}