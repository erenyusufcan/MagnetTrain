using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public GameState gameState;
    public TrainMovement trainMovement;
    public TimerManager timerManager;   
    public CollectableSpawner collectableSpawner;
    public PointManager pointManager;
    public UIManager uiManager;
    public DeliveryZone deliveryZone;
    public AudioManager audioManager;
    [SerializeField] private DirectionalMagnet magnet;

    public DirectionalMagnet Magnet => magnet;

    private void Awake()
    {
        gameState = GameState.MainMenu;
    }

    public void RestartGame()
    {
        deliveryZone.ResetDelivery();
        collectableSpawner.RestartCollectables();
        trainMovement.RestartTrain();
        if (magnet != null)
            magnet.ResetCharge();
        timerManager.RestartTimer();
        pointManager.RestartPoints();
    }

}

public enum GameState
{
    MainMenu,   
    Playing,
    Paused,
    GameOver
}
