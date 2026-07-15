using MegaCrit.Sts2.Core.Random;

namespace TheGeneric;

// Small teaching-mod helpers so the cards can read in a friendly, uniform style.
// These wrap real BaseLib / game APIs; they add no new game behavior.

/// <summary>Shared RNG source for card randomness.</summary>
public static class GameRng
{
    public static Rng CardRandom => Rng.Chaotic;
}

/// <summary>Channel an orb N times (the game's OrbCmd.Channel handles one at a time).</summary>
public static class ChannelCmd
{
    public static async Task Execute(PlayerChoiceContext ctx, OrbModel orb, int amount, Player player)
    {
        for (int i = 0; i < amount; i++)
        {
            await OrbCmd.Channel(ctx, orb, player);
        }
    }
}

/// <summary>Discard a number of randomly-chosen cards from the player's hand.</summary>
public static class CardActions
{
    public static async Task DiscardRandomFromHand(PlayerChoiceContext ctx, Player player, int count)
    {
        var hand = PileType.Hand.GetPile(player).Cards.ToList();
        for (int i = 0; i < count && hand.Count > 0; i++)
        {
            var card = hand.Random(GameRng.CardRandom);
            hand.Remove(card);
            await CardCmd.Discard(ctx, card);
        }
    }
}

public static class TheGenericHelpers
{
    /// <summary>Pick one element at random.</summary>
    public static T Random<T>(this IReadOnlyList<T> list, Rng rng) => list[rng.NextInt(0, list.Count)];

    /// <summary>Every card this player currently has in combat (draw + hand + discard).</summary>
    public static IEnumerable<CardModel> AllCombatCards(this Player player) =>
        new[] { PileType.Draw, PileType.Hand, PileType.Discard }
            .SelectMany(p => p.GetPile(player).Cards);
}
