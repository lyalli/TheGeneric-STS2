namespace TheGeneric.Cards;

[Pool(typeof(TheGenericCardPool))]
public abstract class TheGenericCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target, true, true)
{
    // Friendly cost setter used by OnUpgrade overrides (e.g. `Cost = 0;`).
    protected int Cost
    {
        get => EnergyCost.GetResolved();
        set => EnergyCost.SetCustomBaseCost(value);
    }

    public override string? CustomPortraitPath => Type switch
    {
        CardType.Attack => "res://TheGeneric/images/cards/attack.png",
        CardType.Power => "res://TheGeneric/images/cards/power.png",
        _ => "res://TheGeneric/images/cards/skill.png"
    };
}
