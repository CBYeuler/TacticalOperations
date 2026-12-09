using System;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[DefaultExecutionOrder(50)]
[RequireComponent(typeof(CinemachineCamera), typeof(CinemachineFollow))]
public class TacticalCameraController : MonoBehaviour
{
    [SerializeField] private UnitActionSystem unitActionSystem;
    [SerializeField] private Transform cameraTarget;
    [SerializeField, Min(0f)] private float movementSpeed = 12f;
    [SerializeField, Min(0f)] private float rotationSpeed = 90f;
    [SerializeField, Min(0f)] private float zoomSpeed = 2f;
    [SerializeField, Min(.1f)] private float minimumZoomDistance = 5f;
    [SerializeField, Min(.1f)] private float maximumZoomDistance = 30f;
    [SerializeField, Min(.1f)] private float zoomDistance = 15f;
    [SerializeField, Min(0f)] private float movementSmoothing = .15f;
    [SerializeField, Min(0f)] private float followSmoothing = .3f;
    [SerializeField, Min(0f)] private float zoomSmoothing = .15f;
    [SerializeField, Range(10f, 80f)] private float pitch = 45f;
    [SerializeField] private float yaw = 45f;
    [SerializeField] private bool middleMousePanning = true;
    [SerializeField, Min(0f)] private float panSpeed = .025f;
    [Tooltip("Scroll units per wheel notch; Windows mice commonly report 120.")]
    [SerializeField, Min(.01f)] private float scrollUnitsPerNotch = 120f;

    private CinemachineCamera cinemachineCamera;
    private CinemachineFollow cinemachineFollow;
    private Transform selectedUnitTarget;
    private Vector3 desiredPosition;
    private Vector3 positionVelocity;
    private float currentZoomDistance;
    private float zoomVelocity;
    private bool followSelectedUnit = true;
    private bool subscribed;
    private InputActionMap cameraActions;
    private InputAction moveAction;
    private InputAction rotateAction;
    private InputAction zoomAction;
    private InputAction panAction;
    private InputAction panDeltaAction;
    private InputAction recenterAction;

