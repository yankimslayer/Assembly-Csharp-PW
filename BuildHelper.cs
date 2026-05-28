using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class BuildHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_GetOsName_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVersionNumber_Public_Static_Int32_0;

	static BuildHelper()
	{
		Il2CppClassPointerStore<BuildHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BuildHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BuildHelper>.NativeClassPtr);
		NativeMethodInfoPtr_GetOsName_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHelper>.NativeClassPtr, 100677811);
		NativeMethodInfoPtr_GetVersionNumber_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuildHelper>.NativeClassPtr, 100677812);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251512, RefRangeEnd = 251514, XrefRangeStart = 251504, XrefRangeEnd = 251512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetOsName()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOsName_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetVersionNumber()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVersionNumber_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public BuildHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
