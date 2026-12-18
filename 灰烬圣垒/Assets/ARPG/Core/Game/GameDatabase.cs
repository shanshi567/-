using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Game Database")]
    public class GameDatabase : Singleton<GameDatabase>
    {
        public GameData gameData;

        public List<Character> characters => gameData.characters;
        public List<Item> items => gameData.items;
        public List<Skill> skills => gameData.skills;
        public List<Quest> quests => gameData.quests;

        public int GetElementId<T>(T element) where T : ScriptableObject
        {
            if (element is Character)
                return characters.IndexOf(element as Character);
            else if (element is Item)
                return items.IndexOf(element as Item);
            else if (element is Skill)
                return skills.IndexOf(element as Skill);
            else if (element is Quest)
                return quests.IndexOf(element as Quest);

            return -1;
        }

        public T FindElementById<T>(int id) where T : ScriptableObject
        {
            var type = typeof(T);

            if (type == typeof(Character) && !OutOfRangeFor<Character>(id, characters))
                return characters[id] as T;
            else if (type == typeof(Item) && !OutOfRangeFor<Item>(id, items))
                return items[id] as T;
            else if (type == typeof(Skill) && !OutOfRangeFor<Skill>(id, skills))
                return skills[id] as T;
            else if (type == typeof(Quest) && !OutOfRangeFor<Quest>(id, quests))
                return quests[id] as T;

            return default(T);
        }

        protected virtual bool OutOfRangeFor<T>(int index, List<T> list) =>
            index < 0 || index >= list.Count;
    }
}
