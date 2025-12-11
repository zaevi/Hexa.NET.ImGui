namespace Hexa.NET.ImGuiNodeEditor
{
    using HexaGen.Runtime;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using System.Numerics;

    public static class ImGuiNodeEditorConfig
    {
        public static bool AotStaticLink;
    }

    public static partial class ImGuiNodeEditor
    {
        static ImGuiNodeEditor()
        {
            if (ImGuiNodeEditorConfig.AotStaticLink)
            {
                InitApi(new NativeLibraryContext(Process.GetCurrentProcess().MainModule!.BaseAddress));
            }
            else
            {
                InitApi(new NativeLibraryContext(LibraryLoader.LoadLibrary(GetLibraryName, null)));
            }

            // Add SetImGuiContext binding
            funcTable.Resize(116);
            funcTable.Load(107, "SetImGuiContext");
            funcTable.Load(108, "NodeHasAnyLinks");
            funcTable.Load(109, "NodeBreakLinks");
            funcTable.Load(110, "PushStyleFloat");
            funcTable.Load(111, "PushStyleVec2");
            funcTable.Load(112, "SetCanvasOrigin");
            funcTable.Load(113, "SetCanvasScale");
            funcTable.Load(114, "GetCanvasOrigin");
            funcTable.Load(115, "GetCanvasScale");
        }

        public static string GetLibraryName()
        {
            return "cimguinodeeditor";
        }
    }

    public unsafe partial class ImGuiNodeEditor
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void SetImGuiContextNative(ImGuiContext* ctx)
        {
#if NET5_0_OR_GREATER
            ((delegate* unmanaged[Cdecl]<ImGuiContext*, void>)funcTable[107])(ctx);
#else
            ((delegate* unmanaged[Cdecl]<nint, void>)funcTable[107])((nint)ctx);
#endif
        }

        public static void SetImGuiContext(ImGuiContext* ctx)
        {
            SetImGuiContextNative(ctx);
        }

        public static void SetImGuiContext(ref ImGuiContext ctx)
        {
            fixed (ImGuiContext* pctx = &ctx)
            {
                SetImGuiContextNative((ImGuiContext*)pctx);
            }
        }

        public static void SetImGuiContext(ImGuiContextPtr ctx)
        {
            SetImGuiContextNative(ctx);
        }

        // NodeHasAnyLinks
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool NodeHasAnyLinksNative(NodeId nodeId)
        {
#if NET5_0_OR_GREATER
            return ((delegate* unmanaged[Cdecl]<NodeId, bool>)funcTable[108])(nodeId);
#else
            return ((delegate* unmanaged[Cdecl]<NodeId, bool>)funcTable[108])(nodeId);
#endif
        }

        public static bool NodeHasAnyLinks(NodeId nodeId)
        {
            return NodeHasAnyLinksNative(nodeId);
        }

        // NodeBreakLinks
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int NodeBreakLinksNative(NodeId nodeId)
        {
#if NET5_0_OR_GREATER
            return ((delegate* unmanaged[Cdecl]<NodeId, int>)funcTable[109])(nodeId);
#else
            return ((delegate* unmanaged[Cdecl]<NodeId, int>)funcTable[109])(nodeId);
#endif
        }

        public static int NodeBreakLinks(NodeId nodeId)
        {
            return NodeBreakLinksNative(nodeId);
        }

        // PushStyleFloat
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void PushStyleFloatNative(StyleVar varIndex, float value)
        {
#if NET5_0_OR_GREATER
            ((delegate* unmanaged[Cdecl]<StyleVar, float, void>)funcTable[110])(varIndex, value);
#else
            ((delegate* unmanaged[Cdecl]<StyleVar, float, void>)funcTable[110])(varIndex, value);
#endif
        }

        public static void PushStyleFloat(StyleVar varIndex, float value)
        {
            PushStyleFloatNative(varIndex, value);
        }

        // PushStyleVec2
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void PushStyleVec2Native(StyleVar varIndex, Vector2 value)
        {
#if NET5_0_OR_GREATER
            ((delegate* unmanaged[Cdecl]<StyleVar, Vector2, void>)funcTable[111])(varIndex, value);
#else
            ((delegate* unmanaged[Cdecl]<StyleVar, Vector2, void>)funcTable[111])(varIndex, value);
#endif
        }

        public static void PushStyleVec2(StyleVar varIndex, Vector2 value)
        {
            PushStyleVec2Native(varIndex, value);
        }

        // SetCanvasOrigin
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void SetCanvasOriginNative(Vector2* origin)
        {
#if NET5_0_OR_GREATER
            ((delegate* unmanaged[Cdecl]<Vector2*, void>)funcTable[112])(origin);
#else
            ((delegate* unmanaged[Cdecl]<nint, void>)funcTable[112])((nint)origin);
#endif
        }

        public static void SetCanvasOrigin(Vector2* origin)
        {
            SetCanvasOriginNative(origin);
        }

        public static void SetCanvasOrigin(ref Vector2 origin)
        {
            fixed (Vector2* porigin = &origin)
            {
                SetCanvasOriginNative((Vector2*)porigin);
            }
        }

        // SetCanvasScale
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void SetCanvasScaleNative(float scale)
        {
#if NET5_0_OR_GREATER
            ((delegate* unmanaged[Cdecl]<float, void>)funcTable[113])(scale);
#else
            ((delegate* unmanaged[Cdecl]<float, void>)funcTable[113])(scale);
#endif
        }

        public static void SetCanvasScale(float scale)
        {
            SetCanvasScaleNative(scale);
        }

        // GetCanvasOrigin
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector2 GetCanvasOriginNative()
        {
#if NET5_0_OR_GREATER
            return ((delegate* unmanaged[Cdecl]<Vector2>)funcTable[114])();
#else
            return ((delegate* unmanaged[Cdecl]<Vector2>)funcTable[114])();
#endif
        }

        public static Vector2 GetCanvasOrigin()
        {
            var ret = GetCanvasOriginNative();
            return ret;
        }

        // GetCanvasScale
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static float GetCanvasScaleNative()
        {
#if NET5_0_OR_GREATER
            return ((delegate* unmanaged[Cdecl]<float>)funcTable[115])();
#else
            return ((delegate* unmanaged[Cdecl]<float>)funcTable[115])();
#endif
        }

        public static float GetCanvasScale()
        {
            return GetCanvasScaleNative();
        }
    }

}