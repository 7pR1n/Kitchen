using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DragNDrop : MonoBehaviour
{
    private const string Tag = "Draggable";
    private bool isPressed = false;

    [SerializeField] private int _speedOfDrag = 5;
    [SerializeField] private InputActionAsset InputActions;

    private InputAction m_interactAction;
    [SerializeField] private Transform _playerCamera;
    [SerializeField] private Transform _pickUpSocket;
    [SerializeField] private int maxDistance = 1;

    [SerializeField] private LayerMask _defaultLayerMask;

    private GameObject _draggableObject;
    private Rigidbody _rbOfDraggableObject;
    

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }
    private void Awake()
    {
        m_interactAction = InputSystem.actions.FindAction("Interact");
    }
    void Update()
    {
        RaycastHit hit;

        if(Physics.Raycast(_playerCamera.position, _playerCamera.forward, out hit, maxDistance))
        {
            if (hit.transform.CompareTag(Tag))
            {
                if (m_interactAction.WasPressedThisFrame())
                {
                    PrepareForDrag(hit);
                }
            }
        }

        //if (_draggableObject != null)
        //{
        //    if (m_interactAction.WasReleasedThisFrame())
        //    {
        //        Drop();
        //    }
        //}
    }

    private void FixedUpdate()
    {
        if (m_interactAction.IsPressed() && _draggableObject != null) 
        {
            //_rbOfDraggableObject.isKinematic = true;
            _draggableObject.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
            Drag();
        }
    }

    
    private void Drag()
    {
        Vector3 dragDirection = _pickUpSocket.position - _draggableObject.transform.position; // Направление ускорения при поднятии предмета
        _rbOfDraggableObject.linearVelocity = dragDirection * _speedOfDrag;
    }

    private void Drop()
    {
        _draggableObject.GetComponent<Draggable>().PrepareForDrop();
        _draggableObject = null;
        _rbOfDraggableObject = null;
    }

    private void PrepareForDrag(RaycastHit hit)
    {
        _draggableObject = hit.transform.gameObject;  
        _rbOfDraggableObject = _draggableObject.GetComponent<Rigidbody>();
        _draggableObject.GetComponent<Draggable>().PrepareForDrag();
    }
}
