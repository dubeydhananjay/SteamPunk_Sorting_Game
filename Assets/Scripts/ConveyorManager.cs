using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConveyorManager : MonoBehaviour
{
   public Parts[] pfParts;
   public Transform spawnPoint;
   public Transform endPoint; 
   public static Camera mainCamera;
   public Button quitButton;

   private float timer;

   private void Awake() {
    mainCamera = mainCamera = Camera.main;
    quitButton.onClick.AddListener(QuitApplication);
    Time.timeScale = 1;
   }

   private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= SpeedManager.Instance.spawnInterval)
        {
            SpawnPart();
            timer = 0;
        }
    }

   private void SpawnPart()
    {
        int randomIndex = Random.Range(0, pfParts.Length);
        Parts part = Instantiate(pfParts[randomIndex], spawnPoint.position, Quaternion.identity);
        part.SetDestination(endPoint.position);
    }

    public void QuitApplication()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("HomeScene");
    }

}
