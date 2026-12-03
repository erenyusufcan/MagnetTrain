using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    [SerializeField] private float timerDuration;
    private float _startTime;   
    public TimerUI timerUI;
    public GameDirector gameDirector;


    private void Awake()
    {
        _startTime = timerDuration;
    }
    private void Update()
    {
        if(gameDirector.gameState != GameState.Playing) return; 
        timerDuration -= Time.deltaTime;
        timerUI.SetTime(_startTime,timerDuration);
        timerDuration = Mathf.Clamp(timerDuration, 0f, _startTime);
        if(timerDuration <= 0f)
        {
            gameDirector.gameState = GameState.GameOver;
            gameDirector.pointManager.SetFinalScore();
            gameDirector.uiManager.ShowGameOverUI();
        }
    }

    public void RestartTimer()
    {
        timerDuration = _startTime;
    }

    public void AddTime(int collectableCount)
    {
        print("Collectable Count: " + collectableCount);
        switch (collectableCount)
       {
            case 1:
                timerDuration += 3f;
                AddTimeAnim(3);
                break;
            case 2:
                timerDuration += 1f;
                AddTimeAnim(1);
                break;
            default:
                break;
        }
    }

    public void AddTimeAnim(int time)
    {
        timerUI.AddTimeAnim(time);
    }
}
