namespace TheGeneric.Cards.Uncommon;

// Modeled on Enlightenment: lower the cost of the rest of your hand for this turn.
public sealed class CostReducer() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Magic", 1m)];

    protected override Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        foreach (var card in PileType.Hand.GetPile(Owner).Cards)
        {
            card.EnergyCost.AddThisTurn(-DynamicVars["Magic"].IntValue, reduceOnly: true);
        }
        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 1;
    }
}
