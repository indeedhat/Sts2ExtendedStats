using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using System.Text.Json;
using System.Text.Json.Serialization;
using MegaCrit.Sts2.Core.Platform;
using Godot;

namespace Sts2Stats.Sts2StatsCode;

public class RunState
{
    private static RunStats? state = null;
    private static string currentSeed = "";
    private static readonly string savePath = ProjectSettings.GlobalizePath("user://run_damage_stats.json");

    private static string SavePath(string seed)
    {
        return ProjectSettings.GlobalizePath($"user://extended_stats_{seed}.json");
    }

    public static void InitRunState(IRunState? run)
    {
        if (run == null) {
            return;
        }

        if (state != null && run.Rng.StringSeed == currentSeed) {
            return;
        }

        currentSeed = run.Rng.StringSeed;

        if (System.IO.File.Exists(SavePath(run.Rng.StringSeed))) {
            Load(run.Rng.StringSeed);
            return;
        }

        state = new RunStats{
            Ascention = run!.AscensionLevel,
            Players = new Dictionary<ulong, PlayerStats>(),
        };

        foreach (Player player in run.Players) {
            MainFile.Logger.Info($"assigning player: {player.NetId}");

            var playerName = PlatformUtil.PrimaryPlatform != PlatformType.None
                ? PlatformUtil.GetPlayerName(PlatformUtil.PrimaryPlatform, player.NetId)
                : "[Unknown]";

            state.Players.Add(player.NetId, new PlayerStats{
                Username = playerName,
                Character = player.Character.Id.Entry,
            });
        }
    }

    public static void TrackPlay(CardModel card)
    {
        var cstats = EnsureCard(card.Owner, card);
        if (cstats == null) {
            return;
        }


        // play counts
        cstats.Usage.Use++;

        switch (card.Type) {
        case CardType.Attack:
            state!.Players[card.Owner.NetId].CardPlays.Attack++;
            break;
        case CardType.Skill:
            state!.Players[card.Owner.NetId].CardPlays.Skill++;
            break;
        case CardType.Status:
            state!.Players[card.Owner.NetId].CardPlays.Status++;
            break;
        case CardType.Power:
            state!.Players[card.Owner.NetId].CardPlays.Power++;
            break;
        case CardType.Curse:
            state!.Players[card.Owner.NetId].CardPlays.Curse++;
            break;
        }

        // buffs

        // debuffs
    }

    public static void TrackExhaust(CardModel? card)
    {
        if (card == null) {
            return;
        }

        state!.Players[card.Owner.NetId].CardManip.Exhaust++;

        var cstats = EnsureCard(card.Owner, card);
        cstats!.Usage.Exhaust++;
    }

    public static void TrackDiscard(CardModel? card)
    {
        if (card == null) {
            return;
        }

        state!.Players[card.Owner.NetId].CardManip.Discard++;

        var cstats = EnsureCard(card.Owner, card);
        cstats!.Usage.Discard++;
    }

    public static void TrackDraw(CardModel? card)
    {
        if (card == null) {
            return;
        }

        // TODO: this needs to differentiate between self draw and support
        state!.Players[card.Owner.NetId].CardManip.Draw++;

        var cstats = EnsureCard(card.Owner, card);
        cstats!.Usage.Draw++;
    }

    public static void TrackCardCreate(CardModel card, Player? creator)
    {
        if (creator == null) {
            return;
        }

        state!.Players[creator.NetId].CardManip.Generated++;
        if (creator.NetId != card.Owner.NetId) {
            state!.Players[creator.NetId].SupportGiven.CardGen++;
            state!.Players[card.Owner.NetId].SupportReceived.CardGen++;
        }
    }

    public static void EndCombat(IRunState? run, ICombatState? combat)
    {
        if (run == null) {
            return;
        }

        Save(run!.Rng.StringSeed);
    }

    public static void DamageApplied(Player player, CardModel? card, DamageResult results)
    {
        state!.Players[player.NetId].Damage.Total += results.TotalDamage;
        state!.Players[player.NetId].Damage.Overkill += results.OverkillDamage;
        state!.Players[player.NetId].Damage.Blocked += results.BlockedDamage;
        if (card == null) {
            return;
        }

        var c = EnsureCard(player, card);
        if (c != null) {
            c.Damage.Total += results.TotalDamage;
            c.Damage.Overkill += results.OverkillDamage;
            c.Damage.Blocked += results.BlockedDamage;
        }
    }

    public static void TrackStarGen(Player player, int amount)
    {
        state!.Players[player.NetId].Resource.Star += amount;
    }

    public static void TrackEnergyGain(Player player, int amount)
    {
        state!.Players[player.NetId].Resource.Energy += amount;
    }

    public static void DamageReceived(Player player, Creature? dealer, int blocked, int unblocked)
    {
        if (dealer != null && dealer.IsPlayer && dealer.Player!.NetId == player.NetId) {
            state!.Players[player.NetId].Self.Damage += blocked + unblocked;
        }

        state!.Players[player.NetId].Defend.Taken += unblocked;
        state!.Players[player.NetId].Defend.Blocked += blocked;
    }

    public static void BlockGained(Player player, CardModel? card, int amount)
    {
        state!.Players[player.NetId].Defend.BlockGenerated += amount;

        var c = EnsureCard(player, card);
        if (c != null) {
            c.Defend.BlockGenerated += amount;
        }
    }

    private static void Save(string seed)
    {
        try {
            var opts = new JsonSerializerOptions{
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
                WriteIndented = true,
            };
            var jsonString = JsonSerializer.Serialize(state!, opts);
            MainFile.Logger.Info(jsonString);

            System.IO.File.WriteAllText(SavePath(seed), jsonString);
        } catch {
            MainFile.Logger.Error("failed to save");
        }
    }

    private static void Load(string seed)
    {
        try {
            var jsonString = System.IO.File.ReadAllText(SavePath(seed));
            state = JsonSerializer.Deserialize<RunStats>(jsonString);
        } catch {
            MainFile.Logger.Error("failed to load existing");
        }
    }

    private static CardStats? EnsureCard(Player player, CardModel? card)
    {
        if (card == null) {
            return null;
        }

        PlayerStats p = state!.Players[player.NetId];
        if (!p.Cards.ContainsKey(card.Title)) {
            p.Cards.Add(card.Title, new CardStats());
        }

        return p.Cards[card.Title];
    }
}
