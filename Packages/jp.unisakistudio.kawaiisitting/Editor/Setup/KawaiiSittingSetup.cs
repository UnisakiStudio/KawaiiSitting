using jp.unisakistudio.posingsystemeditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using VRC.SDK3.Avatars.Components;

namespace jp.unisakistudio.kawaiisittingeditor
{
    public static class KawaiiSittingSetup
    {
        [MenuItem("GameObject/ゆにさきスタジオ/可愛い座りツール追加（女）", false, 23)]
        public static void Add0() => Add("可愛い座り[女]");

        [MenuItem("GameObject/ゆにさきスタジオ/可愛い座りツール追加（男）", false, 24)]
        public static void Add1() => Add("可愛い座り[男]");

        static void Add(string name)
        {
            if (!CanAdd()) return;
            var avatar = Selection.activeGameObject.GetComponent<VRCAvatarDescriptor>();
            if (KawaiiSittingMigration.Prepare(avatar) && avatar && Selection.activeGameObject == avatar.gameObject)
                PosingSystemMenuItems.AddPrefab(name);
        }

        [MenuItem("GameObject/ゆにさきスタジオ/可愛い座りツール追加（女）", true)]
        [MenuItem("GameObject/ゆにさきスタジオ/可愛い座りツール追加（男）", true)]
        private static bool CanAdd()
        {
            var target = Selection.activeGameObject;
            return target && !EditorUtility.IsPersistent(target) &&
                PrefabStageUtility.GetPrefabStage(target) == null &&
                target.GetComponent<VRCAvatarDescriptor>() != null;
        }
    }
}
