using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    private const string TagUse = "Use";
    private const string TagDrag = "Draggable";
    private const string TagAtSurface = "AtSurface";
    private const string TagMeat= "Meat";
    private const string TagPan = "Pan";
    private const string TagSpaluta = "Spaluta";

    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private GameObject InteractionUI;

    private InputAction m_mouseUse;
    private Outline _currentOutline;

    [SerializeField] private Transform _playerCamera;
    [SerializeField] private float maxDistance = 2f;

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
        Outline nextOutline = null;
        bool hitSomething = false;

        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out RaycastHit hit, maxDistance))
        {
            if (hit.transform.CompareTag(TagUse))
            {

                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

                if (interactable != null)
                {
                    hitSomething = true;
                    nextOutline = hit.collider.GetComponentInParent<Outline>();
                } 
            }
            else if (hit.transform.CompareTag(TagDrag) || hit.transform.CompareTag(TagAtSurface) || hit.transform.CompareTag(TagMeat) || hit.transform.CompareTag(TagPan) || hit.transform.CompareTag(TagSpaluta))
            {
                nextOutline = hit.collider.GetComponentInParent<Outline>();
            }
        } 

        // ≈сли смотрим на другой объект Ч выключаем старый outline
        if (_currentOutline != null && _currentOutline != nextOutline)
            _currentOutline.enabled = false;
        // ¬ключаем новый
        if (nextOutline != null)
            nextOutline.enabled = true;
        _currentOutline = nextOutline;
        InteractionUI.SetActive(hitSomething);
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
            }
        }
    }
}
