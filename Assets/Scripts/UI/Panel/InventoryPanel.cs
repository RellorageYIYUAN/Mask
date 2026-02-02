using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryPanel : PanelBase
{
    public GameObject content;
    private List<ItemBox> items;

    protected override void Start()
    {
        base.Start();
        items = new List<ItemBox>();
        for (int i = 0; i < 18; i++)
        {
            GameObject obj = Instantiate(Resources.Load<GameObject>("Prefabs/UI/ItemBox"),content.transform);
            items.Add(obj.GetComponent<ItemBox>());
        }
        MessageBus.Subscribe<ItemBoxItem>(AddItem);
    }

    private void AddItem(ItemBoxItem _item)
    {
        for (int i = 0; i < 19; i++)
        {
            if (items[i].IsEmpty())
            {
                items[i].SetItemBox(_item.item);
                break;
            }
        }
    }
}

public class ItemBoxItem
{
    public ItemBase item;
}