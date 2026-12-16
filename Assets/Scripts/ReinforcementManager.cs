
using UnityEngine;
using System.Collections;

public class ReinforcementManager : MonoBehaviour
{
    public UnitSpawner unitSpawner;

    public GameObject blackHawkPrefab;
    public GameObject mi8Prefab;
    public GameObject ospreyPrefab;

    public GameObject blueSoldierPrefab;
    public GameObject redSoldierPrefab;

    public int soldiersPerHelicopter = 6;
    public float flightSpeed = 12f;
    public float ropeHeight = 8f;

    public void CallBlackHawk(Vector3 landingPoint)
    {
        StartCoroutine(DeployHelicopter(
            blackHawkPrefab,
            blueSoldierPrefab,
            landingPoint,
            1
        ));
    }

    public void CallMi8(Vector3 landingPoint)
    {
        StartCoroutine(DeployHelicopter(
            mi8Prefab,
            redSoldierPrefab,
            landingPoint,
            2
        ));
    }

    public void CallOsprey(Vector3 landingPoint)
    {
        StartCoroutine(DeployHelicopter(
            ospreyPrefab,
            redSoldierPrefab,
            landingPoint,
            3
        ));
    }

    IEnumerator DeployHelicopter(
        GameObject helicopterPrefab,
        GameObject soldierPrefab,
        Vector3 target,
        int type)
    {
        if (helicopterPrefab == null ||
            soldierPrefab == null ||
            unitSpawner == null)
            yield break;

        GameObject helicopter = Instantiate(
            helicopterPrefab,
            target + new Vector3(0, ropeHeight + 10, -50),
            Quaternion.identity
        );

        Vector3 hoverPoint = target +
            Vector3.up * ropeHeight;

        while (Vector3.Distance(
            helicopter.transform.position,
            hoverPoint) > 1f)
        {
            helicopter.transform.position =
                Vector3.MoveTowards(
                    helicopter.transform.position,
                    hoverPoint,
                    flightSpeed * Time.deltaTime
                );

            yield return null;
        }

        for (int i = 0; i < soldiersPerHelicopter; i++)
        {
            if (unitSpawner.UnitCount >= unitSpawner.maxUnits)
                break;

            Vector3 spawnPoint = target +
                new Vector3((i % 2) * 2f, 0, (i / 2) * 2f);

            if (type == 1)
                unitSpawner.SpawnBlue(spawnPoint);
            else
                unitSpawner.SpawnRed(spawnPoint);

            yield return new WaitForSeconds(1.5f);
        }

        Vector3 exitPoint = target +
            new Vector3(0, ropeHeight + 10, 50);

        while (Vector3.Distance(
            helicopter.transform.position,
            exitPoint) > 1f)
        {
            helicopter.transform.position =
                Vector3.MoveTowards(
                    helicopter.transform.position,
                    exitPoint,
                    flightSpeed * Time.deltaTime
                );

            yield return null;
        }

        Destroy(helicopter);
    }
}
