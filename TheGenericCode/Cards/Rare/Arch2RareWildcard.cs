namespace TheGeneric.Cards.Rare;

// A Silent-flavored poison nuke in the spirit of Storm of Steel.
// ponytail: the vanilla card discards your hand and generates a Shiv per card discarded; this
// mod ships no Shiv card, so it instead dumps a big Poison stack onto every enemy — same
// "punish the whole board" feel using only the confirmed power API.
public sealed class Arch2RareWildcard() : TheGenericCard(
    1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PoisonPower>(4)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        foreach (var enemy in CombatState.HittableEnemies.ToList())
        {
            await PowerCmd.Apply<PoisonPower>(ctx, enemy, DynamicVars.Poison.BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Poison.UpgradeValueBy(2);
    }
}
