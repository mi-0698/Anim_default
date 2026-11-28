using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MitsukiScript.AnimDefault
{
    /// <summary>
    /// Animator Defaults の設定値管理
    /// EditorPrefsで永続化し、各コンポーネントから参照される
    /// </summary>
    public static class AnimatorDefSettings
    {
        private const string Prefix = "MitsukiAnimDef_";

        // ── Write Defaults ──
        private const string Key_DefaultWriteDefaults   = Prefix + "DefaultWriteDefaults";
        private const string Key_AutoApplyWriteDefaults  = Prefix + "AutoApplyWriteDefaults";

        // ── Transition Defaults ──
        private const string Key_DefaultHasExitTime        = Prefix + "DefaultHasExitTime";
        private const string Key_DefaultExitTime           = Prefix + "DefaultExitTime";
        private const string Key_DefaultHasFixedDuration   = Prefix + "DefaultHasFixedDuration";
        private const string Key_DefaultTransitionDuration = Prefix + "DefaultTransitionDuration";
        private const string Key_DefaultTransitionOffset   = Prefix + "DefaultTransitionOffset";
        private const string Key_DefaultInterruptionSource = Prefix + "DefaultInterruptionSource";
        private const string Key_DefaultOrderedInterruption = Prefix + "DefaultOrderedInterruption";
        private const string Key_DefaultCanTransitionToSelf = Prefix + "DefaultCanTransitionToSelf";
        private const string Key_AutoApplyTransition       = Prefix + "AutoApplyTransition";

        // ────────────────────────────────────
        // Write Defaults
        // ────────────────────────────────────
        public static bool DefaultWriteDefaults
        {
            get => EditorPrefs.GetBool(Key_DefaultWriteDefaults, true);
            set => EditorPrefs.SetBool(Key_DefaultWriteDefaults, value);
        }

        public static bool AutoApplyWriteDefaults
        {
            get => EditorPrefs.GetBool(Key_AutoApplyWriteDefaults, false);
            set => EditorPrefs.SetBool(Key_AutoApplyWriteDefaults, value);
        }

        // ────────────────────────────────────
        // Transition Defaults
        // ────────────────────────────────────
        public static bool DefaultHasExitTime
        {
            get => EditorPrefs.GetBool(Key_DefaultHasExitTime, true);
            set => EditorPrefs.SetBool(Key_DefaultHasExitTime, value);
        }

        public static float DefaultExitTime
        {
            get => EditorPrefs.GetFloat(Key_DefaultExitTime, 1.0f);
            set => EditorPrefs.SetFloat(Key_DefaultExitTime, value);
        }

        public static bool DefaultHasFixedDuration
        {
            get => EditorPrefs.GetBool(Key_DefaultHasFixedDuration, true);
            set => EditorPrefs.SetBool(Key_DefaultHasFixedDuration, value);
        }

        public static float DefaultTransitionDuration
        {
            get => EditorPrefs.GetFloat(Key_DefaultTransitionDuration, 0.25f);
            set => EditorPrefs.SetFloat(Key_DefaultTransitionDuration, value);
        }

        public static float DefaultTransitionOffset
        {
            get => EditorPrefs.GetFloat(Key_DefaultTransitionOffset, 0f);
            set => EditorPrefs.SetFloat(Key_DefaultTransitionOffset, value);
        }

        public static TransitionInterruptionSource DefaultInterruptionSource
        {
            get => (TransitionInterruptionSource)EditorPrefs.GetInt(
                Key_DefaultInterruptionSource, (int)TransitionInterruptionSource.None);
            set => EditorPrefs.SetInt(Key_DefaultInterruptionSource, (int)value);
        }

        public static bool DefaultOrderedInterruption
        {
            get => EditorPrefs.GetBool(Key_DefaultOrderedInterruption, true);
            set => EditorPrefs.SetBool(Key_DefaultOrderedInterruption, value);
        }

        public static bool DefaultCanTransitionToSelf
        {
            get => EditorPrefs.GetBool(Key_DefaultCanTransitionToSelf, true);
            set => EditorPrefs.SetBool(Key_DefaultCanTransitionToSelf, value);
        }

        public static bool AutoApplyTransition
        {
            get => EditorPrefs.GetBool(Key_AutoApplyTransition, false);
            set => EditorPrefs.SetBool(Key_AutoApplyTransition, value);
        }

        /// <summary>全設定をUnityデフォルトにリセット</summary>
        public static void ResetAll()
        {
            EditorPrefs.DeleteKey(Key_DefaultWriteDefaults);
            EditorPrefs.DeleteKey(Key_AutoApplyWriteDefaults);
            EditorPrefs.DeleteKey(Key_DefaultHasExitTime);
            EditorPrefs.DeleteKey(Key_DefaultExitTime);
            EditorPrefs.DeleteKey(Key_DefaultHasFixedDuration);
            EditorPrefs.DeleteKey(Key_DefaultTransitionDuration);
            EditorPrefs.DeleteKey(Key_DefaultTransitionOffset);
            EditorPrefs.DeleteKey(Key_DefaultInterruptionSource);
            EditorPrefs.DeleteKey(Key_DefaultOrderedInterruption);
            EditorPrefs.DeleteKey(Key_DefaultCanTransitionToSelf);
            EditorPrefs.DeleteKey(Key_AutoApplyTransition);
        }

        /// <summary>Transitionにプリファレンスのデフォルト設定を一括適用</summary>
        public static void ApplyTransitionDefaults(AnimatorStateTransition transition)
        {
            transition.hasExitTime          = DefaultHasExitTime;
            transition.exitTime             = DefaultExitTime;
            transition.hasFixedDuration     = DefaultHasFixedDuration;
            transition.duration             = DefaultTransitionDuration;
            transition.offset               = DefaultTransitionOffset;
            transition.interruptionSource   = DefaultInterruptionSource;
            transition.orderedInterruption  = DefaultOrderedInterruption;
            transition.canTransitionToSelf  = DefaultCanTransitionToSelf;
        }
    }

    // ════════════════════════════════════════════════════════════
    // Preferences UI  —  Edit > Preferences > Animator Defaults
    // ════════════════════════════════════════════════════════════

    /// <summary>
    /// Preferences ウィンドウに「Animator Defaults」設定ページを追加
    /// </summary>
    public static class AnimatorDefPreferencesProvider
    {
        private const string PreferencesPath = "Preferences/Animator Defaults";

        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new SettingsProvider(PreferencesPath, SettingsScope.User)
            {
                label = "Animator Defaults",
                keywords = new HashSet<string>(new[]
                {
                    "Animator", "Animation", "Write Defaults", "Transition",
                    "State", "Behaviour", "Duration", "Exit Time"
                }),
                guiHandler = DrawPreferencesGUI
            };
        }

        /// <summary>メニューからPreferencesページを直接開く</summary>
        [MenuItem("Tools/Animator Defaults/Open Preferences")]
        public static void OpenPreferences()
        {
            SettingsService.OpenUserPreferences(PreferencesPath);
        }

        // ── GUI描画 ──
        private static void DrawPreferencesGUI(string searchContext)
        {
            float prevLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 240f;

            DrawWriteDefaultsSection();
            DrawTransitionDefaultsSection();
            DrawBulkApplySection();
            DrawResetSection();

            EditorGUIUtility.labelWidth = prevLabelWidth;
        }

        private static void DrawWriteDefaultsSection()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Write Defaults", EditorStyles.boldLabel);

            using (new EditorGUI.IndentLevelScope())
            {
                AnimatorDefSettings.DefaultWriteDefaults = EditorGUILayout.Toggle(
                    new GUIContent("Default Value",
                        "新規State作成時に適用する Write Defaults の値"),
                    AnimatorDefSettings.DefaultWriteDefaults);

                AnimatorDefSettings.AutoApplyWriteDefaults = EditorGUILayout.Toggle(
                    new GUIContent("Auto Apply to New States",
                        "有効にすると、新規State作成時に自動適用します"),
                    AnimatorDefSettings.AutoApplyWriteDefaults);
            }
        }

        private static void DrawTransitionDefaultsSection()
        {
            EditorGUILayout.Space(14);
            EditorGUILayout.LabelField("Transition Defaults", EditorStyles.boldLabel);

            using (new EditorGUI.IndentLevelScope())
            {
                AnimatorDefSettings.AutoApplyTransition = EditorGUILayout.Toggle(
                    new GUIContent("Auto Apply to New Transitions",
                        "有効にすると、新規Transition作成時に自動適用します"),
                    AnimatorDefSettings.AutoApplyTransition);

                EditorGUILayout.Space(6);

                AnimatorDefSettings.DefaultHasExitTime = EditorGUILayout.Toggle(
                    new GUIContent("Has Exit Time"),
                    AnimatorDefSettings.DefaultHasExitTime);

                using (new EditorGUI.DisabledScope(!AnimatorDefSettings.DefaultHasExitTime))
                {
                    AnimatorDefSettings.DefaultExitTime = EditorGUILayout.FloatField(
                        new GUIContent("Exit Time"),
                        AnimatorDefSettings.DefaultExitTime);
                }

                AnimatorDefSettings.DefaultHasFixedDuration = EditorGUILayout.Toggle(
                    new GUIContent("Has Fixed Duration"),
                    AnimatorDefSettings.DefaultHasFixedDuration);

                AnimatorDefSettings.DefaultTransitionDuration = EditorGUILayout.FloatField(
                    new GUIContent("Transition Duration"),
                    AnimatorDefSettings.DefaultTransitionDuration);

                AnimatorDefSettings.DefaultTransitionOffset = EditorGUILayout.FloatField(
                    new GUIContent("Transition Offset"),
                    AnimatorDefSettings.DefaultTransitionOffset);

                AnimatorDefSettings.DefaultInterruptionSource =
                    (TransitionInterruptionSource)EditorGUILayout.EnumPopup(
                        new GUIContent("Interruption Source"),
                        AnimatorDefSettings.DefaultInterruptionSource);

                AnimatorDefSettings.DefaultOrderedInterruption = EditorGUILayout.Toggle(
                    new GUIContent("Ordered Interruption"),
                    AnimatorDefSettings.DefaultOrderedInterruption);

                AnimatorDefSettings.DefaultCanTransitionToSelf = EditorGUILayout.Toggle(
                    new GUIContent("Can Transition To Self"),
                    AnimatorDefSettings.DefaultCanTransitionToSelf);
            }
        }

        private static void DrawBulkApplySection()
        {
            EditorGUILayout.Space(18);
            EditorGUILayout.LabelField("Bulk Apply to Controller", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Project ウィンドウで AnimatorController を選択してからボタンを押してください。",
                MessageType.Info);

            var controller = Selection.activeObject as AnimatorController;

            using (new EditorGUI.DisabledScope(controller == null))
            {
                if (controller != null)
                    EditorGUILayout.LabelField("Selected:", controller.name, EditorStyles.miniLabel);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Apply Write Defaults to All States"))
                    {
                        if (controller != null)
                            BulkApplyWriteDefaults(controller);
                    }

                    if (GUILayout.Button("Apply Defaults to All Transitions"))
                    {
                        if (controller != null)
                            BulkApplyTransitionDefaults(controller);
                    }
                }
            }
        }

        private static void DrawResetSection()
        {
            EditorGUILayout.Space(18);

            if (GUILayout.Button("Reset All to Unity Defaults", GUILayout.Width(220)))
            {
                if (EditorUtility.DisplayDialog(
                        "Reset Confirmation",
                        "すべての設定を Unity デフォルトに戻しますか？",
                        "Reset", "Cancel"))
                {
                    AnimatorDefSettings.ResetAll();
                }
            }
        }

        // ── 一括適用 ──

        private static void BulkApplyWriteDefaults(AnimatorController controller)
        {
            var states = AnimatorControllerUtility.GetAllStates(controller);
            bool value = AnimatorDefSettings.DefaultWriteDefaults;

            if (!EditorUtility.DisplayDialog(
                    "Bulk Apply Write Defaults",
                    $"{controller.name} の全 {states.Count} ステートの\n" +
                    $"Write Defaults を {value} に変更しますか？",
                    "Apply", "Cancel"))
                return;

            Undo.RecordObjects(states.ToArray(), "Bulk Apply Write Defaults");
            foreach (var state in states)
            {
                state.writeDefaultValues = value;
                EditorUtility.SetDirty(state);
            }

            Debug.Log($"[Animator Defaults] {states.Count} states の Write Defaults を {value} に変更しました。");
        }

        private static void BulkApplyTransitionDefaults(AnimatorController controller)
        {
            var transitions = AnimatorControllerUtility.GetAllTransitions(controller);

            if (!EditorUtility.DisplayDialog(
                    "Bulk Apply Transition Defaults",
                    $"{controller.name} の全 {transitions.Count} トランジションに\nデフォルト設定を適用しますか？",
                    "Apply", "Cancel"))
                return;

            Undo.RecordObjects(transitions.ToArray(), "Bulk Apply Transition Defaults");
            foreach (var t in transitions)
            {
                AnimatorDefSettings.ApplyTransitionDefaults(t);
                EditorUtility.SetDirty(t);
            }

            Debug.Log($"[Animator Defaults] {transitions.Count} transitions にデフォルト設定を適用しました。");
        }
    }

    // ════════════════════════════════════════════════════════════
    // AnimatorController 走査ユーティリティ
    // ════════════════════════════════════════════════════════════

    /// <summary>
    /// AnimatorController からすべての State / Transition を再帰的に収集するユーティリティ
    /// </summary>
    public static class AnimatorControllerUtility
    {
        /// <summary>全Stateを再帰的に取得</summary>
        public static List<AnimatorState> GetAllStates(AnimatorController controller)
        {
            var result = new List<AnimatorState>();
            foreach (var layer in controller.layers)
                CollectStates(layer.stateMachine, result);
            return result;
        }

        /// <summary>全Transitionを再帰的に取得</summary>
        public static List<AnimatorStateTransition> GetAllTransitions(AnimatorController controller)
        {
            var result = new List<AnimatorStateTransition>();
            foreach (var layer in controller.layers)
                CollectTransitions(layer.stateMachine, result);
            return result;
        }

        private static void CollectStates(AnimatorStateMachine sm, List<AnimatorState> result)
        {
            if (sm == null) return;
            foreach (var child in sm.states)
                result.Add(child.state);
            foreach (var child in sm.stateMachines)
                CollectStates(child.stateMachine, result);
        }

        private static void CollectTransitions(AnimatorStateMachine sm, List<AnimatorStateTransition> result)
        {
            if (sm == null) return;
            foreach (var child in sm.states)
            {
                if (child.state.transitions != null)
                    result.AddRange(child.state.transitions);
            }
            if (sm.anyStateTransitions != null)
                result.AddRange(sm.anyStateTransitions);
            foreach (var child in sm.stateMachines)
                CollectTransitions(child.stateMachine, result);
        }
    }
}
