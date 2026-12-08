using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Abilities/Bocce")]
public class BocceAbility : Ability
{
    [SerializeField] private float damageTime = 1.5f;
    [SerializeField] private float scoreMultiplier = 1.0f;
    
    
    public override Sequence RoundEndCast(Marble marble)
    {
        List<Marble> marblesInScoring = new List<Marble>(GameManager.Instance.GetMarblesList());
        var position = marble.transform.position;
        marblesInScoring.Sort((Marble a, Marble b) => (a.transform.position - position).sqrMagnitude.CompareTo((b.transform.position - position)
            .sqrMagnitude));
        List<Marble> closestMarbles = new List<Marble>();
        int totalDamage = 0;
        foreach (var marbleToCompare in marblesInScoring)
        {
            if(marble == marbleToCompare)
                continue;
            if (marble.Team == marbleToCompare.Team)
            {
                totalDamage++;
                closestMarbles.Add(marbleToCompare);
            }
            else
            {
                break;
            }
        }
        marble.marbleParticleSystem.Play();
        Sequence s = HealthEvents.TakeDamage((int)(totalDamage * scoreMultiplier),TeamHelper.Invert(marble.Team),closestMarbles.ToArray());
        AudioManager.TriggerSound(AbilitySound,marble.transform.position);

        return s.Append(WaitForSecondsSequence(damageTime));
    }
}