    private void Awake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
        cinemachineFollow = GetComponent<CinemachineFollow>();
        CreateInputActions();
    }

    private void Start()
    {
        if (unitActionSystem == null || cameraTarget == null ||
            cameraTarget == transform || cameraTarget.IsChildOf(transform))
        {
            Debug.LogError("TacticalCameraController needs a UnitActionSystem and a separate camera target outside its hierarchy.", this);
            enabled = false;
            return;
        }

        // The rig owns smoothing; Cinemachine applies its offset without a second damping layer.
        cinemachineFollow.TrackerSettings.BindingMode = BindingMode.WorldSpace;
        cinemachineFollow.TrackerSettings.PositionDamping = Vector3.zero;
        cinemachineCamera.Follow = cameraTarget;
        cinemachineCamera.LookAt = null;
        currentZoomDistance = zoomDistance;
        desiredPosition = cameraTarget.position;
        Subscribe();
        RestoreFollow();
        if (selectedUnitTarget != null) cameraTarget.position = desiredPosition = selectedUnitTarget.position;
        ApplyCameraPose();
    }

    private void OnEnable()
    {
        cameraActions?.Enable();
        if (cinemachineCamera != null && cameraTarget != null && unitActionSystem != null)
        {
            Subscribe();
            RestoreFollow();
        }
    }

    private void CreateInputActions()
    {
        cameraActions = new InputActionMap("Tactical Camera");
        moveAction = cameraActions.AddAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        rotateAction = cameraActions.AddAction("Rotate", InputActionType.Value);
        rotateAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/q").With("Positive", "<Keyboard>/e");
        zoomAction = cameraActions.AddAction("Zoom", InputActionType.Value, "<Mouse>/scroll/y");
        panAction = cameraActions.AddAction("Pan", InputActionType.Button, "<Mouse>/middleButton");
        panDeltaAction = cameraActions.AddAction("Pan Delta", InputActionType.Value, "<Mouse>/delta");
        recenterAction = cameraActions.AddAction("Recenter", InputActionType.Button, "<Keyboard>/f");
    }

    private void Update()
    {
        if (!subscribed) return;
        float deltaTime = Time.deltaTime;
        Vector2 move = Application.isFocused ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        Vector2 pan = Application.isFocused && middleMousePanning && panAction.IsPressed()
            ? panDeltaAction.ReadValue<Vector2>() : Vector2.zero;
        if (Application.isFocused)
        {
            yaw = Mathf.Repeat(yaw + rotateAction.ReadValue<float>() * rotationSpeed * deltaTime, 360f);
            zoomDistance = Mathf.Clamp(zoomDistance - zoomAction.ReadValue<float>() /
                scrollUnitsPerNotch * zoomSpeed, minimumZoomDistance, maximumZoomDistance);
        }

        Quaternion horizontalRotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 right = horizontalRotation * Vector3.right;
        Vector3 forward = horizontalRotation * Vector3.forward;
        if (move.sqrMagnitude > .0001f || pan.sqrMagnitude > .0001f)
        {
            if (followSelectedUnit)
            {
                desiredPosition = cameraTarget.position;
                positionVelocity = Vector3.zero;
                followSelectedUnit = false;
            }
            desiredPosition += (right * move.x + forward * move.y) * movementSpeed * deltaTime;
            // Pointer delta is already a per-frame displacement, so no deltaTime multiplier.
            desiredPosition -= (right * pan.x + forward * pan.y) * panSpeed;
        }

        // Recenter wins over simultaneous movement input for this frame.
        if (Application.isFocused && recenterAction.WasPressedThisFrame()) RestoreFollow();
        if (followSelectedUnit && selectedUnitTarget != null) desiredPosition = selectedUnitTarget.position;
        float smoothing = followSelectedUnit ? followSmoothing : movementSmoothing;
        cameraTarget.position = smoothing <= 0f ? desiredPosition : Vector3.SmoothDamp(
            cameraTarget.position, desiredPosition, ref positionVelocity, smoothing, Mathf.Infinity, deltaTime);
        currentZoomDistance = zoomSmoothing <= 0f ? zoomDistance : Mathf.SmoothDamp(
            currentZoomDistance, zoomDistance, ref zoomVelocity, zoomSmoothing, Mathf.Infinity, deltaTime);
        ApplyCameraPose();
    }

    private void ApplyCameraPose()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.rotation = rotation;
        cinemachineFollow.FollowOffset = rotation * Vector3.back * currentZoomDistance;
    }

    private void Subscribe()
    {
        if (subscribed) return;
        unitActionSystem.OnSelectedUnitChanged += UnitActionSystem_OnSelectedUnitChanged;
        subscribed = true;
    }

    private void RestoreFollow()
    {
        Unit unit = unitActionSystem.GetSelectedUnit();
        selectedUnitTarget = unit != null ? unit.transform : null;
        followSelectedUnit = true;
        positionVelocity = Vector3.zero;
    }

    private void UnitActionSystem_OnSelectedUnitChanged(object sender, EventArgs e)
    {
        RestoreFollow();
    }

    private void OnDisable()
    {
        cameraActions?.Disable();
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (subscribed && unitActionSystem != null)
            unitActionSystem.OnSelectedUnitChanged -= UnitActionSystem_OnSelectedUnitChanged;
        subscribed = false;
    }

    private void OnDestroy()
    {
        Unsubscribe();
        cameraActions?.Dispose();
    }

    private void OnValidate()
    {
        minimumZoomDistance = Mathf.Max(.1f, minimumZoomDistance);
        maximumZoomDistance = Mathf.Max(minimumZoomDistance, maximumZoomDistance);
        zoomDistance = Mathf.Clamp(zoomDistance, minimumZoomDistance, maximumZoomDistance);
        scrollUnitsPerNotch = Mathf.Max(.01f, scrollUnitsPerNotch);
    }
}
