using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogPanel : PanelBase
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogText;
    [SerializeField] private Dialog[]  dialogs;
    [SerializeField] private int index = 0;
    public Image panelImage;
    Action callback;

    protected override void Start()
    {
        base.Start();
        MessageBus.Subscribe<DialogText>(StartDialog);
    }

    protected void OnDestroy()
    {
        MessageBus.Unsubscribe<DialogText>(StartDialog);
    }

    public void UpdateDialog()
    {
        if (index >= dialogs.Length-1)
        {
            index = 0;
            UIManager.Instance.CloseUI("DialogPanel",UILayer.Normal);
            MessageBus.Broadcast(new MoveMessage { canMove = true });
            Color color = panelImage.color;
            color.a = 0f; 
            panelImage.color = color;
            Debug.Log("Dialog End");
            callback?.Invoke();
            callback -= callback;
            callback = null;
        }

        if (index == 90)
        {
            panelImage.sprite = Resources.Load<Sprite>("Art/TestSprite/cg");
        }
        if (dialogs[index].sprite != null)
        {
            Color color = _image.color;
            color.a = 1f; 
            _image.color = color;
            _image.sprite = dialogs[index].sprite;
        }
        else
        {
            _image.sprite = null;
            Color color = _image.color;
            color.a = 0; 
            _image.color = color;
        }
        nameText.text = dialogs[index].name;
        dialogText.text = dialogs[index].dialog;
        index++;
    }

    private void StartDialog(DialogText text)
    {
        Debug.Log("Start Dialog");
        if (!UIManager.Instance.IsUIOpen("DialogPanel"))
        {
            UIManager.Instance.OpenUI("DialogPanel", UILayer.Normal);
            MessageBus.Broadcast(new MoveMessage { canMove = false });
        }
        index = 0;
        dialogs = TextReader.StoryTextReader(text.textAsset);
        callback += text.dialog;
        UpdateDialog();
    }
}

public class DialogText
{
    public TextAsset textAsset;
    public Action dialog;
}

public class Dialog
{
    public Sprite sprite;
    public string name;
    public string dialog;
}