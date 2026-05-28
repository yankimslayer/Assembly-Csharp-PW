using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class CardGameWinnerAnimation : CardGameCardAnimationBase
{
	public enum RankUpAnimationState
	{
		FadeOutStuff,
		FadeInOld,
		Visible,
		FadeOutOld,
		FadeInNew
	}

	private static readonly IntPtr NativeFieldInfoPtr_tournamentAnimationsStartDelayTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpVisibleTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_blackVeilFadeInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_scaleInLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakFadeLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentTotalPointsLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentLeagueImagesFadeLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpFadeLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpTierLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_tempSizeDelta;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_blackVeilFadeInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_scaleInSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakFadeSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentTotalPointsSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentLeagueImagesFadeSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpFadeSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpTierFadeOutSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpTierScaleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentAnimationsStartDelayTime;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpVisibleTime;

	private static readonly IntPtr NativeFieldInfoPtr_startScale;

	private static readonly IntPtr NativeFieldInfoPtr_endScale;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpTierStartScale;

	private static readonly IntPtr NativeFieldInfoPtr_scaleRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_blackVeil;

	private static readonly IntPtr NativeFieldInfoPtr_playerWon;

	private static readonly IntPtr NativeFieldInfoPtr_isTournament;

	private static readonly IntPtr NativeFieldInfoPtr_isAnimatingTournamentStuff;

	private static readonly IntPtr NativeFieldInfoPtr_shouldAnimateTournamentWinningStreak;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakAnimationFlag;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentLeagueReachAnimationFlag;

	private static readonly IntPtr NativeFieldInfoPtr_rankUpAnimationState;

	private static readonly IntPtr NativeFieldInfoPtr_isRankUpAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_shouldHide;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundFadeInAlphaStart;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundFadeInAlphaEnd;

	private static readonly IntPtr NativeFieldInfoPtr_blackVeilFadeInAlphaStart;

	private static readonly IntPtr NativeFieldInfoPtr_blackVeilFadeInAlphaEnd;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentFadeVisible;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentFadeHidden;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentScaleVisible;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentScaleHidden;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentScaleMax;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakCurrent;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentWinningStreakTarget;

	private static readonly IntPtr NativeFieldInfoPtr_tournamentTotalPointsTarget;

	private static readonly IntPtr NativeFieldInfoPtr_playerSkillLevel;

	private static readonly IntPtr NativeFieldInfoPtr_playerLegendTier;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameUI;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerWon_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetShouldHide_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetIsTournament_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetRankUp_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateRankUpAnimation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateColor_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe float tournamentAnimationsStartDelayTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentAnimationsStartDelayTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentAnimationsStartDelayTimeCounter)) = num;
		}
	}

	public unsafe float rankUpVisibleTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpVisibleTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpVisibleTimeCounter)) = num;
		}
	}

	public unsafe float backgroundFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInLerpValue)) = num;
		}
	}

	public unsafe float blackVeilFadeInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInLerpValue)) = num;
		}
	}

	public unsafe float scaleInLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleInLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleInLerpValue)) = num;
		}
	}

	public unsafe float tournamentWinningStreakLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakLerpValue)) = num;
		}
	}

	public unsafe float tournamentWinningStreakFadeLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakFadeLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakFadeLerpValue)) = num;
		}
	}

	public unsafe float tournamentTotalPointsLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsLerpValue)) = num;
		}
	}

	public unsafe float tournamentLeagueImagesFadeLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentLeagueImagesFadeLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentLeagueImagesFadeLerpValue)) = num;
		}
	}

	public unsafe float rankUpFadeLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpFadeLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpFadeLerpValue)) = num;
		}
	}

	public unsafe float rankUpTierLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierLerpValue)) = num;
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

	public unsafe float backgroundFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInSpeed)) = num;
		}
	}

	public unsafe float blackVeilFadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInSpeed)) = num;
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

	public unsafe float tournamentWinningStreakSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakSpeed)) = num;
		}
	}

	public unsafe float tournamentWinningStreakFadeSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakFadeSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakFadeSpeed)) = num;
		}
	}

	public unsafe float tournamentTotalPointsSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsSpeed)) = num;
		}
	}

	public unsafe float tournamentLeagueImagesFadeSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentLeagueImagesFadeSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentLeagueImagesFadeSpeed)) = num;
		}
	}

	public unsafe float rankUpFadeSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpFadeSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpFadeSpeed)) = num;
		}
	}

	public unsafe float rankUpTierFadeOutSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierFadeOutSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierFadeOutSpeed)) = num;
		}
	}

	public unsafe float rankUpTierScaleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierScaleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierScaleSpeed)) = num;
		}
	}

	public unsafe float tournamentAnimationsStartDelayTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentAnimationsStartDelayTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentAnimationsStartDelayTime)) = num;
		}
	}

	public unsafe float rankUpVisibleTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpVisibleTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpVisibleTime)) = num;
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

	public unsafe float rankUpTierStartScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierStartScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpTierStartScale)) = num;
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

	public unsafe Image blackVeil
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeil);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeil)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe bool playerWon
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWon);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWon)) = flag;
		}
	}

	public unsafe bool isTournament
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isTournament);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isTournament)) = flag;
		}
	}

	public unsafe bool isAnimatingTournamentStuff
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAnimatingTournamentStuff);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAnimatingTournamentStuff)) = flag;
		}
	}

	public unsafe bool shouldAnimateTournamentWinningStreak
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldAnimateTournamentWinningStreak);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldAnimateTournamentWinningStreak)) = flag;
		}
	}

	public unsafe bool tournamentWinningStreakAnimationFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakAnimationFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakAnimationFlag)) = flag;
		}
	}

	public unsafe bool tournamentLeagueReachAnimationFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentLeagueReachAnimationFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentLeagueReachAnimationFlag)) = flag;
		}
	}

	public unsafe RankUpAnimationState rankUpAnimationState
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpAnimationState);
			return *(RankUpAnimationState*)num;
		}
		set
		{
			*(RankUpAnimationState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankUpAnimationState)) = rankUpAnimationState;
		}
	}

	public unsafe bool isRankUpAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRankUpAnimation);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRankUpAnimation)) = flag;
		}
	}

	public unsafe bool shouldHide
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldHide);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldHide)) = flag;
		}
	}

	public unsafe float backgroundFadeInAlphaStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInAlphaStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInAlphaStart)) = num;
		}
	}

	public unsafe float backgroundFadeInAlphaEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInAlphaEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundFadeInAlphaEnd)) = num;
		}
	}

	public unsafe float blackVeilFadeInAlphaStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInAlphaStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInAlphaStart)) = num;
		}
	}

	public unsafe float blackVeilFadeInAlphaEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInAlphaEnd);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilFadeInAlphaEnd)) = num;
		}
	}

	public unsafe float tournamentFadeVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentFadeVisible);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentFadeVisible)) = num;
		}
	}

	public unsafe float tournamentFadeHidden
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentFadeHidden);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentFadeHidden)) = num;
		}
	}

	public unsafe float tournamentScaleVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentScaleVisible);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentScaleVisible)) = num;
		}
	}

	public unsafe float tournamentScaleHidden
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentScaleHidden);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentScaleHidden)) = num;
		}
	}

	public unsafe float tournamentScaleMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentScaleMax);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentScaleMax)) = num;
		}
	}

	public unsafe int tournamentWinningStreakCurrent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakCurrent);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakCurrent)) = num;
		}
	}

	public unsafe int tournamentWinningStreakTarget
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakTarget);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakTarget)) = num;
		}
	}

	public unsafe int tournamentTotalPointsTarget
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsTarget);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsTarget)) = num;
		}
	}

	public unsafe int playerSkillLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSkillLevel);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSkillLevel)) = num;
		}
	}

	public unsafe int playerLegendTier
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLegendTier);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLegendTier)) = num;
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

	static CardGameWinnerAnimation()
	{
		Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameWinnerAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr);
		NativeFieldInfoPtr_tournamentAnimationsStartDelayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentAnimationsStartDelayTimeCounter");
		NativeFieldInfoPtr_rankUpVisibleTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpVisibleTimeCounter");
		NativeFieldInfoPtr_backgroundFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "backgroundFadeInLerpValue");
		NativeFieldInfoPtr_blackVeilFadeInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "blackVeilFadeInLerpValue");
		NativeFieldInfoPtr_scaleInLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "scaleInLerpValue");
		NativeFieldInfoPtr_tournamentWinningStreakLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakLerpValue");
		NativeFieldInfoPtr_tournamentWinningStreakFadeLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakFadeLerpValue");
		NativeFieldInfoPtr_tournamentTotalPointsLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentTotalPointsLerpValue");
		NativeFieldInfoPtr_tournamentLeagueImagesFadeLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentLeagueImagesFadeLerpValue");
		NativeFieldInfoPtr_rankUpFadeLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpFadeLerpValue");
		NativeFieldInfoPtr_rankUpTierLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpTierLerpValue");
		NativeFieldInfoPtr_tempSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tempSizeDelta");
		NativeFieldInfoPtr_backgroundFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "backgroundFadeInSpeed");
		NativeFieldInfoPtr_blackVeilFadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "blackVeilFadeInSpeed");
		NativeFieldInfoPtr_scaleInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "scaleInSpeed");
		NativeFieldInfoPtr_tournamentWinningStreakSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakSpeed");
		NativeFieldInfoPtr_tournamentWinningStreakFadeSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakFadeSpeed");
		NativeFieldInfoPtr_tournamentTotalPointsSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentTotalPointsSpeed");
		NativeFieldInfoPtr_tournamentLeagueImagesFadeSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentLeagueImagesFadeSpeed");
		NativeFieldInfoPtr_rankUpFadeSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpFadeSpeed");
		NativeFieldInfoPtr_rankUpTierFadeOutSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpTierFadeOutSpeed");
		NativeFieldInfoPtr_rankUpTierScaleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpTierScaleSpeed");
		NativeFieldInfoPtr_tournamentAnimationsStartDelayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentAnimationsStartDelayTime");
		NativeFieldInfoPtr_rankUpVisibleTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpVisibleTime");
		NativeFieldInfoPtr_startScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "startScale");
		NativeFieldInfoPtr_endScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "endScale");
		NativeFieldInfoPtr_rankUpTierStartScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpTierStartScale");
		NativeFieldInfoPtr_scaleRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "scaleRectTransform");
		NativeFieldInfoPtr_blackVeil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "blackVeil");
		NativeFieldInfoPtr_playerWon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "playerWon");
		NativeFieldInfoPtr_isTournament = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "isTournament");
		NativeFieldInfoPtr_isAnimatingTournamentStuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "isAnimatingTournamentStuff");
		NativeFieldInfoPtr_shouldAnimateTournamentWinningStreak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "shouldAnimateTournamentWinningStreak");
		NativeFieldInfoPtr_tournamentWinningStreakAnimationFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakAnimationFlag");
		NativeFieldInfoPtr_tournamentLeagueReachAnimationFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentLeagueReachAnimationFlag");
		NativeFieldInfoPtr_rankUpAnimationState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "rankUpAnimationState");
		NativeFieldInfoPtr_isRankUpAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "isRankUpAnimation");
		NativeFieldInfoPtr_shouldHide = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "shouldHide");
		NativeFieldInfoPtr_backgroundFadeInAlphaStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "backgroundFadeInAlphaStart");
		NativeFieldInfoPtr_backgroundFadeInAlphaEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "backgroundFadeInAlphaEnd");
		NativeFieldInfoPtr_blackVeilFadeInAlphaStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "blackVeilFadeInAlphaStart");
		NativeFieldInfoPtr_blackVeilFadeInAlphaEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "blackVeilFadeInAlphaEnd");
		NativeFieldInfoPtr_tournamentFadeVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentFadeVisible");
		NativeFieldInfoPtr_tournamentFadeHidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentFadeHidden");
		NativeFieldInfoPtr_tournamentScaleVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentScaleVisible");
		NativeFieldInfoPtr_tournamentScaleHidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentScaleHidden");
		NativeFieldInfoPtr_tournamentScaleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentScaleMax");
		NativeFieldInfoPtr_tournamentWinningStreakCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakCurrent");
		NativeFieldInfoPtr_tournamentWinningStreakTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentWinningStreakTarget");
		NativeFieldInfoPtr_tournamentTotalPointsTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "tournamentTotalPointsTarget");
		NativeFieldInfoPtr_playerSkillLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "playerSkillLevel");
		NativeFieldInfoPtr_playerLegendTier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "playerLegendTier");
		NativeFieldInfoPtr_cardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, "cardGameUI");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665356);
		NativeMethodInfoPtr_SetPlayerWon_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665357);
		NativeMethodInfoPtr_SetShouldHide_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665358);
		NativeMethodInfoPtr_SetIsTournament_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665359);
		NativeMethodInfoPtr_SetRankUp_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665360);
		NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665361);
		NativeMethodInfoPtr_ActivateRankUpAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665362);
		NativeMethodInfoPtr_DeactivateAnimation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665363);
		NativeMethodInfoPtr_ResetCardAnimation_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665364);
		NativeMethodInfoPtr_UpdateAnimation_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665365);
		NativeMethodInfoPtr_UpdateScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665366);
		NativeMethodInfoPtr_UpdateColor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665367);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr, 100665368);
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
	public unsafe void SetPlayerWon(bool playerWon)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&playerWon);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerWon_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetShouldHide(bool shouldHide)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&shouldHide);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetShouldHide_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 22995, RefRangeEnd = 22996, XrefRangeStart = 22939, XrefRangeEnd = 22995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetIsTournament(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsTournament_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 22996, XrefRangeEnd = 23000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRankUp(int skillLevel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&skillLevel);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRankUp_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 23000, XrefRangeEnd = 23003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ActivateAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ActivateAnimation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 23003, XrefRangeEnd = 23004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateRankUpAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateRankUpAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 23004, XrefRangeEnd = 23007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 23007, XrefRangeEnd = 23109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 23110, RefRangeEnd = 23112, XrefRangeStart = 23109, XrefRangeEnd = 23110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 23115, RefRangeEnd = 23118, XrefRangeStart = 23112, XrefRangeEnd = 23115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateColor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 23118, XrefRangeEnd = 23121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameWinnerAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameWinnerAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameWinnerAnimation(IntPtr pointer)
		: base(pointer)
	{
	}
}
