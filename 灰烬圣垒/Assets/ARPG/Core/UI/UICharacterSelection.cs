using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/UI/UI Character Selection")]
    public class UICharacterSelection : MonoBehaviour
    {
        [Header("设置")]
        public bool selectFirstOnStart = true;

        [Header("角色引用")]
        public UICharacterWindow characterWindow;

        public UICharacterButton characterSlot;

        public UICharacterForm characterForm;

        public GameObject charactersWindow;

        public GameObject characterActions;

        public Transform charactersContainer;

        [Header("按钮引用")]
        public Button newCharacterButton;

        public Button startGameButton;

        public Button deleteCharacterButton;

        [Header("音频引用")]
        public AudioClip selectCharacterAudio;

        public AudioClip deleteCharacterAudio;

        [Space(15)]
        public UnityEvent<CharacterInstance> onCharacterSelected;

        protected CanvasGroup m_charactersWindowGroup;
        protected CanvasGroup m_characterActionsGroup;

        protected int m_currentCharacterId = -1;
        protected bool m_creatingCharacter;

        protected List<UICharacterButton> m_characters = new();

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void InitializeGroups()
        {
            if (!charactersWindow.TryGetComponent(out m_charactersWindowGroup))
                m_charactersWindowGroup = charactersWindow.AddComponent<CanvasGroup>();

            if (!characterActions.TryGetComponent(out m_characterActionsGroup))
                m_characterActionsGroup = characterActions.AddComponent<CanvasGroup>();
        }

        protected virtual void InitializeCallbacks()
        {
            newCharacterButton.onClick.AddListener(ToggleCharacterCreation);
            characterForm.onSubmit.AddListener(ToggleCharacterCreation);
            characterForm.onCancel.AddListener(ToggleCharacterCreation);
            startGameButton.onClick.AddListener(StartGame);

            deleteCharacterButton.onClick.AddListener(() =>
            {
                m_audio.PlayUiEffect(deleteCharacterAudio);
                DeleteSelectedCharacter();
            });

            Game.instance.onCharacterAdded.AddListener(AddCharacter);
            Game.instance.onDataLoaded.AddListener(RefreshList);
            Game.instance.onCharacterDeleted.AddListener(() =>
            {
                var nextToSelect = m_currentCharacterId - 1;
                m_currentCharacterId = -1;
                RefreshList();

                if (nextToSelect >= 0)
                    SelectCharacter(nextToSelect);
            });
        }

        public virtual void ToggleCharacterCreation()
        {
            m_creatingCharacter = !m_creatingCharacter;
            m_charactersWindowGroup.alpha = m_characterActionsGroup.alpha = m_creatingCharacter ? 0.5f : 1;
            m_charactersWindowGroup.blocksRaycasts = m_characterActionsGroup.blocksRaycasts = !m_creatingCharacter;
            characterForm.gameObject.SetActive(m_creatingCharacter);
        }

        public virtual void StartGame()
        {
            characterActions.SetActive(false);
            Game.instance.StartGame(m_currentCharacterId);
        }

        public virtual void AddCharacter(int characterId)
        {
            m_currentCharacterId = -1;
            RefreshList();
            SelectCharacter(characterId);
        }

        public virtual void DeleteSelectedCharacter()
        {
            if (m_currentCharacterId < 0 || m_currentCharacterId >= m_characters.Count)
                return;

            characterWindow.gameObject.SetActive(false);
            characterActions.gameObject.SetActive(false);
            Game.instance.DeleteCharacter(m_currentCharacterId);
        }

        public virtual void SelectCharacter(int characterId)
        {
            if (characterId < 0 || characterId >= m_characters.Count)
                return;

            if (m_currentCharacterId >= 0 && m_currentCharacterId < m_characters.Count)
                m_characters[m_currentCharacterId]?.SetSelected(false);

            m_currentCharacterId = characterId;
            m_characters[m_currentCharacterId].SetSelected(true);
            characterWindow.gameObject.SetActive(true);
            characterActions.gameObject.SetActive(true);
            characterWindow.UpdateTexts(m_characters[characterId].character);
            onCharacterSelected.Invoke(m_characters[characterId].character);
        }

        public virtual void SelectFirstCharacter()
        {
            if (m_characters.Count > 0)
                SelectCharacter(0);
        }

        public virtual void RefreshList()
        {
            var characters = Game.instance.characters;

            foreach (var character in m_characters)
            {
                character.gameObject.SetActive(false);
            }

            for (int i = 0; i < characters.Count; i++)
            {
                if (m_characters.Count < i + 1)
                {
                    var index = i;

                    m_characters.Add(Instantiate(characterSlot, charactersContainer));
                    m_characters[i].onSelect.AddListener((character) =>
                    {
                        m_audio.PlayUiEffect(selectCharacterAudio);
                        SelectCharacter(index);
                    });
                }

                m_characters[i].SetCharacter(characters[i]);
                m_characters[i].gameObject.SetActive(true);
                m_characters[i].SetSelected(i == m_currentCharacterId);
            }
        }

        protected virtual void Start()
        {
            Game.instance.ReloadGameData();
            InitializeGroups();
            InitializeCallbacks();
            RefreshList();

            if (selectFirstOnStart)
                SelectFirstCharacter();
        }
    }
}
