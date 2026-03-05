using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeTile : MonoBehaviour
{
    public bool isSource;
    public bool isHouse;
    
    public int x;
    public int y;

    public bool[] connections = new bool[4]; 

    void OnMouseDown()
    {
        if (GameManager.Instance.isGameOver) return;

        SoundManager.Instance.PlayClick();
        bool temp = connections[3];
        for (int i = 3; i > 0; i--) connections[i] = connections[i - 1];
        connections[0] = temp;

        transform.Rotate(0, 90, 0, Space.World);

        GameManager.Instance.ProcessTurn();
    }
}
