using FMOD.Studio;
using FMODUnity;
using UnityEngine;

[CreateAssetMenu(fileName = "EllenAudio", menuName = "Scriptable Objects/EllenAudio")]
public class EllenAudio : ScriptableObject
{
    [SerializeField] private EventReference meleeSound;
    public void MeleeAudioPlay(int index)
    {
        RuntimeManager.PlayOneShot(meleeSound);
    }
}
