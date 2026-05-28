using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public static class LimitedOfferResourceLoader : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_loadedSprites;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadSprite_Private_Static_Sprite_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadSprites_Private_Static_Il2CppReferenceArray_1_Sprite_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadTitleTextGraphic_Public_Static_Sprite_LimitedOfferType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTitleTextGraphicScale_Public_Static_Single_LimitedOfferType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadShopFrames_Public_Static_Il2CppReferenceArray_1_Sprite_LimitedOfferType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadPackInfoGraphic_Public_Static_Sprite_LimitedOfferType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadReminderPopupMainGraphic_Public_Static_Sprite_LimitedOfferType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadReminderPopupTopGraphic_Public_Static_Sprite_LimitedOfferType_0;

	public unsafe static Dictionary<string, Sprite> loadedSprites
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_loadedSprites, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, Sprite>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_loadedSprites, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static LimitedOfferResourceLoader()
	{
		Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LimitedOfferResourceLoader");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr);
		NativeFieldInfoPtr_loadedSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, "loadedSprites");
		NativeMethodInfoPtr_LoadSprite_Private_Static_Sprite_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669044);
		NativeMethodInfoPtr_LoadSprites_Private_Static_Il2CppReferenceArray_1_Sprite_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669045);
		NativeMethodInfoPtr_LoadTitleTextGraphic_Public_Static_Sprite_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669046);
		NativeMethodInfoPtr_GetTitleTextGraphicScale_Public_Static_Single_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669047);
		NativeMethodInfoPtr_LoadShopFrames_Public_Static_Il2CppReferenceArray_1_Sprite_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669048);
		NativeMethodInfoPtr_LoadPackInfoGraphic_Public_Static_Sprite_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669049);
		NativeMethodInfoPtr_LoadReminderPopupMainGraphic_Public_Static_Sprite_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669050);
		NativeMethodInfoPtr_LoadReminderPopupTopGraphic_Public_Static_Sprite_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOfferResourceLoader>.NativeClassPtr, 100669051);
	}

	[CallerCount(78)]
	[CachedScanResults(RefRangeStart = 79265, RefRangeEnd = 79343, XrefRangeStart = 79245, XrefRangeEnd = 79265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadSprite(string path)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadSprite_Private_Static_Sprite_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 79375, RefRangeEnd = 79376, XrefRangeStart = 79343, XrefRangeEnd = 79375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Sprite> LoadSprites(Il2CppStringArray paths)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)paths);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadSprites_Private_Static_Il2CppReferenceArray_1_Sprite_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 79445, RefRangeEnd = 79449, XrefRangeStart = 79376, XrefRangeEnd = 79445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadTitleTextGraphic(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadTitleTextGraphic_Public_Static_Sprite_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 79449, RefRangeEnd = 79450, XrefRangeStart = 79449, XrefRangeEnd = 79449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetTitleTextGraphicScale(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTitleTextGraphicScale_Public_Static_Single_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 79914, RefRangeEnd = 79915, XrefRangeStart = 79450, XrefRangeEnd = 79914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Sprite> LoadShopFrames(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadShopFrames_Public_Static_Il2CppReferenceArray_1_Sprite_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 80008, RefRangeEnd = 80009, XrefRangeStart = 79915, XrefRangeEnd = 80008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadPackInfoGraphic(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadPackInfoGraphic_Public_Static_Sprite_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 80078, RefRangeEnd = 80079, XrefRangeStart = 80009, XrefRangeEnd = 80078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadReminderPopupMainGraphic(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadReminderPopupMainGraphic_Public_Static_Sprite_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 80079, XrefRangeEnd = 80080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadReminderPopupTopGraphic(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadReminderPopupTopGraphic_Public_Static_Sprite_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	public LimitedOfferResourceLoader(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
