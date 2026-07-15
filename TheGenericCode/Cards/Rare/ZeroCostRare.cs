namespace TheGeneric.Cards.Rare;

public sealed class ZeroCostRare() : TheGenericCard(
    0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(2), new CardsVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.Damage(ctx, Owner.Creature, 6,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, play);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.IntValue, Owner);
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Cards.BaseValue += 2;
    }
}
