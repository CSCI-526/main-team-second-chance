using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public enum MarbleTeam
{
    Player,
    Enemy
}

public static class TeamHelper
{
    // can update this function to handle teamless or multiple teams
    public static MarbleTeam Invert(MarbleTeam team)
    {
        return team == MarbleTeam.Player ? MarbleTeam.Enemy : MarbleTeam.Player;
    }
}

public class Marble : MonoBehaviour
{
    private static readonly int MarbleColor = Shader.PropertyToID("_MarbleColor");
    private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");
    
    [SerializeField]
    private MarbleData marbleData;

    [FormerlySerializedAs("particleSystem")] public ParticleSystem marbleParticleSystem;
    [SerializeField] private Collider scoringCollider;
    [SerializeField] private Collider physicsCollider;
    [SerializeField] private SpriteRenderer marbleImage;
    public MarbleData GetMarbleData() { return marbleData; }

    public Collider GetScoringCollider() { return scoringCollider; }

    public Collider GetPhysicsCollider() { return physicsCollider; }

    public Rigidbody GetMarbleRigidbody() { return rb; }
    public int GetPoints() { return _pointsValue;}
    
    public string GetMarbleName() { return marbleData ? marbleData.MarbleName : "NULL MARBLE DATA"; }
    public string GetMarbleDescription() { return marbleData ? marbleData.MarbleDescription : "NULL MARBLE DATA"; }
    public bool bIsInsideGameplayCircle = true;
    public bool bIsInsideScoringCircle = false;
    public MarbleTeam Team;
    //public bool cool = false;
    private int _pointsValue = 1;

    public int timesCasted = 0;

    private Rigidbody rb;
    private void Awake()
    {
        //If not already set in prefab, set Marble properities based on MarbleData
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        MarbleEvents.OnMarbleKnockout += CastKnockoutAbility;
    }

    private void OnDisable()
    {
        MarbleEvents.OnMarbleKnockout -= CastKnockoutAbility;
    }

