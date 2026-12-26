using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using static UnityEngine.Rendering.HighDefinition.WaterSurface;



// Night Data

[System.Serializable]
public struct NightSave
{
    public GameModes Mode;
    public int CurrentNight;
    public bool NightIsCompleted;
}

[System.Serializable]
public class GameData
{
    public NightSave[] Nights;
}

public class GameDataManager : MonoBehaviour
{
    GameData mGameDataSave;
    string mSaveName = "gamedata";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        DontDestroyOnLoad(this);
        LoadGameData();
    }

    public void SaveGameData()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        string path = Application.persistentDataPath + "/" + mSaveName + ".bin";
        BinaryFormatter format = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);
        format.Serialize(stream, mGameDataSave);
        stream.Close();

    }

    GameData LoadGameData()
    {
        string path = Application.persistentDataPath + "/" + mSaveName + ".bin";

        if (File.Exists(path))
        {
            BinaryFormatter format = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            mGameDataSave = format.Deserialize(stream) as GameData;
            stream.Close();

            if (mGameDataSave == null || mGameDataSave.Nights == null)
                SetUpNight();

            Debug.Log("Save Loaded");
            return mGameDataSave;

        }
        else
        {
            Debug.Log("No Save Found");
            SetUpNight();
            return mGameDataSave;
        }
    }

    void SetUpNight()
    {
        Debug.Log("Creating Night");

        if (mGameDataSave == null)
            mGameDataSave = new GameData();

        mGameDataSave.Nights = new NightSave[
            System.Enum.GetValues(typeof(GameModes)).Length
        ];

        for (int i = 0; i < mGameDataSave.Nights.Length; i++)
        {
            mGameDataSave.Nights[i].Mode = (GameModes)i;
            mGameDataSave.Nights[i].CurrentNight = 1;
            mGameDataSave.Nights[i].NightIsCompleted = false;
            Debug.Log("Created Night");
        }
        Debug.Log("Creating Night Completed");
    }

    public void SaveNight(GameModes _mode, int _night, bool _completed)
    {
        for (int i = 0; i < mGameDataSave.Nights.Length; i++)
        {
            if (mGameDataSave.Nights[i].Mode != _mode) continue;

            mGameDataSave.Nights[i].CurrentNight = _night;
            mGameDataSave.Nights[i].NightIsCompleted = _completed;

            SaveGameData();

            break;
        }
    }

    public NightSave GetNightData(GameModes _mode)
    {
        if (mGameDataSave == null)
        {
            SetUpNight();
        }

        for (int i = 0; i < mGameDataSave.Nights.Length; i++)
        {
            if (mGameDataSave.Nights[i].Mode != _mode) continue;
            Debug.Log("Loaded Night with Mode: " + System.Enum.GetName(typeof(GameModes), _mode));
            return mGameDataSave.Nights[i];
        }

        return new NightSave();
    }

    public void ResetSave(GameModes _mode)
    {
        for (int i = 0; i < mGameDataSave.Nights.Length; i++)
        {
            if (mGameDataSave.Nights[i].Mode != _mode) continue;

            mGameDataSave.Nights[i].CurrentNight = 1;
            mGameDataSave.Nights[i].NightIsCompleted = false;

            SaveGameData();

            break;
        }
    }
}
