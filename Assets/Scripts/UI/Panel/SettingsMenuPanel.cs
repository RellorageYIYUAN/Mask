using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenuPanel : PanelBase
{
    public Button BackBtn;
    public Button SettingsBtn;
    public Button QuitBtn;

    protected override void Start()
    {
        base.Start();
        BackBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.CloseUI("SettingsMenu",UILayer.Popup);
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                
            }
        });
        SettingsBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.OpenUI("AudioPanel",UILayer.Popup);
        });
        QuitBtn.onClick.AddListener(() =>
        {
            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                
            }
            else
            {
                UIManager.Instance.CloseAllUI();
                UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
                SceneLoadManager.Instance.LoadSceneAsync("MainMenu", () =>
                {
                    UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                    UIManager.Instance.OpenUI("MainMenu",UILayer.Normal);
                });
            }
        });
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            QuitBtn.gameObject.SetActive(false);
        }
        else
        {
            QuitBtn.gameObject.SetActive(true);
        }
    }
}
