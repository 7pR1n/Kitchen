using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    private const string TagUse = "Use";
    private const string TagDrag = "Draggable";

    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private GameObject InteractionUI;

    private InputAction m_mouseUse;
    private Outline _currentOutline;

    [SerializeField] private Transform _playerCamera;
    [SerializeField] private float maxDistance = 3f;

    private void OnEnable()
    {
        m_mouseUse.Enable();
        m_mouseUse.performed += TryUse;
    }

    private void OnDisable()
    {
        m_mouseUse.performed -= TryUse;
        m_mouseUse.Disable();
    }

    private void Awake()
    {
        var playerMap = InputActions.FindActionMap("Player", true);
        m_mouseUse = playerMap.FindAction("MyInteract", true);
    }

    private void Update()
    {
        UpdateHoverOutline();
    }

    private void UpdateHoverOutline()
    {
        bool hitSomething = false;

        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance))
        {
            if (hit.transform.CompareTag(TagUse))
            {
                Debug.Log("1");
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

                if (interactable != null)
                {
                    hitSomething = true;
                } else
                {
                    hitSomething = false;
                }

                InteractionUI.SetActive(hitSomething);
            }
            InteractionUI.SetActive(hitSomething);
        }

    }

    private void TryUse(InputAction.CallbackContext _)
    {
        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance))
        {

            if (hit.transform.CompareTag(TagUse))
            {

                IInteractable interactable = hit.collider.GetComponent<IInteractable>();

                if (interactable != null)
                {

                    interactable.Interact();
                }

                //InteractionUI.SetActive(hitSomething);
            }
            //InteractionUI.SetActive(hitSomething);
        }
    }

    //void Update()
    //{
    //    if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance))
    //    {
    //        bool hitSomething = false;
    //        if (hit.transform.CompareTag(TagUse))
    //        {
    //            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

    //            if (interactable != null)
    //            {
    //                hitSomething = true;
    //                if (m_mouseUse.WasPressedThisFrame())
    //                {
    //                    interactable.Interact();
    //                }

    //            }
    //            else
    //            {
    //                hitSomething = false;
    //            }
    //            //InteractionUI.SetActive(hitSomething);
    //        }
    //        //InteractionUI.SetActive(hitSomething);
    //    }
    //}
}
