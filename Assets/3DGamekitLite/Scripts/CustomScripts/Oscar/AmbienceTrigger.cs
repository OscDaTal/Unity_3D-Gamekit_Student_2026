using UnityEngine;
using FMOD.Studio;
using FMODUnity;
public class AmbienceTrigger : MonoBehaviour
{
    [SerializeField] AmbienceType enterAmbience;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AmbienceManager.instance.PlayAmbiance(enterAmbience);
        }
    }
}