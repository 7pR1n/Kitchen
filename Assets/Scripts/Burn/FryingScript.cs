using UnityEngine;
using UnityEngine.UI;

public class FryingScript : MonoBehaviour
{
    private float nowRoasting = 0f;
    private float maxRoasting = 5f;
    public bool IsActiveBurn {get; set;}
    public bool IsFry { get; set; }

    [SerializeField] private GameObject ProgressBar;
    [SerializeField] private Slider slider;

    void Update()
    {
        if (IsActiveBurn)
        {
            if (nowRoasting >= maxRoasting)
            {
                nowRoasting = maxRoasting;
                IsActiveBurn = false;
                
                IsFry = true;
            }
            else
            {
                nowRoasting += Time.deltaTime;
                slider.normalizedValue = nowRoasting / maxRoasting;
            }
        }
    }

    public void StartFrying()
    {
        IsActiveBurn = true;
        ProgressBar.SetActive(true);
    }

    public void EndFrying()
    {
        IsActiveBurn = false;
        ProgressBar.SetActive(false);
    }
}
