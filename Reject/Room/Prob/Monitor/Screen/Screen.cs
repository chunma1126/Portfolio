using MessagePipe;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using VContainer;

[RequireComponent(typeof(MeshCollider))]
public class Screen : MonoBehaviour
{
    private Camera rayCamera;
    private MeshCollider screenCollider;
    private Vector2 lastPixelPos;
    private bool isHitting;
    private bool wasHovering;
    private bool isDragging;
    private bool isPhoneHidden;
    private IPublisher<PointerEventType, PointerScreenEvent> pointerPublisher;
    private IDisposable phoneHiddenSubscription;

    [SerializeField] private InputReader inputReader;
    [SerializeField] private RenderTexture screenRT;

    public RenderTexture ScreenRT { set => screenRT = value; }

    [Inject]
    private void Configure(IPublisher<PointerEventType, PointerScreenEvent> publisher, ISubscriber<BooleanEventType, bool> subscriber)
    {
        pointerPublisher = publisher;
        phoneHiddenSubscription = subscriber.Subscribe(BooleanEventType.PhoneHidden, isHidden => isPhoneHidden = isHidden);
    }

    private void OnDestroy()
    {
        phoneHiddenSubscription?.Dispose();
    }

    private void Awake()
    {
        screenCollider = GetComponent<MeshCollider>();
        rayCamera = Camera.main;
    }

    private void OnEnable()
    {
        inputReader.OnUseEvent += HandleUse;
    }

    private void OnDisable()
    {
        inputReader.OnUseEvent -= HandleUse;
    }

    private void Update()
    {
        if (rayCamera == null || screenRT == null || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = rayCamera.ScreenPointToRay(mousePos);

        if (inputReader.IsEnabled && !inputReader.IsDialogueLocked && Physics.Raycast(ray, out RaycastHit hit) && hit.collider == screenCollider)
        {
            Vector2 uv = hit.textureCoord;
            lastPixelPos = new Vector2(uv.x * screenRT.width, uv.y * screenRT.height);
            isHitting = true;

            Publish(PointerEventType.Hover);
            wasHovering = true;
        }
        else
        {
            isHitting = false;

            if (wasHovering)
            {
                Publish(PointerEventType.Exit);
                wasHovering = false;
            }
        }

        UpdateDrag();
    }

    private void UpdateDrag()
    {
        if (isHitting && Mouse.current.leftButton.wasPressedThisFrame)
        {
            isDragging = true;
            Publish(PointerEventType.Down);
            Publish(PointerEventType.BeginDrag);
        }

        if (!isDragging)
            return;

        if (Mouse.current.leftButton.isPressed)
            Publish(PointerEventType.Drag);

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
            Publish(PointerEventType.Up);
            Publish(PointerEventType.EndDrag);
        }
    }

    private void HandleUse()
    {
        if (isHitting && !isPhoneHidden)
        {
            Publish(PointerEventType.Click);
        }
    }

    private void Publish(PointerEventType type)
    {
        pointerPublisher.Publish(type, new PointerScreenEvent(lastPixelPos, screenRT));
    }
}
