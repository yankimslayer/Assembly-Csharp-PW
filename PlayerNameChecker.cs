using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class PlayerNameChecker : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_NameValidity_0;

	static PlayerNameChecker()
	{
		Il2CppClassPointerStore<PlayerNameChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerNameChecker");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerNameChecker>.NativeClassPtr);
		NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerNameChecker>.NativeClassPtr, 100678255);
		NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_NameValidity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerNameChecker>.NativeClassPtr, 100678256);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 259087, RefRangeEnd = 259090, XrefRangeStart = 259046, XrefRangeEnd = 259087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NameValidity Validate(string playerName, bool allowInfluencerBrackets = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerName);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &allowInfluencerBrackets;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(NameValidity*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 259158, RefRangeEnd = 259160, XrefRangeStart = 259090, XrefRangeEnd = 259158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetErrorMessage(NameValidity nameValidity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&nameValidity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_NameValidity_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public PlayerNameChecker(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
