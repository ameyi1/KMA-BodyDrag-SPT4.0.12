using System.Reflection;
using EFT.Interactive;
using HarmonyLib;
using UnityEngine;

namespace KMABodyDrag.Utilities
{
    // 4.0.12 port: RagdollClass has no _isPhysicsDone; approximate it by checking that
    // every rigidbody of the ragdoll is asleep or kinematic.
    internal static class RagdollCompat
    {
        public static bool IsPhysicsDone(this RagdollClass ragdoll)
        {
            if (ragdoll == null) return true;
            var spawners = ragdoll.RigidbodySpawner_0;
            if (spawners == null || spawners.Length == 0) return true;
            foreach (var spawner in spawners)
            {
                if (spawner == null) continue;
                var body = spawner.Rigidbody;
                if (body == null || body.isKinematic) continue;
                if (!body.IsSleeping()) return false;
            }
            return true;
        }
    }

    // 4.0.12 port: Corpse.TransformSyncs is a cached property (gstruct138_0 ??= method_20()).
    // The 4.1 GetTransformSync() recomputed on every call, so call method_20() directly to
    // get fresh bone poses (otherwise a dropped corpse snaps back to its first pose).
    internal static class CorpseCompat
    {
        private static readonly MethodInfo Fresh =
            AccessTools.Method(typeof(Corpse), "method_20");

        public static TransformSync[] FreshTransformSyncs(Corpse corpse)
        {
            if (corpse == null) return null;
            if (Fresh != null)
            {
                try
                {
                    return (TransformSync[])Fresh.Invoke(corpse, null);
                }
                catch
                {
                    // fall back to the cached property
                }
            }
            return corpse.TransformSyncs;
        }
    }
}
