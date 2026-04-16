using UnityEngine;

public class Lamp : MonoBehaviour
{
    [SerializeField] private Light lampLight;
    [SerializeField] private bool isOn;

    private void Start()
    {
        if (lampLight != null)
            lampLight.enabled = isOn;
    }
    public void Interact()
    {
        isOn = !isOn;
        if (lampLight != null)
            lampLight.enabled = isOn;
    }
}
