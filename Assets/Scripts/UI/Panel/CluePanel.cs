using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CluePanel : PanelBase
{
    public Button backBtn;
    public TMP_Text description;
    public TMP_Text nameText;
    public Image _image;
    protected override void Start()
    {
        base.Start();
        backBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.CloseUI("CluePanel",UILayer.Normal);
            MessageBus.Broadcast(new MoveMessage { canMove = true });
        });
        MessageBus.Subscribe<ItemMessage>(SetClueData);
    }

    private void SetClueData(ItemMessage msg)
    {
        description.text = msg.item.description;
        nameText.text = msg.item.name;
        _image.sprite = TextReader.GetSprite(msg.item.iconPathID);
    }
}

public class ItemMessage
{
    public ItemBase item;
}