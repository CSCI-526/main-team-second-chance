using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public static class HealthEvents
{
    public static event Action<MarbleTeam> OnKill;
    public static void OnKilled(MarbleTeam team)
    {
        OnKill?.Invoke(team);
    }

    public static event Func<int, MarbleTeam, Marble[], Sequence> OnDamage;
    public static event Func<int, Marble[], Sequence> OnPlayerDamage;
    public static event Func<int, Marble[], Sequence> OnEnemyDamage;
    public static Sequence TakeDamage(int damage, MarbleTeam team, Marble[] source)
    {
        if (team == MarbleTeam.Player)
        {
            return OnPlayerDamage?.Invoke(damage, source);
        }
        else if (team == MarbleTeam.Enemy)
        {
            return OnEnemyDamage?.Invoke(damage, source);
        }
        
        return OnDamage?.Invoke(damage,team,source);
    }
}
