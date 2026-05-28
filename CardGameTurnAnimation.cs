using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardGameTurnAnimation : CardGameCardAnimationBase
{
	private static readonly IntPtr NativeFieldInfoPtr_delayTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_scaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_showScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_fadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_selectedTimerFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_deselectedTimerFadeOutLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_selectedHighlightFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_deselectedHighlightFadeOutLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_selectedOverlayFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_selectedOverlayFadeOutLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_selectedHighlightScaleLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_endTurnButtonSizeDeltaLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_scaleInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_fadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_showScaleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_scaleOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_fadeOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_selectedTimerFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deselectedTimerFadeOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_selectedHighlightFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_deselectedHighlightFadeOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_selectedOverlayFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_selectedOverlayFadeOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_selectedHighlightScaleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_endTurnButtonSizeDeltaSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_selectedOverlayDelay;

	private static readonly IntPtr NativeFieldInfoPtr_selectedTimerDelay;

	private static readonly IntPtr NativeFieldInfoPtr_animationDirection;

	private static readonly IntPtr NativeFieldInfoPtr_startScale;

	private static readonly IntPtr NativeFieldInfoPtr_endScale;

	private static readonly IntPtr NativeFieldInfoPtr_showScale;

	private static readonly IntPtr NativeFieldInfoPtr_startFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endFadeInShadowAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startSelectedTimerFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endSelectedTimerFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startDeselectedTimerFadeOutAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endDeselectedTimerFadeOutAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startSelectedHighlightFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endSelectedHighlightFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startDeselectedHighlightFadeOutAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endDeselectedHighlightFadeOutAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startSelectedOverlayFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_endSelectedOverlayFadeInAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_startSelectedHighlightScale;

	private static readonly IntPtr NativeFieldInfoPtr_endSelectedHighlightScale;

	private static readonly IntPtr NativeFieldInfoPtr_endTurnButtonStartSizeDelta;

	private static readonly IntPtr NativeFieldInfoPtr_endTurnButtonEndSizeDelta;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponent;

	private static readonly IntPtr NativeFieldInfoPtr_isStartGame;

	private static readonly IntPtr NativeFieldInfoPtr_scaleRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_fadeInImages;

	private static readonly IntPtr NativeFieldInfoPtr_fadeInShadowImages;

	private static readonly IntPtr NativeFieldInfoPtr_fadeInText;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameUI;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateText_Public_Void_String_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateColor_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSizeDelta_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdatePlayerAndOpponentImages_Private_Void_Single_0;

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

	public unsafe float scaleLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleLerpValue)) = num;
		}
	}

	public unsafe float showScaleLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showScaleLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showScaleLerpValue)) = num;
		}
	}

	public unsafe float fadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInLerpValue)) = num;
		}
	}

	public unsafe float selectedTimerFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedTimerFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedTimerFadeInLerpValue)) = num;
		}
	}

	public unsafe float deselectedTimerFadeOutLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedTimerFadeOutLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedTimerFadeOutLerpValue)) = num;
		}
	}

	public unsafe float selectedHighlightFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightFadeInLerpValue)) = num;
		}
	}

	public unsafe float deselectedHighlightFadeOutLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedHighlightFadeOutLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedHighlightFadeOutLerpValue)) = num;
		}
	}

	public unsafe float selectedOverlayFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeInLerpValue)) = num;
		}
	}

	public unsafe float selectedOverlayFadeOutLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeOutLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeOutLerpValue)) = num;
		}
	}

	public unsafe float selectedHighlightScaleLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightScaleLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightScaleLerpValue)) = num;
		}
	}

	public unsafe float endTurnButtonSizeDeltaLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonSizeDeltaLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonSizeDeltaLerpValue)) = num;
		}
	}

	public unsafe float scaleInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleInSpeed)) = num;
		}
	}

	public unsafe float fadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInSpeed)) = num;
		}
	}

	public unsafe float showScaleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showScaleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showScaleSpeed)) = num;
		}
	}

	public unsafe float scaleOutSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleOutSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleOutSpeed)) = num;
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

	public unsafe float selectedTimerFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedTimerFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedTimerFadeInSpeed)) = num;
		}
	}

	public unsafe float deselectedTimerFadeOutSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedTimerFadeOutSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedTimerFadeOutSpeed)) = num;
		}
	}

	public unsafe float selectedHighlightFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightFadeInSpeed)) = num;
		}
	}

	public unsafe float deselectedHighlightFadeOutSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedHighlightFadeOutSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deselectedHighlightFadeOutSpeed)) = num;
		}
	}

	public unsafe float selectedOverlayFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeInSpeed)) = num;
		}
	}

	public unsafe float selectedOverlayFadeOutSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeOutSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayFadeOutSpeed)) = num;
		}
	}

	public unsafe float selectedHighlightScaleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightScaleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedHighlightScaleSpeed)) = num;
		}
	}

	public unsafe float endTurnButtonSizeDeltaSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonSizeDeltaSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonSizeDeltaSpeed)) = num;
		}
	}

	public unsafe float selectedOverlayDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayDelay);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedOverlayDelay)) = num;
		}
	}

	public unsafe float selectedTimerDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedTimerDelay);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedTimerDelay)) = num;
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

	public unsafe float showScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showScale)) = num;
		}
	}

	public unsafe float startFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startFadeInAlpha)) = num;
		}
	}

	public unsafe float endFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endFadeInAlpha)) = num;
		}
	}

	public unsafe float endFadeInShadowAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endFadeInShadowAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endFadeInShadowAlpha)) = num;
		}
	}

	public unsafe float startSelectedTimerFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedTimerFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedTimerFadeInAlpha)) = num;
		}
	}

	public unsafe float endSelectedTimerFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedTimerFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedTimerFadeInAlpha)) = num;
		}
	}

	public unsafe float startDeselectedTimerFadeOutAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDeselectedTimerFadeOutAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDeselectedTimerFadeOutAlpha)) = num;
		}
	}

	public unsafe float endDeselectedTimerFadeOutAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDeselectedTimerFadeOutAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDeselectedTimerFadeOutAlpha)) = num;
		}
	}

	public unsafe float startSelectedHighlightFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedHighlightFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedHighlightFadeInAlpha)) = num;
		}
	}

	public unsafe float endSelectedHighlightFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedHighlightFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedHighlightFadeInAlpha)) = num;
		}
	}

	public unsafe float startDeselectedHighlightFadeOutAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDeselectedHighlightFadeOutAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDeselectedHighlightFadeOutAlpha)) = num;
		}
	}

	public unsafe float endDeselectedHighlightFadeOutAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDeselectedHighlightFadeOutAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDeselectedHighlightFadeOutAlpha)) = num;
		}
	}

	public unsafe float startSelectedOverlayFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedOverlayFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedOverlayFadeInAlpha)) = num;
		}
	}

	public unsafe float endSelectedOverlayFadeInAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedOverlayFadeInAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedOverlayFadeInAlpha)) = num;
		}
	}

	public unsafe float startSelectedHighlightScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedHighlightScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startSelectedHighlightScale)) = num;
		}
	}

	public unsafe float endSelectedHighlightScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedHighlightScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endSelectedHighlightScale)) = num;
		}
	}

	public unsafe Vector2 endTurnButtonStartSizeDelta
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonStartSizeDelta);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonStartSizeDelta)) = vector;
		}
	}

	public unsafe Vector2 endTurnButtonEndSizeDelta
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonEndSizeDelta);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonEndSizeDelta)) = vector;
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

	public unsafe bool isStartGame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStartGame);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStartGame)) = flag;
		}
	}

	public unsafe RectTransform scaleRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<Image> fadeInImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInImages);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> fadeInShadowImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInShadowImages);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInShadowImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe TextMeshProUGUI fadeInText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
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

	static CardGameTurnAnimation()
	{
		Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameTurnAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr);
		NativeFieldInfoPtr_delayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "delayTimeCounter");
		NativeFieldInfoPtr_scaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "scaleLerpValue");
		NativeFieldInfoPtr_showScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "showScaleLerpValue");
		NativeFieldInfoPtr_fadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "fadeInLerpValue");
		NativeFieldInfoPtr_selectedTimerFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedTimerFadeInLerpValue");
		NativeFieldInfoPtr_deselectedTimerFadeOutLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "deselectedTimerFadeOutLerpValue");
		NativeFieldInfoPtr_selectedHighlightFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedHighlightFadeInLerpValue");
		NativeFieldInfoPtr_deselectedHighlightFadeOutLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "deselectedHighlightFadeOutLerpValue");
		NativeFieldInfoPtr_selectedOverlayFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedOverlayFadeInLerpValue");
		NativeFieldInfoPtr_selectedOverlayFadeOutLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedOverlayFadeOutLerpValue");
		NativeFieldInfoPtr_selectedHighlightScaleLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedHighlightScaleLerpValue");
		NativeFieldInfoPtr_endTurnButtonSizeDeltaLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endTurnButtonSizeDeltaLerpValue");
		NativeFieldInfoPtr_scaleInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "scaleInSpeed");
		NativeFieldInfoPtr_fadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "fadeInSpeed");
		NativeFieldInfoPtr_showScaleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "showScaleSpeed");
		NativeFieldInfoPtr_scaleOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "scaleOutSpeed");
		NativeFieldInfoPtr_fadeOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "fadeOutSpeed");
		NativeFieldInfoPtr_selectedTimerFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedTimerFadeInSpeed");
		NativeFieldInfoPtr_deselectedTimerFadeOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "deselectedTimerFadeOutSpeed");
		NativeFieldInfoPtr_selectedHighlightFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedHighlightFadeInSpeed");
		NativeFieldInfoPtr_deselectedHighlightFadeOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "deselectedHighlightFadeOutSpeed");
		NativeFieldInfoPtr_selectedOverlayFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedOverlayFadeInSpeed");
		NativeFieldInfoPtr_selectedOverlayFadeOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedOverlayFadeOutSpeed");
		NativeFieldInfoPtr_selectedHighlightScaleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedHighlightScaleSpeed");
		NativeFieldInfoPtr_endTurnButtonSizeDeltaSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endTurnButtonSizeDeltaSpeed");
		NativeFieldInfoPtr_selectedOverlayDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedOverlayDelay");
		NativeFieldInfoPtr_selectedTimerDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "selectedTimerDelay");
		NativeFieldInfoPtr_animationDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "animationDirection");
		NativeFieldInfoPtr_startScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startScale");
		NativeFieldInfoPtr_endScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endScale");
		NativeFieldInfoPtr_showScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "showScale");
		NativeFieldInfoPtr_startFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startFadeInAlpha");
		NativeFieldInfoPtr_endFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endFadeInAlpha");
		NativeFieldInfoPtr_endFadeInShadowAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endFadeInShadowAlpha");
		NativeFieldInfoPtr_startSelectedTimerFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startSelectedTimerFadeInAlpha");
		NativeFieldInfoPtr_endSelectedTimerFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endSelectedTimerFadeInAlpha");
		NativeFieldInfoPtr_startDeselectedTimerFadeOutAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startDeselectedTimerFadeOutAlpha");
		NativeFieldInfoPtr_endDeselectedTimerFadeOutAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endDeselectedTimerFadeOutAlpha");
		NativeFieldInfoPtr_startSelectedHighlightFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startSelectedHighlightFadeInAlpha");
		NativeFieldInfoPtr_endSelectedHighlightFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endSelectedHighlightFadeInAlpha");
		NativeFieldInfoPtr_startDeselectedHighlightFadeOutAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startDeselectedHighlightFadeOutAlpha");
		NativeFieldInfoPtr_endDeselectedHighlightFadeOutAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endDeselectedHighlightFadeOutAlpha");
		NativeFieldInfoPtr_startSelectedOverlayFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startSelectedOverlayFadeInAlpha");
		NativeFieldInfoPtr_endSelectedOverlayFadeInAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endSelectedOverlayFadeInAlpha");
		NativeFieldInfoPtr_startSelectedHighlightScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "startSelectedHighlightScale");
		NativeFieldInfoPtr_endSelectedHighlightScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endSelectedHighlightScale");
		NativeFieldInfoPtr_endTurnButtonStartSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endTurnButtonStartSizeDelta");
		NativeFieldInfoPtr_endTurnButtonEndSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "endTurnButtonEndSizeDelta");
		NativeFieldInfoPtr_isOpponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "isOpponent");
		NativeFieldInfoPtr_isStartGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "isStartGame");
		NativeFieldInfoPtr_scaleRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "scaleRectTransform");
		NativeFieldInfoPtr_fadeInImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "fadeInImages");
		NativeFieldInfoPtr_fadeInShadowImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "fadeInShadowImages");
		NativeFieldInfoPtr_fadeInText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "fadeInText");
		NativeFieldInfoPtr_cardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, "cardGameUI");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665334);
		NativeMethodInfoPtr_UpdateText_Public_Void_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665335);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665336);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665337);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665338);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665339);
		NativeMethodInfoPtr_UpdateScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665340);
		NativeMethodInfoPtr_UpdateColor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665341);
		NativeMethodInfoPtr_UpdateSizeDelta_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665342);
		NativeMethodInfoPtr_UpdatePlayerAndOpponentImages_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665343);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr, 100665344);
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

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 22838, RefRangeEnd = 22839, XrefRangeStart = 22813, XrefRangeEnd = 22838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateText(string localizationKey, bool isOpponent, bool isStartGame)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(localizationKey);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isOpponent;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &isStartGame;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateText_Public_Void_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22839, XrefRangeEnd = 22854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22854, XrefRangeEnd = 22862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22862, XrefRangeEnd = 22867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 22868, RefRangeEnd = 22870, XrefRangeStart = 22867, XrefRangeEnd = 22868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 22875, RefRangeEnd = 22876, XrefRangeStart = 22870, XrefRangeEnd = 22875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateColor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22880, RefRangeEnd = 22882, XrefRangeStart = 22876, XrefRangeEnd = 22880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSizeDelta()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSizeDelta_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 22900, RefRangeEnd = 22902, XrefRangeStart = 22882, XrefRangeEnd = 22900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePlayerAndOpponentImages(float deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&deltaTime);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePlayerAndOpponentImages_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22902, XrefRangeEnd = 22905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameTurnAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameTurnAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameTurnAnimation(IntPtr pointer)
		: base(pointer)
	{
	}
}
