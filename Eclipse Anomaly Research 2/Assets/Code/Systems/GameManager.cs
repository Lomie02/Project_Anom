using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("General")]
    public bool mUseEscapeQuit;
    public UnityEvent mOnConfigure;

    public GameObject mLoadingScreen;
    public GameObject mPauseMenu;

    public UnityEvent mOnPaused;
    public UnityEvent mOnResume;

    public bool mAllowedToPause = true;
    void Start()
    {
        mOnConfigure.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (mUseEscapeQuit)
            {
                Application.Quit();
            }
            else if (!mUseEscapeQuit && !mPauseMenu.activeSelf)
            {
                PauseGame();
            }

        }

    }

    public void SetPauseMenuInteractionPermission(bool _state)
    {
        mAllowedToPause = _state;
    }

    public void PauseGame()
    {
        if (!mAllowedToPause) return;

        mOnPaused.Invoke();
        if (mPauseMenu)
            mPauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!mAllowedToPause) return;

        mOnResume.Invoke();
        if (mPauseMenu)
            mPauseMenu.SetActive(false);
    }

    public void ChangeScene(string _name)
    {
        if (mLoadingScreen)
            mLoadingScreen.SetActive(true);

        StartCoroutine(LoadScene(_name));
    }

    IEnumerator LoadScene(string _name)
    {
        AsyncOperation scene = SceneManager.LoadSceneAsync(_name);

        if (!scene.isDone)
        {
            yield return null;
        }
    }

    public void RestartLevel()
    {
        ChangeScene(SceneManager.GetActiveScene().name);
    }
}
