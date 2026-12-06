using System;
using ERROR.OuterWilds.Common.Components;
using UnityEngine;

namespace TheVestige.Scripts.Ending;

public class TempestDunesController : MonoBehaviour
{
    [SerializeField] private OWTriggerVolume _quantumLightPillar;
    [SerializeField] private AudioVolume _tdAmbience;
    [SerializeField] private AudioVolume _southPoleAudioOverride;

    private void Awake()
    {
        _quantumLightPillar.OnEntry += OnEnterQuantumPillar;
    }

    private void OnDestroy()
    {
        _quantumLightPillar.OnEntry -= OnEnterQuantumPillar;
    }

    private void OnEnterQuantumPillar(GameObject hitObj)
    {
        OWRigidbody rb = hitObj.GetAttachedOWRigidbody();
        
        if (rb == null) return;
        if (!rb.CompareTag("Player")) return;

        foreach (var quantumPillar in GetComponentsInChildren<LightMSQuantumObject>(true))
            quantumPillar.gameObject.SetActive(true);
        
        _southPoleAudioOverride.gameObject.SetActive(false);
        _tdAmbience.Activate();
    }
}