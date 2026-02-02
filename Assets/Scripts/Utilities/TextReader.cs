using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TextReader
{
    private static Dictionary<int,ItemBase> items = new Dictionary<int, ItemBase>();
    private static Dictionary<int,string> sprites = new Dictionary<int, string>();
    private static Dictionary<int,string> cSprites = new Dictionary<int, string>();

    public static void Init()
    {
        ItemTextReader();
        SpritePathReader();
    }
    
    public static void ItemTextReader()
    {
        //todo:路径
        TextAsset _textAsset = Resources.Load<TextAsset>("Text/Item");
        items.Clear();
        string[] textRows = _textAsset.text.Split("\n");
        for (int i = 1; i < textRows.Length-1; i++)
        {
            if (i == 4)
            {
                
            }
            string[] cells = textRows[i].Split(',');
            ItemBase item = new ItemBase();
            item.ID = int.Parse(cells[0]);
            item.name = cells[1];
            item.description = cells[3];
            item.person = cells[4];
            //todo:
            item.iconPathID = item.ID;
            sprites.Add(item.ID,cells[5]);
            items.Add(item.ID,item);
        }
    }

    public static void SpritePathReader()
    {
        //todo:路径
        TextAsset _textAsset = Resources.Load<TextAsset>("Text/IDandSprite");
        cSprites.Clear();
        string[] textRows = _textAsset.text.Split("\n");
        for (int i = 1; i < textRows.Length-1; i++)
        {
            string[] cells = textRows[i].Split(',');
            string[] _cells  = cells[1].Split('\r');
            cSprites.Add(int.Parse(cells[0]), _cells[0]);
        }
    }
    public static ItemBase GetItem(int id)
    {
        return items[id];
    }
    public static Sprite GetSprite(int id)
    {
        if (id == 004)
        {
            
        }
        return Resources.Load<Sprite>(sprites[id]);
    }
    public static Sprite GetCSprite(int id)
    {
        return Resources.Load<Sprite>(cSprites[id]);
    }
    //todo:读取路径，放进字典
    public static Dialog[] StoryTextReader(TextAsset _textAsset)
    {
        string[] textRows = _textAsset.text.Split("\n");
        Dialog[] dialogs = new Dialog[textRows.Length];
        for (int i = 0; i < textRows.Length-1; i++)
        {
            Dialog dialog = new Dialog();
            string[] cells = textRows[i].Split(',');
            dialog.name  = cells[0];
            dialog.dialog = cells[1];
            if (int.Parse(cells[2]) == 0)
            {
                dialog.sprite = null;
            }
            else
            {
                int j = int.Parse(cells[2]);
                string s = cSprites[int.Parse(cells[2])];
                dialog.sprite = Resources.Load<Sprite>(cSprites[int.Parse(cells[2])]);
            }

            dialogs[i] = dialog;
        }
        return dialogs;
    }
}
