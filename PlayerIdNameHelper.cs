using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class PlayerIdNameHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_splitChar;

	private static readonly System.IntPtr NativeMethodInfoPtr_CombineIdAndName_Public_Static_String_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SplitCombined_Public_Static_Il2CppStringArray_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerIdFromCombined_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerNameFromCombined_Public_Static_String_String_0;

	public unsafe static char splitChar
	{
		get
		{
			Unsafe.SkipInit(out char result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_splitChar, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_splitChar, (void*)(&c));
		}
	}

	static PlayerIdNameHelper()
	{
		Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerIdNameHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr);
		NativeFieldInfoPtr_splitChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr, "splitChar");
		NativeMethodInfoPtr_CombineIdAndName_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr, 100678250);
		NativeMethodInfoPtr_SplitCombined_Public_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr, 100678251);
		NativeMethodInfoPtr_GetPlayerIdFromCombined_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr, 100678252);
		NativeMethodInfoPtr_GetPlayerNameFromCombined_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerIdNameHelper>.NativeClassPtr, 100678253);
	}

	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 258999, RefRangeEnd = 259020, XrefRangeStart = 258989, XrefRangeEnd = 258999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string CombineIdAndName(string playerId, string name)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CombineIdAndName_Public_Static_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 259026, RefRangeEnd = 259030, XrefRangeStart = 259020, XrefRangeEnd = 259026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray SplitCombined(string combinedString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(combinedString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SplitCombined_Public_Static_Il2CppStringArray_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 259035, RefRangeEnd = 259038, XrefRangeStart = 259030, XrefRangeEnd = 259035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPlayerIdFromCombined(string combinedString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(combinedString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerIdFromCombined_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 259043, RefRangeEnd = 259046, XrefRangeStart = 259038, XrefRangeEnd = 259043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPlayerNameFromCombined(string combinedString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(combinedString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerNameFromCombined_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public PlayerIdNameHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
