using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;


public enum AmbienceType
{
    None, Jungle, Cave
}

public class AmbienceManager : MonoBehaviour
{
    public static AmbienceManager instance { get; private set; }
    public AmbienceType currentAmbience = AmbienceType.None;

    // signelton pattern setup. Gör så att det bara finns en AudioManager
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAmbiance(AmbienceType ambType)
    {
        Debug.Log("current ambience type: " + ambType);
    }
}
