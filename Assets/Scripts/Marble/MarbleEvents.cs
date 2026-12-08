using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MarbleEvents
{
    // some stuff 
    public static event Action<Marble> OnMarbleSpawned;
    public static void OnMarbleSpawn(Marble marble)
    {
        OnMarbleSpawned?.Invoke(marble);
    }
    public static event Action<Marble> OnMarbleLaunched;
    public static void OnMarbleLaunch(Marble marble)
    {
        OnMarbleLaunched?.Invoke(marble);
    }
    public static event Action<MarbleTeam, MarbleData, Vector3, float, Vector3, bool, bool> OnMarbleReadyToLaunch;
    public static void MarbleReadyToLaunch(MarbleTeam Team, MarbleData Type, Vector3 Direction, float Force, Vector3 Location, bool bOverrideWaiting, bool bTriggerCast = true)
    {
        OnMarbleReadyToLaunch?.Invoke(Team, Type, Direction, Force, Location, bOverrideWaiting, bTriggerCast);
    }
    public static event Action<MarbleTeam> OnScoreChange;
    public static void OnScoreChanged(MarbleTeam Team)
    {
        OnScoreChange?.Invoke(Team);
    }

    public static event Action<Marble> OnMarbleHover;

    public static void OnMarbleHovered(Marble marble)
    {
        OnMarbleHover?.Invoke(marble);
    }

    public static event Action<Marble,Ability.AbilityCastType> OnMarbleAbilityCast;

    public static void OnMarbleAbilityCasted(Marble marble,Ability.AbilityCastType castType)
    {
        OnMarbleAbilityCast?.Invoke(marble,castType);
    }

    public static event Action<Marble, Marble> OnMarbleKnockout;
    public static void OnMarbleKnockedOut(Marble knocker, Marble knocked)
    {
        OnMarbleKnockout?.Invoke(knocker,knocked);
    }
    
    public static event Action<Marble> OnMarbleDestroyed;
    public static void OnMarbleDestroy(Marble destroyed)
    {
        OnMarbleDestroyed?.Invoke(destroyed);
    }
}
