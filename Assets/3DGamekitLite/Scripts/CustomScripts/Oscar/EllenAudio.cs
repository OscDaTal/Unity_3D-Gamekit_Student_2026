using FMOD.Studio;
using FMODUnity;
using Gamekit3D;
using Mono.Cecil;
using UnityEngine;

public class EllenAudio : MonoBehaviour
{
    [SerializeField] public CharacterAudio characterAudio;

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
}
