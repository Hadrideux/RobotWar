using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public static class Library
{
    public static List<Vector3> UnitRepartitionPoint(Vector3 center, int unitCount, float spacing)
    {
        if(unitCount <= 0)
        {
            return new List<Vector3>();
        }
        Vector3 position = Vector3.zero;
        List<Vector3> positionList = new List<Vector3>();

        if (NavMesh.SamplePosition(center, out NavMeshHit centerHit, spacing / 2, NavMesh.AllAreas))
        {
            positionList.Add(centerHit.position);

            if (positionList.Count >= unitCount)
            {
                return positionList;
            }
        }

        for (int i = 1; i < 10; i++)
        {
            float ray = i * spacing;      
            int freePlace = Mathf.FloorToInt(2 * Mathf.PI * ray / spacing);

            for (int j = 0; j < freePlace; j++)
            {
                float angle = j * 2 * Mathf.PI / freePlace;
                position = center + (new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * ray);

                if (NavMesh.SamplePosition(position, out NavMeshHit hit, spacing / 2, NavMesh.AllAreas))
                {
                    positionList.Add(hit.position);

                    if(positionList.Count >= unitCount)
                    {
                        return positionList;
                    }
                }
            }
        }
        return positionList;
    }
}
