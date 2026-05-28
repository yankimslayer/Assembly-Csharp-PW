using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class CardGameCardAnimationDrawFromOwnDeck : CardGameCardAnimationBase
{
	private static readonly IntPtr NativeFieldInfoPtr_cardScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionFullScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_cardRotationLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_shadowOffsetMin;

	private static readonly IntPtr NativeFieldInfoPtr_shadowOffsetMax;

	private static readonly IntPtr NativeFieldInfoPtr_startOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_startOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_endOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_endOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_slowVersionEndOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_slowVersionEndOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponent;

	private static readonly IntPtr NativeFieldInfoPtr_cardFullScalePoint;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionSpeedReal;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionPositionSpeed1;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal1;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionPositionSpeed2;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal2;

	private static readonly IntPtr NativeFieldInfoPtr_cardRotationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionRotationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionFullScaleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardEndScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionEndScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardSlowVersionFullScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardNormalScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardsStartRotationZ;

	private static readonly IntPtr NativeFieldInfoPtr_cardsEndRotationZ;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperEndPositionOffsetFromZero;

	private static readonly IntPtr NativeFieldInfoPtr_cardsStartEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_cardsEndEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_isSlowVersion;

	private static readonly IntPtr NativeFieldInfoPtr_slowVersionAnimationFlag;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_cardScaleRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_slowVersionTargetRectTransform;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetIsSlowVersion_Public_Void_Boolean_RectTransform_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdatePosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlowVersionFullScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateShadow_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateRotation_Private_Void_0;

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

	public unsafe float cardSlowVersionFullScaleLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionFullScaleLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionFullScaleLerpValue)) = num;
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

	public unsafe float cardRotationLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardRotationLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardRotationLerpValue)) = num;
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

	public unsafe float slowVersionEndOffsetX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionEndOffsetX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionEndOffsetX)) = num;
		}
	}

	public unsafe float slowVersionEndOffsetY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionEndOffsetY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionEndOffsetY)) = num;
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

	public unsafe float cardFullScalePoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardFullScalePoint);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardFullScalePoint)) = num;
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

	public unsafe float cardSlowVersionPositionSpeed1
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeed1);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeed1)) = num;
		}
	}

	public unsafe float cardSlowVersionPositionSpeedReal1
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal1);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal1)) = num;
		}
	}

	public unsafe float cardSlowVersionPositionSpeed2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeed2);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeed2)) = num;
		}
	}

	public unsafe float cardSlowVersionPositionSpeedReal2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal2);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal2)) = num;
		}
	}

	public unsafe float cardRotationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardRotationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardRotationSpeed)) = num;
		}
	}

	public unsafe float cardSlowVersionRotationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionRotationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionRotationSpeed)) = num;
		}
	}

	public unsafe float cardSlowVersionFullScaleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionFullScaleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionFullScaleSpeed)) = num;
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

	public unsafe float cardSlowVersionEndScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionEndScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionEndScale)) = num;
		}
	}

	public unsafe float cardSlowVersionFullScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionFullScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSlowVersionFullScale)) = num;
		}
	}

	public unsafe float cardNormalScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNormalScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNormalScale)) = num;
		}
	}

	public unsafe float cardsStartRotationZ
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsStartRotationZ);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsStartRotationZ)) = num;
		}
	}

	public unsafe float cardsEndRotationZ
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsEndRotationZ);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsEndRotationZ)) = num;
		}
	}

	public unsafe float shadowWrapperEndPositionOffsetFromZero
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperEndPositionOffsetFromZero);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperEndPositionOffsetFromZero)) = num;
		}
	}

	public unsafe Vector3 cardsStartEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsStartEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsStartEulerAngles)) = vector;
		}
	}

	public unsafe Vector3 cardsEndEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsEndEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsEndEulerAngles)) = vector;
		}
	}

	public unsafe bool isSlowVersion
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSlowVersion);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSlowVersion)) = flag;
		}
	}

	public unsafe bool slowVersionAnimationFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionAnimationFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionAnimationFlag)) = flag;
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

	public unsafe RectTransform slowVersionTargetRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionTargetRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slowVersionTargetRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	static CardGameCardAnimationDrawFromOwnDeck()
	{
		Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameCardAnimationDrawFromOwnDeck");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr);
		NativeFieldInfoPtr_cardScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardScaleLerpValue");
		NativeFieldInfoPtr_cardSlowVersionFullScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionFullScaleLerpValue");
		NativeFieldInfoPtr_cardPositionLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardPositionLerpValue");
		NativeFieldInfoPtr_cardRotationLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardRotationLerpValue");
		NativeFieldInfoPtr_shadowOffsetMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "shadowOffsetMin");
		NativeFieldInfoPtr_shadowOffsetMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "shadowOffsetMax");
		NativeFieldInfoPtr_startOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "startOffsetX");
		NativeFieldInfoPtr_startOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "startOffsetY");
		NativeFieldInfoPtr_endOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "endOffsetX");
		NativeFieldInfoPtr_endOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "endOffsetY");
		NativeFieldInfoPtr_slowVersionEndOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "slowVersionEndOffsetX");
		NativeFieldInfoPtr_slowVersionEndOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "slowVersionEndOffsetY");
		NativeFieldInfoPtr_isOpponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "isOpponent");
		NativeFieldInfoPtr_cardFullScalePoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardFullScalePoint");
		NativeFieldInfoPtr_cardPositionSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardPositionSpeed");
		NativeFieldInfoPtr_cardPositionSpeedReal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardPositionSpeedReal");
		NativeFieldInfoPtr_cardSlowVersionPositionSpeed1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionPositionSpeed1");
		NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionPositionSpeedReal1");
		NativeFieldInfoPtr_cardSlowVersionPositionSpeed2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionPositionSpeed2");
		NativeFieldInfoPtr_cardSlowVersionPositionSpeedReal2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionPositionSpeedReal2");
		NativeFieldInfoPtr_cardRotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardRotationSpeed");
		NativeFieldInfoPtr_cardSlowVersionRotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionRotationSpeed");
		NativeFieldInfoPtr_cardSlowVersionFullScaleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionFullScaleSpeed");
		NativeFieldInfoPtr_cardStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardStartScale");
		NativeFieldInfoPtr_cardEndScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardEndScale");
		NativeFieldInfoPtr_cardSlowVersionEndScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionEndScale");
		NativeFieldInfoPtr_cardSlowVersionFullScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardSlowVersionFullScale");
		NativeFieldInfoPtr_cardNormalScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardNormalScale");
		NativeFieldInfoPtr_cardsStartRotationZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardsStartRotationZ");
		NativeFieldInfoPtr_cardsEndRotationZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardsEndRotationZ");
		NativeFieldInfoPtr_shadowWrapperEndPositionOffsetFromZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "shadowWrapperEndPositionOffsetFromZero");
		NativeFieldInfoPtr_cardsStartEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardsStartEulerAngles");
		NativeFieldInfoPtr_cardsEndEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardsEndEulerAngles");
		NativeFieldInfoPtr_isSlowVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "isSlowVersion");
		NativeFieldInfoPtr_slowVersionAnimationFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "slowVersionAnimationFlag");
		NativeFieldInfoPtr_cardPositionRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardPositionRectTransform");
		NativeFieldInfoPtr_cardScaleRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "cardScaleRectTransform");
		NativeFieldInfoPtr_shadowWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "shadowWrapperRectTransform");
		NativeFieldInfoPtr_slowVersionTargetRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, "slowVersionTargetRectTransform");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665174);
		NativeMethodInfoPtr_SetIsSlowVersion_Public_Void_Boolean_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665175);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665176);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665177);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665178);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665179);
		NativeMethodInfoPtr_UpdatePosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665180);
		NativeMethodInfoPtr_UpdateScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665181);
		NativeMethodInfoPtr_UpdateSlowVersionFullScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665182);
		NativeMethodInfoPtr_UpdateShadow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665183);
		NativeMethodInfoPtr_UpdateRotation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665184);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr, 100665185);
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

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 21930, RefRangeEnd = 21932, XrefRangeStart = 21930, XrefRangeEnd = 21930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetIsSlowVersion(bool isSlowVersion, RectTransform slowVersionTargetRectTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isSlowVersion);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slowVersionTargetRectTransform);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsSlowVersion_Public_Void_Boolean_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 21932, XrefRangeEnd = 22000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22000, XrefRangeEnd = 22005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void DeactivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22005, XrefRangeEnd = 22037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ResetCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22037, XrefRangeEnd = 22046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22046, XrefRangeEnd = 22049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22057, RefRangeEnd = 22059, XrefRangeStart = 22049, XrefRangeEnd = 22057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22059, XrefRangeEnd = 22061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSlowVersionFullScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSlowVersionFullScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22076, RefRangeEnd = 22078, XrefRangeStart = 22061, XrefRangeEnd = 22076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateShadow()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateShadow_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22082, RefRangeEnd = 22084, XrefRangeStart = 22078, XrefRangeEnd = 22082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateRotation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateRotation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22084, XrefRangeEnd = 22091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameCardAnimationDrawFromOwnDeck()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameCardAnimationDrawFromOwnDeck>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameCardAnimationDrawFromOwnDeck(IntPtr pointer)
		: base(pointer)
	{
	}
}
