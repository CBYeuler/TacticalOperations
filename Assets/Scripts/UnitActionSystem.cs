using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitActionSystem : MonoBehaviour
{

    public static UnitActionSystem Instance {get; private set;}
    public event EventHandler OnSelectedUnitChanged;
    [SerializeField] private Unit selectedUnit;
    [SerializeField] private LayerMask unitLayerMask;

    private void Awake()
    {

        if (Instance != null)
        {
            Debug.LogError("There is more than one UnitActionSystem!" + transform + "-" + Instance);
            Destroy(gameObject);
            return;

        }
        Instance = this;
    }

    
    private void Update()
    {
        var mouse = UnityEngine.InputSystem.Mouse.current;

        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            HandleUnitSelection();
        }

        if (mouse.rightButton.wasPressedThisFrame &&
            selectedUnit != null)
        {
            selectedUnit.Move(Mouse.GetPosition());
        }
    }

    private void HandleUnitSelection()
    {
        Debug.Log("Left mouse button clicked");

        Ray ray = Camera.main.ScreenPointToRay(
            UnityEngine.InputSystem.Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray, out RaycastHit raycastHit,
            float.MaxValue))
        {
            Debug.Log("Raycast hit: " + raycastHit.collider.name);

            Unit unit = raycastHit.collider.GetComponentInParent<Unit>();

            if (unit != null)
            {
                SetSelectedUnit(unit);
                Debug.Log("Selected unit: " + selectedUnit.name);
            }
            else
            {
                Debug.LogWarning("Unit component not found");
            }
        }
        else
        {
            Debug.LogWarning("Raycast did not hit the Unit layer");
        }

    }


    private void SetSelectedUnit(Unit unit)
    {
        selectedUnit = unit;

        OnSelectedUnitChanged?.Invoke(this, EventArgs.Empty);
    }

    public Unit GetSelectedUnit()
    {
        return selectedUnit;
    }
}
