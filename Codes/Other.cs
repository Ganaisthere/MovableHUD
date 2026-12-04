using BepInEx.Bootstrap;
using HarmonyLib;
using MTM101BaldAPI.AssetTools;
using System;
using UnityEngine;

namespace MovableHUD
{
    public static class Other
    {
        public static T ReflectionGetVariableAs<T>(this object obj, string name)
        {
            return (T)AccessTools.Field(obj.GetType(), name).GetValue(obj);
        }

        public static T ReflectionGetVariableAs<T>(this object obj, Type type, string name)
        {
            return (T)AccessTools.Field(type, name).GetValue(obj);
        }

        public static bool TryFind(this Transform transform0, string n, out Transform transform1)
        {
            bool success = false;
            transform1 = transform0.Find(n);
            if (transform1 != null)
            {
                success = true;
            }
            return success;
        }

        public static bool TryGetNPC<T>(this EnvironmentController ec, out T? c) where T : NPC
        {
            c = null;
            foreach (NPC npc in ec.Npcs)
            {
                if (npc.TryGetComponent(out T component))
                {
                    c = component;
                    return true;
                }
            }
            return false;
        }

        public static bool AnykeyDown()
        {
            return Input.anyKeyDown || Singleton<InputManager>.Instance.GetDigitalInput("MouseSubmit", onDown: true) || Singleton<InputManager>.Instance.GetDigitalInput("Pause", onDown: true) || Singleton<InputManager>.Instance.AnyButton(onDown: true);
        }

        public static string GLT(string key)
        {
            return Singleton<LocalizationManager>.Instance.GetLocalizedText(key);
        }

        public static bool TryGet<T>(this AssetManager assetMan, string key, out T item)
        {
            item = assetMan.Get<T>(key);
            if (item == null)
            {
                return false;
            }
            return true;
        }

        public static bool CLC(string i)
        {
            return Chainloader.PluginInfos.ContainsKey(i);
        }
    }
}
