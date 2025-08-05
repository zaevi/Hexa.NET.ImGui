namespace Hexa.NET.ImGuiNodeEditor
{
    using HexaGen.Runtime;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;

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
            funcTable.Resize(108);
            funcTable.Load(107, "SetImGuiContext");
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
    }
}