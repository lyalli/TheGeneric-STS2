namespace TheGeneric.Cards.Rare;

// Modeled on Double Energy: gain Energy equal to your current Energy, then Exhaust.
public sealed class EnergyBomb() : TheGenericCard(
    1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Core];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PlayerCmd.GainEnergy(Owner.PlayerCombatState.Energy, Owner);
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 0;
    }
}
