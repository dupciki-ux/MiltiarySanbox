
using UnityEngine;

public class SandboxUI : MonoBehaviour
{
    public UnitSpawner unitSpawner;
    public VehicleSpawner vehicleSpawner;
    public DayNightCycle dayNightCycle;

    public void SpawnBlueSoldier()
    {
        if (unitSpawner != null)
            unitSpawner.SpawnBlue(Vector3.zero);
    }

    public void SpawnRedSoldier()
    {
        if (unitSpawner != null)
            unitSpawner.SpawnRed(Vector3.zero);
    }

    public void SpawnBlueTank()
    {
        if (vehicleSpawner != null)
            vehicleSpawner.SpawnBlueTank(Vector3.zero);
    }

    public void SpawnRedTank()
    {
        if (vehicleSpawner != null)
            vehicleSpawner.SpawnRedTank(Vector3.zero);
    }

    public void SetDay()
    {
        if (dayNightCycle != null)
            dayNightCycle.SetDay();
    }

    public void SetNight()
    {
        if (dayNightCycle != null)
            dayNightCycle.SetNight();
    }

    public void ClearBattlefield()
    {
        if (unitSpawner != null)
            unitSpawner.RemoveAllUnits();

        if (vehicleSpawner != null)
            vehicleSpawner.RemoveAllVehicles();
    }
}
