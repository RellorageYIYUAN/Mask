using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>, IManager
{
    public enum GameState
    { 
        PreGame,
        Playing,
        Paused,
        GameOver
    };
    private GameState currentState;
    public event Action<GameState> OnGameStateChanged;

    #region 游戏数据
    public bool[] UnlockedClue = new bool[19];
    public Dictionary<int, int> changedItem = new Dictionary<int, int>();
    public Dictionary<int, bool> getAble = new Dictionary<int, bool>();
    public bool door;
    #endregion


    void Start()
    {
        UIManager.Instance.OpenUI("MainMenu", UILayer.Normal);
        TextReader.Init();
        SetGameState(GameState.PreGame);
        MessageBus.Subscribe<ChangeItemMessage>(HandleChangeItem);
        MessageBus.Subscribe<ItemMonoMessage>(HandleChangeGetable);
    }

    public void SetGameState(GameState state)
    {
        if (currentState == state)
            return;
        currentState = state;
        OnGameStateChanged?.Invoke(state);

        switch (currentState)
        {
            case GameState.PreGame:
                Time.timeScale = 1.0f;
                break;
            case GameState.Playing:
                Time.timeScale = 1.0f;
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }
    }
    public void StartGame()
    {
        SetGameState(GameState.Playing);
    }
    public void PauseGame()
    {
        SetGameState(GameState.Paused);
    }
    public void ResumeGame()
    {
        SetGameState(GameState.Playing);
    }
    public void GameOver()
    {
        SetGameState(GameState.GameOver);
    }

    public void UnlockClue(int ID)
    {
        UnlockedClue[ID - 1] = true;
    }

    public void HandleChangeItem(ChangeItemMessage msg)
    {
        if (!changedItem.TryGetValue(msg.fromID, out var _))
            changedItem.Add(msg.fromID, msg.toID);
    }

    public void HandleChangeGetable(ItemMonoMessage msg)
    {
        if (!getAble.TryGetValue(msg.ID, out var _))
            getAble.Add(msg.ID, msg.canGet);
        else
            getAble[msg.ID] = msg.canGet;
    }

    public void HandleChangeDoor(ChangeDoorMessage msg)
    {
        door = msg.isTriggered;
    }

}
