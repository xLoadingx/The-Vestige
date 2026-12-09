using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;
using HarmonyLib;
using UnityEngine;

namespace ERROR.OuterWilds.Common.Modules;

public class CreditsModule : Module
{
    private TextAsset _creditsFile;

    private static TextAsset _baseCreditsFile;

    public void Initialize(TextAsset creditsFile, bool prepend)
    {
        _creditsFile = creditsFile;
        
        if (prepend)
            Credits_Start_Patch.OnBuildCredits += OnBuildCredits;
        else
            _baseCreditsFile = creditsFile;
    }

    public void OnBuildCredits(Credits __instance)
    {
        // Gets first type of any 'Scroll' section (some copy from others just to change certain variables)
        const string scrollSection = "//section[@type='Scroll' and not(@copy-content)]";
            
        var orig = XDocument.Parse(__instance._creditsAsset.xml.text);
        var current = XDocument.Parse(_creditsFile.text);
            
        // Gets the scroll section of the original and adds the scroll section of the custom one before it
        orig.XPathSelectElement(scrollSection).AddFirst(current.XPathSelectElement(scrollSection).Elements());

        __instance._creditsAsset.xml = new TextAsset(orig.ToString());
    }
    
    // ----------------------------------------------------------

    [HarmonyPriority(Priority.Last)]
    [HarmonyPatch(typeof(Credits), nameof(Credits.Start))]
    public static class Credits_Start_Patch
    {
        internal static event Action<Credits> OnBuildCredits;

        private static void Prefix(Credits __instance)
        {
            __instance._creditsAsset = Instantiate(__instance._creditsAsset);
            
            if (_baseCreditsFile != null)
                __instance._creditsAsset.xml = _baseCreditsFile;
            
            OnBuildCredits?.Invoke(__instance);
        }
    }
}