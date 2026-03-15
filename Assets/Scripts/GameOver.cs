using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private static GameOver instance;
   public Button restartButton;
   public Button quitButton;
   public static GameOver Instance => instance;

   private void Awake() 
   {
    instance = this;
    restartButton.onClick.AddListener(RestartGame);
    quitButton.onClick.AddListener(QuitApplication);
    Activation(false);
   }
   private void RestartGame()
   {
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
   }

   public void Activation(bool activate) 
   {
    gameObject.SetActive(activate);
   }

   public void QuitApplication()
    {
       UnityEngine.SceneManagement.SceneManager.LoadScene("HomeScene");
    }
}
