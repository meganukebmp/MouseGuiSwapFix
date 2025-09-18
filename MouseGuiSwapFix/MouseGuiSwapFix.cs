using Vintagestory.API.Client;
using Vintagestory.API.Common;

using Vintagestory.Client.NoObf;
using HarmonyLib;
using System;
using System.Reflection;

namespace ModTemplate
{
    public class MouseGuiSwapFix : ModSystem
    {
        Harmony harmony = new Harmony("vsmouseguifix");
        ICoreClientAPI _capi;

        // Called on client
        public override void StartClientSide(ICoreClientAPI api)
        {
            _capi = api;
            api.Logger.Notification("MouseGuiSwapFix");
            harmony.PatchAll();
        }

        public override void Dispose()
        {
            harmony.UnpatchAll();
        }

    }

    public static class MouseEventPatch
    {
        private static FieldInfo buttonField;
        // Patch MouseEvent constructor
        [HarmonyPatch(typeof(MouseEvent), MethodType.Constructor)]
        [HarmonyPatch(new Type[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(EnumMouseButton), typeof(int) })]
        public static class ConstructorPatch
        {
            static void Postfix(MouseEvent __instance)
            {
                if (buttonField == null)
                {
                    buttonField = typeof(MouseEvent).GetField("<Button>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
                }
            }
        }

        // Create button setter method
        public static void SetButon(MouseEvent instance, EnumMouseButton button)
        {
            buttonField.SetValue(instance, button);
        }

        [HarmonyPatch(typeof(GuiManager), nameof(GuiManager.OnMouseDown))]
        public static class OnMouseDownPatch
        {
            static void Prefix(GuiManager __instance, out EnumMouseButton __state, ref MouseEvent args)
            {
                __state = args.Button;
                switch(args.Button)
                {
                    case EnumMouseButton.Left:
                        SetButon(args, EnumMouseButton.Right);
                        break;
                    case EnumMouseButton.Right:
                        SetButon(args, EnumMouseButton.Left);
                        break;
                    default:
                        break;
                }
            }

            static void Postfix(MouseEvent __instance, EnumMouseButton __state, ref MouseEvent args)
            {
                if (__state != args.Button)
                {
                    SetButon(args, __state);
                }
            }
        }

        [HarmonyPatch(typeof(GuiManager), nameof(GuiManager.OnMouseUp))]
        public static class OnMouseUpPatch
        {
            static void Prefix(GuiManager __instance, out EnumMouseButton __state, ref MouseEvent args)
            {
                __state = args.Button;
                switch (args.Button)
                {
                    case EnumMouseButton.Left:
                        SetButon(args, EnumMouseButton.Right);
                        break;
                    case EnumMouseButton.Right:
                        SetButon(args, EnumMouseButton.Left);
                        break;
                    default:
                        break;
                }
            }

            static void Postfix(MouseEvent __instance, EnumMouseButton __state, ref MouseEvent args)
            {
                if (__state != args.Button)
                {
                    SetButon(args, __state);
                }
            }
        }
    }
}