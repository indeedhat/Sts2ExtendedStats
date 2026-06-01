using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sts2Stats.Sts2StatsCode;


[HarmonyPatch(typeof(Hook), nameof(Hook.AfterRoomEntered))]
public class BeforeCombatStartWatcher
{
    public static void Postfix(IRunState? runState, AbstractRoom room)
    {
        MainFile.Logger.Info("BeforeCombatStart");
        RunState.InitRunState(runState);
    }
}


[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
public class AfterCardPlayWatcher
{
    public static void Postfix(ICombatState combatState, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        RunState.TrackPlay(cardPlay.Card);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardExhausted))]
public class AfterCardExhaustWatcher
{
    public static void Postfix(ICombatState combatState, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        RunState.TrackExhaust(cardPlay.Card);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardDiscarded))]
public class AfterCardDiscardWatcher
{
    public static void Postfix(ICombatState combatState, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        RunState.TrackDiscard(cardPlay.Card);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardGeneratedForCombat))]
public class AfterCardCreateWatcher
{
    public static void Postfix(ICombatState combatState, CardModel card, Player? creator)
    {
        RunState.TrackCardCreate(card, creator);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardDrawn))]
public class AfterCardDrawWatcher
{
    public static void Postfix(ICombatState combatState, PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (fromHandDraw) {
            return;
        }

        RunState.TrackDraw(card);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterStarsGained))]
public class AfterStarGainWatcher
{
    public static void Postfix(ICombatState combatState, int amount, Player recipient)
    {
        RunState.TrackStarGen(recipient, amount);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
public class AfterCombatEndWatcher
{
    public static void Postfix(IRunState? runState, ICombatState? combatState)
    {
        MainFile.Logger.Info("AfterCombatEnd");
        RunState.EndCombat(runState, combatState);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterPlayerTurnStart))]
public class AfterPlayerTurnStartWatcher
{
    public static void Postfix(ICombatState? combatState, PlayerChoiceContext? choiceContext, Player player)
    {
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageGiven))]
public class AfterDamageGivenWatcher
{
    public static void Postfix(
        PlayerChoiceContext? choiceContext,
        CombatState? combatState,
        Creature? dealer,
        DamageResult? results,
        ValueProp props,
        Creature? target,
        CardModel? cardSource
    ) {
        MainFile.Logger.Info("AfterDamageGiven");
        if (dealer?.IsPlayer != true || results == null) {
            return;
        }

        RunState.DamageApplied(dealer.Player!, cardSource, results);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageReceived))]
public class AfterDamageReceivedWatcher
{
    public static void Postfix(
        PlayerChoiceContext choiceContext,
        IRunState runState,
        ICombatState? combatState,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource
    ) {
        MainFile.Logger.Info("AfterDamageReceived");
        if (target?.IsPlayer != true || result == null) {
            return;
        }

        RunState.DamageReceived(target.Player!, dealer, result.BlockedDamage, result.UnblockedDamage);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterBlockGained))]
public class AfterBlockGainedWatcher
{
    public static void Postfix(
        ICombatState combatState,
        Creature creature,
        decimal amount,
        ValueProp props,
        CardModel? cardSource
    ) {
        MainFile.Logger.Info("AfterDamageReceived");
        if (creature?.IsPlayer != true) {
            return;
        }

        RunState.BlockGained(creature.Player!, cardSource, Convert.ToInt32(amount));
    }
}
