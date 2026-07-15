namespace TheGeneric.Cards.Rare;

// Modeled on Juggernaut: deal damage to a random enemy whenever you gain Block.
public sealed class RareFillerPower() : TheGenericCard(
    2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<JuggernautPower>(6)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<JuggernautPower>(ctx, Owner.Creature, DynamicVars["JuggernautPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["JuggernautPower"].UpgradeValueBy(2);
    }
}
