using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class ClanValidator : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_ValidateClanName_Public_Static_NameValidity_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ValidateClanTag_Public_Static_NameValidity_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ValidateClanInfo_Public_Static_NameValidity_byref_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StripTags_Public_Static_Void_byref_String_0;

	static ClanValidator()
	{
		Il2CppClassPointerStore<ClanValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ClanValidator");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClanValidator>.NativeClassPtr);
		NativeMethodInfoPtr_ValidateClanName_Public_Static_NameValidity_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanValidator>.NativeClassPtr, 100677843);
		NativeMethodInfoPtr_ValidateClanTag_Public_Static_NameValidity_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanValidator>.NativeClassPtr, 100677844);
		NativeMethodInfoPtr_ValidateClanInfo_Public_Static_NameValidity_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanValidator>.NativeClassPtr, 100677845);
		NativeMethodInfoPtr_StripTags_Public_Static_Void_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanValidator>.NativeClassPtr, 100677846);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 252074, RefRangeEnd = 252076, XrefRangeStart = 252063, XrefRangeEnd = 252074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NameValidity ValidateClanName(string clanName)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(clanName);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateClanName_Public_Static_NameValidity_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(NameValidity*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 252172, RefRangeEnd = 252174, XrefRangeStart = 252076, XrefRangeEnd = 252172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NameValidity ValidateClanTag(string tag)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateClanTag_Public_Static_NameValidity_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(NameValidity*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 252186, RefRangeEnd = 252189, XrefRangeStart = 252174, XrefRangeEnd = 252186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NameValidity ValidateClanInfo(ref string info)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(info);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateClanInfo_Public_Static_NameValidity_byref_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		info = IL2CPP.Il2CppStringToManaged(intPtr);
		return *(NameValidity*)IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 252189, XrefRangeEnd = 252196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StripTags(ref string text)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(text);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StripTags_Public_Static_Void_byref_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		text = IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public ClanValidator(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
