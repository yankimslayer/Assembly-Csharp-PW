using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class CardGameDeckCardAnimationDisappear : CardGameCardAnimationBase
{
	private static readonly IntPtr NativeFieldInfoPtr_delayTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_fadeOutLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_scaleUpLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_scaleDownLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_delayTime;

	private static readonly IntPtr NativeFieldInfoPtr_fadeOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_scaleUpSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_scaleDownSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_startAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startScale;

	private static readonly IntPtr NativeFieldInfoPtr_maxScale;

	private static readonly IntPtr NativeFieldInfoPtr_endScale;

	private static readonly IntPtr NativeFieldInfoPtr_animationDirection;

	private static readonly IntPtr NativeFieldInfoPtr_tempScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameDeckCardSlot;

	private static readonly IntPtr NativeFieldInfoPtr_cardCollectionUI;

	private static readonly IntPtr NativeFieldInfoPtr_data;

	private static readonly IntPtr NativeFieldInfoPtr_deckType;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetValues_Public_Void_CollectionCardData_CardDeckType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateColor_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe float delayTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTimeCounter)) = num;
		}
	}

	public unsafe float fadeOutLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeOutLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeOutLerpValue)) = num;
		}
	}

	public unsafe float scaleUpLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleUpLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleUpLerpValue)) = num;
		}
	}

	public unsafe float scaleDownLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleDownLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleDownLerpValue)) = num;
		}
	}

	public unsafe float delayTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTime)) = num;
		}
	}

	public unsafe float fadeOutSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeOutSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeOutSpeed)) = num;
		}
	}

	public unsafe float scaleUpSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleUpSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleUpSpeed)) = num;
		}
	}

	public unsafe float scaleDownSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleDownSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleDownSpeed)) = num;
		}
	}

	public unsafe float startAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startAlpha)) = num;
		}
	}

	public unsafe float endAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endAlpha)) = num;
		}
	}

	public unsafe float startScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startScale)) = num;
		}
	}

	public unsafe float maxScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxScale)) = num;
		}
	}

	public unsafe float endScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endScale)) = num;
		}
	}

	public unsafe bool animationDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationDirection);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationDirection)) = flag;
		}
	}

	public unsafe Vector3 tempScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempScale);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempScale)) = vector;
		}
	}

	public unsafe CardGameDeckCardSlot cardGameDeckCardSlot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardSlot);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameDeckCardSlot>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardSlot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameDeckCardSlot));
		}
	}

	public unsafe CardCollectionUI cardCollectionUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionUI);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardCollectionUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardCollectionUI));
		}
	}

	public unsafe CardConfigData.CollectionCardData data
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_data);
			return *(CardConfigData.CollectionCardData*)num;
		}
		set
		{
			*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_data)) = collectionCardData;
		}
	}

	public unsafe CardDeckType deckType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckType);
			return *(CardDeckType*)num;
		}
		set
		{
			*(CardDeckType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckType)) = cardDeckType;
		}
	}

	static CardGameDeckCardAnimationDisappear()
	{
		Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameDeckCardAnimationDisappear");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr);
		NativeFieldInfoPtr_delayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "delayTimeCounter");
		NativeFieldInfoPtr_fadeOutLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "fadeOutLerpValue");
		NativeFieldInfoPtr_scaleUpLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "scaleUpLerpValue");
		NativeFieldInfoPtr_scaleDownLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "scaleDownLerpValue");
		NativeFieldInfoPtr_delayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "delayTime");
		NativeFieldInfoPtr_fadeOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "fadeOutSpeed");
		NativeFieldInfoPtr_scaleUpSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "scaleUpSpeed");
		NativeFieldInfoPtr_scaleDownSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "scaleDownSpeed");
		NativeFieldInfoPtr_startAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "startAlpha");
		NativeFieldInfoPtr_endAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "endAlpha");
		NativeFieldInfoPtr_startScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "startScale");
		NativeFieldInfoPtr_maxScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "maxScale");
		NativeFieldInfoPtr_endScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "endScale");
		NativeFieldInfoPtr_animationDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "animationDirection");
		NativeFieldInfoPtr_tempScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "tempScale");
		NativeFieldInfoPtr_cardGameDeckCardSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "cardGameDeckCardSlot");
		NativeFieldInfoPtr_cardCollectionUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "cardCollectionUI");
		NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "data");
		NativeFieldInfoPtr_deckType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, "deckType");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665278);
		NativeMethodInfoPtr_SetValues_Public_Void_CollectionCardData_CardDeckType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665279);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665280);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665281);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665282);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665283);
		NativeMethodInfoPtr_UpdateColor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665284);
		NativeMethodInfoPtr_UpdateScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665285);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr, 100665286);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetValues(CardConfigData.CollectionCardData data, CardDeckType deckType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&data);
		*(CardDeckType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &deckType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetValues_Public_Void_CollectionCardData_CardDeckType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22564, XrefRangeEnd = 22570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22570, XrefRangeEnd = 22573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void DeactivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override void ResetCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22573, XrefRangeEnd = 22584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void UpdateAnimation(float deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&deltaTime);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 22588, RefRangeEnd = 22591, XrefRangeStart = 22584, XrefRangeEnd = 22588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateColor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 22592, RefRangeEnd = 22595, XrefRangeStart = 22591, XrefRangeEnd = 22592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22595, XrefRangeEnd = 22598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameDeckCardAnimationDisappear()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameDeckCardAnimationDisappear>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameDeckCardAnimationDisappear(IntPtr pointer)
		: base(pointer)
	{
	}
}
