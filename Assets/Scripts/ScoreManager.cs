using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ScoreManager : MonoBehaviour
{
   public Text scoreText;
   public int defScore = 5;
   public static ScoreManager Instance => instance;
   private int score = 0;

   private static ScoreManager instance;

   private void Awake() {
    instance = this;
   }


   private void Start() {
    UpdateScoreText();
   }

   private void UpdateScoreText() {
    scoreText.text = score + "";
   }


   public void AddScore() {
    score += (defScore * 2);
    UpdateScoreText();
   }

   public void MinusScore() {
    score -= defScore;
    UpdateScoreText();
   }
}
