namespace TheGeneric.Cards.Uncommon;

// Modeled on Piercing Wail: debuff every enemy, then leave play.
public sealed class Arch1UncommonWildcardB() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<WeakPower>(2), new PowerVar<VulnerablePower>(2)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        foreach (var enemy in CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<WeakPower>(ctx, enemy, DynamicVars.Weak.BaseValue, Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(ctx, enemy, DynamicVars.Vulnerable.BaseValue, Owner.Creature, this);
        }
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Weak.UpgradeValueBy(1);
        DynamicVars.Vulnerable.UpgradeValueBy(1);
    }
}
