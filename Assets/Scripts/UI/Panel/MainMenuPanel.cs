using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuPanel : PanelBase
{
    public Button NewGameBtn;
    public Button SettingsBtn;
    public Button QuitBtn;

    protected override void Start()
    {
        base.Start();
        NewGameBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
            
            //
            SceneLoadManager.Instance.LoadSceneAsync("Canteen1", () =>
            {
                AudioManager.Instance.PlayBGM("初始场景");
                UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                UIManager.Instance.OpenUI("Inventory",UILayer.Background);
                UIManager.Instance.OpenUI("MaskPanel",UILayer.Background);
                SceneLoadManager.Instance.LoadFirstScene();
            });
            UIManager.Instance.CloseUI("MainMenu",UILayer.Normal);
        });
        SettingsBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.OpenUI("SettingsMenu",UILayer.Popup);
        });
        QuitBtn.onClick.AddListener(() =>
        {
#if UNITY_EDITOR
            Debug.Log("QuitGame");
#else
            Application.Quit();
#endif
        });
    }
    protected override void OnEnable()
    {
        base.OnEnable();

    }

}
