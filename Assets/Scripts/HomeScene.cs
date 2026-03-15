using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeScene : MonoBehaviour
{
    public Button playBtn;
    public Button exitBtn;
    private AudioSource audioSource;

    private void Awake() {
        playBtn.onClick.AddListener(Play);
        exitBtn.onClick.AddListener(QuitApplication);
        audioSource = GetComponent<AudioSource>();
    }

    private void Play() {
        audioSource.Play();
        StartCoroutine(WaitToPlay());
    }

    private void QuitApplication() 
    {
        Application.Quit();
    }

    private IEnumerator WaitToPlay()
    {
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene("GameScene");
    }
}
