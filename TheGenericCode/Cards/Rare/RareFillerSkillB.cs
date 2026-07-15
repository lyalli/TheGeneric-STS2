namespace TheGeneric.Cards.Rare;

// Modeled on Calculated Gamble: discard your hand and redraw the same number, then Exhaust.
public sealed class RareFillerSkillB() : TheGenericCard(
    0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Flex];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var hand = PileType.Hand.GetPile(Owner).Cards.ToList();
        await CardCmd.DiscardAndDraw(ctx, hand, hand.Count);
        await CardCmd.Exhaust(ctx, this);
    }
}
