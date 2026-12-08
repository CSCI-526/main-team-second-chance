using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private MarbleTeam marbleTeam;
    [SerializeField] private RectTransform healthTransform;
    private HealthManager _manager;
    private Vector3 _damageTargetPos;

    private void Start()
    {
        if (!GameManager.UseCombatSystem)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        _manager = marbleTeam == MarbleTeam.Player
            ? GameManager.Instance.GetPlayerManager().GetHealthManager()
            : GameManager.Instance.GetEnemyManager().GetHealthManager();
        
       _manager.OnHealthUpdate += UpdateHealth;
       _manager.GetDamageTargetLocation += ManagerOnGetDamageTargetLocation;
       
       _damageTargetPos = Camera.main.ScreenToWorldPoint(healthTransform.position);
       _damageTargetPos.y = 1.0f;
    }

    private void OnDisable()
    {
        _manager.OnHealthUpdate -= UpdateHealth;
        _manager.GetDamageTargetLocation -= ManagerOnGetDamageTargetLocation;
    }

    private void UpdateHealth(int curHealth, int maxHealth)
    {
        healthBar.value = (float)curHealth / maxHealth;
        healthText.text = curHealth + "/" + maxHealth;
        Sequence jump = transform.DOJump(transform.position, -30.0f, 1, 0.3f * Time.timeScale);
    }
    
    private Vector3 ManagerOnGetDamageTargetLocation()
    {
        return _damageTargetPos;
    }
}
