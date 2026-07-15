namespace TheGeneric.Cards.Rare;

// Modeled on Royalties: gain Gold whenever you play a card.
// ponytail: fixed Gold-per-card amount via a Magic var, instead of the vanilla card's larger
// scaling bonus, to keep the demonstrated var count simple.
public sealed class UtilityRarePowerB() : TheGenericCard(
    1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Magic", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<RoyaltiesPower>(ctx, Owner.Creature, DynamicVars["Magic"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 1;
    }
}
