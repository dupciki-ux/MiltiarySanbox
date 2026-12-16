
using UnityEngine;
using System.Collections.Generic;

public class UnitSpawner : MonoBehaviour
{
    public GameObject blueSoldierPrefab;
    public GameObject redSoldierPrefab;

    public int maxUnits = 100;
    public float spawnRadius = 3f;

    private List<GameObject> units = new List<GameObject>();

    public int UnitCount
    {
        get
        {
            units.RemoveAll(unit => unit == null);
            return units.Count;
        }
    }

    public bool SpawnBlue(Vector3 position)
    {
        return SpawnUnit(blueSoldierPrefab, position);
    }

    public bool SpawnRed(Vector3 position)
    {
        return SpawnUnit(redSoldierPrefab, position);
    }

    private bool SpawnUnit(GameObject prefab, Vector3 position)
    {
        if (UnitCount >= maxUnits || prefab == null)
            return false;

        Vector3 offset = Random.insideUnitSphere * spawnRadius;
        offset.y = 0;

        GameObject unit = Instantiate(
            prefab,
            position + offset,
            Quaternion.identity
        );

        units.Add(unit);
        return true;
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
}
