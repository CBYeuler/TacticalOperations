using UnityEngine;

[RequireComponent(typeof(GridSystemComponent))]
public class Testing : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GridSystem gridSystem;

    private void Start()
    {
        GridSystemComponent gridSystemComponent = GetComponent<GridSystemComponent>();
        // RequireComponent does not migrate pre-existing scene instances automatically.
        if (gridSystemComponent == null)
        {
            gridSystemComponent = gameObject.AddComponent<GridSystemComponent>();
        }
        gridSystem = gridSystemComponent.GetGridSystem();

        Debug.Log(new GridPosition(5, 7));
    }

    private void Update()
    {
        Debug.Log(gridSystem.GetGridPosition(Mouse.GetPosition()));
    }
}
