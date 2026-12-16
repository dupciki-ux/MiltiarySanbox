
using UnityEngine;

public class BattlefieldSpawner : MonoBehaviour
{
    public Camera battleCamera;
    public UnitSpawner unitSpawner;

    public LayerMask groundLayer = ~0;

    private enum Army
    {
        Blue,
        Red
    }

    private Army selectedArmy = Army.Blue;

    public void SelectBlueArmy()
    {
        selectedArmy = Army.Blue;
    }

    public void SelectRedArmy()
    {
        selectedArmy = Army.Red;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SpawnAt(Input.mousePosition);
        }

        if (Input.touchCount == 1 &&
            Input.GetTouch(0).phase == TouchPhase.Began)
        {
            SpawnAt(Input.GetTouch(0).position);
        }
    }

    void SpawnAt(Vector2 screenPosition)
    {
        if (battleCamera == null || unitSpawner == null)
            return;

        Ray ray = battleCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f,
            groundLayer))
        {
            if (selectedArmy == Army.Blue)
                unitSpawner.SpawnBlue(hit.point);
            else
                unitSpawner.SpawnRed(hit.point);
        }
    }
}
