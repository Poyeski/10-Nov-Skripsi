using System.Collections.Generic;
using UnityEngine;
using System.Linq;


public class SoundEffectLibrary: MonoBehaviour
{
    [SerializeField] private SoundEffectGroup[] soundEffectGroups;
    //string = name
    private Dictionary<string, List<AudioClip>> soundDictionary; 

    private void Awake()
    {
        InitializeDictionary();
    }

    private void InitializeDictionary()
    {
        soundDictionary = new Dictionary<string, List<AudioClip>>();
        foreach (SoundEffectGroup soundEffectGroups in soundEffectGroups)
        {
            soundDictionary[soundEffectGroups.name] = soundEffectGroups.audioClips;
        }
    }

    public AudioClip GetRandomClip(string name)
    {
        if (soundDictionary.ContainsKey(name))
        {
            List<AudioClip> audioClips = soundDictionary[name];
            if (audioClips.Count > 0)
            {
                return audioClips[Random.Range(0, audioClips.Count)];
            }
        }
        else
        {
            Debug.LogWarning($"Sound effect group not found: {name}");
            
        }
        return null;
    }

}

[System.Serializable]
public struct SoundEffectGroup
{
    public string name;
    public List<AudioClip> audioClips;
    
}
