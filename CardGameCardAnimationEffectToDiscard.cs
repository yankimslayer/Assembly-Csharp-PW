using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class CardGameCardAnimationEffectToDiscard : CardGameCardAnimationBase
{
	private static readonly IntPtr NativeFieldInfoPtr_cardScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_shadowOffsetMin;

	private static readonly IntPtr NativeFieldInfoPtr_shadowOffsetMax;

	private static readonly IntPtr NativeFieldInfoPtr_startOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_startOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_endOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_endOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_endPosition;

	private static readonly IntPtr NativeFieldInfoPtr_cardScaleSpeedStart;

	private static readonly IntPtr NativeFieldInfoPtr_cardScaleSpeedEnd;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionSpeedReal;

	private static readonly IntPtr NativeFieldInfoPtr_cardStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardEndScale;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperStartPositionOffsetFromZero;

	private static readonly IntPtr NativeFieldInfoPtr_isWaitingEnd;

	private static readonly IntPtr NativeFieldInfoPtr_isWaitingPlayerMoveConfirmed;

	private static readonly IntPtr NativeFieldInfoPtr_scaleDirection;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponent;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_cardScaleRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameUI;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetEndPosition_Public_Void_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayerMoveConfirmed_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimationAfterMove_Public_Void_Boolean_CollectionCardData_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdatePosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateShadow_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe float cardScaleLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleLerpValue)) = num;
		}
	}

	public unsafe float cardPositionLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionLerpValue)) = num;
		}
	}

	public unsafe Vector3 shadowOffsetMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowOffsetMin);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowOffsetMin)) = vector;
		}
	}

	public unsafe Vector3 shadowOffsetMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowOffsetMax);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowOffsetMax)) = vector;
		}
	}

	public unsafe float startOffsetX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startOffsetX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startOffsetX)) = num;
		}
	}

	public unsafe float startOffsetY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startOffsetY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startOffsetY)) = num;
		}
	}

	public unsafe float endOffsetX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endOffsetX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endOffsetX)) = num;
		}
	}

	public unsafe float endOffsetY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endOffsetY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endOffsetY)) = num;
		}
	}

	public unsafe Vector3 endPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPosition)) = vector;
		}
	}

	public unsafe float cardScaleSpeedStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleSpeedStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleSpeedStart)) = num;
		}
	}

	public unsafe float cardScaleSpeedEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleSpeedEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleSpeedEnd)) = num;
		}
	}

	public unsafe float cardPositionSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionSpeed)) = num;
		}
	}

	public unsafe float cardPositionSpeedReal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionSpeedReal);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionSpeedReal)) = num;
		}
	}

	public unsafe float cardStartScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardStartScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardStartScale)) = num;
		}
	}

	public unsafe float cardEndScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardEndScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardEndScale)) = num;
		}
	}

	public unsafe float shadowWrapperStartPositionOffsetFromZero
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperStartPositionOffsetFromZero);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperStartPositionOffsetFromZero)) = num;
		}
	}

	public unsafe bool isWaitingEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWaitingEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWaitingEnd)) = flag;
		}
	}

	public unsafe bool isWaitingPlayerMoveConfirmed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWaitingPlayerMoveConfirmed);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWaitingPlayerMoveConfirmed)) = flag;
		}
	}

	public unsafe bool scaleDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleDirection);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleDirection)) = flag;
		}
	}

	public unsafe bool isOpponent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOpponent);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOpponent)) = flag;
		}
	}

	public unsafe RectTransform cardPositionRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPositionRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform cardScaleRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform shadowWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe CardGameUI cardGameUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameUI);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameUI));
		}
	}

	static CardGameCardAnimationEffectToDiscard()
	{
		Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameCardAnimationEffectToDiscard");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr);
		NativeFieldInfoPtr_cardScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardScaleLerpValue");
		NativeFieldInfoPtr_cardPositionLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardPositionLerpValue");
		NativeFieldInfoPtr_shadowOffsetMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "shadowOffsetMin");
		NativeFieldInfoPtr_shadowOffsetMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "shadowOffsetMax");
		NativeFieldInfoPtr_startOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "startOffsetX");
		NativeFieldInfoPtr_startOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "startOffsetY");
		NativeFieldInfoPtr_endOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "endOffsetX");
		NativeFieldInfoPtr_endOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "endOffsetY");
		NativeFieldInfoPtr_endPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "endPosition");
		NativeFieldInfoPtr_cardScaleSpeedStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardScaleSpeedStart");
		NativeFieldInfoPtr_cardScaleSpeedEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardScaleSpeedEnd");
		NativeFieldInfoPtr_cardPositionSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardPositionSpeed");
		NativeFieldInfoPtr_cardPositionSpeedReal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardPositionSpeedReal");
		NativeFieldInfoPtr_cardStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardStartScale");
		NativeFieldInfoPtr_cardEndScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardEndScale");
		NativeFieldInfoPtr_shadowWrapperStartPositionOffsetFromZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "shadowWrapperStartPositionOffsetFromZero");
		NativeFieldInfoPtr_isWaitingEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "isWaitingEnd");
		NativeFieldInfoPtr_isWaitingPlayerMoveConfirmed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "isWaitingPlayerMoveConfirmed");
		NativeFieldInfoPtr_scaleDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "scaleDirection");
		NativeFieldInfoPtr_isOpponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "isOpponent");
		NativeFieldInfoPtr_cardPositionRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardPositionRectTransform");
		NativeFieldInfoPtr_cardScaleRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardScaleRectTransform");
		NativeFieldInfoPtr_shadowWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "shadowWrapperRectTransform");
		NativeFieldInfoPtr_cardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, "cardGameUI");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665193);
		NativeMethodInfoPtr_SetEndPosition_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665194);
		NativeMethodInfoPtr_PlayerMoveConfirmed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665195);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665196);
		NativeMethodInfoPtr_DeactivateAnimationAfterMove_Public_Void_Boolean_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665197);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665198);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665199);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665200);
		NativeMethodInfoPtr_UpdatePosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665201);
		NativeMethodInfoPtr_UpdateScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665202);
		NativeMethodInfoPtr_UpdateShadow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665203);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr, 100665204);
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
	public unsafe void SetEndPosition(Vector3 end)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&end);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEndPosition_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void PlayerMoveConfirmed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerMoveConfirmed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22107, XrefRangeEnd = 22128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 22133, RefRangeEnd = 22140, XrefRangeStart = 22128, XrefRangeEnd = 22133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateAnimationAfterMove(bool success, CardConfigData.CollectionCardData cardData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&success);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &cardData;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateAnimationAfterMove_Public_Void_Boolean_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void DeactivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22140, XrefRangeEnd = 22170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ResetCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22170, XrefRangeEnd = 22174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void UpdateAnimation(float deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&deltaTime);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22174, XrefRangeEnd = 22175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22175, XrefRangeEnd = 22177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22182, RefRangeEnd = 22184, XrefRangeStart = 22177, XrefRangeEnd = 22182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateShadow()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateShadow_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22184, XrefRangeEnd = 22187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameCardAnimationEffectToDiscard()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameCardAnimationEffectToDiscard>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameCardAnimationEffectToDiscard(IntPtr pointer)
		: base(pointer)
	{
	}
}
