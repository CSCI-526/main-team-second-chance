using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Think of the "MarbleData" ScriptableObject as a wrapper for the Marble prefab/prefab variant data
[CreateAssetMenu(fileName = "NewMarbleData", menuName = "ScriptableObjects/MarbleData")]
public class MarbleData : ScriptableObject
{
    // Prefab & Type
    [Header("Marble Identification")]
    //public GameObject MarblePrefab; //Redundent under current implementation, might delete
    public GameObject MarblePrefabOverride;
    public Sprite sprite; // For later reference when we add UI/bag

    [Header("Marble Properties")] 
    [Min(0)] public int EnergyCost = 1;
    [Min(0)] public int Points = 1;
    public bool Exhaust = false;
    [Min(0.1f)] public float Mass = 1f;
    [Min(0.1f)] public float UniformScale = 0.5f;
    [Min(0.1f)] public float Drag = 0.7f;
    public string MarbleName;
    public string MarbleDescription;
    //...and whatever properties we want to individually adjust
    public AudioInfo CollisionSounds;
    public GameObject ParticlePrefab = null;
    [Header("Ability Properties")]
    public Ability AbilityObject;
}
