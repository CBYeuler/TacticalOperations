using System;
using UnityEngine;

public class UnitSelectedVisual : MonoBehaviour
{
    private Unit unit;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        unit = GetComponentInParent<Unit>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        UnitActionSystem.Instance.OnSelectedUnitChanged +=
            UnitActionSystem_OnSelectedUnitChanged;

        UpdateVisual();
    }

    private void UnitActionSystem_OnSelectedUnitChanged(
        object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        bool isSelected =
            UnitActionSystem.Instance.GetSelectedUnit() == unit;
    
        Debug.Log(
            $"Visual: {gameObject.name} | " +
            $"Owner: {unit?.name} | " +
            $"Selected: {UnitActionSystem.Instance.GetSelectedUnit()?.name} | " +
            $"Visible: {isSelected}"
        );
    
        meshRenderer.enabled = isSelected;
    }

    private void OnDestroy()
    {
        if (UnitActionSystem.Instance != null)
        {
            UnitActionSystem.Instance.OnSelectedUnitChanged -=
                UnitActionSystem_OnSelectedUnitChanged;
        }
    }
}