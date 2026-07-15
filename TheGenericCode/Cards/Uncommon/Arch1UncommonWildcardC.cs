namespace TheGeneric.Cards.Uncommon;

// Modeled on Dark Shackles: sap an enemy's Strength, then leave play.
// ponytail: applies a permanent Strength reduction (negative StrengthPower) instead of a
// temporary "restored at end of turn" debuff, which would need a bespoke power class.
public sealed class Arch1UncommonWildcardC() : TheGenericCard(
    0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Magic", 9m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await PowerCmd.Apply<StrengthPower>(ctx, play.Target, -DynamicVars["Magic"].IntValue, Owner.Creature, this);
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 6;
    }
}
