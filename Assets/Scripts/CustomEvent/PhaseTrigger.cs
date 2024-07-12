using System;
using UnityEngine;
using UnityEditor;


[Serializable]
public class PhaseTrigger 
{
    public TriggerAction triggerActions;
    public string triggerTargets;
    public PhaseToActivate phaseToActivate;
    public PhasePrereq phasePrereq;
}

public enum TriggerAction
{
    Asked,
    NotAsked,
    Quantity
}

public enum PhasePrereq
{
    None,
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

public enum PhaseToActivate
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
