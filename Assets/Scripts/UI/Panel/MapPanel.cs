using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapPanel : PanelBase
{
    [SerializeField]private Button backBtn;
    [SerializeField]private Button Area1Btn;
    [SerializeField]private Button Area2Btn;
    [SerializeField]private Button Area3Btn;
    [SerializeField]private Button Area4Btn;
    [SerializeField]private Button Area5Btn;

    private bool isDeck = false;
    private bool isGallery = false;
    private bool isChangingRoom = false;
    private bool isOffice = false;

    private bool isFirst = true;
    protected override void Start()
    {
        base.Start();
        backBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.CloseUI("MapPanel",UILayer.Normal);
        });
        Area1Btn.onClick.AddListener(() =>
        {
            if (SceneManager.GetActiveScene().name != "Canteen1")
            {
                UIManager.Instance.CloseAllUI();
                AudioManager.Instance.StopBGM(false);
                UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
                SceneLoadManager.Instance.LoadSceneAsync("Canteen1",
                    () =>
                    {
                        AudioManager.Instance.PlayBGM("初始场景");
                        UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                        UIManager.Instance.OpenUI("Inventory", UILayer.Background);
                        UIManager.Instance.OpenUI("MaskPanel",UILayer.Background);
                    
                    });
            }
        });
        Area2Btn.onClick.AddListener(() =>
        {
            if (SceneManager.GetActiveScene().name != "Deck")
            {
                if (!isDeck) return;
                UIManager.Instance.CloseAllUI();
                AudioManager.Instance.StopBGM(false);
                UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
                SceneLoadManager.Instance.LoadSceneAsync("Deck",
                    () =>
                    {
                        AudioManager.Instance.PlayBGM("甲板背景音效");
                        UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                        UIManager.Instance.OpenUI("Inventory", UILayer.Background);
                        UIManager.Instance.OpenUI("MaskPanel",UILayer.Background);
                    
                    });
            }
        });
        Area3Btn.onClick.AddListener(() =>
        {
            if (SceneManager.GetActiveScene().name != "Gallery")
            {
                if (!isGallery) return;
                UIManager.Instance.CloseAllUI();
                AudioManager.Instance.StopBGM(false);
                UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
                SceneLoadManager.Instance.LoadSceneAsync("Gallery",
                    () =>
                    {
                        if (isFirst)
                        {
                            MessageBus.Broadcast(new DialogText { textAsset = Resources.Load<TextAsset>("Text/4/Dialog4") });
                            isFirst = false;
                        }
                        AudioManager.Instance.PlayBGM("画廊");
                        UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                        UIManager.Instance.OpenUI("Inventory", UILayer.Background);
                        UIManager.Instance.OpenUI("MaskPanel",UILayer.Background);
                    });
            }
        });
        Area4Btn.onClick.AddListener(() =>
        {
            if (SceneManager.GetActiveScene().name != "ChangingRoom")
            {
                if (!isChangingRoom) return;
                UIManager.Instance.CloseAllUI();
                AudioManager.Instance.StopBGM(false);
                UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
                SceneLoadManager.Instance.LoadSceneAsync("ChangingRoom",
                    () =>
                    {
                        AudioManager.Instance.PlayBGM("更衣室");
                        UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                        UIManager.Instance.OpenUI("MaskPanel",UILayer.Background);
                        UIManager.Instance.OpenUI("Inventory", UILayer.Background);
                    
                    });
            }
        });
        Area5Btn.onClick.AddListener(() =>
        {
            if (SceneManager.GetActiveScene().name != "Office")
            {
                if (!isOffice) return;
                UIManager.Instance.CloseAllUI();
                AudioManager.Instance.StopBGM(false);
                UIManager.Instance.OpenUI("LoadingPanel",UILayer.Loading);
                SceneLoadManager.Instance.LoadSceneAsync("Office",
                    () =>
                    {
                        AudioManager.Instance.PlayBGM("画廊");
                        UIManager.Instance.CloseUI("LoadingPanel",UILayer.Loading);
                        UIManager.Instance.OpenUI("MaskPanel",UILayer.Background);
                        UIManager.Instance.OpenUI("Inventory", UILayer.Background);
                    
                    });
            }
        });
        MessageBus.Subscribe<MapName>(OpenArea);
    }

    private void OpenArea(MapName mapName)
    {
        if (mapName.name == "Deck")
        {
            isDeck = true;
        }
        else if (mapName.name == "Gallery")
        {
            isGallery = true;
        }
        else if (mapName.name == "ChangingRoom")
        {
            isChangingRoom = true;
        }
        else if (mapName.name == "Office")
        {
            isOffice = true;
        }
    }
}

public class MapName
{
    public string name;
}
