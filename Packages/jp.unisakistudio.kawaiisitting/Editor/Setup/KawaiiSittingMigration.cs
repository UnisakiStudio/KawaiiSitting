using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using jp.unisakistudio.posingsystem;
using L = jp.unisakistudio.posingsystemeditor.PosingSystemLocalization;
using Avatar = VRC.SDK3.Avatars.Components.VRCAvatarDescriptor;
using Menu = VRC.SDK3.Avatars.ScriptableObjects.VRCExpressionsMenu;
using Parameters = VRC.SDK3.Avatars.ScriptableObjects.VRCExpressionParameters;
using Object = UnityEngine.Object;

namespace jp.unisakistudio.kawaiisittingeditor
{
    // The direct installer in 2.1 wrote into the descriptor and sometimes shared
    // assets. Only reassign references on the selected scene avatar.
    [InitializeOnLoad]
    internal static class KawaiiSittingMigration
    {
        const string Title = "可愛い座りツールの旧設定を取り除く";
        const string Review = "他のツールと併用する旧設定や、変更された設定が見つかりました。自動では取り除けません。アバターの設定を確認してください。";
        const string Controller = "1dff99db8849ff74ba64daea5517470b";
        const string Combined = "b1bcede4572c470439bcb79267489b44";
        const string NormalMenu = "90513d6f21d61bf43acf807437a0e30c";
        const string HeightMenu = "f2037eb39e1479e4faf76c05555e4cda";

        static readonly Dictionary<string, Parameters.ValueType> OldTypes = new Dictionary<string, Parameters.ValueType>
        {
            { "SitShallow", Parameters.ValueType.Float }, { "SitDeep", Parameters.ValueType.Float },
            { "SitSleep", Parameters.ValueType.Float }, { "FootHeight", Parameters.ValueType.Float },
            { "HeadTrackingLock", Parameters.ValueType.Bool }, { "HandTrackingLock", Parameters.ValueType.Bool },
            { "LocomotionLock", Parameters.ValueType.Bool }
        };

        static KawaiiSittingMigration()
        {
            Editor.finishedDefaultHeaderGUI += AvatarHeader;
        }

        static bool Editable(Avatar avatar) =>
            avatar && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorUtility.IsPersistent(avatar)
            && avatar.gameObject.scene.IsValid() && PrefabStageUtility.GetPrefabStage(avatar.gameObject) == null;

        static void AvatarHeader(Editor editor)
        {
            if (!(editor.target is GameObject go) || editor.targets.Length != 1 ||
                !go.TryGetComponent<Avatar>(out var avatar)) return;
            Draw(avatar);
        }

        static string GuidOf(Object item) =>
            item && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(item, out string guid, out long _) ? guid : "";

        static bool OldMenu(Menu menu) => GuidOf(menu) is NormalMenu or HeightMenu;
        static bool Sub(Menu.Control c) => c != null && c.type == Menu.Control.ControlType.SubMenu && c.subMenu;

        sealed class Plan
        {
            internal int Base = -1;
            internal bool Blocked, Root;
            internal readonly HashSet<Menu> Copies = new HashSet<Menu>();
            internal readonly HashSet<string> Names = new HashSet<string>();
            internal bool Found => Blocked || Base >= 0 || Root || Copies.Count != 0;

            internal string Description(Avatar avatar)
            {
                var lines = new List<string>();
                if (Base >= 0) lines.Add("Base  →  Default");
                if (Root || Copies.Count > 0) lines.Add("Expressions Menu  /  " + L.Text("可愛い座りツール"));
                if (Names.Count > 0) lines.Add("Expression Parameters\n" + string.Join(", ", Names.OrderBy(s => s, StringComparer.Ordinal)));
                return L.Format("{0} に旧版の可愛い座りツールの設定が残っています。表示された項目をこのアバターから取り除きます。メニューとパラメーターは必要なものだけコピーし、元のファイルを残します。", avatar.name)
                    + "\n\n" + string.Join("\n", lines);
            }
        }

