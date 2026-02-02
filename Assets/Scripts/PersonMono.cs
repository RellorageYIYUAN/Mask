using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersonMono : MonoBehaviour, IInteractor
{
    public Character character;
    public List<TextAsset> textAsset;
    public int index;
    public Action dialog;
    bool[] maskGetted = { false, false, false };
    private bool isSe = false;

    private void Awake()
    {
        dialog += callBack;
        index = StoryManager.Instance.indexs[character];
    }

    public void Interaction()
    {
        index = StoryManager.Instance.indexs[character];
        //触发对话
        if (index == 2&&!isSe)
        {
            isSe = true;
            var pers = FindObjectsOfType<PersonMono>();
            for (int i = 0; i < pers.Length; i++)
            {
                if(!pers[i].isSe)return;
            }
            MessageBus.Broadcast(new MapName(){name = "Gallery"});
        }

        if (index == 6)
        {
            
        }
        MessageBus.Broadcast(new DialogText { textAsset = textAsset[index], dialog = dialog});
        Debug.Log($"已触发和{name}的对话。");
    }

    public void callBack()
    {
        if(index == 1)
        {
            switch (character)
            {
                case Character.A:
                    if (!maskGetted[0])
                    {
                        PlayerManager.Instance.Masks[Mask.Kamyra] = true;
                        //加入物品
                        MessageBus.Broadcast(new ItemBoxItem { item = TextReader.GetItem(2) });
                        //弹出物品描述
                        MessageBus.Broadcast(new ItemMessage { item = TextReader.GetItem(2) });
                        UIManager.Instance.OpenUI("CluePanel", UILayer.Normal);
                        MessageBus.Broadcast(new MoveMessage { canMove = false });
                        maskGetted[0] = true;
                    }
                    GameManager.Instance.UnlockClue(2);
                    break;
                case Character.B:
                    if (!maskGetted[1])
                    {
                        PlayerManager.Instance.Masks[Mask.Lerum] = true;
                        //加入物品
                        MessageBus.Broadcast(new ItemBoxItem { item = TextReader.GetItem(3) });
                        //弹出物品描述
                        MessageBus.Broadcast(new ItemMessage { item = TextReader.GetItem(3) });
                        UIManager.Instance.OpenUI("CluePanel", UILayer.Normal);
                        MessageBus.Broadcast(new MoveMessage { canMove = false });
                        maskGetted[1] = true;
                    }
                    GameManager.Instance.UnlockClue(3);
                    break;
                case Character.C:
                    if (!maskGetted[2])
                    {
                        PlayerManager.Instance.Masks[Mask.Sofia] = true;
                        //加入物品
                        MessageBus.Broadcast(new ItemBoxItem { item = TextReader.GetItem(4) });
                        //弹出物品描述
                        MessageBus.Broadcast(new ItemMessage { item = TextReader.GetItem(4) });
                        UIManager.Instance.OpenUI("CluePanel", UILayer.Normal);
                        MessageBus.Broadcast(new MoveMessage { canMove = false });
                        maskGetted[2] = true;
                    }
                    GameManager.Instance.UnlockClue(4);
                    break;
            }
            if(GameManager.Instance.UnlockedClue[1] && GameManager.Instance.UnlockedClue[2] && GameManager.Instance.UnlockedClue[3])
            {
                UIManager.Instance.CloseUI("DialogPanel", UILayer.Normal);
                MessageBus.Broadcast(new DialogText { textAsset = Resources.Load<TextAsset>("Text/2/Dialog2") });
                InputSytManager.Instance.isCanMap = true;
                MessageBus.Broadcast(new MapName { name = "Deck" });
            }
        }
        if(index == 6 && character == Character.A)
        {
            UIManager.Instance.CloseUI("Inventory", UILayer.Background);
            UIManager.Instance.CloseUI("MaskPanel", UILayer.Background);
            UIManager.Instance.OpenUI("LoadingPanel", UILayer.Loading);
            SceneLoadManager.Instance.LoadSceneAsync("MainMenu", () =>
            {
                UIManager.Instance.CloseUI("LoadingPanel", UILayer.Loading);
                UIManager.Instance.OpenUI("MainMenu", UILayer.Normal);
            });
        }
    }


}
public enum Character
{
    A,
    B,
    C
}