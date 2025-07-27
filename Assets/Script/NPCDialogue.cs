using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

// This script defines a ScriptableObject for NPC dialogue in a Unity game.
[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject 
{
    public string npcName; // Name of the NPC
    public Sprite npcPortrait; // Portrait of the NPC
    public string[] dialogueLines; // Array of dialogue lines
    public bool[] autoProgressLines; // Array indicating if each line should auto-progress
    public float autoProgressDelay = 1.5f; // Delay before auto-progressing to the next line
    public float typingSpeed = 0.05f; // Speed at which dialogue is typed out
    public AudioClip voiceSound; // Sound effect played while typing out dialogue
    public float voicePitch = 1.0f; // Pitch of the voice sound effect
    
}
