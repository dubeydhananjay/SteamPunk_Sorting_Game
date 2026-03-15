using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartsBin : MonoBehaviour
{
    public PartsTypes.Types types;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public GameObject correctImage;
    public GameObject wrongImage;
    private AudioSource audioSource; 

    private void Awake() {
        audioSource = GetComponent<AudioSource>();
        correctImage.SetActive(false);
        wrongImage.SetActive(false);
    }

     private void OnTriggerStay2D(Collider2D collision)
    {
       Parts parts = collision.gameObject.GetComponent<Parts>();
       if(parts == null || parts.IsDragged) return;
       parts.GetComponent<Collider2D>().enabled = false;
       if (parts.types == types)
        {
            ScoreManager.Instance.AddScore();
            PlaySound(correctSound);
            StartCoroutine(ShowFeedback(correctImage));
        }
        else 
        {
            ScoreManager.Instance.MinusScore();
            PlaySound(wrongSound);
            StartCoroutine(ShowFeedback(wrongImage));
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private IEnumerator ShowFeedback(GameObject feedbackImage)
    {
        feedbackImage.SetActive(true);
        yield return new WaitForSeconds(2);
        feedbackImage.SetActive(false);
    }
}
