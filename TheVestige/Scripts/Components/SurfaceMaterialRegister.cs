using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheVestige.Scripts.Components;

public static class RegisterExtension
{
    public static void RegisterSurfaceMaterials(this GameObject root)
    {
        foreach (var register in root.GetComponentsInChildren<SurfaceMaterialRegister>(true))
            register.Register(Locator.GetSurfaceManager()._lookupTable);
    }
}

// For some reason, Unity doesn't deserialize custom classes loaded
// at runtime, so I have to make a new component for every single surface
// type. Why unity qwp
public class SurfaceMaterialRegister : MonoBehaviour
{
    [SerializeField] private SurfaceType _type;
    [SerializeField] private Material[] _materials;

    public void Register(Dictionary<Material, SurfaceType> _lookup)
    {
        foreach (var material in _materials)
        {
            if (material == null) continue;
            _lookup.Add(material, _type);
        }
    }
}