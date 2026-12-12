using UnityEngine;
using UnityEngine.UI;

public class ProgresBarUI : MonoBehaviour
{
    public Slider slider;
    public PlayerController controller;

    private void Start()
    {
        if (controller == null)
            return;

        slider.maxValue = controller.MaxStamina;
        slider.value = controller.CurrentStamina;
    }

    private void Update()
    {
        slider.value = controller.CurrentStamina;
    }
}
