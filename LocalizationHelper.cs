using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class LocalizationHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_GetDay_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHour_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMinute_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSecond_Public_Static_String_0;

	static LocalizationHelper()
	{
		Il2CppClassPointerStore<LocalizationHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LocalizationHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalizationHelper>.NativeClassPtr);
		NativeMethodInfoPtr_GetDay_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizationHelper>.NativeClassPtr, 100675973);
		NativeMethodInfoPtr_GetHour_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizationHelper>.NativeClassPtr, 100675974);
		NativeMethodInfoPtr_GetMinute_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizationHelper>.NativeClassPtr, 100675975);
		NativeMethodInfoPtr_GetSecond_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizationHelper>.NativeClassPtr, 100675976);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191950, RefRangeEnd = 191951, XrefRangeStart = 191948, XrefRangeEnd = 191950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDay()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDay_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191953, RefRangeEnd = 191954, XrefRangeStart = 191951, XrefRangeEnd = 191953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetHour()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHour_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191956, RefRangeEnd = 191957, XrefRangeStart = 191954, XrefRangeEnd = 191956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetMinute()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMinute_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 191959, RefRangeEnd = 191961, XrefRangeStart = 191957, XrefRangeEnd = 191959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetSecond()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSecond_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public LocalizationHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
