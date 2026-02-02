using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MaskPanel : PanelBase
{
    public Image _image;
    public TMP_Text text;

    override protected void Start()
    {
        base.Start();
        MessageBus.Subscribe<MaskData>(ChangePanel);
    }
    private void ChangePanel(MaskData mask)
    {
        switch (mask.type)
        {
            case Mask.Heinrich:
                text.text = "没有佩戴的面具";
                _image.sprite = null;
                break;
            case Mask.Kamyra:
                text.text = "卡米拉的面具";
                _image.sprite = Resources.Load<Sprite>("Art/ItemSprite/002");
                break;
            case Mask.Lerum:
                text.text = "莱昂的面具";
                _image.sprite = Resources.Load<Sprite>("Art/ItemSprite/003");
                break;
            case Mask.Sofia:
                text.text = "索菲亚的面具";
                _image.sprite = Resources.Load<Sprite>("Art/ItemSprite/004");
                break;
        }
    }
}

public class MaskData
{
    public Mask type;
}