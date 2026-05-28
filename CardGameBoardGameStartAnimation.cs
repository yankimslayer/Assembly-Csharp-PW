using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class CardGameBoardGameStartAnimation : CardGameCardAnimationBase
{
	private static readonly IntPtr NativeFieldInfoPtr_startDelayTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_delayTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsDelayTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_positionLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardAmountsScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_effectAndDiscardFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardAmountsFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsIsAudioPlayed;

	private static readonly IntPtr NativeFieldInfoPtr_tempSizeDelta;

	private static readonly IntPtr NativeFieldInfoPtr_boardWidthStart;

	private static readonly IntPtr NativeFieldInfoPtr_boardWidthEnd;

	private static readonly IntPtr NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart;

	private static readonly IntPtr NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionEnd;

	private static readonly IntPtr NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart;

	private static readonly IntPtr NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionEnd;

	private static readonly IntPtr NativeFieldInfoPtr_isStartAudioPlayed;

	private static readonly IntPtr NativeFieldInfoPtr_shouldUpdateEffectAndDiscard;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponent;

	private static readonly IntPtr NativeFieldInfoPtr_animateDeckCards;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountAnimationFlag;

	private static readonly IntPtr NativeFieldInfoPtr_shouldAnimateDeckCardsAmount;

	private static readonly IntPtr NativeFieldInfoPtr_startDelay;

	private static readonly IntPtr NativeFieldInfoPtr_openDelay;

	private static readonly IntPtr NativeFieldInfoPtr_positionSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountScaleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountScaleSpeedBackToOne;

	private static readonly IntPtr NativeFieldInfoPtr_effectAndDiscardFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsDelay;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsStartPosOffset;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsEndPos;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardShadowsEndPos;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsEndScale;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountMaxScale;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountEndScale;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsStartRotationZ;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsEndRotationZ;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsStartEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsEndEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_effectAndDiscardFadeInAlphaStart;

	private static readonly IntPtr NativeFieldInfoPtr_effectAndDiscardFadeInAlphaEnd;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsFadeInAlphaStart;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsFadeInAlphaEnd;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountFadeInAlphaStart;

	private static readonly IntPtr NativeFieldInfoPtr_deckCardsAmountFadeInAlphaEnd;

	private static readonly IntPtr NativeFieldInfoPtr_effectAndDiscardImages;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameUI;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetValues_Public_Void_Single_Single_Vector2_Vector2_Vector2_Vector2_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdatePosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateDeltaSize_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateDeckCard_Private_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateEffectAndDiscardColor_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateDeckCardsAmountColor_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateDeckCardsAmountScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe float startDelayTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDelayTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDelayTimeCounter)) = num;
		}
	}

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

	public unsafe Il2CppStructArray<float> deckCardsDelayTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsDelayTimeCounter);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsDelayTimeCounter)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float positionLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_positionLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_positionLerpValue)) = num;
		}
	}

	public unsafe float deckCardAmountsScaleLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardAmountsScaleLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardAmountsScaleLerpValue)) = num;
		}
	}

	public unsafe float effectAndDiscardFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInLerpValue)) = num;
		}
	}

	public unsafe float deckCardAmountsFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardAmountsFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardAmountsFadeInLerpValue)) = num;
		}
	}

	public unsafe Il2CppStructArray<float> deckCardsLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsLerpValue);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsLerpValue)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> deckCardsIsAudioPlayed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsIsAudioPlayed);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsIsAudioPlayed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 tempSizeDelta
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeDelta);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeDelta)) = vector;
		}
	}

	public unsafe float boardWidthStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthStart)) = num;
		}
	}

	public unsafe float boardWidthEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthEnd)) = num;
		}
	}

	public unsafe Vector2 playerHandAndDeckWrapperAnchoredPositionStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart)) = vector;
		}
	}

	public unsafe Vector2 playerHandAndDeckWrapperAnchoredPositionEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionEnd);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionEnd)) = vector;
		}
	}

	public unsafe Vector2 opponentHandAndDeckWrapperAnchoredPositionStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart)) = vector;
		}
	}

	public unsafe Vector2 opponentHandAndDeckWrapperAnchoredPositionEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionEnd);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionEnd)) = vector;
		}
	}

	public unsafe bool isStartAudioPlayed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStartAudioPlayed);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStartAudioPlayed)) = flag;
		}
	}

	public unsafe bool shouldUpdateEffectAndDiscard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldUpdateEffectAndDiscard);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldUpdateEffectAndDiscard)) = flag;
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

	public unsafe bool animateDeckCards
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animateDeckCards);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animateDeckCards)) = flag;
		}
	}

	public unsafe bool deckCardsAmountAnimationFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountAnimationFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountAnimationFlag)) = flag;
		}
	}

	public unsafe bool shouldAnimateDeckCardsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldAnimateDeckCardsAmount);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldAnimateDeckCardsAmount)) = flag;
		}
	}

	public unsafe float startDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDelay);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDelay)) = num;
		}
	}

	public unsafe float openDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_openDelay);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_openDelay)) = num;
		}
	}

	public unsafe float positionSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_positionSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_positionSpeed)) = num;
		}
	}

	public unsafe float deckCardsSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsSpeed)) = num;
		}
	}

	public unsafe float deckCardsAmountScaleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountScaleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountScaleSpeed)) = num;
		}
	}

	public unsafe float deckCardsAmountScaleSpeedBackToOne
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountScaleSpeedBackToOne);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountScaleSpeedBackToOne)) = num;
		}
	}

	public unsafe float effectAndDiscardFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInSpeed)) = num;
		}
	}

	public unsafe float deckCardsAmountFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountFadeInSpeed)) = num;
		}
	}

	public unsafe Il2CppStructArray<float> deckCardsDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsDelay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsDelay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 deckCardsStartPosOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartPosOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartPosOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> deckCardsEndPos
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndPos);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndPos)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> deckCardShadowsEndPos
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardShadowsEndPos);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardShadowsEndPos)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float deckCardsStartScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartScale)) = num;
		}
	}

	public unsafe float deckCardsEndScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndScale)) = num;
		}
	}

	public unsafe float deckCardsAmountStartScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountStartScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountStartScale)) = num;
		}
	}

	public unsafe float deckCardsAmountMaxScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountMaxScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountMaxScale)) = num;
		}
	}

	public unsafe float deckCardsAmountEndScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountEndScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountEndScale)) = num;
		}
	}

	public unsafe float deckCardsStartRotationZ
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartRotationZ);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartRotationZ)) = num;
		}
	}

	public unsafe float deckCardsEndRotationZ
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndRotationZ);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndRotationZ)) = num;
		}
	}

	public unsafe Vector3 deckCardsStartEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsStartEulerAngles)) = vector;
		}
	}

	public unsafe Vector3 deckCardsEndEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsEndEulerAngles)) = vector;
		}
	}

	public unsafe float effectAndDiscardFadeInAlphaStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInAlphaStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInAlphaStart)) = num;
		}
	}

	public unsafe float effectAndDiscardFadeInAlphaEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInAlphaEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardFadeInAlphaEnd)) = num;
		}
	}

	public unsafe float deckCardsFadeInAlphaStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsFadeInAlphaStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsFadeInAlphaStart)) = num;
		}
	}

	public unsafe float deckCardsFadeInAlphaEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsFadeInAlphaEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsFadeInAlphaEnd)) = num;
		}
	}

	public unsafe float deckCardsAmountFadeInAlphaStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountFadeInAlphaStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountFadeInAlphaStart)) = num;
		}
	}

	public unsafe float deckCardsAmountFadeInAlphaEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountFadeInAlphaEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckCardsAmountFadeInAlphaEnd)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<Image> effectAndDiscardImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardImages);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectAndDiscardImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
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

	static CardGameBoardGameStartAnimation()
	{
		Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameBoardGameStartAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr);
		NativeFieldInfoPtr_startDelayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "startDelayTimeCounter");
		NativeFieldInfoPtr_delayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "delayTimeCounter");
		NativeFieldInfoPtr_deckCardsDelayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsDelayTimeCounter");
		NativeFieldInfoPtr_positionLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "positionLerpValue");
		NativeFieldInfoPtr_deckCardAmountsScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardAmountsScaleLerpValue");
		NativeFieldInfoPtr_effectAndDiscardFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "effectAndDiscardFadeInLerpValue");
		NativeFieldInfoPtr_deckCardAmountsFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardAmountsFadeInLerpValue");
		NativeFieldInfoPtr_deckCardsLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsLerpValue");
		NativeFieldInfoPtr_deckCardsIsAudioPlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsIsAudioPlayed");
		NativeFieldInfoPtr_tempSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "tempSizeDelta");
		NativeFieldInfoPtr_boardWidthStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "boardWidthStart");
		NativeFieldInfoPtr_boardWidthEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "boardWidthEnd");
		NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "playerHandAndDeckWrapperAnchoredPositionStart");
		NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "playerHandAndDeckWrapperAnchoredPositionEnd");
		NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "opponentHandAndDeckWrapperAnchoredPositionStart");
		NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "opponentHandAndDeckWrapperAnchoredPositionEnd");
		NativeFieldInfoPtr_isStartAudioPlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "isStartAudioPlayed");
		NativeFieldInfoPtr_shouldUpdateEffectAndDiscard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "shouldUpdateEffectAndDiscard");
		NativeFieldInfoPtr_isOpponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "isOpponent");
		NativeFieldInfoPtr_animateDeckCards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "animateDeckCards");
		NativeFieldInfoPtr_deckCardsAmountAnimationFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountAnimationFlag");
		NativeFieldInfoPtr_shouldAnimateDeckCardsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "shouldAnimateDeckCardsAmount");
		NativeFieldInfoPtr_startDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "startDelay");
		NativeFieldInfoPtr_openDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "openDelay");
		NativeFieldInfoPtr_positionSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "positionSpeed");
		NativeFieldInfoPtr_deckCardsSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsSpeed");
		NativeFieldInfoPtr_deckCardsAmountScaleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountScaleSpeed");
		NativeFieldInfoPtr_deckCardsAmountScaleSpeedBackToOne = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountScaleSpeedBackToOne");
		NativeFieldInfoPtr_effectAndDiscardFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "effectAndDiscardFadeInSpeed");
		NativeFieldInfoPtr_deckCardsAmountFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountFadeInSpeed");
		NativeFieldInfoPtr_deckCardsDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsDelay");
		NativeFieldInfoPtr_deckCardsStartPosOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsStartPosOffset");
		NativeFieldInfoPtr_deckCardsEndPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsEndPos");
		NativeFieldInfoPtr_deckCardShadowsEndPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardShadowsEndPos");
		NativeFieldInfoPtr_deckCardsStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsStartScale");
		NativeFieldInfoPtr_deckCardsEndScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsEndScale");
		NativeFieldInfoPtr_deckCardsAmountStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountStartScale");
		NativeFieldInfoPtr_deckCardsAmountMaxScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountMaxScale");
		NativeFieldInfoPtr_deckCardsAmountEndScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountEndScale");
		NativeFieldInfoPtr_deckCardsStartRotationZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsStartRotationZ");
		NativeFieldInfoPtr_deckCardsEndRotationZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsEndRotationZ");
		NativeFieldInfoPtr_deckCardsStartEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsStartEulerAngles");
		NativeFieldInfoPtr_deckCardsEndEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsEndEulerAngles");
		NativeFieldInfoPtr_effectAndDiscardFadeInAlphaStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "effectAndDiscardFadeInAlphaStart");
		NativeFieldInfoPtr_effectAndDiscardFadeInAlphaEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "effectAndDiscardFadeInAlphaEnd");
		NativeFieldInfoPtr_deckCardsFadeInAlphaStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsFadeInAlphaStart");
		NativeFieldInfoPtr_deckCardsFadeInAlphaEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsFadeInAlphaEnd");
		NativeFieldInfoPtr_deckCardsAmountFadeInAlphaStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountFadeInAlphaStart");
		NativeFieldInfoPtr_deckCardsAmountFadeInAlphaEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "deckCardsAmountFadeInAlphaEnd");
		NativeFieldInfoPtr_effectAndDiscardImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "effectAndDiscardImages");
		NativeFieldInfoPtr_cardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, "cardGameUI");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665089);
		NativeMethodInfoPtr_SetValues_Public_Void_Single_Single_Vector2_Vector2_Vector2_Vector2_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665090);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665091);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665092);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665093);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665094);
		NativeMethodInfoPtr_UpdatePosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665095);
		NativeMethodInfoPtr_UpdateDeltaSize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665096);
		NativeMethodInfoPtr_UpdateDeckCard_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665097);
		NativeMethodInfoPtr_UpdateEffectAndDiscardColor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665098);
		NativeMethodInfoPtr_UpdateDeckCardsAmountColor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665099);
		NativeMethodInfoPtr_UpdateDeckCardsAmountScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665100);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr, 100665101);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20935, XrefRangeEnd = 20937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetValues(float boardWidthStart, float boardWidthEnd, Vector2 playerHandAndDeckWrapperAnchoredPositionStart, Vector2 playerHandAndDeckWrapperAnchoredPositionEnd, Vector2 opponentHandAndDeckWrapperAnchoredPositionStart, Vector2 opponentHandAndDeckWrapperAnchoredPositionEnd, bool isOpponent, bool shouldUpdateEffectAndDiscard)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[8];
		*ptr = (nint)(&boardWidthStart);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &boardWidthEnd;
		*(Vector2**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &playerHandAndDeckWrapperAnchoredPositionStart;
		*(Vector2**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &playerHandAndDeckWrapperAnchoredPositionEnd;
		*(Vector2**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &opponentHandAndDeckWrapperAnchoredPositionStart;
		*(Vector2**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &opponentHandAndDeckWrapperAnchoredPositionEnd;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &isOpponent;
		*(bool**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = &shouldUpdateEffectAndDiscard;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetValues_Public_Void_Single_Single_Vector2_Vector2_Vector2_Vector2_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20937, XrefRangeEnd = 20952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20952, XrefRangeEnd = 20953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void DeactivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20953, XrefRangeEnd = 20963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ResetCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20963, XrefRangeEnd = 20978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void UpdateAnimation(float deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&deltaTime);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 20983, RefRangeEnd = 20985, XrefRangeStart = 20978, XrefRangeEnd = 20983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 20989, RefRangeEnd = 20991, XrefRangeStart = 20985, XrefRangeEnd = 20989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateDeltaSize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateDeltaSize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 21027, RefRangeEnd = 21029, XrefRangeStart = 20991, XrefRangeEnd = 21027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateDeckCard(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateDeckCard_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 21031, RefRangeEnd = 21033, XrefRangeStart = 21029, XrefRangeEnd = 21031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateEffectAndDiscardColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateEffectAndDiscardColor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 21039, RefRangeEnd = 21041, XrefRangeStart = 21033, XrefRangeEnd = 21039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateDeckCardsAmountColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateDeckCardsAmountColor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 21045, RefRangeEnd = 21048, XrefRangeStart = 21041, XrefRangeEnd = 21045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateDeckCardsAmountScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateDeckCardsAmountScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 21048, XrefRangeEnd = 21055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameBoardGameStartAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameBoardGameStartAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameBoardGameStartAnimation(IntPtr pointer)
		: base(pointer)
	{
	}
}
