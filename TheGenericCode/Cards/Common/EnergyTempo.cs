namespace TheGeneric.Cards.Common;

public sealed class EnergyTempo() : TheGenericCard(
    0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(2), new DynamicVar("Magic", 3m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.Damage(ctx, Owner.Creature, DynamicVars["Magic"].IntValue,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, play);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Energy.BaseValue += 1;
    }
}
