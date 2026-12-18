using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using System.Linq;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/UI/UI Character Form")]
    public class UICharacterForm : MonoBehaviour
    {
        public InputField characterName;

        public Dropdown characterClass;

        public Button createButton;
        public UnityEvent onSubmit;
        public UnityEvent onCancel;

        [Header("音频设置")]
        public AudioClip showFormClip;

        public AudioClip cancelFormClip;

        public AudioClip submitFormClip;

        protected string[] m_characterNames;

        protected GameAudio m_audio => GameAudio.instance;

        public virtual void Cancel()
        {
            m_audio.PlayUiEffect(cancelFormClip);
            onCancel.Invoke();
        }

        protected virtual void HandleSubmit()
        {
            if (!ValidName(characterName.text))
                return;

            Game.instance.CreateCharacter(characterName.text, characterClass.value);
            m_audio.PlayUiEffect(submitFormClip);
            onSubmit.Invoke();
        }

        protected virtual bool ValidName(string name) =>
            name.Length > 0 && !m_characterNames.Contains(name);

        protected IEnumerator SelectInputField()
        {
            yield return null;

            characterName.ActivateInputField();
            characterName.Select();
        }

        protected virtual void Start()
        {
            createButton.onClick.AddListener(HandleSubmit);
            characterName.onValueChanged.AddListener((value) =>
                createButton.interactable = ValidName(value));
        }

#if UNITY_STANDALONE || UNITY_WEBGL
        protected virtual void Update()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
                HandleSubmit();
            else if (Keyboard.current.escapeKey.wasPressedThisFrame)
                Cancel();
        }
#endif

        protected virtual void OnEnable()
        {
            var classes = GameDatabase.instance.characters.Select(c => c.name);

            m_characterNames = Game.instance.characters.Select(c => c.name).ToArray();
            characterClass.ClearOptions();
            characterClass.AddOptions(classes.ToList());
            characterName.text = "";
            createButton.interactable = false;
            StartCoroutine(SelectInputField());
            m_audio.PlayUiEffect(showFormClip);
        }
    }
}
