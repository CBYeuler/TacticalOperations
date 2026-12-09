using UnityEngine;

// Scene ownership only. GridSystem remains responsible for all coordinate maths.
[DisallowMultipleComponent]
public class GridSystemComponent : MonoBehaviour
{
    [SerializeField, Min(1)] private int width = 10;
    [SerializeField, Min(1)] private int height = 10;
    [SerializeField, Min(.01f)] private float cellSize = 2f;

    private GridSystem gridSystem;

    private void Awake()
    {
        GetGridSystem();
    }

    public GridSystem GetGridSystem()
    {
        // Also safe when another component's Awake runs first.
        if (gridSystem == null)
        {
            gridSystem = new GridSystem(Mathf.Max(1, width), Mathf.Max(1, height),
                Mathf.Max(.01f, cellSize));
        }

        return gridSystem;
    }
}
