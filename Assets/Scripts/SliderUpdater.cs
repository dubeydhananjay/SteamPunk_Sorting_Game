using UnityEngine;
using UnityEngine.UI;

public class SliderUpdater : MonoBehaviour
{
    public Slider slider;                
    public float fillDuration = 2.0f;    
    private float startTime;              

    private void Start()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>(); 
        }
        slider.value = 0;
        startTime = Time.time;
    }

    void Update() 
    {
        float elapsedTime = Time.time - startTime;
        float targetFill = elapsedTime / fillDuration;
        slider.value = Mathf.Lerp(slider.value, targetFill, Time.deltaTime * 10);

        if (slider.value >= 1.1f - Mathf.Epsilon) 
        {
            slider.value = 1.1f;
            GameOver.Instance.Activation(true);
            Time.timeScale = 0;
        }
    }
}
