using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Game Data", menuName = "PLAYER TWO/ARPG Project/Game/Game Data")]
    public class GameData : ScriptableObject
    {
        public List<Character> characters;

        public List<Item> items;

        public List<Skill> skills;

        public List<Quest> quests;
    }
}
