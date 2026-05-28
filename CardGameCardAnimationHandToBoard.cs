using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class CardGameCardAnimationHandToBoard : CardGameCardAnimationBase
{
	private static readonly IntPtr NativeFieldInfoPtr_cardScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_rotationLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_shadowOffsetMin;

	private static readonly IntPtr NativeFieldInfoPtr_shadowOffsetMax;

	private static readonly IntPtr NativeFieldInfoPtr_startOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_startOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_endOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_endOffsetY;

	private static readonly IntPtr NativeFieldInfoPtr_rotateStartEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_rotateEndEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_endPosition;

	private static readonly IntPtr NativeFieldInfoPtr_slotIndex;

	private static readonly IntPtr NativeFieldInfoPtr_cardScaleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardPowerfulScaleUpSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardPowerfulScaleDownSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardRotationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionSpeedReal;

	private static readonly IntPtr NativeFieldInfoPtr_cardStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardPowerfulScaleMultiplierFromStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_cardEndScale;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperStartPositionOffsetFromZero;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperPowerfulPositionOffsetFromZero;

	private static readonly IntPtr NativeFieldInfoPtr_isWaitingEnd;

	private static readonly IntPtr NativeFieldInfoPtr_isWaitingPlayerMoveConfirmed;

	private static readonly IntPtr NativeFieldInfoPtr_usePowerfulAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_powerfulAnimationDirection;

	private static readonly IntPtr NativeFieldInfoPtr_shouldUseRotation;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponent;

	private static readonly IntPtr NativeFieldInfoPtr_cardPositionRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_cardScaleRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_shadowWrapperRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationCardSelected;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameUI;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetEndPosition_Public_Void_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetSlotIndex_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetRotateEulerAngles_Public_Void_Vector3_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateRotation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateRotation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayerMoveConfirmed_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UsePowerfulAnimation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimationAfterMove_Public_Void_Boolean_CollectionCardData_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimationAfterDiscard_Public_Void_Boolean_CollectionCardData_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdatePosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateScale_Private_Void_0;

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

	public unsafe float rotationLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotationLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotationLerpValue)) = num;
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

	public unsafe Vector3 rotateStartEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateStartEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateStartEulerAngles)) = vector;
		}
	}

	public unsafe Vector3 rotateEndEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateEndEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateEndEulerAngles)) = vector;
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

	public unsafe int slotIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slotIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slotIndex)) = num;
		}
	}

	public unsafe float cardScaleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardScaleSpeed)) = num;
		}
	}

	public unsafe float cardPowerfulScaleUpSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPowerfulScaleUpSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPowerfulScaleUpSpeed)) = num;
		}
	}

	public unsafe float cardPowerfulScaleDownSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPowerfulScaleDownSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPowerfulScaleDownSpeed)) = num;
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

	public unsafe float cardPowerfulScaleMultiplierFromStartScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPowerfulScaleMultiplierFromStartScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPowerfulScaleMultiplierFromStartScale)) = num;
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

	public unsafe float shadowWrapperPowerfulPositionOffsetFromZero
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperPowerfulPositionOffsetFromZero);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowWrapperPowerfulPositionOffsetFromZero)) = num;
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

	public unsafe bool usePowerfulAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePowerfulAnimation);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePowerfulAnimation)) = flag;
		}
	}

	public unsafe bool powerfulAnimationDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_powerfulAnimationDirection);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_powerfulAnimationDirection)) = flag;
		}
	}

	public unsafe bool shouldUseRotation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldUseRotation);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldUseRotation)) = flag;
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

	public unsafe CardGameCardAnimationCardSelected cardGameCardAnimationCardSelected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationCardSelected);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationCardSelected>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationCardSelected)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationCardSelected));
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

	static CardGameCardAnimationHandToBoard()
	{
		Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameCardAnimationHandToBoard");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr);
		NativeFieldInfoPtr_cardScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardScaleLerpValue");
		NativeFieldInfoPtr_cardPositionLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPositionLerpValue");
		NativeFieldInfoPtr_rotationLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "rotationLerpValue");
		NativeFieldInfoPtr_shadowOffsetMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "shadowOffsetMin");
		NativeFieldInfoPtr_shadowOffsetMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "shadowOffsetMax");
		NativeFieldInfoPtr_startOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "startOffsetX");
		NativeFieldInfoPtr_startOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "startOffsetY");
		NativeFieldInfoPtr_endOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "endOffsetX");
		NativeFieldInfoPtr_endOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "endOffsetY");
		NativeFieldInfoPtr_rotateStartEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "rotateStartEulerAngles");
		NativeFieldInfoPtr_rotateEndEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "rotateEndEulerAngles");
		NativeFieldInfoPtr_endPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "endPosition");
		NativeFieldInfoPtr_slotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "slotIndex");
		NativeFieldInfoPtr_cardScaleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardScaleSpeed");
		NativeFieldInfoPtr_cardPowerfulScaleUpSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPowerfulScaleUpSpeed");
		NativeFieldInfoPtr_cardPowerfulScaleDownSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPowerfulScaleDownSpeed");
		NativeFieldInfoPtr_cardPositionSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPositionSpeed");
		NativeFieldInfoPtr_cardRotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardRotationSpeed");
		NativeFieldInfoPtr_cardPositionSpeedReal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPositionSpeedReal");
		NativeFieldInfoPtr_cardStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardStartScale");
		NativeFieldInfoPtr_cardPowerfulScaleMultiplierFromStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPowerfulScaleMultiplierFromStartScale");
		NativeFieldInfoPtr_cardEndScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardEndScale");
		NativeFieldInfoPtr_shadowWrapperStartPositionOffsetFromZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "shadowWrapperStartPositionOffsetFromZero");
		NativeFieldInfoPtr_shadowWrapperPowerfulPositionOffsetFromZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "shadowWrapperPowerfulPositionOffsetFromZero");
		NativeFieldInfoPtr_isWaitingEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "isWaitingEnd");
		NativeFieldInfoPtr_isWaitingPlayerMoveConfirmed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "isWaitingPlayerMoveConfirmed");
		NativeFieldInfoPtr_usePowerfulAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "usePowerfulAnimation");
		NativeFieldInfoPtr_powerfulAnimationDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "powerfulAnimationDirection");
		NativeFieldInfoPtr_shouldUseRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "shouldUseRotation");
		NativeFieldInfoPtr_isOpponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "isOpponent");
		NativeFieldInfoPtr_cardPositionRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardPositionRectTransform");
		NativeFieldInfoPtr_cardScaleRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardScaleRectTransform");
		NativeFieldInfoPtr_shadowWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "shadowWrapperRectTransform");
		NativeFieldInfoPtr_cardGameCardAnimationCardSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardGameCardAnimationCardSelected");
		NativeFieldInfoPtr_cardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, "cardGameUI");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665212);
		NativeMethodInfoPtr_SetEndPosition_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665213);
		NativeMethodInfoPtr_SetSlotIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665214);
		NativeMethodInfoPtr_SetRotateEulerAngles_Public_Void_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665215);
		NativeMethodInfoPtr_ActivateRotation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665216);
		NativeMethodInfoPtr_DeactivateRotation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665217);
		NativeMethodInfoPtr_PlayerMoveConfirmed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665218);
		NativeMethodInfoPtr_UsePowerfulAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665219);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665220);
		NativeMethodInfoPtr_DeactivateAnimationAfterMove_Public_Void_Boolean_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665221);
		NativeMethodInfoPtr_DeactivateAnimationAfterDiscard_Public_Void_Boolean_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665222);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665223);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665224);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665225);
		NativeMethodInfoPtr_UpdatePosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665226);
		NativeMethodInfoPtr_UpdateScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665227);
		NativeMethodInfoPtr_UpdateShadow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665228);
		NativeMethodInfoPtr_UpdateRotation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665229);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr, 100665230);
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
	public unsafe void SetSlotIndex(int slotIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&slotIndex);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSlotIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetRotateEulerAngles(Vector3 start, Vector3 end)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&start);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &end;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRotateEulerAngles_Public_Void_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ActivateRotation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateRotation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void DeactivateRotation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateRotation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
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
	public unsafe void UsePowerfulAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UsePowerfulAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22202, XrefRangeEnd = 22226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 22228, RefRangeEnd = 22231, XrefRangeStart = 22226, XrefRangeEnd = 22228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22236, RefRangeEnd = 22238, XrefRangeStart = 22231, XrefRangeEnd = 22236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateAnimationAfterDiscard(bool success, CardConfigData.CollectionCardData cardData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&success);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &cardData;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateAnimationAfterDiscard_Public_Void_Boolean_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22238, XrefRangeEnd = 22271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ResetCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22271, XrefRangeEnd = 22275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22275, XrefRangeEnd = 22276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 22282, RefRangeEnd = 22283, XrefRangeStart = 22276, XrefRangeEnd = 22282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22293, RefRangeEnd = 22295, XrefRangeStart = 22283, XrefRangeEnd = 22293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateShadow()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateShadow_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22295, XrefRangeEnd = 22298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateRotation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateRotation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22298, XrefRangeEnd = 22301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameCardAnimationHandToBoard()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameCardAnimationHandToBoard>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameCardAnimationHandToBoard(IntPtr pointer)
		: base(pointer)
	{
	}
}
