using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DragNew : MonoBehaviour
{
    private const string TagDrag = "Draggable";
    private const string TagUse = "Use";

    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private Transform _playerCamera;
    [SerializeField] private Transform _pickUpSocket;
    [SerializeField] private float maxDistance = 3f;

    [SerializeField] private LayerMask _defaultLayerMask;

    private ObjectGrabbable _currentObject;
    private InputAction m_interactAction;

    private void OnEnable()
    {
        m_interactAction.Enable();
        m_interactAction.performed += OnInteractPerformed;
    }

    private void OnDisable()
    {
        m_interactAction.performed -= OnInteractPerformed;
        m_interactAction.Disable(); 
    }

    private void Awake()
    {
        var playerMap = InputActions.FindActionMap("Player", true);
        m_interactAction = playerMap.FindAction("Interact", true);
    }

    private void OnInteractPerformed(InputAction.CallbackContext _)
    {
        
        if (_currentObject == null)
        {
            //Debug.Log("Interact performed");
            TryPickup();
        } else
        {
            _currentObject.Drop();
            _currentObject = null;
        }
    }

    private void TryPickup()
    {

        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance))
        {
            if (hit.transform.CompareTag(TagDrag))
            {
                if (hit.transform.TryGetComponent(out ObjectGrabbable grabbable))
                {
                    _currentObject = grabbable;
                    _currentObject.Grab(_pickUpSocket);
                }
            }
            //else if (hit.transform.CompareTag(TagUse))
            //{
            //    bool hitSomething = false;

            //    IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            //    if (interactable != null)
            //    {
            //        hitSomething = true;
            //        if (m_interactAction.WasPressedThisFrame())
            //        {
            //            interactable.Interact();
            //        }

            //    }
            //    else
            //    {
            //        hitSomething = false;
            //    }
            //    //InteractionUI.SetActive(hitSomething);
            //}
            //InteractionUI.SetActive(hitSomething);
        }
      
    } 
}
