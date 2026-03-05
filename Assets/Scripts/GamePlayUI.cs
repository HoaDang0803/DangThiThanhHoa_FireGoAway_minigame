using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayUI : MonoBehaviour
{
    public Button mapBtn;
    public Button homeBtn;

    void Start()
    {
        if (mapBtn) mapBtn.onClick.AddListener(OnClickMap);
        if (homeBtn) homeBtn.onClick.AddListener(OnClickHome);
    }

    public void OnClickMap()
    {
        GameManager.Instance.mapPanel.SetActive(true);
    }

    public void OnClickHome()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("HomeScene");
    }
}
