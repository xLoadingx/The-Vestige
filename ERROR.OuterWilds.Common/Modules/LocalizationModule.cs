using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Newtonsoft.Json;
using UnityEngine;

namespace ERROR.OuterWilds.Common.Modules;

/// <summary>
/// Module that localizes local text assets.
/// <para>
/// Any bundle must explicitly contain the text assets
/// that require localization.
/// </para>
/// <para>
/// SourceName = XML filename without extension.
/// Dialogue page and option indices are zero-based.
/// </para>
/// <list type="bullet">
/// <item>Nomai: SourceName:TextBlockID</item>
/// <item>NPC Dialogue: SourceName:NodeName:Page:Index</item>
/// <item>Player Option: SourceName:NodeName:Option:Index</item>
/// <item>Ship log entry: EntryID:Name</item>
/// <item>Explore fact: FactID:Text</item>
/// <item>Rumor fact: RumorID:Text</item>
/// <item>Alternative text: FactID:AltText</item>
/// <item>Rumor name: RumorID:RumorName</item>
/// </list>
/// </summary>
public class LocalizationModule : Module
{
    private Dictionary<string, string> _englishTranslations = new();
    private Dictionary<string, string> _currentTranslations = new();

    private TextTranslation _translation;
    private string _textAssetsPath;
    
    internal HashSet<string> _shipLogFactIDs = [];

    public void Initialize(string textAssetsPath)
    {
        _textAssetsPath = textAssetsPath;
        
        _englishTranslations = LoadTranslation(TextTranslation.Language.ENGLISH);
        _currentTranslations = LoadTranslation(TextTranslation.Get().GetLanguage());
        
        _translation = TextTranslation.Get();
        
        RegisterLocalizationFrom(_textAssetsPath);
        
        _translation.OnLanguageChanged += () => StartCoroutine(OnLanguageChanged());
    }

    public void OnEnable() => Patches._localizationInstances.Add(this);
    public void OnDisable() => Patches._localizationInstances.Remove(this);

    public override void OnStarSystemLoaded(string starSystem)
    {
        StartCoroutine(OnLanguageChanged());
    }
    
    public void RegisterNomaiText(XmlDocument document, string sourceName)
    {
        if (_translation?.m_table == null)
            return;

        int count = 0;
        
        foreach (XmlNode textBlock in document.SelectNodes("NomaiObject/TextBlock"))
        {
            string id = textBlock.SelectSingleNode("ID").InnerText;
            string translationKey = $"{sourceName}:{id}";

            string text = textBlock.SelectSingleNode("Text").InnerText;

            if (!string.IsNullOrEmpty(text))
            {
                string value = GetTranslation(translationKey, text);
                _translation.m_table.Insert(text, value);
                count++;
            }
        }
        
        Log.Info(Mod, $"Registered {count} Nomai Text translations from {sourceName}");
    }

    public void RegisterShipLog(XmlDocument document, string sourceName)
    {
        if (_translation?.m_table == null)
            return;

        int count = 0;
        
        foreach (XmlNode entry in document.SelectNodes("AstroObjectEntry/Entry"))
            count += RegisterShipLogEntry(entry);
        
        Log.Info(Mod, $"Registered {count} Ship Log translations from {sourceName}");
    }

    public int RegisterShipLogEntry(XmlNode entry)
    {
        int count = 0;
        
        string entryID = entry.SelectSingleNode("ID")?.InnerText;
        string entryName = entry.SelectSingleNode("Name")?.InnerText;

        if (string.IsNullOrEmpty(entryID) || string.IsNullOrEmpty(entryName))
            return 0;

        string translatedName = GetTranslation($"{entryID}:Name", entryName);

        // InsertShipLog refuses to replace existing entries
        // NH already places my translations in there, but I need to
        // replace that.
        _translation.m_table.theShipLogTable[entryName] = translatedName;
        count++;

        foreach (XmlNode fact in entry.SelectNodes("ExploreFact"))
        {
            string factID = fact.SelectSingleNode("ID")?.InnerText;
            string factText = fact.SelectSingleNode("Text")?.InnerText;
            string altFactText = fact.SelectSingleNode("AltText/Text")?.InnerText;

            if (string.IsNullOrEmpty(factID))
                continue;
            
            _shipLogFactIDs.Add(factID);

            if (!string.IsNullOrEmpty(factText))
            {
                _translation.m_table.theShipLogTable[entryName + factText] = GetTranslation($"{factID}:Text", factText);
                count++;
            }

            if (!string.IsNullOrEmpty(altFactText))
            {
                _translation.m_table.theShipLogTable[entryName + altFactText] = GetTranslation($"{factID}:AltText", altFactText);
                count++;
            }
        }

        foreach (XmlNode rumor in entry.SelectNodes("RumorFact"))
        {
            string rumorID = rumor.SelectSingleNode("ID")?.InnerText;
            string rumorText = rumor.SelectSingleNode("Text")?.InnerText;
            string rumorName = rumor.SelectSingleNode("RumorName")?.InnerText;
            string altRumorText = rumor.SelectSingleNode("AltText/Text")?.InnerText;

            if (string.IsNullOrEmpty(rumorID))
                continue;
            
            _shipLogFactIDs.Add(rumorID);

            if (!string.IsNullOrEmpty(rumorText))
            {
                _translation.m_table.theShipLogTable[entryName + rumorText] = GetTranslation($"{rumorID}:Text", rumorText);
                count++;
            }

            if (!string.IsNullOrEmpty(altRumorText))
            {
                _translation.m_table.theShipLogTable[entryName + altRumorText] = GetTranslation($"{rumorID}:AltText", altRumorText);
                count++;
            }

            if (!string.IsNullOrEmpty(rumorName))
            {
                _translation.m_table.theShipLogTable[rumorName] = GetTranslation($"{rumorID}:RumorName", rumorName);
                count++;
            }
        }
        
        foreach (XmlNode childEntry in entry.SelectNodes("Entry"))
            count += RegisterShipLogEntry(childEntry);

        return count;
    }

