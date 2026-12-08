using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "NewFriendAbility", menuName = "ScriptableObjects/Abilities/Friend")]
public class FriendAbility : Ability
{
    public override void CollisionCast(Marble marble, Marble other)
    {
        if (marble.Team == other.Team)
        {
            HealthEvents.TakeDamage(other.GetPoints(),TeamHelper.Invert(marble.Team),new []{
                marble});
            AudioManager.TriggerSound(AbilitySound,marble.transform.position);
            marble.marbleParticleSystem.Play();
        }
    }
}
