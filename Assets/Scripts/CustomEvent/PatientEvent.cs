using System;
using UnityEngine;
using UnityEditor;

[Serializable]
public class PatientEvent
{
    public string Question;
    public string QuestionID;
    public string QuestionHint;
    public string FileName;
    public int SCORMID;
    public int ScormScore;
    public PromptCategory PromptCategory;
    public string PromptTarget;
    public Phase PhaseNumber;
}

public enum PromptCategory
{
    Asked,
    NotAsked,
    Quantity
}

public enum Phase
{
    One,
    Two,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten
}


