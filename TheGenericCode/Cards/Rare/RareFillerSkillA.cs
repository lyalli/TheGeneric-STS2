namespace TheGeneric.Cards.Rare;

// Modeled on Apotheosis: Upgrade every card you are holding this combat, then Exhaust.
public sealed class RareFillerSkillA() : TheGenericCard(
    2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Flex];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        foreach (var card in Owner.AllCombatCards().Where(c => !c.IsUpgraded).ToList())
        {
            CardCmd.Upgrade(card);
        }
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 1;
    }
}
