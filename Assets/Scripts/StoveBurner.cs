using UnityEngine;


public class StoveBurner : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator m_Animator;
    [SerializeField] private bool isSwitch;
    [SerializeField] private ParticleSystem sparkParticles;
    void Start()
    {
        Interact();
    }

    public void Interact()
    {
        isSwitch = !isSwitch;

        if (!isSwitch) 
        {
            m_Animator.SetBool("IsSwitch", true);
            sparkParticles.Play();
        }
        else 
        { 
            m_Animator.SetBool("IsSwitch", false);
            sparkParticles.Stop();
        }
    }
    
}
