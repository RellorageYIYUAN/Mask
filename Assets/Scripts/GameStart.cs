using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStart : MonoBehaviour
{
    void Start()
    {
        UIManager.Instance.OpenUI("MainMenu",UILayer.Normal);
        TextReader.Init();
    }
    
}
