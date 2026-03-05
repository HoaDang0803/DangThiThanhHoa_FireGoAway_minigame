using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeManager : MonoBehaviour
{
    public Button playBtn;
    public Button tutorBtn;
    public Button mapBtn;
    public Button closePanelsBtn;
    public Button homeBtn;

    public GameObject tutorPanel;
    public GameObject mapPanel;

    public string level1SceneName = "Level1";

    void Start()
    {
        if (tutorPanel) tutorPanel.SetActive(false);
        if (mapPanel) mapPanel.SetActive(false);

        if (playBtn) playBtn.onClick.AddListener(OnClickPlay);
        if (tutorBtn) tutorBtn.onClick.AddListener(OnClickTutor);
        if (mapBtn) mapBtn.onClick.AddListener(OnClickMap);
        if (closePanelsBtn) closePanelsBtn.onClick.AddListener(OnClickClosePanels);
        if (homeBtn) homeBtn.onClick.AddListener(OnClickClosePanels);
    }

    public void OnClickPlay()
    {
        SceneManager.LoadScene(level1SceneName);
    }

    public void OnClickTutor()
    {
        tutorPanel.SetActive(true);
        mapPanel.SetActive(false);
    }

    public void OnClickMap()
    {
        mapPanel.SetActive(true);
        tutorPanel.SetActive(false);
    }

    public void OnClickClosePanels()
    {
        tutorPanel.SetActive(false);
        mapPanel.SetActive(false);
    }
}
