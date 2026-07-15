namespace TheGeneric.Cards.Rare;

public sealed class ComplexRareSkill() : TheGenericCard(
    1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Core];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var strength = Owner.Creature.GetPower<StrengthPower>();
        if (strength != null && strength.Amount > 0)
        {
            await PowerCmd.Apply<StrengthPower>(ctx, Owner.Creature, strength.Amount, Owner.Creature, this);
        }
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 0;
    }
}
