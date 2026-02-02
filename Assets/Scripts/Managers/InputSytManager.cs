using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[AutoInitManager(InitOrder = 10)]
public class InputSytManager : MonoSingleton<InputSytManager>,IManager
{
    //todo:改成和三个嫌疑人对话完
    public bool isCanMap = false;
    private void Update()
    {
        if (UIManager.Instance.IsUIOpen("DialogPanel"))
        {

            if (Input.anyKeyDown)
            {
                if (UIManager.Instance.IsUIOpen("CluePanel"))
                {
                    return;
                }
                UIManager.Instance.FindUI("DialogPanel").GetComponent<DialogPanel>().UpdateDialog();
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                Debug.Log("pressed escape");
                if (!UIManager.Instance.IsUIOpen("SettingsMenu")&&UIManager.Instance.ActiveUICount<3)
                {
                    Debug.Log("escape setting");
                    UIManager.Instance.OpenUI("SettingsMenu",UILayer.Popup);
                    
                    return;
                }

                if (UIManager.Instance.IsUIOpen("AudioPanel"))
                {
                    UIManager.Instance.CloseUI("AudioPanel",UILayer.Popup);
                    return;
                }

                if (UIManager.Instance.IsUIOpen("SettingsMenu"))
                {
                    UIManager.Instance.CloseUI("SettingsMenu",UILayer.Popup);
                }
                if (UIManager.Instance.IsUIOpen("CluePanel"))
                {
                    UIManager.Instance.CloseUI("CluePanel",UILayer.Normal);
                }

                if (UIManager.Instance.IsUIOpen("MapPanel"))
                {
                    UIManager.Instance.CloseUI("MapPanel",UILayer.Normal);
                }
            }
            else
            {
                if (UIManager.Instance.IsUIOpen("AudioPanel"))
                {
                    UIManager.Instance.CloseUI("AudioPanel",UILayer.Popup);
                    return;
                }
                if (UIManager.Instance.IsUIOpen("SettingsMenu"))
                {
                    UIManager.Instance.CloseUI("SettingsMenu",UILayer.Popup);
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            if (!isCanMap)return;
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                Debug.Log("pressed m");
                if (!UIManager.Instance.IsUIOpen("SettingsMenu")&&!UIManager.Instance.IsUIOpen("AudioMenu")&&!UIManager.Instance.IsUIOpen("LoadingPanel")&&!UIManager.Instance.IsUIOpen("CluePanel")&&!UIManager.Instance.IsUIOpen("DialogPanel"))
                {
                    if (!UIManager.Instance.IsUIOpen("MapPanel"))
                    {
                        UIManager.Instance.OpenUI("MapPanel",UILayer.Normal);
                    }
                    else
                    {
                        UIManager.Instance.CloseUI("MapPanel",UILayer.Normal);
                    }
                }
                else
                {
                    return;
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.B))
        {
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                if (!UIManager.Instance.IsUIOpen("SettingsMenu") && !UIManager.Instance.IsUIOpen("AudioMenu") && !UIManager.Instance.IsUIOpen("LoadingPanel") && !UIManager.Instance.IsUIOpen("CluePanel") && !UIManager.Instance.IsUIOpen("MapPanel"))
                {
                    if (!UIManager.Instance.IsUIOpen("Inventory"))
                    {
                        UIManager.Instance.OpenUI("Inventory", UILayer.Background);
                    }
                    else
                    {
                        UIManager.Instance.CloseUI("Inventory", UILayer.Background);
                    }
                }
                else
                {
                    return;
                }
            }
        }
    }
}
