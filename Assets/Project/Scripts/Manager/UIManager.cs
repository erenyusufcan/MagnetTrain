using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public PointUI pointUI;
    public JoyStickUI joyStickUI;
    public CollectablUI collectablUI;
    public MainMenuUI mainMenuUI;
    public TimerUI timerUI;
    public GameOverUI gameOverUI;
    public MagnetButtonUI magnetButtonUI;
    public RulesUI rulesUI; 

    public void ShowRulesUI()
    {
        rulesUI.Show();
    }
    public void HideRulesUI()
    {
        rulesUI.Hide();
    }
    public void ClickRulesButton()
    {
        HideMainMenuUI();
        ShowRulesUI();
    }
    public void ClickCloseRulesButton()
    {
        ShowMainMenuUI();
        HideRulesUI();
    }

    public void ShowGameOverUI()
    {
        magnetButtonUI.Hide();
        gameOverUI.Show();
    }   
    public void HideGameOverUI()
    {
        gameOverUI.Hide();
    }
    public void ClickPLayAgainButton()
    {
        HideGameOverUI();
        gameDirector.RestartGame();
        gameDirector.gameState = GameState.Playing;
        magnetButtonUI.Show();
    }
    public void ClickMainMenuButton()
    {
        HideGameOverUI();
        ShowMainMenuUI();
        gameDirector.gameState = GameState.MainMenu;
    }
    public void ClickMagnetButton()
    {
        gameDirector.Magnet.CollectWithMagnet();
    }

    public void ShowMainMenuUI()
    {
        magnetButtonUI.Hide();
        mainMenuUI.Show();
    }
    public void HideMainMenuUI()
    {
        mainMenuUI.Hide();
    }
    public void ClickStartGameButton()
    {
        HideMainMenuUI();
        gameDirector.RestartGame();

        ShowCollectablUI();
        ShowPointUI();
        ShowJoyStickUI();
        ShowTimerUI();

        gameDirector.gameState = GameState.Playing;
        magnetButtonUI.Show();
    }

    public void ShowTimerUI()
    {
       timerUI.Show();
    }
    public void HideTimerUI()
    {
        timerUI.Hide();
    }

    public void ShowCollectablUI()
    {
        collectablUI.Show();
    }
    public void HideCollectablUI()
    {
        collectablUI.Hide();
    }

    public void ShowPointUI()
    {
        pointUI.Show();
    }   
    public void HidePointUI()
    {
       pointUI.Hide();
    } 
    public void ShowJoyStickUI()
    {
        joyStickUI.Show();
    }
    public void HideJoyStickUI()
    {
        joyStickUI.Hide();
    }   


}
