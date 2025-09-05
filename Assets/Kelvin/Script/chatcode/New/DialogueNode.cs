using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class DialogueNode
{
    public string dialogueId;
    public string message;
    public TextEffect textEffect;
    public bool requiresInput;
    public InputType inputType;
    public List<DialogueOption> options;
    public string expectedAnswer;
    public string answerHint;
    public UnityEngine.Events.UnityEvent onDialogueComplete;
    public System.Action customFunction;
    public Texture2D imageAttachment;
    public string nextDialogueId;
    public MessageAlignment messageAlignment = MessageAlignment.Left;
    public Color messageColor = Color.white;
    public MessageSender sender = MessageSender.NPC;
}

public enum MessageSender
{
    NPC,
    User
}

public enum MessageAlignment
{
    Left,
    Right,
    Center
}

[Serializable]
public class DialogueOption
{
 
    public string optionText;
    public string nextDialogueId;
}

public enum InputType
{
    None,
    FreeForm,
    PredefinedAnswer
}

public enum TextEffect
{
    None,
    Typewriter,
    Fade,
    Shake
}