    void FixedUpdate()
    {
        if (marbleParticleSystem != null)
        {
            marbleParticleSystem.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Marble"))
        {
            Marble otherMarble = other.gameObject.GetComponent<Marble>();
            if (marbleData.AbilityObject != null && otherMarble != null)
            {
                marbleData.AbilityObject.CollisionCast(this, otherMarble);
                MarbleEvents.OnMarbleAbilityCasted(this,Ability.AbilityCastType.Collision);
            }
            AudioManager.TriggerSound(marbleData.CollisionSounds,transform.position);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
    }

    #region Abilities
    // Function call to start ability cast, can be hooked up to event/action later
    public void CastAbility()
    {
        // Marble Abilities, called via polymorphic scriptable object abilities
        if (marbleData.AbilityObject != null) 
            DOVirtual.DelayedCall(marbleData.AbilityObject.abilityTriggerDelay * Time.timeScale, () =>
            {
                marbleData.AbilityObject.Cast(this);
                MarbleEvents.OnMarbleAbilityCasted(this,Ability.AbilityCastType.Timed);
            },false);
    }

    // returns time to wait before next round
    public Sequence CastSettleAbility()
    {
        if (marbleData.AbilityObject != null)
        {
            return marbleData.AbilityObject.SettledCast(this);
        }
        return null;
    }
    
    public Sequence CastRoundEndAbility()
    {
        if (marbleData.AbilityObject != null)
        {
            return marbleData.AbilityObject.RoundEndCast(this);
        }
        return null;
    }

    public void CastSpawnAbility()
    {
        if (marbleData.AbilityObject != null)
        {
            marbleData.AbilityObject.SpawnCast(this);
            MarbleEvents.OnMarbleAbilityCasted(this,Ability.AbilityCastType.Spawn);
        }
    }

    private void CastKnockoutAbility(Marble knocker, Marble knocked)
    {
        if (marbleData.AbilityObject != null)
        {
            marbleData.AbilityObject.KnockoutCast(knocker,knocked,this);
            MarbleEvents.OnMarbleAbilityCasted(this,Ability.AbilityCastType.Knockout);
        }
    }

    // ...and we put other abilities here vvv; probably should be a separate script, but this should suffice
    #endregion

    private void SetMarbleTeam(MarbleTeam team)
    {
        Team = team;
        
        MeshRenderer MarbleRenderer = GetComponent<MeshRenderer>();
        if (!MarbleRenderer)
        {
            Debug.LogError("MarbleLauncher.LaunchMarble(): Prefab does not contain a mesh renderer is not attached to marble prefab");
            return;
        }

        ColorInfo colorInfo = GameManager.Instance.GetColorInfo();
        MarbleRenderer.materials[0].SetColor(MarbleColor, team == MarbleTeam.Player ? colorInfo.playerMarbleColor : colorInfo.enemyMarbleColor);
        MarbleRenderer.materials[0].renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        MarbleRenderer.materials[1].SetColor(OutlineColor, team == MarbleTeam.Player ? colorInfo.playerOutlineColor : colorInfo.enemyOutlineColor);
    }

    private void SetMarbleSprite(Sprite sprite)
    {
        marbleImage.sprite = sprite;
        if (sprite != null)
        {
            float scale = 0.25f * 256.0f / sprite.rect.size.y;
            marbleImage.transform.localScale = new Vector3(scale, scale, scale);
        }
    }

    private void SetMarblePoints(int newPoints)
    {
        _pointsValue = newPoints;
    }

    public void SetMarblePoints(MarbleTeam team, int newPoints)
    {
        // only need to update the score if it is currently counted
        if (bIsInsideScoringCircle)
        {
            bool teamSwap = team != Team;
            if (teamSwap)
            {
                // remove the old value from the prev team
                GameManager.Instance.UpdateEntityScore(Team, -_pointsValue);
                // add the new value to the new team
                GameManager.Instance.UpdateEntityScore(team, newPoints);
            }
            else
            {
                // if not just apply the difference between the new and old points
                GameManager.Instance.UpdateEntityScore(Team, newPoints - _pointsValue);
            }
        }



        SetMarblePoints(newPoints);
        SetMarbleTeam(team);
    }

    public static Marble CreateMarble(MarbleData marbleData, MarbleTeam team)
    {
        GameObject MarbleObject = Instantiate(marbleData.MarblePrefabOverride != null ? marbleData.MarblePrefabOverride : GameManager.Instance.GetDeckManager().GetBaseMarblePrefab());
        Marble MarbleIns = MarbleObject.GetComponent<Marble>();
        MarbleIns.marbleData = marbleData;
        MarbleIns.transform.localScale = new Vector3(marbleData.UniformScale, marbleData.UniformScale, marbleData.UniformScale);
        MarbleIns.rb.mass = marbleData.Mass;
        MarbleIns.rb.drag = marbleData.Drag;
        MarbleIns.SetMarbleTeam(team);
        MarbleIns.SetMarbleSprite(marbleData.sprite);
        MarbleIns.SetMarblePoints(marbleData.Points);
        if (marbleData.ParticlePrefab != null)
        {
            GameObject particles = Instantiate(marbleData.ParticlePrefab, MarbleIns.transform);
            MarbleIns.marbleParticleSystem = particles.GetComponent<ParticleSystem>();
        }
        
        return MarbleIns;
    }

    public void FlagForDestroyMarble()
    {
        if (bIsInsideScoringCircle)
        {
            GameManager.Instance.UpdateEntityScore(Team, -_pointsValue);
        }

        ProcessDestroy(() => gameObject.SetActive(false));
        //gameObject.SetActive(false);
    }

    public void DestroyMarble()
    {
        MarbleEvents.OnMarbleDestroy(this);
        ProcessDestroy(() => Destroy(gameObject));
    }

    private void ProcessDestroy(TweenCallback callback)
    {
        float t = 0.0f;
        Vector3 targetScale = new Vector3(0.01f, 0.01f, 0.01f);
        var currentScale = transform.localScale;
        Sequence growSequence = DOTween.Sequence();
        growSequence.Append(
            DOTween.To(() => t, x =>
            {
                t = x;
                var newScale = Vector3.Lerp(currentScale, targetScale, t);
                transform.localScale = newScale;
            }, 1.0f, 0.15f * Time.timeScale));
        growSequence.OnComplete(callback);
    }
}
