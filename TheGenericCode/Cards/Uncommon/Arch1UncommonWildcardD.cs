namespace TheGeneric.Cards.Uncommon;

// Modeled on Second Wind: exhaust every non-Attack in hand and turn each into Block.
public sealed class Arch1UncommonWildcardD() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, BlockProps.card)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var hand = PileType.Hand.GetPile(Owner);
        foreach (var card in hand.Cards.Where(c => c.Type != CardType.Attack).ToList())
        {
            await CardCmd.Exhaust(ctx, card);
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(2);
    }
}
