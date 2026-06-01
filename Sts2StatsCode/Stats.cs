namespace Sts2Stats.Sts2StatsCode;

internal class RunStats
{
    public int Ascention { get; set; }
    public Dictionary<ulong, PlayerStats> Players { get; set; } = new Dictionary<ulong, PlayerStats>();
}

internal class PlayerStats
{
    public string Username { get; set; } = "";
    public string Character { get; set; } = "";
    public LifeEffects Self { get; set; } = new LifeEffects();
    public DamageDoneStats Damage { get; set; } = new DamageDoneStats();
    public DefendStats Defend { get; set; } = new DefendStats();
    public BuffStats Buff { get; set; } = new BuffStats();
    public DebuffStats Debuff { get; set; } = new DebuffStats();
    public CardManipStats CardManip { get; set; } = new CardManipStats();
    public EnergyManipStats Resource { get; set; } = new EnergyManipStats();
    public CardPlayStats CardPlays { get; set; } = new CardPlayStats();
    public CardRewardStats CardRewards { get; set; } = new CardRewardStats();
    public SupportStats SupportGiven { get; set; } = new SupportStats();
    public SupportStats SupportReceived { get; set; } = new SupportStats();

    public Dictionary<string, CardStats> Cards { get; set; } = new Dictionary<string, CardStats>();
}

internal class CardStats
{
    public CardUsageStats Usage { get; set; } = new CardUsageStats();
    public DamageDoneStats Damage { get; set; } = new DamageDoneStats();
    public DefendStats Defend { get; set; } = new DefendStats();
    public BuffStats Buff { get; set; } = new BuffStats();
    public DebuffStats Debuff { get; set; } = new DebuffStats();
    public SupportStats Support { get; set; } = new SupportStats();
    public CardManipStats CardManip { get; set; } = new CardManipStats();
    public EnergyManipStats Energy { get; set; } = new EnergyManipStats();
}

internal class SupportStats
{
    public int Draw { get; set; } // TODO
    public int Energy { get; set; } // TODO
    public int OstyHealth { get; set; } // TODO
    public int CardGen { get; set; }
}

internal class CardRewardStats
{
    public int Skipped { get; set; } // TODO
    public int Upgraded { get; set; } // TODO
}

internal class LifeEffects
{
    public int Damage { get; set; }
    public int Heal { get; set; } // TODO
}

internal class DefendStats
{
    public int Taken { get; set; }
    public int Blocked { get; set; }
    public int BlockGenerated { get; set; }
}

internal class DamageDoneStats
{
    public int Total { get; set; }
    public int Overkill { get; set; }
    public int Blocked { get; set; }
    public int Poision { get; set; } // TODO
    public int Evoke { get; set; } // TODO
}

internal class CardPlayStats
{
    public int Attack { get; set; }
    public int Skill { get; set; }
    public int Power { get; set; }
    public int Curse { get; set; }
    public int Status { get; set; }
}

internal class CardUsageStats
{
    public int Draw { get; set; }
    public int Discard { get; set; }
    public int Use { get; set; }
    public int Exhaust { get; set; }
}

internal class CardManipStats
{
    public int Draw { get; set; }
    public int Discard { get; set; }
    public int Exhaust { get; set; }
    public int Generated { get; set; }
    public int Upgraded { get; set; } // TODO
}

internal class EnergyManipStats
{
    public int Energy { get; set; } // TODO
    public int Star { get; set; }
}

internal class BuffStats
{
    public int Strength { get; set; } // TODO
    public int Focus { get; set; } // TODO
    public int Dexterity { get; set; } // TODO
}

internal class DebuffStats
{
    public int Poison { get; set; } // TODO
    public int Doom { get; set; } // TODO
    public int Weak { get; set; } // TODO
    public int Vunerable { get; set; } // TODO
    public int StrenghRemoved { get; set; } // TODO
}
