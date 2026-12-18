using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    public class GameTags : MonoBehaviour
    {
        public static string Untagged = "Untagged";
        public static string Player = "Entity/Player";
        public static string Enemy = "Entity/Enemy";
        public static string Summoned = "Entity/Summoned";
        public static string Interactive = "Interactive";
        public static string Destructible = "Destructible";
        public static string Collectible = "Collectible";

        public static bool IsTarget(GameObject gameObject) =>
            gameObject && (gameObject.CompareTag(Enemy) || gameObject.CompareTag(Destructible));

        public static bool IsInteractive(GameObject gameObject) =>
            gameObject && (gameObject.CompareTag(Interactive) || gameObject.CompareTag(Collectible));

        public static bool InTagList(Collider collider, List<string> list) =>
            InTagList(collider.gameObject, list);

        public static bool InTagList(GameObject gameObject, List<string> list) =>
            list != null && list.Contains(gameObject.tag);

        public static bool IsEntity(GameObject gameObject) =>
            gameObject && (gameObject.CompareTag(Player) ||
            gameObject.CompareTag(Enemy) || gameObject.CompareTag(Summoned));
    }
}
