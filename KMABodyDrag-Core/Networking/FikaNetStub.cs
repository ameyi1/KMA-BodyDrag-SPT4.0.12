using System;
using EFT;
using UnityEngine;

namespace KMABodyDrag.Networking
{
    // 4.0.12 solo build: Fika is not available for this SPT version; this stub mirrors the
    // signatures of KMABodyDrag.Fika's FikaNet so the rest of the mod compiles unchanged.
    // FikaBridge.Present is false without Fika, so none of these are called.
    internal static class FikaNet
    {
        public static void Init(
            Action<object> logError,
            Action<GameWorld, string> onRaidStarted,
            Action<string> onRaidEnded,
            Action<Player> afterPlayerPose,
            Action<string, string, bool, string> onDragState,
            Action<string, float> onDragHeading,
            Action<string, string, Vector3, TransformSync[]> onRest)
        {
        }

        public static bool IsServer() => true;
        public static bool IsHeadless() => false;
        public static void SendDragState(string corpseId, string draggerId, bool active, string declarerId) { }
        public static void SendDragHeading(string draggerId, float yaw) { }
        public static void SendRest(string corpseId, string declarerId, Vector3 root, TransformSync[] bones) { }
    }
}
