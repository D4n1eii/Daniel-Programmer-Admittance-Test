using System.Collections.Generic;
using UnityEngine;

public class TargetSelector
{

    public bool IsValidTarget(IDamageable target,Faction faction)
    {
        if (target is not Component comp)
            return false;

        IFactionProvider targetFactionProvider = comp.GetComponentInParent<IFactionProvider>();
        if (targetFactionProvider == null) return false;

        if (HostilityAssessor.Instance.TestHostile(faction, targetFactionProvider.Faction)) return true;
        return false;
    }


    public List<IDamageable> SelectTargets(IDamageable[] targets,Faction faction)
    {
        List<IDamageable> filteredTargets = new List<IDamageable>();
        foreach (IDamageable target in targets)
        {
            if(IsValidTarget(target,faction)) filteredTargets.Add(target);
        }
        return filteredTargets;
    }
}