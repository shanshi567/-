    using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Game")]
    public class Game : Singleton<Game>
    {
        [Header("游戏设置")]
        public int baseExperience = 1973;
        public int experiencePerLevel = 179;
        public int baseEnemyDefeatExperience = 679;
        public int levelUpPoints = 5;

        [Header("战斗设置")]
        public float criticalMultiplier = 1.25f;

        public int maxAttackSpeed = 1000;

        public float maxBlockChance = 0.75f;

        public int maxBlockSpeed = 1000;

        public float maxStunChance = 0.75f;

        public int maxStunSpeed = 1000;

        [Header("物品属性设置")]
        public float maxAttributeChance = 0.8f;
        public float minAttributeChance = 0.1f;
        public int pricePerAttribute = 500;

        [Header("可拾取物预制体")]
        public CollectibleItem collectibleItemPrefab;
        public CollectibleMoney collectibleMoneyPrefab;

        [Space(15)]
        public UnityEvent<int> onCharacterAdded;
        public UnityEvent onCharacterDeleted;
        public UnityEvent onDataLoaded;

        protected GameStash m_stash;
        protected bool m_gameLoaded;
        protected int m_currentCharacterId = -1;

        public List<CharacterInstance> characters { get; protected set; } = new List<CharacterInstance>();

        public CharacterInstance currentCharacter
        {
            get
            {
                LoadGameData();

                if (m_currentCharacterId < 0 ||
                    m_currentCharacterId >= characters.Count)
                {
                    if (characters.Count == 0)
                        CreateCharacter("PLAYERTWO", 0);

                    m_currentCharacterId = 0;
                }

                return characters[m_currentCharacterId];
            }
        }

        public QuestsManager quests => currentCharacter.quests.manager;

        public GameStash stash
        {
            get
            {
                if (!m_stash)
                    m_stash = GetComponent<GameStash>();

                return m_stash;
            }
        }

        public virtual void StartGame(int index)
        {
            if (characters.Count == 0) return;

            m_currentCharacterId = index;

            if (currentCharacter.currentScene != null)
                GameScenes.instance.LoadScene(currentCharacter.currentScene);
        }

        public virtual void ExitGame()
        {
#if UNITY_EDITOR
            Fader.instance.FadeOut(() =>
                UnityEditor.EditorApplication.isPlaying = false);
#elif UNITY_STANDALONE
            Fader.instance.FadeOut(() => Application.Quit());
#endif
        }

        public virtual void CreateCharacter(string name, int classId)
        {
            var characterType = GameDatabase.instance.FindElementById<Character>(classId);
            var character = new CharacterInstance(characterType, name);
            characters.Add(character);
            m_currentCharacterId = characters.Count - 1;
            onCharacterAdded?.Invoke(m_currentCharacterId);
        }

        public virtual void DeleteCharacter(int characterId)
        {
            if (characterId < 0 || characterId >= characters.Count)
                return;

            characters.RemoveAt(characterId);
            onCharacterDeleted?.Invoke();
        }

        public virtual void LoadGameData()
        {
            if (m_gameLoaded) return;

            var data = GameSave.instance.Load();

            m_gameLoaded = true;

            if (data == null) return;

            characters = data.characters.Select(c =>
                CharacterInstance.CreateFromSerializer(c)).ToList();

            stash.LoadData(data.stashes);
            onDataLoaded?.Invoke();
        }

        public virtual void ReloadGameData()
        {
            m_gameLoaded = false;
            LoadGameData();
        }

        protected override void Initialize()
        {
            LoadGameData();
            DontDestroyOnLoad(gameObject);
        }

        protected virtual void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                GameSave.instance.Save();
        }

        protected virtual void OnApplicationQuit() => GameSave.instance.Save();
    }
}
