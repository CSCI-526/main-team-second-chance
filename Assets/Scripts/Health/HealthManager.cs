using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private MarbleTeam marbleTeam;
    private int _maxHealth = 0;
    private int _currentHealth = 0;
    
    public event Action<int, int> OnHealthUpdate;
    public event Func<Vector3> GetDamageTargetLocation;

    private void OnEnable()
    {
        if (marbleTeam == MarbleTeam.Player)
        {
            HealthEvents.OnPlayerDamage += TakeDamage;
        }
        else
        {
            HealthEvents.OnEnemyDamage += TakeDamage;
        }
    }

    private void OnDisable()
    {
        if (marbleTeam == MarbleTeam.Player)
        {
            HealthEvents.OnPlayerDamage -= TakeDamage;
        }
        else
        {
            HealthEvents.OnEnemyDamage -= TakeDamage;
        }
    }

    public int GetCurHealth()
    {
        return _currentHealth;
    }

    public void SetHealth(int newCur, int newMax)
    {
        _currentHealth = newCur;
        _maxHealth = newMax;
        OnHealthUpdate?.Invoke(_currentHealth,_maxHealth);
    }
    
    private Sequence TakeDamage(int damage, Marble[] source)
    {
        _currentHealth -= damage;

        if (marbleTeam == MarbleTeam.Player)
        {
            NodeManager.Instance.SetPlayerHealth(_currentHealth);
        }
        
        if (_currentHealth <= 0)
        {
            HealthEvents.OnKilled(marbleTeam);
        }

        return DamageVFXSequence(GetDamageTargetLocation.Invoke(),source);
    }
    
    private Sequence DamageVFXSequence(Vector3 target, Marble[] source)
    {
        Sequence s = null;
        ColorInfo colorInfo = GameManager.Instance.GetColorInfo();
        foreach (var marble in source)
        {
            DamageVFX vfx = Instantiate(colorInfo.damageVFX, marble.transform.position, Quaternion.identity).GetComponent<DamageVFX>();
            s = vfx.FlyToTarget(target, 0.75f,
                marbleTeam == MarbleTeam.Player ? colorInfo.enemyUIColor : colorInfo.playerUIColor);
        }

        
        if (s != null)
        {
            s.OnComplete(() =>
            {
                OnHealthUpdate?.Invoke(_currentHealth,_maxHealth);
                //CameraEvents.CameraShake(CameraManager.ShakeIntensity.Low);
            });
        }
        else
        {
            OnHealthUpdate?.Invoke(_currentHealth,_maxHealth);
        }
        

        return s;
    }
    
}