        static Plan Inspect(Avatar avatar)
        {
            var plan = new Plan();
            var layers = avatar.baseAnimationLayers;
            for (int i = 0; layers != null && i < layers.Length; ++i)
            {
                if (layers[i].type != Avatar.AnimLayerType.Base || !layers[i].animatorController) continue;
                var controller = layers[i].animatorController;
                var guid = GuidOf(controller);
                if (guid == Controller && plan.Base == -1) plan.Base = i;
                else if (guid == Combined || controller.name.Contains("KawaiiSitting_Locomotion")) plan.Blocked = true;
            }

            // Discover every path to a product submenu. Only parents on those paths
            // need copies. A visited set handles shared children and menu cycles.
            var menus = new HashSet<Menu>();
            var parents = new Dictionary<Menu, List<Menu>>();
            var queue = new Queue<Menu>();
            var used = new HashSet<string>();
            bool height = false;
            void Visit(Menu menu)
            {
                if (!menu || !menus.Add(menu) || menu.controls == null) return;
                foreach (var control in menu.controls)
                {
                    if (control == null) continue;
                    if (Sub(control))
                    {
                        var child = control.subMenu;
                        if (OldMenu(child))
                        {
                            if (plan.Copies.Add(menu)) queue.Enqueue(menu);
                            height |= GuidOf(child) == HeightMenu;
                            continue;
                        }
                        if (!parents.TryGetValue(child, out var routes)) parents[child] = routes = new List<Menu>();
                        routes.Add(menu);
                        Visit(child);
                    }
                    if (control.parameter != null) used.Add(control.parameter.name);
                    if (control.subParameters != null)
                        foreach (var p in control.subParameters) if (p != null) used.Add(p.name);
                }
            }
            var root = avatar.expressionsMenu;
            plan.Root = OldMenu(root);
            if (plan.Root) height = GuidOf(root) == HeightMenu;
            else Visit(root);
            if (!plan.Found) return plan; // parameter names by themselves never identify this product
            while (queue.Count > 0)
                if (parents.TryGetValue(queue.Dequeue(), out var routes))
                    foreach (var parent in routes) if (plan.Copies.Add(parent)) queue.Enqueue(parent);

            var parameters = avatar.expressionParameters ? avatar.expressionParameters.parameters : null;
            if (parameters != null)
            {
                foreach (var p in parameters)
                {
                    if (p == null || string.IsNullOrEmpty(p.name)) continue;
                    if (p.name is "SleepTogether" or "RightStationType" or "LeftStationType" or "VirtualLoveType")
                        plan.Blocked = true;
                    if (!OldTypes.TryGetValue(p.name, out var type)) continue;
                    if (p.name == "FootHeight" && !height && (plan.Root || plan.Copies.Count > 0)) continue;
                    if (p.valueType != type || p.defaultValue != 0 || !p.saved || !p.networkSynced ||
                        used.Contains(p.name) || !plan.Names.Add(p.name)) plan.Blocked = true;
                }
            }
            void CheckOtherLayers(Avatar.CustomAnimLayer[] list, int skip)
            {
                for (int i = 0; list != null && i < list.Length; i++)
                {
                    if (i == skip || list[i].isDefault) continue;
                    var other = list[i].animatorController;
                    if (other is AnimatorOverrideController overrides) other = overrides.runtimeAnimatorController;
                    if (other is UnityEditor.Animations.AnimatorController controller &&
                        controller.parameters.Any(p => plan.Names.Contains(p.name))) plan.Blocked = true;
                }
            }
            CheckOtherLayers(layers, plan.Base);
            CheckOtherLayers(avatar.specialAnimationLayers, -1);
            return plan;
        }

        internal static bool Draw(Avatar avatar)
        {
            if (!Editable(avatar)) return false;
            var plan = Inspect(avatar);
            if (!plan.Found) return false;
            if (plan.Blocked) EditorGUILayout.HelpBox(L.Text(Review), MessageType.Warning);
            else if (GUILayout.Button(L.Text(Title), EditorStyles.miniButton))
            {
                Prepare(avatar, Confirm);
                GUIUtility.ExitGUI();
            }
            return true;
        }

        static bool Confirm(string message) => !Application.isBatchMode &&
            EditorUtility.DisplayDialog(L.Text(Title), message, L.Text("旧設定を取り除く"), L.Text("キャンセル"));

        internal static bool Prepare(Avatar avatar) => Prepare(avatar, Confirm);

        internal static bool Prepare(Avatar avatar, Func<string, bool> confirm)
        {
            if (!Editable(avatar)) return false;
            var plan = Inspect(avatar);
            if (!plan.Found) return true;
            if (plan.Blocked)
            {
                if (!Application.isBatchMode) EditorUtility.DisplayDialog(L.Text(Title), L.Text(Review), "OK");
                return false;
            }
            var message = plan.Description(avatar);
            if (!confirm(message) || !Editable(avatar)) return false;
            plan = Inspect(avatar);
            if (!plan.Found || plan.Blocked || message != plan.Description(avatar)) return false;
            Apply(avatar, plan);
            return true;
        }

        static void Apply(Avatar avatar, Plan plan)
        {
            var copies = new Dictionary<Menu, Menu>();
            var root = avatar.expressionsMenu;
            var parameters = avatar.expressionParameters;
            // Build the new, isolated menu graph before touching the descriptor.
            foreach (var source in plan.Copies)
                copies.Add(source, Copy(source, "Menu"));
            foreach (var copy in copies.Values)
            {
                copy.controls.RemoveAll(c => Sub(c) && OldMenu(c.subMenu));
                foreach (var control in copy.controls)
                    if (Sub(control) && copies.TryGetValue(control.subMenu, out var child)) control.subMenu = child;
                EditorUtility.SetDirty(copy);
            }
            foreach (var copy in copies.Values) AssetDatabase.SaveAssetIfDirty(copy);
            if (plan.Names.Count != 0)
            {
                parameters = Copy(parameters, "Parameters");
                parameters.parameters = parameters.parameters.Where(p => p == null || !plan.Names.Contains(p.name)).ToArray();
                EditorUtility.SetDirty(parameters);
                AssetDatabase.SaveAssetIfDirty(parameters);
            }

            Undo.RecordObject(avatar, L.Text(Title));
            if (plan.Base >= 0)
            {
                var layers = avatar.baseAnimationLayers;
                layers[plan.Base].animatorController = null;
                layers[plan.Base].isDefault = true;
                layers[plan.Base].isEnabled = true;
                avatar.baseAnimationLayers = layers;
            }
            if (plan.Root) avatar.expressionsMenu = null;
            else if (root && copies.TryGetValue(root, out var replacement)) avatar.expressionsMenu = replacement;
            avatar.expressionParameters = parameters;
            if (PrefabUtility.IsPartOfPrefabInstance(avatar)) PrefabUtility.RecordPrefabInstancePropertyModifications(avatar);
            EditorUtility.SetDirty(avatar);
            foreach (var tool in avatar.GetComponentsInChildren<PosingSystem>(true)) tool.previousErrorCheckTime = DateTime.MinValue;
        }

        static T Copy<T>(T source, string label) where T : ScriptableObject
        {
            var path = AssetDatabase.GenerateUniqueAssetPath("Assets/KawaiiSitting_" + label + ".asset");
            var copy = Object.Instantiate(source);
            AssetDatabase.CreateAsset(copy, path);
            if (AssetDatabase.GetAssetPath(copy) != path) throw new InvalidOperationException(path);
            return copy;
        }
    }
}
