using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    public Button closeMapBtn;
    public Button[] levelButtons;

    public string levelNamePrefix = "Level";

    void Start()
    {
        if (closeMapBtn) closeMapBtn.onClick.AddListener(OnClickCloseMap);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i + 1;

            if (levelButtons[i] != null)
            {
                levelButtons[i].onClick.AddListener(() => LoadLevel(levelIndex));
            }
        }
    }

    private void LoadLevel(int levelIndex)
    {
        string sceneName = levelNamePrefix + levelIndex;

        Debug.Log("Đang tải màn chơi: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    private void OnClickCloseMap()
    {
        GameManager.Instance.mapPanel.SetActive(false);
    }
}
