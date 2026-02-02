using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemBox : MonoBehaviour
{
    private Button btn;
    private Image image;
    private ItemBase item;

    void Start()
    {
        btn = GetComponent<Button>();
        image = GetComponent<Image>();
        btn.onClick.AddListener(() =>
        {
            if (item != null)
            {
                ItemMessage msg = new ItemMessage();
                msg.item =  item;
                MessageBus.Broadcast(msg);
                if (!UIManager.Instance.IsUIOpen("DialogPanel"))
                    UIManager.Instance.OpenUI("CluePanel", UILayer.Normal);
                else
                    Debug.Log("正在对话中");
            }
            else
            {
                Debug.Log("你点击了一个空的物品格");
            }
        });
    }

    public void SetItemBox(ItemBase _item)
    {
        item = _item;
        image.sprite = TextReader.GetSprite(item.iconPathID);
        Color color = image.color;
        color =  Color.white; 
        image.color = color;
    }
    
    public bool IsEmpty()
    {
        return item == null;
    }
}
