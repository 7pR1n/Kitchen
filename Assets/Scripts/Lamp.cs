using UnityEngine;

public class Lamp : MonoBehaviour, IInteractable
{
    [SerializeField] private Light[] lampLight;
    [SerializeField] private bool isOn;

    private void Start()
    {
        isOn = true;
    }

    public void Interact()
    {
        isOn = !isOn;
        foreach (Light light in lampLight) { light.enabled = isOn; }

    }
}
