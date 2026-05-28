using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.UI;

public static class Functions : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_tempSizeDelta;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempAnchorMin;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempAnchorMax;

	private static readonly System.IntPtr NativeFieldInfoPtr_hueAdjust;

	private static readonly System.IntPtr NativeFieldInfoPtr_satAndLigAdjust;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyErrorDebug_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyDebug_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFinite_Public_Static_Boolean_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFake3DVolumeFactorByDistance_Public_Static_Single_Single_Fake3DAudioDistance_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFakeLava3DVolumeFactorByDistance_Public_Static_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFakeJetRaceSaw3DVolumeFactorByDistance_Public_Static_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HSLToColor_Public_Static_Color_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetImageHSL_Public_Static_Void_InventoryItemType_BlockType_Image_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFloatingItemScaleMultiplier_Public_Static_Single_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDisplayBlockScaleMultiplier_Public_Static_Single_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGiftBoxPrizeScaleMultiplier_Public_Static_Single_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CountSpriteUIOffset_Public_Static_Vector3_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDistanceFromLocalPlayerCenterPoint_Public_Static_Single_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRarityBadge_Public_Static_Void_Image_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RectTransformSetter_Public_Static_Void_RectTransform_Image_Vector2_Vector2_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RectTransformSetter_Public_Static_Void_RectTransform_RectTransform_Vector2_Vector2_Vector2_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RectTransformSetterSliced_Public_Static_Void_RectTransform_Image_Vector2_Vector2_Vector2_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateRectTransformPixelsPerUnitMultiplier_Public_Static_Void_RectTransform_Image_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CardImageRectTransformSetter_Public_Static_Void_RectTransform_RectTransform_Vector2_Vector2_Vector2_Vector2_Vector2_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetStringFromTimeSpan_Public_Static_String_TimeSpan_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UintToHSLArray_Public_Static_Il2CppStructArray_1_Int32_UInt32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_KeyCodeFromInt_Public_Static_Boolean_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadAllKeyCodesFromSave_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetAllKeyCodesToDefault_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AreKeyCodesDefault_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadKeyCodeFromSave_Public_Static_Void_byref_KeyCode_KeyCode_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveKeyCodeToSave_Public_Static_Void_KeyCode_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetKeyDown_Public_Static_Boolean_byref_KeyCode_0;

	public unsafe static Vector2 tempSizeDelta
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempSizeDelta, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempSizeDelta, (void*)(&vector));
		}
	}

	public unsafe static Vector2 tempAnchorMin
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempAnchorMin, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempAnchorMin, (void*)(&vector));
		}
	}

	public unsafe static Vector2 tempAnchorMax
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempAnchorMax, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempAnchorMax, (void*)(&vector));
		}
	}

	public unsafe static int hueAdjust
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hueAdjust, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hueAdjust, (void*)(&num));
		}
	}

	public unsafe static int satAndLigAdjust
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_satAndLigAdjust, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_satAndLigAdjust, (void*)(&num));
		}
	}

	static Functions()
	{
		Il2CppClassPointerStore<Functions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Functions");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Functions>.NativeClassPtr);
		NativeFieldInfoPtr_tempSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Functions>.NativeClassPtr, "tempSizeDelta");
		NativeFieldInfoPtr_tempAnchorMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Functions>.NativeClassPtr, "tempAnchorMin");
		NativeFieldInfoPtr_tempAnchorMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Functions>.NativeClassPtr, "tempAnchorMax");
		NativeFieldInfoPtr_hueAdjust = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Functions>.NativeClassPtr, "hueAdjust");
		NativeFieldInfoPtr_satAndLigAdjust = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Functions>.NativeClassPtr, "satAndLigAdjust");
		NativeMethodInfoPtr_MyErrorDebug_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675926);
		NativeMethodInfoPtr_MyDebug_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675927);
		NativeMethodInfoPtr_IsFinite_Public_Static_Boolean_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675928);
		NativeMethodInfoPtr_GetFake3DVolumeFactorByDistance_Public_Static_Single_Single_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675929);
		NativeMethodInfoPtr_GetFakeLava3DVolumeFactorByDistance_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675930);
		NativeMethodInfoPtr_GetFakeJetRaceSaw3DVolumeFactorByDistance_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675931);
		NativeMethodInfoPtr_HSLToColor_Public_Static_Color_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675932);
		NativeMethodInfoPtr_SetImageHSL_Public_Static_Void_InventoryItemType_BlockType_Image_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675933);
		NativeMethodInfoPtr_GetFloatingItemScaleMultiplier_Public_Static_Single_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675934);
		NativeMethodInfoPtr_GetDisplayBlockScaleMultiplier_Public_Static_Single_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675935);
		NativeMethodInfoPtr_GetGiftBoxPrizeScaleMultiplier_Public_Static_Single_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675936);
		NativeMethodInfoPtr_CountSpriteUIOffset_Public_Static_Vector3_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675937);
		NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675938);
		NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675939);
		NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675940);
		NativeMethodInfoPtr_GetDistanceFromLocalPlayerCenterPoint_Public_Static_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675941);
		NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675942);
		NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675943);
		NativeMethodInfoPtr_SetRarityBadge_Public_Static_Void_Image_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675944);
		NativeMethodInfoPtr_RectTransformSetter_Public_Static_Void_RectTransform_Image_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675945);
		NativeMethodInfoPtr_RectTransformSetter_Public_Static_Void_RectTransform_RectTransform_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675946);
		NativeMethodInfoPtr_RectTransformSetterSliced_Public_Static_Void_RectTransform_Image_Vector2_Vector2_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675947);
		NativeMethodInfoPtr_UpdateRectTransformPixelsPerUnitMultiplier_Public_Static_Void_RectTransform_Image_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675948);
		NativeMethodInfoPtr_CardImageRectTransformSetter_Public_Static_Void_RectTransform_RectTransform_Vector2_Vector2_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675949);
		NativeMethodInfoPtr_GetStringFromTimeSpan_Public_Static_String_TimeSpan_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675950);
		NativeMethodInfoPtr_UintToHSLArray_Public_Static_Il2CppStructArray_1_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675951);
		NativeMethodInfoPtr_KeyCodeFromInt_Public_Static_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675952);
		NativeMethodInfoPtr_LoadAllKeyCodesFromSave_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675953);
		NativeMethodInfoPtr_ResetAllKeyCodesToDefault_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675954);
		NativeMethodInfoPtr_AreKeyCodesDefault_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675955);
		NativeMethodInfoPtr_LoadKeyCodeFromSave_Public_Static_Void_byref_KeyCode_KeyCode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675956);
		NativeMethodInfoPtr_SaveKeyCodeToSave_Public_Static_Void_KeyCode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675957);
		NativeMethodInfoPtr_GetKeyDown_Public_Static_Boolean_byref_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Functions>.NativeClassPtr, 100675958);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 190538, XrefRangeEnd = 190542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MyErrorDebug(string value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyErrorDebug_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 190542, XrefRangeEnd = 190546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MyDebug(string value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyDebug_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe static bool IsFinite(Vector3 v)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&v);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFinite_Public_Static_Boolean_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 190552, RefRangeEnd = 190559, XrefRangeStart = 190546, XrefRangeEnd = 190552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetFake3DVolumeFactorByDistance(float distance, Fake3DAudioDistance fake3DAudioDistance)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&distance);
		*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFake3DVolumeFactorByDistance_Public_Static_Single_Single_Fake3DAudioDistance_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 190559, XrefRangeEnd = 190565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetFakeLava3DVolumeFactorByDistance(float distance)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&distance);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFakeLava3DVolumeFactorByDistance_Public_Static_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 190565, XrefRangeEnd = 190571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetFakeJetRaceSaw3DVolumeFactorByDistance(float distance)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&distance);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFakeJetRaceSaw3DVolumeFactorByDistance_Public_Static_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static Color HSLToColor(int hue, int saturation, int lightness)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&hue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &saturation;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &lightness;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HSLToColor_Public_Static_Color_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(76)]
	[CachedScanResults(RefRangeStart = 190583, RefRangeEnd = 190659, XrefRangeStart = 190571, XrefRangeEnd = 190583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetImageHSL(PlayerData.InventoryItemType inventoryItemType, World.BlockType blockType, Image image)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&inventoryItemType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetImageHSL_Public_Static_Void_InventoryItemType_BlockType_Image_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 190682, RefRangeEnd = 190684, XrefRangeStart = 190659, XrefRangeEnd = 190682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetFloatingItemScaleMultiplier(Sprite sprite)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFloatingItemScaleMultiplier_Public_Static_Single_Sprite_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 190707, RefRangeEnd = 190708, XrefRangeStart = 190684, XrefRangeEnd = 190707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetDisplayBlockScaleMultiplier(Sprite sprite)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDisplayBlockScaleMultiplier_Public_Static_Single_Sprite_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 190731, RefRangeEnd = 190732, XrefRangeStart = 190708, XrefRangeEnd = 190731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetGiftBoxPrizeScaleMultiplier(Sprite sprite)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGiftBoxPrizeScaleMultiplier_Public_Static_Single_Sprite_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 190749, RefRangeEnd = 190750, XrefRangeStart = 190732, XrefRangeEnd = 190749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 CountSpriteUIOffset(Sprite sprite)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CountSpriteUIOffset_Public_Static_Vector3_Sprite_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(68)]
	[CachedScanResults(RefRangeStart = 190766, RefRangeEnd = 190834, XrefRangeStart = 190750, XrefRangeEnd = 190766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetDistanceFromLocalPlayer(Transform otherTransform)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)otherTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Transform_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(110)]
	[CachedScanResults(RefRangeStart = 190865, RefRangeEnd = 190975, XrefRangeStart = 190834, XrefRangeEnd = 190865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetDistanceFromLocalPlayer(Vector3 otherPosition)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&otherPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191001, RefRangeEnd = 191002, XrefRangeStart = 190975, XrefRangeEnd = 191001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetDistanceFromLocalPlayer(Vector2i mapPoint)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDistanceFromLocalPlayer_Public_Static_Single_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 191027, RefRangeEnd = 191029, XrefRangeStart = 191002, XrefRangeEnd = 191027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetDistanceFromLocalPlayerCenterPoint(Vector3 otherPosition)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&otherPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDistanceFromLocalPlayerCenterPoint_Public_Static_Single_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 191034, RefRangeEnd = 191037, XrefRangeStart = 191029, XrefRangeEnd = 191034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ChangeLayersRecursively(GameObject gameObject, string name)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 191067, RefRangeEnd = 191086, XrefRangeStart = 191037, XrefRangeEnd = 191067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ChangeLayersRecursively(GameObject gameObject, int layer)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &layer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(20)]
	[CachedScanResults(RefRangeStart = 191113, RefRangeEnd = 191133, XrefRangeStart = 191086, XrefRangeEnd = 191113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetRarityBadge(Image rarityBadgeImage, PlayerData.InventoryKey inventoryKey)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rarityBadgeImage);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &inventoryKey;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRarityBadge_Public_Static_Void_Image_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(34)]
	[CachedScanResults(RefRangeStart = 191184, RefRangeEnd = 191218, XrefRangeStart = 191133, XrefRangeEnd = 191184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RectTransformSetter(RectTransform targetBaseRectTransform, Image image, Vector2 pivotOffset, Vector2 sizeMultiplier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetBaseRectTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image);
		*(Vector2**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &pivotOffset;
		*(Vector2**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &sizeMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RectTransformSetter_Public_Static_Void_RectTransform_Image_Vector2_Vector2_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(59)]
	[CachedScanResults(RefRangeStart = 191238, RefRangeEnd = 191297, XrefRangeStart = 191218, XrefRangeEnd = 191238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RectTransformSetter(RectTransform targetBaseRectTransform, RectTransform rectTransform, Vector2 size, Vector2 pivotOffset, Vector2 sizeMultiplier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetBaseRectTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform);
		*(Vector2**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &size;
		*(Vector2**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pivotOffset;
		*(Vector2**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &sizeMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RectTransformSetter_Public_Static_Void_RectTransform_RectTransform_Vector2_Vector2_Vector2_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 191306, RefRangeEnd = 191323, XrefRangeStart = 191297, XrefRangeEnd = 191306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RectTransformSetterSliced(RectTransform targetBaseRectTransform, Image image, Vector2 size, Vector2 pivotOffset, Vector2 sizeMultiplier, float defaultSizeX)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetBaseRectTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image);
		*(Vector2**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &size;
		*(Vector2**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pivotOffset;
		*(Vector2**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &sizeMultiplier;
		*(float**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &defaultSizeX;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RectTransformSetterSliced_Public_Static_Void_RectTransform_Image_Vector2_Vector2_Vector2_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191323, XrefRangeEnd = 191325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UpdateRectTransformPixelsPerUnitMultiplier(RectTransform targetBaseRectTransform, Image image, float defaultSizeX)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetBaseRectTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image);
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &defaultSizeX;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateRectTransformPixelsPerUnitMultiplier_Public_Static_Void_RectTransform_Image_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 191345, RefRangeEnd = 191347, XrefRangeStart = 191325, XrefRangeEnd = 191345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CardImageRectTransformSetter(RectTransform targetBaseRectTransform, RectTransform rectTransform, Vector2 size, Vector2 sizeAdditional, Vector2 pivotOffset, Vector2 pivotOffsetAdditional, Vector2 sizeMultiplier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetBaseRectTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform);
		*(Vector2**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &size;
		*(Vector2**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &sizeAdditional;
		*(Vector2**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pivotOffset;
		*(Vector2**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &pivotOffsetAdditional;
		*(Vector2**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &sizeMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CardImageRectTransformSetter_Public_Static_Void_RectTransform_RectTransform_Vector2_Vector2_Vector2_Vector2_Vector2_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 191384, RefRangeEnd = 191394, XrefRangeStart = 191347, XrefRangeEnd = 191384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetStringFromTimeSpan(Il2CppSystem.TimeSpan ts, int showMaxThisManyDifferentTimeTypes)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&ts);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &showMaxThisManyDifferentTimeTypes;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStringFromTimeSpan_Public_Static_String_TimeSpan_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 191403, RefRangeEnd = 191405, XrefRangeStart = 191394, XrefRangeEnd = 191403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<int> UintToHSLArray(uint packetUint)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&packetUint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UintToHSLArray_Public_Static_Il2CppStructArray_1_Int32_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191405, XrefRangeEnd = 191419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool KeyCodeFromInt(ref int keyCodeInt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)Unsafe.AsPointer(ref keyCodeInt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_KeyCodeFromInt_Public_Static_Boolean_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 191486, RefRangeEnd = 191489, XrefRangeStart = 191419, XrefRangeEnd = 191486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LoadAllKeyCodesFromSave()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadAllKeyCodesFromSave_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191669, RefRangeEnd = 191670, XrefRangeStart = 191489, XrefRangeEnd = 191669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ResetAllKeyCodesToDefault()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetAllKeyCodesToDefault_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191732, RefRangeEnd = 191733, XrefRangeStart = 191670, XrefRangeEnd = 191732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool AreKeyCodesDefault()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AreKeyCodesDefault_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(30)]
	[CachedScanResults(RefRangeStart = 191751, RefRangeEnd = 191781, XrefRangeStart = 191733, XrefRangeEnd = 191751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LoadKeyCodeFromSave(ref KeyCode saveToKeyCode, KeyCode defaultKeyCode, string keyCodeSaveKey)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)Unsafe.AsPointer(ref saveToKeyCode);
		*(KeyCode**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &defaultKeyCode;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(keyCodeSaveKey);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadKeyCodeFromSave_Public_Static_Void_byref_KeyCode_KeyCode_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191781, XrefRangeEnd = 191786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveKeyCodeToSave(KeyCode keyCode, string keyCodeSaveKey)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&keyCode);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(keyCodeSaveKey);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveKeyCodeToSave_Public_Static_Void_KeyCode_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 191811, RefRangeEnd = 191812, XrefRangeStart = 191786, XrefRangeEnd = 191811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool GetKeyDown(ref KeyCode keyCode)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)Unsafe.AsPointer(ref keyCode);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKeyDown_Public_Static_Boolean_byref_KeyCode_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public Functions(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
