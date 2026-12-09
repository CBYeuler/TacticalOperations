using UnityEngine;
using UnityEngine.InputSystem;

public class Mouse : MonoBehaviour
{
    private static Mouse instance;

    [SerializeField] private LayerMask mousePlaneLayerMask;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        transform.position = GetPosition();
    }

    public static Vector3 GetPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(
            UnityEngine.InputSystem.Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray, out RaycastHit raycastHit,
            float.MaxValue, instance.mousePlaneLayerMask))
        {
            return raycastHit.point;
        }

        return instance.transform.position;
    }
}