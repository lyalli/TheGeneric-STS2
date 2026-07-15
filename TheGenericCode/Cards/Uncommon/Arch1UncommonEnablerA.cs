namespace TheGeneric.Cards.Uncommon;

// Modeled on Battle Trance: burst draw with a self-imposed downside so it can't be chained.
public sealed class Arch1UncommonEnablerA() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.IntValue, Owner);
        await PowerCmd.Apply<NoDrawPower>(ctx, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Cards.BaseValue += 1;
    }
}
