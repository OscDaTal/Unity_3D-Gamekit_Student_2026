using FMOD.Studio;
using FMODUnity;
using Gamekit3D;
using Mono.Cecil;
using UnityEngine;

public class EllenAudio : MonoBehaviour
{
    [SerializeField] public CharacterAudio characterAudio;
    [SerializeField] public GameObject footObj;

    private EventInstance meleeInstance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        meleeInstance = RuntimeManager.CreateInstance(characterAudio.meleeEvent);
        
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
        
        meleeInstance.setParameterByName("ComboValue", comboValue);

        meleeInstance.start();
        
        meleeInstance.release();
        meleeInstance.clearHandle();

    }

    public void FootStepAudioPlay(GameObject footObj, string surfaceTag)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(characterAudio.footstepEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        eventInstance.setParameterByNameWithLabel("Surface", surfaceTag);
        eventInstance.start();
        eventInstance.release();
        eventInstance.clearHandle();
    }
}
