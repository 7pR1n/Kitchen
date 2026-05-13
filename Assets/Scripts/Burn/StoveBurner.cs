using UnityEngine;


public class StoveBurner : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator m_Animator;
    [SerializeField] private bool isSwitch = false;
    [SerializeField] private ParticleSystem sparkParticles;

    [SerializeField] private PlacementSlot ps;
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
            ps.StartFrying();
        }
        else 
        { 
            m_Animator.SetBool("IsSwitch", false);
            sparkParticles.Stop();
            ps.EndFrying();
        }
    }
    
}
