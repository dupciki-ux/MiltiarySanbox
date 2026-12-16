
using UnityEngine;
using System.Collections.Generic;

public class VehicleSpawner : MonoBehaviour
{
    public GameObject blueTankPrefab;
    public GameObject redTankPrefab;

    public GameObject blueTruckPrefab;
    public GameObject redTruckPrefab;

    public int maxVehicles = 20;

    private List<GameObject> vehicles =
        new List<GameObject>();

    public void SpawnBlueTank(Vector3 position)
    {
        SpawnVehicle(blueTankPrefab, position);
    }

    public void SpawnRedTank(Vector3 position)
    {
        SpawnVehicle(redTankPrefab, position);
    }

    public void SpawnBlueTruck(Vector3 position)
    {
        SpawnVehicle(blueTruckPrefab, position);
    }

    public void SpawnRedTruck(Vector3 position)
    {
        SpawnVehicle(redTruckPrefab, position);
    }

    private void SpawnVehicle(
        GameObject prefab,
        Vector3 position)
    {
        vehicles.RemoveAll(v => v == null);

        if (vehicles.Count >= maxVehicles)
            return;

        if (prefab == null)
        {
            Debug.LogWarning("Vehicle prefab missing!");
            return;
        }

        GameObject vehicle = Instantiate(
            prefab,
            position,
            Quaternion.identity
        );

        vehicles.Add(vehicle);
    }

    public void RemoveAllVehicles()
    {
        foreach (GameObject vehicle in vehicles)
        {
            if (vehicle != null)
                Destroy(vehicle);
        }

        vehicles.Clear();
    }
}
