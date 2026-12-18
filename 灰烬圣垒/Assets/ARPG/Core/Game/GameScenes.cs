using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Game Scenes")]
    public class GameScenes : Singleton<GameScenes>
    {
        [Header("加载设置")]
        public GameObject loadingScreen;

        public Slider loadingSlider;

        public bool showLoadingScreen;

        [Header("加载设置")]
        public AudioClip loadStartClip;

        public AudioClip loadFinishClip;

        protected (Vector3 position, Quaternion rotation)? m_nextSceneCoordinates;

        public static string NormalizeSceneName(string scene)
        {
            switch (scene)
            {
                case "Title":
                    return "Login";
                case "Tutorial":
                    return "Game";
                default:
                    return scene;
            }
        }

        public virtual void SetNextSceneCoordinates(Vector3 position, Vector3 rotation)
        {
            m_nextSceneCoordinates = new()
            {
                position = position,
                rotation = Quaternion.Euler(rotation)
            };
        }

        public virtual void ClearNextSceneCoordinates() => m_nextSceneCoordinates = null;

        protected virtual void TeleportPlayer()
        {
            if (m_nextSceneCoordinates == null)
                return;

            var position = (Vector3)m_nextSceneCoordinates?.position;
            var rotation = (Quaternion)m_nextSceneCoordinates?.rotation;

            if (Physics.Raycast(position, Vector3.down, out var hit))
                Level.instance.player.Teleport(hit.point + Vector3.up, rotation);
        }

        public virtual void LoadScene(string scene, bool setAsCharacterScene = false)
        {
            scene = NormalizeSceneName(scene);
            GameSave.instance.Save();
            Game.instance.ReloadGameData();
            GameAudio.instance.PlayEffect(loadStartClip);
            Fader.instance.FadeOut(() => StartCoroutine(LoadSceneRoutine(scene, setAsCharacterScene)));
        }

        protected virtual IEnumerator LoadSceneRoutine(string scene, bool setAsCharacterScene)
        {
            var operation = SceneManager.LoadSceneAsync(scene);

            if (operation == null)
            {
                Debug.LogError($"Scene '{scene}' couldn't be loaded. Check the scene name and Build Settings.");
                Fader.instance.FadeIn();
                yield break;
            }

            var shouldShowLoadingScreen = showLoadingScreen && loadingScreen;

            if (shouldShowLoadingScreen)
                loadingScreen.SetActive(true);

            while (!operation.isDone)
            {
                if (shouldShowLoadingScreen && loadingSlider)
                    loadingSlider.value = operation.progress;

                yield return null;
            }

            if (setAsCharacterScene)
                Game.instance.currentCharacter.currentScene = scene;

            TeleportPlayer();
            ClearNextSceneCoordinates();

            if (loadingScreen)
                loadingScreen.SetActive(false);

            Fader.instance.FadeIn();
            GameAudio.instance.PlayEffect(loadFinishClip);
        }
    }
}
