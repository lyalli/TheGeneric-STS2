namespace TheGeneric.Cards.Uncommon;

// A "recurring" engine in the spirit of Nightmare: recycle a spent card back into your draw.
// ponytail: instead of Nightmare's "pick a card, add copies next turn" (which needs a card-
// selection prompt and a custom power), it pulls a random card from your discard to the top of
// your draw pile and draws it — same recycling fantasy on the confirmed pile API.
public sealed class RecurringSetup() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var discard = PileType.Discard.GetPile(Owner).Cards.ToList();
        if (discard.Count > 0)
        {
            var card = discard.Random(GameRng.CardRandom);
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
        }
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Cards.BaseValue += 1;
    }
}
