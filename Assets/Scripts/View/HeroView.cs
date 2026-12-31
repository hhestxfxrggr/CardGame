using UnityEngine;

public class HeroView : CombatantView
{
   public void Setup(HeroData heroData)
    {
        SetupBase(heroData.Health, heroData.Image);
        SetBaseStat(StatType.Strength, heroData.Strength);
        SetBaseStat(StatType.Agility, heroData.Agility);
        SetBaseStat(StatType.Intelligence, heroData.Intelligence);
        SetBaseStat(StatType.Luck, heroData.Luck);
    }
}
