using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    public float initialPartSpeed = 2f;
    public float speedIncrementInterval = 20f;
    public float speedIncreaseAmount = 0.5f;
    public float spawnInterval = 3f;

    public float speed;
    public static SpeedManager Instance => instance;

    private static SpeedManager instance;

    private float timer;

    private void Awake() {
        instance = this;
    }

    private void Start() {
        speed = initialPartSpeed;
    }

    private void Update() {
        timer += Time.deltaTime;
        if (timer >= speedIncrementInterval)
        {
            spawnInterval -= 0.5f;
            if(spawnInterval <= 1.5f) spawnInterval = 1.5f;
            speed += speedIncreaseAmount;
            timer = 0;
        }
    }
}
