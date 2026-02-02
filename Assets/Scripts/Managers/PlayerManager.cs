using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : MonoSingleton<PlayerManager>, IManager
{
    public Dictionary<Mask, bool> Masks = new Dictionary<Mask, bool>();
    private List<Mask> keys = new List<Mask>();
    //todo装玩家们的预制体
    public Mask currentmask = Mask.Heinrich;
    private int index = 0;
    public bool CanChange = true;

    private void Awake()
    {
        Masks.Add(Mask.Heinrich, true);
        Masks.Add(Mask.Kamyra, false);
        Masks.Add(Mask.Lerum, false);
        Masks.Add(Mask.Sofia, false);
        //Masks.Add(Mask.Edger, true);
        //todo记得最后初始化为false，随剧情推进解锁
        keys.Add(Mask.Heinrich);
        keys.Add(Mask.Kamyra);
        keys.Add(Mask.Heinrich);
        keys.Add(Mask.Lerum);
        keys.Add(Mask.Heinrich);
        keys.Add(Mask.Sofia);
        //keys.Add(Mask.Heinrich);
        //keys.Add(Mask.Edger);
        MessageBus.Broadcast(new MaskData { type = currentmask });
    }

    private void Update()
    {
        Change();
    }

    public void Change()
    {
        if (!CanChange)
            return;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            while (!Masks[keys[index]] || currentmask == keys[index])
            {
                if (index == 5)
                {
                    index = 0;
                    break;
                }
                index++;
            }
            //todo启用和禁用玩家的预制体//不需要更改视角
            //todo相机跟随//不需要更改视角了
            //todo黑屏转换视角//不需要更改视角
            currentmask = keys[index];
            switch( currentmask)
            {
                case Mask.Heinrich:
                    MessageBus.Broadcast(new MaskData { type = currentmask });
                    MessageBus.Broadcast(new ItemMonoMessage { ID = 6, canGet = false });
                    MessageBus.Broadcast(new ChangeDoorMessage { isTriggered = false });
                    break;
                    case Mask.Kamyra:
                    MessageBus.Broadcast(new MaskData { type = currentmask });
                    break;
                    case Mask.Lerum:
                    MessageBus.Broadcast(new MaskData { type = currentmask });
                    MessageBus.Broadcast(new ChangeDoorMessage { isTriggered = true });
                    break;
                    case Mask.Sofia:
                    MessageBus.Broadcast(new MaskData { type = currentmask });
                    MessageBus.Broadcast(new ItemMonoMessage { ID = 6, canGet = true });
                    break;
                       
            }

            InputSytManager.Instance.isCanMap = true;
            Debug.Log($"现在操作人物：{currentmask}");
            Debug.Log($"允许使用地图");

        }
    }
}
public enum Mask
{
    Heinrich,
    Kamyra,
    Lerum,
    Sofia,
    Edger
}