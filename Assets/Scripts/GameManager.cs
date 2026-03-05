using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int width = 3;
    public int height = 3;

    public int maxRotations = 12;
    private int currentRotations;
    public bool isGameOver = false;

    public TextMeshProUGUI rotationsText;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject mapPanel;

    private PipeTile[,] grid;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentRotations = maxRotations;
        rotationsText.text = $"Rotations: {currentRotations}";
        Invoke("InitMap", 0.1f);
    }

    void InitMap()
    {
        grid = new PipeTile[width, height];
        PipeTile[] allPipes = FindObjectsOfType<PipeTile>();

        foreach (var p in allPipes)
        {
            if (p.x >= 0 && p.x < width && p.y >= 0 && p.y < height)
            {
                grid[p.x, p.y] = p;
            }
            else
            {
                Debug.LogError($"Ống {p.gameObject.name} bị điền sai tọa độ x, y!");
            }
        }
        CheckWater();
    }

    public void ProcessTurn()
    {
        if (isGameOver) return;

        currentRotations--;
        Debug.Log($"Số lượt còn lại: {currentRotations}");
        rotationsText.text = $"Rotations: {currentRotations}";
        CheckWater();
    }

    public void CheckWater()
    {
        List<PipeTile> houses = new List<PipeTile>();
        PipeTile source = null;

        foreach (var p in FindObjectsOfType<PipeTile>())
        {
            if (p.isSource) source = p;
            if (p.isHouse) houses.Add(p);
        }

        if (source == null) return;

        bool[,] visited = new bool[width, height];
        Queue<PipeTile> queue = new Queue<PipeTile>();

        queue.Enqueue(source);
        visited[source.x, source.y] = true;

        int housesSaved = 0;

        while (queue.Count > 0)
        {
            PipeTile curr = queue.Dequeue();

            if (curr.isHouse) housesSaved++;

            int cx = curr.x;
            int cy = curr.y;

            // Kiểm tra LÊN (0) -> nối DƯỚI (2)
            if (curr.connections[0] && cy + 1 < height && grid[cx, cy + 1] != null)
            {
                if (grid[cx, cy + 1].connections[2] && !visited[cx, cy + 1])
                {
                    visited[cx, cy + 1] = true; queue.Enqueue(grid[cx, cy + 1]);
                }
            }
            // Kiểm tra PHẢI (1) -> nối TRÁI (3)
            if (curr.connections[1] && cx + 1 < width && grid[cx + 1, cy] != null)
            {
                if (grid[cx + 1, cy].connections[3] && !visited[cx + 1, cy])
                {
                    visited[cx + 1, cy] = true; queue.Enqueue(grid[cx + 1, cy]);
                }
            }
            // Kiểm tra DƯỚI (2) -> nối TRÊN (0)
            if (curr.connections[2] && cy - 1 >= 0 && grid[cx, cy - 1] != null)
            {
                if (grid[cx, cy - 1].connections[0] && !visited[cx, cy - 1])
                {
                    visited[cx, cy - 1] = true; queue.Enqueue(grid[cx, cy - 1]);
                }
            }
            // Kiểm tra TRÁI (3) -> nối PHẢI (1)
            if (curr.connections[3] && cx - 1 >= 0 && grid[cx - 1, cy] != null)
            {
                if (grid[cx - 1, cy].connections[1] && !visited[cx - 1, cy])
                {
                    visited[cx - 1, cy] = true; queue.Enqueue(grid[cx - 1, cy]);
                }
            }
        }



        if (housesSaved > 0 && housesSaved == houses.Count)
        {
            isGameOver = true;
            StartCoroutine(ShowWinPanel());
        }
        else if (currentRotations <= 0)
        {
            isGameOver = true;
            StartCoroutine(ShowLosePanel());
        }
    }

    IEnumerator ShowWinPanel()
    {
        SoundManager.Instance.PlayWaterfalling();
        yield return new WaitForSeconds(1f);
        SoundManager.Instance.PlayWin();
        winPanel.SetActive(true);
    }

    IEnumerator ShowLosePanel()
    {
        yield return new WaitForSeconds(1f);
        SoundManager.Instance.PlayLose();
        losePanel.SetActive(true);
    }
}
