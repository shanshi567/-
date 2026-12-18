using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public partial class EntityStatsManager
    {
        protected virtual MinMax CalculateDamage()
        {
            var weaponDamage = GetItemsDamage();

            return new MinMax
            {
                min = (strength / 8) + weaponDamage.min + m_additionalAttributes.damage,
                max = (strength / 4) + weaponDamage.max + m_additionalAttributes.damage
            };
        }

        protected virtual MinMax CalculateMagicDamage()
        {
            return new MinMax
            {
                min = energy / 4,
                max = energy / 2
            };
        }

        protected virtual int CalculateNextLevelExperience()
        {
            return Game.instance.baseExperience + (Game.instance.experiencePerLevel * (level - 1));
        }

        protected virtual int CalculateMaxHealth()
        {
            return (int)((level * 10 + vitality * 2 + m_additionalAttributes.health) * m_additionalAttributes.healthMultiplier);
        }

        protected virtual int CalculateMaxMana()
        {
            return (int)((level * 5 + energy * 2 + m_additionalAttributes.mana) * m_additionalAttributes.manaMultiplier);
        }

        protected virtual int CalculateAttackSpeed()
        {
            return Mathf.Min((dexterity + GetItemsAttackSpeed()) / 10 + m_additionalAttributes.attackSpeed, Game.instance.maxAttackSpeed);
        }

        protected virtual float CalculateCriticalChance()
        {
            return (dexterity / 10 + 20) / 100f * m_additionalAttributes.criticalChanceMultiplier;
        }

        protected virtual int CalculateDefense()
        {
            return (int)(((dexterity / 4) + GetItemsDefense() + m_additionalAttributes.defense) * m_additionalAttributes.defenseMultiplier);
        }

        protected virtual float CalculateChanceToBlock()
        {
            return Mathf.Min((dexterity / 20 + 5 + level) / 100f * GetItemsChanceToBlock(), Game.instance.maxBlockChance);
        }

        protected virtual int CalculateBlockSpeed()
        {
            return Mathf.Min(dexterity / 5 + 100 + level * 10, Game.instance.maxBlockSpeed);
        }

        protected virtual float CalculateStunChance()
        {
            return Mathf.Min((strength / 10 + level) / 100f, Game.instance.maxStunChance);
        }

        protected virtual int CalculateStunSpeed()
        {
            return Mathf.Min(dexterity / 2 + 100 + level * 20, Game.instance.maxStunSpeed);
        }
    }
}
