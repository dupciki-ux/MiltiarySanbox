
using UnityEngine;
using System.Collections.Generic;

public class UnitSpawner : MonoBehaviour
{
    public GameObject blueSoldierPrefab;
    public GameObject redSoldierPrefab;

    public int maxUnits = 100;
    public float spawnRadius = 3f;

    private List<GameObject> units = new List<GameObject>();

    public void SpawnBlue(Vector3 position)
    {
        SpawnUnit(blueSoldierPrefab, position);
    }

    public void SpawnRed(Vector3 position)
    {
        SpawnUnit(redSoldierPrefab, position);
    }

    private void SpawnUnit(GameObject prefab, Vector3 position)
    {
        if (units.Count >= maxUnits)
            return;

        if (prefab == null)
        {
            Debug.LogWarning("Soldier prefab is missing!");
            return;
        }

        Vector3 offset = Random.insideUnitSphere * spawnRadius;
        offset.y = 0;

        GameObject unit = Instantiate(
            prefab,
            position + offset,
            Quaternion.identity
        );

        units.Add(unit);
    }

    public void RemoveAllUnits()
    {
        foreach (GameObject unit in units)
        {
            if (unit != null)
                Destroy(unit);
        }

        units.Clear();
    }

    public int GetUnitCount()
    {
        return units.Count;
    }
}
