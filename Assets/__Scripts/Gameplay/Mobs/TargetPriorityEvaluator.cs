using System.Collections.Generic;
using UnityEngine;

public class TargetPriorityEvaluator
{
    public IDamageable GetTopPriorityTarget(List<IDamageable> filteredCandidates,Transform originalTransform)
    {
        IDamageable closestTarget = null;
        float minDistance = float.PositiveInfinity;
        foreach (IDamageable target in filteredCandidates)
        {
            if (target is not Component comp)
                continue;

            float distance = Vector2.Distance(originalTransform.position, comp.transform.root.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                closestTarget = target;
            }
        }
        return closestTarget;
    }
}
