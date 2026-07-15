namespace TheGeneric.Cards.Uncommon;

// Modeled on Footwork: a permanent Dexterity buff that scales your Block.
public sealed class ScalingPower() : TheGenericCard(
    1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DexterityPower>(2)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<DexterityPower>(ctx, Owner.Creature, DynamicVars.Dexterity.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Dexterity.UpgradeValueBy(1);
    }
}