    public void RegisterDialogue(XmlDocument document, string sourceName)
    {
        int count = 0;

        foreach (XmlNode entry in document.SelectNodes("DialogueTree"))
        {
            string nameField = entry.SelectSingleNode("NameField")?.InnerText;

            if (string.IsNullOrEmpty(nameField))
                continue;

            foreach (XmlNode node in entry.SelectNodes("DialogueNode"))
            {
                string dialogueName = node.SelectSingleNode("Name")?.InnerText;

                // NPC Dialogue
                int pageCount = 0;
                foreach (XmlNode page in node.SelectNodes("Dialogue/Page"))
                {
                    string text = page.InnerText;
                    string key = $"{sourceName}:{dialogueName}:Page:{pageCount}";

                    _translation.m_table.theTable[dialogueName + text.Trim()] = GetTranslation(key, text);

                    pageCount++;
                    count++;
                }

                // Player dialogue options
                int optionCount = 0;
                foreach (XmlNode option in node.SelectNodes("DialogueOptionsList/DialogueOption"))
                {
                    string text = option.SelectSingleNode("Text")?.InnerText;
                    string key = $"{sourceName}:{dialogueName}:Option:{optionCount}";
                    
                    _translation.m_table.theTable[nameField + dialogueName + text.Trim()] = GetTranslation(key, text);

                    optionCount++;
                    count++;
                }
            }
        }

        Log.Info(Mod, $"Registered {count} Dialogue translations from {sourceName}");
    }

    public void RegisterLocalizationFrom(string path)
    {
        foreach (var file in Directory.GetFiles(path, "*.xml"))
        {
            var doc = new XmlDocument();

            try
            {
                doc.Load(file);
            }
            catch (XmlException)
            {
                continue;
            }
            
            RegisterLocalization(doc, Path.GetFileNameWithoutExtension(file));
        }
    }

    public void RegisterLocalizationFrom(AssetBundle bundle)
    {
        foreach (var textAsset in bundle.LoadAllAssets<TextAsset>())
        {
            var doc = new XmlDocument();

            try
            {
                doc.LoadXml(textAsset.text);
            }
            catch (XmlException)
            {
                continue;
            }
            
            RegisterLocalization(doc, textAsset.name);
        }
    }

    public void RegisterLocalization(XmlDocument document, string sourceName)
    {
        switch (document.DocumentElement?.Name)
        {
            case "DialogueTree":
                RegisterDialogue(document, sourceName);
                break;
            
            case "AstroObjectEntry":
                RegisterShipLog(document, sourceName);
                break;
            
            case "NomaiObject":
                RegisterNomaiText(document, sourceName);
                break;
        }
    }

    private Dictionary<string, string> LoadTranslation(TextTranslation.Language language)
    {
        string fileName = language switch
        {
            TextTranslation.Language.ENGLISH => "english.json",
            TextTranslation.Language.SPANISH_LA => "spanish.json",
            _ => null
        };

        if (fileName == null)
        {
            Log.Error(Mod, $"Unknown or untranslated language: {language.ToString()} | Defaulting to English", false);
            fileName = "english.json";
        }

        // Frickin UI popup on the first session of the mod
        // requires me to use an ENITRE DIFFERENT folder
        // for its localization qwp
        string path = Path.Combine(
            Mod.ModHelper.Manifest.ModFolderPath,
            "translations (actual ones)",
            fileName
        );

        if (!File.Exists(path))
        {
            Log.Error(Mod, $"Translation file for language {language.ToString()} not found.", false);
            return new();
        }

        var json = JsonConvert.DeserializeObject<Dictionary<string, string>>(
            File.ReadAllText(path)
        ) ?? new();
        
        return json;
    }

    public string GetTranslation(string key, string fallback)
    {
        if (_currentTranslations.TryGetValue(key, out var translated))
            return translated;

        if (_englishTranslations.TryGetValue(key, out translated))
            return translated;
        
        return fallback;
    }

    private IEnumerator OnLanguageChanged()
    {
        // For NH language change
        yield return null;
        
        Log.Info(Mod, "Loaded new Language");
        
        _currentTranslations.Clear();

        _currentTranslations = LoadTranslation(TextTranslation.Get().GetLanguage());

        BundleModule bundleModule;
        if ((bundleModule = GetModule<BundleModule>()) != null)
        {
            foreach (var bundle in bundleModule.loadedBundles.Values)
                RegisterLocalizationFrom(bundle: bundle);
        }
        
        RegisterLocalizationFrom(_textAssetsPath);
    }
}