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

    void Start()
    {
        mOnConfigure.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && mUseEscapeQuit)
        {
            Application.Quit();
        }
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
}
