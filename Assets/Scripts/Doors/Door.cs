using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator m_Animator;
    [SerializeField] private bool isOpen;

    void Start()
    {
        if (isOpen) { m_Animator.SetBool("isOpen", true); }
    }

    public void Interact()
    {
        isOpen = !isOpen;

        if (!isOpen) { m_Animator.SetBool("isOpen", true); }
        else { m_Animator.SetBool("isOpen", false); }
    }
}
