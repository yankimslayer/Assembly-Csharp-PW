using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class TMP_StringHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_AddZeroWidthSpace_Public_Static_String_String_0;

	static TMP_StringHelper()
	{
		Il2CppClassPointerStore<TMP_StringHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TMP_StringHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_StringHelper>.NativeClassPtr);
		NativeMethodInfoPtr_AddZeroWidthSpace_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_StringHelper>.NativeClassPtr, 100681198);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 322739, RefRangeEnd = 322741, XrefRangeStart = 322736, XrefRangeEnd = 322739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string AddZeroWidthSpace(this string str)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddZeroWidthSpace_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public TMP_StringHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
