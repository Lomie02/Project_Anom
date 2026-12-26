using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct ModeProfile
{
    public bool mActiveMode;
    public string mName;
    public string mDescription;
    public string mNightsToPlay;
    public string mLevelName;
    public bool mUseNewGame;
    public Sprite mThumbnail;
    public GameModes mMode;
}

public enum GameModes
{
   story = 0,
   perma,
   endless,
   extra_1,
   extra_2,
}



public class ModeSelectManager : MonoBehaviour
{
    [Header("General")]
    public GameObject mGameModeViewPanel;
    public TextMeshProUGUI mGameModeName;
    public TextMeshProUGUI mGameModeDescription;

    public Button mNewGameButton;
    public Image mModeThumbnail;

    public List<ModeProfile> mGameModes = new List<ModeProfile>();
    GameManager mGameManager;
    [Header("Prefab")]
    public GameObject mContainer;
    [SerializeField] GameObject mButtonPrefab;
    [SerializeField] GameObject mSpacer;
    [SerializeField] GameObject mReturnButton;

    [SerializeField] TextMeshProUGUI mCurrentNightText;

    int mCurrentModeSelected = -1;

    GameDataManager mDataManager;

    private void Start()
    {
        mDataManager = FindAnyObjectByType<GameDataManager>();
        mGameManager = FindAnyObjectByType<GameManager>();

        SetViewer(false);

        CreateModes();
        SelectMode(0);
    }

    void CreateModes()
    {
        for(int i = 0; i < mGameModes.Count; i++)
        {
            if (!mGameModes[i].mActiveMode) continue;

            GameObject button = GameObject.Instantiate(mButtonPrefab, mContainer.GetComponent<RectTransform>());
            int id = i;

            button.name = mGameModes[i].mName + "_Button";
            button.SetActive(true);
            button.GetComponent<Button>().onClick.AddListener(() => SelectMode(id));
            button.GetComponentInChildren<TextMeshProUGUI>().text = mGameModes[i].mName;
        }

        mSpacer.GetComponent<RectTransform>().SetAsLastSibling();
        mReturnButton.GetComponent<RectTransform>().SetAsLastSibling();
    }

    public void SelectMode(int _id)
    {
        if (_id >= mGameModes.Count) return; // Dont allow outside ints

        mCurrentModeSelected = _id;
        mNewGameButton.gameObject.SetActive(mGameModes[mCurrentModeSelected].mUseNewGame); // Set new game state if supported by mode

        //===============================
        mGameModeName.text = mGameModes[mCurrentModeSelected].mName;
        mGameModeDescription.text = mGameModes[mCurrentModeSelected].mDescription;

        if (mCurrentNightText && mDataManager)
            mCurrentNightText.text = "Night Progress: " + mDataManager.GetNightData((GameModes)mCurrentModeSelected).CurrentNight;

        if (mGameModes[mCurrentModeSelected].mThumbnail)
        {
            mModeThumbnail.sprite = mGameModes[mCurrentModeSelected].mThumbnail;
        }
    }

    public void SetViewer(bool _state)
    {
        mGameModeViewPanel.SetActive(_state);
    }

    public void BeginGameLoad()
    {
        PlayerPrefs.SetInt("game_mode", (int)mGameModes[mCurrentModeSelected].mMode);
        PlayerPrefs.Save();


        mGameManager.ChangeScene(mGameModes[mCurrentModeSelected].mLevelName);
    }

    public void BeginNewGameLoad()
    {
        PlayerPrefs.SetInt("new_game_load", 1);
        PlayerPrefs.SetInt("game_mode", (int)mGameModes[mCurrentModeSelected].mMode);
        PlayerPrefs.Save();

        mDataManager.ResetSave(mGameModes[mCurrentModeSelected].mMode);

        mGameManager.ChangeScene(mGameModes[mCurrentModeSelected].mLevelName);
    }

    public void AddGameMode(ModeProfile _mode)
    {

    }

}
