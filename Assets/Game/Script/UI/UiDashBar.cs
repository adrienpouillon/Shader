using UnityEngine;
using UnityEngine.UI;


public class UiDashBar : MonoBehaviour
{
    [SerializeField] DashComponent _dash;
    [SerializeField] Slider _slider;

    void Reset()
    {
        _slider = GetComponent<Slider>();
        _dash = GameObject.FindFirstObjectByType<DashComponent>();
    }

    void Update()
    {
        _slider.value = 1f - (_dash._cooldownTimer / _dash._dashCooldown);
    }
}
