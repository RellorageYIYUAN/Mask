using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class ItemMono : MonoBehaviour,IInteractor
{
    ItemBase _item;
    public int itemID;
    public bool isTriggered;
    public bool canGet;
    public List<TextAsset> ItemDialog;
    public int index;

    private void Awake()
    {
        _item = TextReader.GetItem(itemID);
        if (itemID == 12)
        {
            if (GameManager.Instance.UnlockedClue[10])
            {
                canGet = true;
            }
            else
            {
                canGet = false;
            }
        }
        if (itemID == 13)
        {
            if (GameManager.Instance.UnlockedClue[10])
            {
                canGet = true;
            }
            else
            {
                canGet = false;
            }
        }
        if (itemID == 14)
        {
            if (GameManager.Instance.UnlockedClue[12])
            {
                canGet = true;
            }
            else
            {
                canGet = false;
            }
        }
        if (itemID == 17)
        {
            if (GameManager.Instance.UnlockedClue[15])
            {
                canGet = true;
            }
            else
            {
                canGet = false;
            }
        }
        
    }
    public void Interaction()
    {
        if(GameManager.Instance.getAble.TryGetValue(itemID, out var temp))
        {
            canGet = temp;
        }
        if (!canGet)
        {
            Debug.Log("目前不能交互");
            return;
        }
        if (GameManager.Instance.changedItem.TryGetValue(itemID, out var toID))
        {
            itemID = toID;
            _item = TextReader.GetItem(itemID);
            isTriggered = false;
            canGet = true;
            index = 1;
        }
        Debug.Log("交互成功");
        if (UIManager.Instance.IsUIOpen("IconPanel"))
        {
            UIManager.Instance.CloseUI("IconPanel", UILayer.Normal);
        }
        
        if (GameManager.Instance.UnlockedClue[itemID - 1])
        {
            isTriggered = true;
        }
        

        if( itemID == 9)
        {
            if (PlayerManager.Instance.currentmask != Mask.Lerum)
            {
                index = 0;
            }
            else
            {
                index = 1;
            }
        }
        DialogText dlg = new DialogText();
        dlg.textAsset = ItemDialog[index];
        if (itemID == 9)
        {
            if (index == 1)
            {
                if (!isTriggered)
                {
                    dlg.dialog += AddClueItem;
                    if(itemID == 1)
                    {
                        StoryManager.Instance.indexs[Character.A] = 1;
                        StoryManager.Instance.indexs[Character.B] = 1;
                        StoryManager.Instance.indexs[Character.C] = 1;
                    }
                }
                else
                    Debug.Log("多次触发，不会重复加物品");
                MessageBus.Broadcast(dlg);
            }
            else
            {
                MessageBus.Broadcast(dlg);
            }
        }
        else
        {
            if (!isTriggered)
            {
                dlg.dialog += AddClueItem;
                if(itemID == 1)
                {
                    StoryManager.Instance.indexs[Character.A] = 1;
                    StoryManager.Instance.indexs[Character.B] = 1;
                    StoryManager.Instance.indexs[Character.C] = 1;
                }
            }
            else
                Debug.Log("多次触发，不会重复加物品");
            MessageBus.Broadcast(dlg);
        }
    }



    public void AddClueItem()
    {
        GameManager.Instance.UnlockClue(itemID);
        if (GameManager.Instance.UnlockedClue[4] && (!GameManager.Instance.UnlockedClue[5]))
        {
            StoryManager.Instance.indexs[Character.A] = 2;
            StoryManager.Instance.indexs[Character.B] = 2;
            StoryManager.Instance.indexs[Character.C] = 2;
            
            Debug.Log("我都跑到这里了，你居然加载不出地图？？");
        }
        if (GameManager.Instance.UnlockedClue[5] && (!GameManager.Instance.UnlockedClue[6]))
        {
            StoryManager.Instance.indexs[Character.A] = 3;
            StoryManager.Instance.indexs[Character.B] = 3;
            StoryManager.Instance.indexs[Character.C] = 3;
            MessageBus.Broadcast(new MapName { name = "ChangingRoom" });
            MessageBus.Broadcast(new MapName { name = "Office" });
        }
        if (GameManager.Instance.UnlockedClue[8])
        {
            StoryManager.Instance.indexs[Character.B] = 4;
        }
        if (GameManager.Instance.UnlockedClue[6] && GameManager.Instance.UnlockedClue[7] && GameManager.Instance.UnlockedClue[8] && GameManager.Instance.UnlockedClue[9])
        {
            StoryManager.Instance.indexs[Character.A] = 4;
        }
        if (GameManager.Instance.UnlockedClue[10])
        {
            StoryManager.Instance.indexs[Character.C] = 4;
        }
        if (GameManager.Instance.UnlockedClue[11])
        {
            StoryManager.Instance.indexs[Character.B] = 5;
        }
        if (GameManager.Instance.UnlockedClue[12] )
        {
            StoryManager.Instance.indexs[Character.C] = 5;
            MessageBus.Broadcast(new ItemMonoMessage { ID = 14, canGet = true });
            MessageBus.Broadcast(new ChangeItemMessage { fromID = 1, toID = 16 });
        }
        if (GameManager.Instance.UnlockedClue[13])
        {
            StoryManager.Instance.indexs[Character.C] = 6;
            MessageBus.Broadcast(new ChangeItemMessage { fromID = 8, toID = 15 });
        }
        if (GameManager.Instance.UnlockedClue[14] && GameManager.Instance.UnlockedClue[15])
        {
            StoryManager.Instance.indexs[Character.A] = 5;
            StoryManager.Instance.indexs[Character.C] = 7 ;
            MessageBus.Broadcast(new ChangeItemMessage { fromID = 7, toID = 18 });
            MessageBus.Broadcast(new ItemMonoMessage { ID = 17, canGet = true });
        }

        if (GameManager.Instance.UnlockedClue[16])
        {
            StoryManager.Instance.indexs[Character.B] = 6;
        }
        if (GameManager.Instance.UnlockedClue[17])
        {
            StoryManager.Instance.indexs[Character.A] = 6;
        }
        //加入物品
        MessageBus.Broadcast(new ItemBoxItem { item = _item });
        //弹出物品描述
        MessageBus.Broadcast(new ItemMessage { item = _item });
        UIManager.Instance.OpenUI("CluePanel", UILayer.Normal);
        MessageBus.Broadcast(new MoveMessage { canMove = false });
        Debug.Log("已加入物品栏，不会重复添加");
        isTriggered = true;
    }
}
public class ItemMonoMessage
{
    public int ID;
    public bool canGet;
}

public class ChangeItemMessage
{
    public int fromID;
    public int toID;
}

public class ChangeDoorMessage
{
    public bool isTriggered;
}
