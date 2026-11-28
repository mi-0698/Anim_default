using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MitsukiScript.AnimDefault
{
    /// <summary>
    /// 新規作成された AnimatorState / AnimatorStateTransition を検出し、
    /// プリファレンスのデフォルト値を自動適用するバックグラウンドモニター。
    ///
    /// EditorApplication.update で定期的にポーリングし、
    /// 選択中の AnimatorController に対して新規要素を検知する。
    /// </summary>
    [InitializeOnLoad]
    public static class AnimatorDefaultApplier
    {
        // 既知のState/TransitionをInstanceIDで追跡
        private static readonly Dictionary<int, HashSet<int>> _knownStateIds      = new Dictionary<int, HashSet<int>>();
        private static readonly Dictionary<int, HashSet<int>> _knownTransitionIds = new Dictionary<int, HashSet<int>>();

        private static double _lastCheckTime;
        private const double CheckIntervalSeconds = 0.5;

        // 前回監視対象だったControllerのInstanceID (変更検知用)
        private static int _lastControllerId;

        static AnimatorDefaultApplier()
        {
            EditorApplication.update += OnUpdate;
        }

        private static void OnUpdate()
        {
            // 両方無効なら何もしない
            if (!AnimatorDefSettings.AutoApplyWriteDefaults && !AnimatorDefSettings.AutoApplyTransition)
                return;

            // 負荷軽減のためインターバル制御
            if (EditorApplication.timeSinceStartup - _lastCheckTime < CheckIntervalSeconds)
                return;
            _lastCheckTime = EditorApplication.timeSinceStartup;

            var controller = GetActiveAnimatorController();
            if (controller == null) return;

            int controllerId = controller.GetInstanceID();

            // Controllerが切り替わったら追跡をリセット
            if (controllerId != _lastControllerId)
            {
                _lastControllerId = controllerId;
                // 初回スキャンでは既存要素を記録するのみ（適用はしない）
                InitializeTracking(controller, controllerId);
                return;
            }

            DetectAndApplyDefaults(controller, controllerId);
        }

        /// <summary>
        /// 現在アクティブな AnimatorController を取得。
        /// Selection から AnimatorController / AnimatorState / AnimatorStateTransition を検出。
        /// </summary>
        private static AnimatorController GetActiveAnimatorController()
        {
            // AnimatorController を直接選択
            if (Selection.activeObject is AnimatorController ac)
                return ac;

            // AnimatorState が選択されている → 親Controllerを取得
            if (Selection.activeObject is AnimatorState state)
            {
                string path = AssetDatabase.GetAssetPath(state);
                if (!string.IsNullOrEmpty(path))
                    return AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            }

            // AnimatorStateTransition が選択されている
            if (Selection.activeObject is AnimatorStateTransition transition)
            {
                string path = AssetDatabase.GetAssetPath(transition);
                if (!string.IsNullOrEmpty(path))
                    return AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            }

            // AnimatorStateMachine が選択されている
            if (Selection.activeObject is AnimatorStateMachine sm)
            {
                string path = AssetDatabase.GetAssetPath(sm);
                if (!string.IsNullOrEmpty(path))
                    return AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            }

            return null;
        }

        /// <summary>初回スキャン: 既存要素をすべて記録</summary>
        private static void InitializeTracking(AnimatorController controller, int controllerId)
        {
            var stateIds = new HashSet<int>();
            var transitionIds = new HashSet<int>();

            var allStates = AnimatorControllerUtility.GetAllStates(controller);
            foreach (var s in allStates)
                stateIds.Add(s.GetInstanceID());

            var allTransitions = AnimatorControllerUtility.GetAllTransitions(controller);
            foreach (var t in allTransitions)
                transitionIds.Add(t.GetInstanceID());

            _knownStateIds[controllerId]      = stateIds;
            _knownTransitionIds[controllerId] = transitionIds;
        }

        /// <summary>新規要素を検出してデフォルト値を適用</summary>
        private static void DetectAndApplyDefaults(AnimatorController controller, int controllerId)
        {
            // 追跡データがなければ初期化
            if (!_knownStateIds.ContainsKey(controllerId))
            {
                InitializeTracking(controller, controllerId);
                return;
            }

            // ── States ──
            if (AnimatorDefSettings.AutoApplyWriteDefaults)
            {
                var currentStates = AnimatorControllerUtility.GetAllStates(controller);
                var knownStates   = _knownStateIds[controllerId];
                bool defaultWD    = AnimatorDefSettings.DefaultWriteDefaults;

                foreach (var state in currentStates)
                {
                    int id = state.GetInstanceID();
                    if (!knownStates.Contains(id))
                    {
                        knownStates.Add(id);
                        state.writeDefaultValues = defaultWD;
                        EditorUtility.SetDirty(state);
                    }
                }

                // 削除されたStateのIDをクリーンアップ
                var currentIds = new HashSet<int>(currentStates.Select(s => s.GetInstanceID()));
                knownStates.IntersectWith(currentIds);
            }

            // ── Transitions ──
            if (AnimatorDefSettings.AutoApplyTransition)
            {
                var currentTransitions = AnimatorControllerUtility.GetAllTransitions(controller);
                var knownTransitions   = _knownTransitionIds[controllerId];

                foreach (var transition in currentTransitions)
                {
                    int id = transition.GetInstanceID();
                    if (!knownTransitions.Contains(id))
                    {
                        knownTransitions.Add(id);
                        AnimatorDefSettings.ApplyTransitionDefaults(transition);
                        EditorUtility.SetDirty(transition);
                    }
                }

                // 削除されたTransitionのIDをクリーンアップ
                var currentIds = new HashSet<int>(currentTransitions.Select(t => t.GetInstanceID()));
                knownTransitions.IntersectWith(currentIds);
            }
        }
    }
}
