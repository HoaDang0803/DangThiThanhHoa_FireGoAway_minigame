using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoseUI : MonoBehaviour
{
    public Button replayBtn;
    public Button homeBtn;

    public string homeSceneName = "HomeScene";

    void Start()
    {
        if (replayBtn != null) replayBtn.onClick.AddListener(ReplayLevel);
        if (homeBtn != null) homeBtn.onClick.AddListener(GoToHome);
    }

    private void ReplayLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    private void GoToHome()
    {
        SceneManager.LoadScene(homeSceneName);
    }
}
