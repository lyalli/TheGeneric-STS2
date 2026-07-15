namespace TheGeneric.Cards.Uncommon;

// Modeled on Bouncing Flask: apply Poison to a random enemy several times.
public sealed class Arch2UncommonWildcardB() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<PoisonPower>(3), new DynamicVar("Magic", 3m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        for (int i = 0; i < DynamicVars["Magic"].IntValue; i++)
        {
            var enemies = CombatState.HittableEnemies.ToList();
            if (enemies.Count == 0) break;
            var target = enemies.Random(GameRng.CardRandom);
            await PowerCmd.Apply<PoisonPower>(ctx, target, DynamicVars.Poison.BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 1;
    }
}
