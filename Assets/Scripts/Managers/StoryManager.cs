using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class StoryManager : MonoSingleton<StoryManager>, IManager
{
    [Header("当前角色对话")]
    public Dictionary<Character, int> indexs = new Dictionary<Character, int>();

    private void Awake()
    {
        indexs.Add(Character.A, 0);
        indexs.Add(Character.B, 0);
        indexs.Add(Character.C, 0);
    }
}
