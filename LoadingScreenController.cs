using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class LoadingScreenController : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_instance;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInstance_Public_Static_LoadingScreen_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetText_Public_Static_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowLoading_Public_Static_Void_String_Boolean_String_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HideLoading_Public_Static_Void_0;

	public unsafe static LoadingScreen instance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_instance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<LoadingScreen>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_instance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)loadingScreen));
		}
	}

	static LoadingScreenController()
	{
		Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LoadingScreenController");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr);
		NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr, "instance");
		NativeMethodInfoPtr_GetInstance_Public_Static_LoadingScreen_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr, 100686530);
		NativeMethodInfoPtr_SetText_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr, 100686531);
		NativeMethodInfoPtr_ShowLoading_Public_Static_Void_String_Boolean_String_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr, 100686532);
		NativeMethodInfoPtr_HideLoading_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadingScreenController>.NativeClassPtr, 100686533);
	}

	[CallerCount(35)]
	[CachedScanResults(RefRangeStart = 423821, RefRangeEnd = 423856, XrefRangeStart = 423793, XrefRangeEnd = 423821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LoadingScreen GetInstance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInstance_Public_Static_LoadingScreen_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<LoadingScreen>(intPtr) : null;
	}

	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 423873, RefRangeEnd = 423890, XrefRangeStart = 423856, XrefRangeEnd = 423873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetText(string text, bool addDots = true)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &addDots;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetText_Public_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(74)]
	[CachedScanResults(RefRangeStart = 423907, RefRangeEnd = 423981, XrefRangeStart = 423890, XrefRangeEnd = 423907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ShowLoading(string text = "", bool fullScreen = false, string worldName = "", float offsetY = 0f, bool showBlackVeil = true)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fullScreen;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(worldName);
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &offsetY;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &showBlackVeil;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowLoading_Public_Static_Void_String_Boolean_String_Single_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(157)]
	[CachedScanResults(RefRangeStart = 423999, RefRangeEnd = 424156, XrefRangeStart = 423981, XrefRangeEnd = 423999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void HideLoading()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideLoading_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public LoadingScreenController(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
