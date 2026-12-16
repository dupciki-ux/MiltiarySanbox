
using UnityEngine;

public class ReinforcementPointSelector : MonoBehaviour
{
    public Camera battleCamera;
    public ReinforcementManager reinforcementManager;

    private enum HelicopterType
    {
        BlackHawk,
        Mi8,
        Osprey
    }

    private HelicopterType selectedHelicopter;

    public void SelectBlackHawk()
    {
        selectedHelicopter = HelicopterType.BlackHawk;
    }

    public void SelectMi8()
    {
        selectedHelicopter = HelicopterType.Mi8;
    }

    public void SelectOsprey()
    {
        selectedHelicopter = HelicopterType.Osprey;
    }

    public void CancelSelection()
    {
        enabled = false;
    }

    public void EnableSelection()
    {
        enabled = true;
    }

    public void SetTarget(Vector3 position)
    {
        if (reinforcementManager == null)
            return;

        switch (selectedHelicopter)
        {
            case HelicopterType.BlackHawk:
                reinforcementManager.CallBlackHawk(position);
                break;

            case HelicopterType.Mi8:
                reinforcementManager.CallMi8(position);
                break;

            case HelicopterType.Osprey:
                reinforcementManager.CallOsprey(position);
                break;
        }
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                TrySelectPoint(touch.position);
        }
    }

    void TrySelectPoint(Vector2 screenPosition)
    {
        if (battleCamera == null)
            return;

        Ray ray = battleCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            SetTarget(hit.point);
            enabled = false;
        }
    }
}
