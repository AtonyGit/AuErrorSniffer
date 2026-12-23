using AmongUs.GameOptions;
using HarmonyLib;
using UnityEngine;

namespace AuErrorSniffer.Patches;

[HarmonyPatch(typeof(HudManager))]
public static class HudManagerPatches
{
    [HarmonyPatch(nameof(HudManager.Start))]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Last)]
    public static bool StartPrefix(HudManager __instance)
    {
        Info("Setting up Touch Type");
        __instance.DelayedInitTouchType();
        Info("Setting up Map Button");
        __instance.MapButton.OnClick.AddListener((Action)(() =>
        {
            __instance.ToggleMapVisible(GameManager.Instance.GetMapOptions());
        }));
        return false;
    }
    
    [HarmonyPatch(nameof(HudManager.Update))]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Last)]
    public static bool UpdatePrefix(HudManager __instance)
    {
        if (__instance.consoleUIRoot.transform.localPosition.x != __instance.consoleUIHorizontalShift)
        {
            Vector3 localPosition = __instance.consoleUIRoot.transform.localPosition;
            localPosition.x = __instance.consoleUIHorizontalShift;
            __instance.consoleUIRoot.transform.localPosition = localPosition;
        }
        if (__instance.joystickR != null && LobbyBehaviour.Instance != null)
        {
            __instance.joystickR.ToggleVisuals(false);
        }
        __instance.taskDirtyTimer += Time.deltaTime;
        if (__instance.taskDirtyTimer > 0.25f)
        {
            float num = __instance.taskDirtyTimer;
            __instance.taskDirtyTimer = 0f;
            if (!PlayerControl.LocalPlayer)
            {
                __instance.TaskPanel.SetTaskText(string.Empty);
                return false;
            }
            NetworkedPlayerInfo data = PlayerControl.LocalPlayer.Data;
            if (data == null)
            {
                return false;
            }
            bool flag = data.Role != null && data.Role.IsImpostor;
            __instance.tasksString.Clear();
            if (PlayerControl.LocalPlayer.myTasks == null || PlayerControl.LocalPlayer.myTasks.Count == 0)
            {
                __instance.tasksString.Append("None");
            }
            else
            {
                for (int i = 0; i < PlayerControl.LocalPlayer.myTasks.Count; i++)
                {
                    PlayerTask playerTask = PlayerControl.LocalPlayer.myTasks[i];
                    if (playerTask)
                    {
                        if (playerTask.TaskType == TaskTypes.FixComms && !flag)
                        {
                            __instance.tasksString.Clear();
                            playerTask.AppendTaskText(__instance.tasksString);
                            break;
                        }
                        playerTask.AppendTaskText(__instance.tasksString);
                    }
                }
                if (data.Role != null)
                {
                    data.Role.AppendTaskHint(__instance.tasksString);
                }
                if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek && ShipStatus.Instance.HideCountdown > 0f)
                {
                    ShipStatus.Instance.HideCountdown -= num;
                    __instance.tasksString.Append("\n\n" + (int)ShipStatus.Instance.HideCountdown);
                }
                __instance.tasksString.TrimEnd();
            }
            __instance.TaskPanel.SetTaskText(__instance.tasksString.ToString());
        }
        return false;
    }
}
