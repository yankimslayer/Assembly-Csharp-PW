using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
	public enum SoundType
	{
		CollectItem,
		CollectGem,
		ChangeWearable,
		BreakBlock,
		PlayerHit,
		PlayerShoot,
		BlockTakeHit,
		CreateBlock,
		ActivateBlock,
		DeactivateBlock,
		EnterWater,
		ExitWater,
		ButtonClick,
		TrapDoAction,
		GotHitFromBlock,
		PlayerDying,
		GoInPortal,
		GoOutPortal,
		PlayerBounce,
		PlayerBounceWithJump,
		PlayerJump,
		PlayerLanding,
		PlayerStep,
		GoInTo,
		GoOutFrom,
		LotteryChange,
		LotteryResult,
		LevelUpPlayer,
		ChangeBackground,
		PlayerWings,
		OpenWrenchMenu,
		CloseWrenchMenu,
		MoveItemToContainer,
		TakeItemFromContainer,
		OtherPlayerDying,
		PlantSeed,
		CrossbreedSeed,
		GotHitFromOtherPlayer,
		TradeAccept,
		TradePopup,
		TradeSuccess,
		TradeAddItemToSlot,
		TradeTakeItemFromSlot,
		OtherPlayerEnterWorld,
		OtherPlayerExitWorld,
		FriendRequestSent,
		TradeWarning,
		SelectionClick,
		PurchaseSuccess,
		PurchaseFail,
		ClaimNormalPrize,
		ClaimMainPrize,
		BonusRaffle,
		ShopFlipCard,
		ShopFlipCardRare,
		ShopFlipCardUltraRare,
		PrizeAcquired,
		ClaimPrizeShow,
		ThrowBlock,
		AchievementNotify,
		StarHit,
		PotsOfGemsEventStart,
		PotsOfGemsEventFail,
		PotsOfGemsEventSuccess,
		PrivateMessageNotification,
		LockCompress,
		PlayerRocketEmpty,
		ShopFlipCardLegendary,
		BlockTakeHitExtraAudio,
		DeathByBlock,
		CollectItemFromGiftBox,
		DailyQuestCompletedNotification,
		Fertilized,
		SummonAppear,
		SummonDisappear,
		SummerEventStart,
		SummerEventFail,
		SummerEventSuccess,
		PlayerStepExtra,
		PlayerJumpExtra,
		PlayerLandingExtra,
		ChangeFamiliar,
		PuzzleDrag,
		PuzzleSolved,
		PuzzleFail,
		BattleOn,
		BattleOff,
		BattleKill,
		BattleCrit,
		SpiritAppear,
		SpiritDisappear,
		SpiritDying,
		ChangePlayerCostume,
		PlayerCostumeWerewolfBodyExpression,
		ResetPlayerCostume,
		HalloweenTowerStart,
		HalloweenTowerEnd,
		CostumeDying,
		HalloweenTowerCounter,
		HalloweenTowerDying,
		GotHitFromAIEnemy,
		AIEnemyGemBurst,
		AIEnemyPreCharge,
		AIEnemyStep,
		AIEnemyShoot,
		AIEnemyDying,
		AIEnemyChargeStep,
		NetherStart,
		NetherExitOpen,
		CollectItemWithSpecialAudio,
		NetherEndSuccess,
		NetherEndFail,
		NetherWorldNotification,
		FireworksLaunch,
		FireworksExplosion,
		FireworksCrackle,
		XmasSnowflakeDying,
		UseSrollEffect,
		DeepNetherExitOpen,
		DeepNetherStart,
		DeepNetherEndSuccess,
		DeepNetherEndFail,
		DeepNetherNotification,
		AIEnemyEnemyDieBurst,
		ValentinesDayHeartDying,
		ButterflyDisappear,
		EasterEggAppear,
		EasterEggDisappear,
		BlueParticleAppear,
		BlueParticleDisappear,
		BlueParticleDying,
		ActivateNetherGroupPortal,
		DeactivateNetherGroupPortal,
		UseRecycler,
		ActivateLabExitPortal,
		ActivateBluePortal,
		DeactivateBluePortal,
		AIEnemySelfDestruction,
		LabBossRoomDoorOpen,
		LabBossJetStart,
		AIEnemyActivateAnimation,
		AIEnemyPreStomp,
		AIEnemyStomp,
		BossDyingSmallExplosion,
		BossDyingLargeExplosion,
		LabStart,
		DefeatTheBoss,
		LabEndSuccess,
		LabEndFail,
		LabTopNotification,
		LabBossCrash,
		NoobLockUpgrade,
		WishingWellThrowCoin,
		WishingWellPrize1,
		WishingWellPrize2,
		WishingWellPrize3,
		WishingWellPrize4,
		SwordInStoneSuccess,
		UsePotion,
		PotionEffectEnd,
		WishingWellPrize5,
		WishingWellPrize6,
		WishingWellPrize7,
		ExtraDropFromAIEnemy,
		Recall,
		FishingStart,
		FishStrikes,
		FishLost,
		FishingBaitStolen,
		FishRun,
		FishLandButtonActivated,
		FishCaught,
		FishPopupWin,
		FishPopupLose,
		FishSuccess,
		FishHook,
		FishRunRemote,
		FishLostRemote,
		FishSuccessPersonalRecord,
		FishSuccessWorldRecord,
		FishSuccessTopTenRecord,
		FishingTournamentTicketEnd,
		PlayerDyingExplosion,
		BadBowels,
		PlayerDyingDieCloud,
		OtherPlayerDyingDieCloud,
		Typewriter,
		CinematicsEnd,
		TutorialPodEffect,
		RiftDisappear,
		WiringUseTool,
		WiringConnect,
		WiringDisconnect,
		WiringCancel,
		WorldScreenshot,
		ChangeWeather,
		LevelUpClan,
		NetherBossWraithShieldAppear,
		NetherBossWraithShieldDisappear,
		PetTalk1,
		PetTalk2,
		PetEat1,
		PetAngry1,
		PetClean,
		PetFreeze,
		PetAdventureStartEnd,
		PetInteractSuccess,
		ChangeLighting,
		ActivatePortalCryptic,
		DeactivatePortalCryptic,
		BlockTakeHitWeaponBroken,
		WeaponPickaxeBroken,
		AIEnemySpawn,
		AIEnemyDisappear,
		MiningStart,
		PickaxeRepair,
		PickaxeUpgrade,
		InsertCoin,
		RouletteSpin,
		RoulettePrizeOneStar,
		RoulettePrizeTwoStar,
		RoulettePrizeThreeStar,
		RoulettePrizeFourStar,
		RoulettePrizeFiveStar,
		MountFlyingEngine,
		ActivateJetRaceGroupPortal,
		DeactivateJetRaceGroupPortal,
		PlayerDyingFlyingMountExplosion,
		PlayerActivatedJetRaceAwardGate,
		JetRaceSawStop,
		InsertCoin2,
		JetRaceStart,
		JetRaceEnd,
		JetRaceCounter,
		JetRaceDying,
		BestSetCardAppear,
		BestSetCardSelect,
		BestSetWin,
		BestSetBadge,
		CardCollectionMoveToDeck,
		CardCollectionRemoveFromDeck,
		CardCollectionDust,
		CardCollectionCraft,
		CardCollectionToInventory,
		CardConsumeCardFromInventory,
		CardPackOpen,
		CardPackCardReveal,
		CardPackCardRevealGold,
		CardGameOpenBoard,
		CardGameStartDeck,
		CardGameDealFromDeck,
		CardGameStartPlayerTurn,
		CardGameEndPlayerTurn,
		CardGameSelectCard,
		CardGameCardToBoard,
		CardGameDuel,
		CardGameYouWin,
		CardGameOpponentWin,
		CardGameNumericTimerChange,
		CardGameNumericTimerZero,
		CardGameOpenUI,
		CardGameMoveCard,
		CardCollectionAddToDeck,
		CardGameEffectOrActionImpact,
		CardGameDiscardFromDeck,
		CardGameTournamentWinningStreakWin,
		CardGameTournamentWinningStreakLose,
		CardGameTournamentLeagueReach,
		CardGameTournamentLastLeagueReach,
		CardGameTournamentWinningStreakBonus,
		CardGameRankUp,
		CardGameLegendTierUp,
		NONE
	}

	public class Sounds : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_soundsHashtable;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DDistanceHashtable;

		private static readonly System.IntPtr NativeFieldInfoPtr_lastTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_canPlaySoundTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_volume;

		private static readonly System.IntPtr NativeFieldInfoPtr_pitch;

		private static readonly System.IntPtr NativeFieldInfoPtr_pitchUpDown;

		private static readonly System.IntPtr NativeFieldInfoPtr_audioMixerType;

		private static readonly System.IntPtr NativeFieldInfoPtr_shouldMuteWhenSFXIsMuted;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Hashtable_Hashtable_Single_Single_Single_Single_Single_AudioMixerType_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetVolume_Public_Single_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPitch_Public_Single_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPitchUpDown_Public_Single_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAudioMixerType_Public_AudioMixerType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetShouldMuteWhenSFXIsMuted_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CanPlaySound_Public_Boolean_0;

		public unsafe Hashtable soundsHashtable
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soundsHashtable);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Hashtable>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soundsHashtable)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hashtable));
			}
		}

		public unsafe Hashtable fake3DDistanceHashtable
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DDistanceHashtable);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Hashtable>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DDistanceHashtable)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hashtable));
			}
		}

		public unsafe float lastTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTime);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTime)) = num;
			}
		}

		public unsafe float canPlaySoundTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_canPlaySoundTime);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_canPlaySoundTime)) = num;
			}
		}

		public unsafe float volume
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_volume);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_volume)) = num;
			}
		}

		public unsafe float pitch
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pitch);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pitch)) = num;
			}
		}

		public unsafe float pitchUpDown
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pitchUpDown);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pitchUpDown)) = num;
			}
		}

		public unsafe AudioMixerType audioMixerType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioMixerType);
				return *(AudioMixerType*)num;
			}
			set
			{
				*(AudioMixerType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioMixerType)) = audioMixerType;
			}
		}

		public unsafe bool shouldMuteWhenSFXIsMuted
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldMuteWhenSFXIsMuted);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldMuteWhenSFXIsMuted)) = flag;
			}
		}

		static Sounds()
		{
			Il2CppClassPointerStore<Sounds>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "Sounds");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Sounds>.NativeClassPtr);
			NativeFieldInfoPtr_soundsHashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "soundsHashtable");
			NativeFieldInfoPtr_fake3DDistanceHashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "fake3DDistanceHashtable");
			NativeFieldInfoPtr_lastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "lastTime");
			NativeFieldInfoPtr_canPlaySoundTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "canPlaySoundTime");
			NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "volume");
			NativeFieldInfoPtr_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "pitch");
			NativeFieldInfoPtr_pitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "pitchUpDown");
			NativeFieldInfoPtr_audioMixerType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "audioMixerType");
			NativeFieldInfoPtr_shouldMuteWhenSFXIsMuted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sounds>.NativeClassPtr, "shouldMuteWhenSFXIsMuted");
			NativeMethodInfoPtr__ctor_Public_Void_Hashtable_Hashtable_Single_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666149);
			NativeMethodInfoPtr_GetVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666150);
			NativeMethodInfoPtr_GetPitch_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666151);
			NativeMethodInfoPtr_GetPitchUpDown_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666152);
			NativeMethodInfoPtr_GetAudioMixerType_Public_AudioMixerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666153);
			NativeMethodInfoPtr_GetShouldMuteWhenSFXIsMuted_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666154);
			NativeMethodInfoPtr_CanPlaySound_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sounds>.NativeClassPtr, 100666155);
		}

		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 34530, RefRangeEnd = 34536, XrefRangeStart = 34530, XrefRangeEnd = 34530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sounds(Hashtable soundsHashtable, Hashtable fake3DAudioDistanceHashtable, float lastTime, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Sounds>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[9];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHashtable);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fake3DAudioDistanceHashtable);
			*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &lastTime;
			*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
			*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
			*(float**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
			*(float**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
			*(AudioMixerType**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
			*(bool**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Hashtable_Hashtable_Single_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe float GetPitch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPitch_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe float GetPitchUpDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPitchUpDown_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe AudioMixerType GetAudioMixerType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAudioMixerType_Public_AudioMixerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(AudioMixerType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe bool GetShouldMuteWhenSFXIsMuted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShouldMuteWhenSFXIsMuted_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 34538, RefRangeEnd = 34543, XrefRangeStart = 34536, XrefRangeEnd = 34538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPlaySound()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlaySound_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public Sounds(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class SoundsHelper : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_audioClipStrings;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Fake3DAudioDistance_0;

		public unsafe Il2CppStringArray audioClipStrings
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Fake3DAudioDistance fake3DAudioDistance
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
				return *(Fake3DAudioDistance*)num;
			}
			set
			{
				*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
			}
		}

		static SoundsHelper()
		{
			Il2CppClassPointerStore<SoundsHelper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "SoundsHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundsHelper>.NativeClassPtr);
			NativeFieldInfoPtr_audioClipStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelper>.NativeClassPtr, "audioClipStrings");
			NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelper>.NativeClassPtr, "fake3DAudioDistance");
			NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundsHelper>.NativeClassPtr, 100666156);
		}

		[CallerCount(201)]
		[CachedScanResults(RefRangeStart = 34543, RefRangeEnd = 34744, XrefRangeStart = 34543, XrefRangeEnd = 34543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundsHelper(Il2CppStringArray audioClipStrings, Fake3DAudioDistance fake3DAudioDistance = Fake3DAudioDistance.Medium)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundsHelper>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClipStrings);
			*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public SoundsHelper(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class SoundsHelperWithBlockType : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_audioClipStrings;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Il2CppStringArray_Fake3DAudioDistance_0;

		public unsafe World.BlockType blockType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType)) = blockType;
			}
		}

		public unsafe Il2CppStringArray audioClipStrings
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Fake3DAudioDistance fake3DAudioDistance
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
				return *(Fake3DAudioDistance*)num;
			}
			set
			{
				*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
			}
		}

		static SoundsHelperWithBlockType()
		{
			Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "SoundsHelperWithBlockType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_audioClipStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr, "audioClipStrings");
			NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr, "fake3DAudioDistance");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Il2CppStringArray_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr, 100666157);
		}

		[CallerCount(1269)]
		[CachedScanResults(RefRangeStart = 34744, RefRangeEnd = 36013, XrefRangeStart = 34744, XrefRangeEnd = 34744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundsHelperWithBlockType(World.BlockType blockType, Il2CppStringArray audioClipStrings, Fake3DAudioDistance fake3DAudioDistance = Fake3DAudioDistance.Medium)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundsHelperWithBlockType>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&blockType);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClipStrings);
			*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Il2CppStringArray_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public SoundsHelperWithBlockType(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class SoundsHelperWithBlockMaterialClass : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockMaterialClass;

		private static readonly System.IntPtr NativeFieldInfoPtr_audioClipStrings;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockMaterialClass_Il2CppStringArray_Fake3DAudioDistance_0;

		public unsafe World.BlockMaterialClass blockMaterialClass
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockMaterialClass);
				return *(World.BlockMaterialClass*)num;
			}
			set
			{
				*(World.BlockMaterialClass*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockMaterialClass)) = blockMaterialClass;
			}
		}

		public unsafe Il2CppStringArray audioClipStrings
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Fake3DAudioDistance fake3DAudioDistance
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
				return *(Fake3DAudioDistance*)num;
			}
			set
			{
				*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
			}
		}

		static SoundsHelperWithBlockMaterialClass()
		{
			Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "SoundsHelperWithBlockMaterialClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr);
			NativeFieldInfoPtr_blockMaterialClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr, "blockMaterialClass");
			NativeFieldInfoPtr_audioClipStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr, "audioClipStrings");
			NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr, "fake3DAudioDistance");
			NativeMethodInfoPtr__ctor_Public_Void_BlockMaterialClass_Il2CppStringArray_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr, 100666158);
		}

		[CallerCount(1269)]
		[CachedScanResults(RefRangeStart = 34744, RefRangeEnd = 36013, XrefRangeStart = 34744, XrefRangeEnd = 36013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundsHelperWithBlockMaterialClass(World.BlockMaterialClass blockMaterialClass, Il2CppStringArray audioClipStrings, Fake3DAudioDistance fake3DAudioDistance = Fake3DAudioDistance.Medium)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundsHelperWithBlockMaterialClass>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&blockMaterialClass);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClipStrings);
			*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockMaterialClass_Il2CppStringArray_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public SoundsHelperWithBlockMaterialClass(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class SoundsHelperWithAIEnemyType : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyType;

		private static readonly System.IntPtr NativeFieldInfoPtr_audioClipStrings;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIEnemyType_Il2CppStringArray_Fake3DAudioDistance_0;

		public unsafe AIEnemyType aiEnemyType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType);
				return *(AIEnemyType*)num;
			}
			set
			{
				*(AIEnemyType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType)) = aIEnemyType;
			}
		}

		public unsafe Il2CppStringArray audioClipStrings
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Fake3DAudioDistance fake3DAudioDistance
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
				return *(Fake3DAudioDistance*)num;
			}
			set
			{
				*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
			}
		}

		static SoundsHelperWithAIEnemyType()
		{
			Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "SoundsHelperWithAIEnemyType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr);
			NativeFieldInfoPtr_aiEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr, "aiEnemyType");
			NativeFieldInfoPtr_audioClipStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr, "audioClipStrings");
			NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr, "fake3DAudioDistance");
			NativeMethodInfoPtr__ctor_Public_Void_AIEnemyType_Il2CppStringArray_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr, 100666159);
		}

		[CallerCount(1269)]
		[CachedScanResults(RefRangeStart = 34744, RefRangeEnd = 36013, XrefRangeStart = 34744, XrefRangeEnd = 36013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundsHelperWithAIEnemyType(AIEnemyType aiEnemyType, Il2CppStringArray audioClipStrings, Fake3DAudioDistance fake3DAudioDistance = Fake3DAudioDistance.Medium)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundsHelperWithAIEnemyType>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&aiEnemyType);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClipStrings);
			*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIEnemyType_Il2CppStringArray_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public SoundsHelperWithAIEnemyType(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class SoundsHelperWithCardRarity : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_cardRarity;

		private static readonly System.IntPtr NativeFieldInfoPtr_audioClipStrings;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_CardRarity_Il2CppStringArray_Fake3DAudioDistance_0;

		public unsafe CardRarity cardRarity
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardRarity);
				return *(CardRarity*)num;
			}
			set
			{
				*(CardRarity*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardRarity)) = cardRarity;
			}
		}

		public unsafe Il2CppStringArray audioClipStrings
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Fake3DAudioDistance fake3DAudioDistance
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
				return *(Fake3DAudioDistance*)num;
			}
			set
			{
				*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
			}
		}

		static SoundsHelperWithCardRarity()
		{
			Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "SoundsHelperWithCardRarity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr);
			NativeFieldInfoPtr_cardRarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr, "cardRarity");
			NativeFieldInfoPtr_audioClipStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr, "audioClipStrings");
			NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr, "fake3DAudioDistance");
			NativeMethodInfoPtr__ctor_Public_Void_CardRarity_Il2CppStringArray_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr, 100666160);
		}

		[CallerCount(1269)]
		[CachedScanResults(RefRangeStart = 34744, RefRangeEnd = 36013, XrefRangeStart = 34744, XrefRangeEnd = 36013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundsHelperWithCardRarity(CardRarity cardRarity, Il2CppStringArray audioClipStrings, Fake3DAudioDistance fake3DAudioDistance = Fake3DAudioDistance.Medium)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundsHelperWithCardRarity>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&cardRarity);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClipStrings);
			*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_CardRarity_Il2CppStringArray_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public SoundsHelperWithCardRarity(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class SoundsHelperWithCardType : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_cardType;

		private static readonly System.IntPtr NativeFieldInfoPtr_audioClipStrings;

		private static readonly System.IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_CardType_Il2CppStringArray_Fake3DAudioDistance_0;

		public unsafe CardType cardType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardType);
				return *(CardType*)num;
			}
			set
			{
				*(CardType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardType)) = cardType;
			}
		}

		public unsafe Il2CppStringArray audioClipStrings
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioClipStrings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Fake3DAudioDistance fake3DAudioDistance
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
				return *(Fake3DAudioDistance*)num;
			}
			set
			{
				*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
			}
		}

		static SoundsHelperWithCardType()
		{
			Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "SoundsHelperWithCardType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr);
			NativeFieldInfoPtr_cardType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr, "cardType");
			NativeFieldInfoPtr_audioClipStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr, "audioClipStrings");
			NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr, "fake3DAudioDistance");
			NativeMethodInfoPtr__ctor_Public_Void_CardType_Il2CppStringArray_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr, 100666161);
		}

		[CallerCount(1269)]
		[CachedScanResults(RefRangeStart = 34744, RefRangeEnd = 36013, XrefRangeStart = 34744, XrefRangeEnd = 36013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundsHelperWithCardType(CardType cardType, Il2CppStringArray audioClipStrings, Fake3DAudioDistance fake3DAudioDistance = Fake3DAudioDistance.Medium)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundsHelperWithCardType>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&cardType);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClipStrings);
			*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_CardType_Il2CppStringArray_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public SoundsHelperWithCardType(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public enum AudioMixerType
	{
		PlayerMovement,
		SFX
	}

	[ObfuscatedName("AudioManager+<WaitToPlayMusic>d__423")]
	public sealed class _WaitToPlayMusic_d__423 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr_seconds;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeFieldInfoPtr_index;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe float seconds
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seconds);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seconds)) = num;
			}
		}

		public unsafe AudioManager __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioManager>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioManager));
			}
		}

		public unsafe int index
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_index);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_index)) = num;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _WaitToPlayMusic_d__423()
		{
			Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "<WaitToPlayMusic>d__423");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr_seconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, "seconds");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, "<>4__this");
			NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, "index");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, 100666162);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, 100666163);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, 100666164);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, 100666165);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, 100666166);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr, 100666167);
		}

		[CallerCount(0)]
		public unsafe _WaitToPlayMusic_d__423(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_WaitToPlayMusic_d__423>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36013, XrefRangeEnd = 36016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36016, XrefRangeEnd = 36021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _WaitToPlayMusic_d__423(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainMenuNormalMusic;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainMenuHalloweenMusic;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainMenuMusicVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_musics;

	private static readonly System.IntPtr NativeFieldInfoPtr_musicNames;

	private static readonly System.IntPtr NativeFieldInfoPtr_ambients;

	private static readonly System.IntPtr NativeFieldInfoPtr_masterAudioMixer;

	private static readonly System.IntPtr NativeFieldInfoPtr_sfxAudioMixerGroup;

	private static readonly System.IntPtr NativeFieldInfoPtr_fadedMusicSnapshot;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalMusicSnapshot;

	private static readonly System.IntPtr NativeFieldInfoPtr_fadedAmbientSnapshot;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalAmbientSnapshot;

	private static readonly System.IntPtr NativeFieldInfoPtr_delayToStartNormalMusicAfterEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_musicVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_ambientVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectItemEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectItemEffectPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectItemEffectPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectGemEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectGemEffectPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectGemEffectPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeWearableVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_breakBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_breakBlockPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_breakBlockPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHitVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHitPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHitPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerShootVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerShootPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerShootPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitWeaponBrokenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponPickaxeBrokenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponPickaxeBrokenPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponPickaxeBrokenPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_createBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_createBlockPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_createBlockPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_activateBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deactivateBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_enterWaterVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingEngineVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_exitWaterVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_buttonClickVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_trapDoActionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_gotHitFromBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_otherPlayerDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDyingExplosionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDyingFlyingMountExplosionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_goInPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_goOutPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBounceVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBouncePitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBouncePitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBounceWithJumpVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBounceWithJumpPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBounceWithJumpPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerJumpVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerJumpPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerJumpPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerLandingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerLandingPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerLandingPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStepVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStepPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStepPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_goInToVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_goOutFromVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_lotteryChangeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_lotteryChangePitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_lotteryChangePitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_lotteryResultVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_levelUpPlayerVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_levelUpClanVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeBackgroundVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerWingsVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerWingsPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerWingsPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_openWrenchMenuVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_closeWrenchMenuVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_moveItemToContainerVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_takeItemFromContainerVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_plantSeedVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_plantSeedPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_plantSeedPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_crossbreedSeedVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_crossbreedSeedPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_crossbreedSeedPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_gotHitFromOtherPlayerVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeAcceptVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradePopupVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeWarningVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeAddItemToSlotVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeTakeItemFromSlotVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_otherPlayerEnterWorldVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_otherPlayerExitWorldVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_friendRequestSentVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_selectionClickVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_purchaseSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_purchaseFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_claimNormalPrizeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_claimMainPrizeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bonusRaffleVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_shopFlipCardVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_throwBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_throwBlockPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_throwBlockPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_achievementNotifyVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_starHitVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_potsOfGemsEventStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_potsOfGemsEventFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_potsOfGemsEventSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_privateMessageNotificationVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_lockCompressVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerSwimVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerUseRocketVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRocketEmptyVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitExtraAudioVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitExtraAudioPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTakeHitExtraAudioPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_deathByBlockVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectItemFromGiftBoxVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyQuestCompletedNotificationVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fertilizedTreeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_summonAppearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_summonDisappearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerEventStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerEventFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerEventSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStepExtraVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStepExtraPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStepExtraPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerJumpExtraVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerJumpExtraPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerJumpExtraPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerLandingExtraVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerLandingExtraPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerLandingExtraPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeFamiliarVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_puzzleDragVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_puzzleSolvedVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_puzzleFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_battleOnVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_battleOffVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_battleKillVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_battleCritVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_spiritAppearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_spiritDisappearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_spiritDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_spiritVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_xmasSnowflakeDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_changePlayerCostumeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_resetPlayerCostumeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerCostumeWerewolfBodyExpressionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenTowerStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenTowerEndVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenTowerCounterVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenTowerDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenLavaVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceEndVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCounterVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceSawVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_costumeDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_gotHitFromAIEnemyVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemBurstVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyPreChargeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyStepVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyStepPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyStepPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyShootVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyChargeStepVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyChargeStepPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyChargeStepPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemySelfDestructionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemySpawnVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyDisappearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_pickaxeRepairVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_pickaxeUpgradeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_insertCoinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_insertCoin2Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_rouletteSpinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_roulettePrizeOneStarVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_roulettePrizeTwoStarVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_roulettePrizeThreeStarVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_roulettePrizeFourStarVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_roulettePrizeFiveStarVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherExitOpenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectItemWithSpecialAudioVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherEndSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherEndFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherWorldNotificationVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksLaunchVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksLaunchPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksLaunchPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksExplosionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksExplosionPitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksExplosionPitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksCrackleVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksCracklePitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksCracklePitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_useSrollEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherExitOpenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherEndSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherEndFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherNotificationVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyEnemyDieBurstVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_valentinesDayHeartDyingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_butterflyDisappearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_easterEggAppearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_easterEggDisappearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_blueParticleAppear;

	private static readonly System.IntPtr NativeFieldInfoPtr_blueParticleDisappear;

	private static readonly System.IntPtr NativeFieldInfoPtr_blueParticleDying;

	private static readonly System.IntPtr NativeFieldInfoPtr_activateNetherGroupPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deactivateNetherGroupPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_activateJetRaceGroupPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deactivateJetRaceGroupPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_useRecyclerVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_activateBluePortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deactivateBluePortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_activateLabExitPortalVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossRoomDoorOpenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossJetStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyActivateAnimationVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyPreStompVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyStompVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bossDyingSmallExplosionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bossDyingLargeExplosionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_defeatTheBossVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labEndSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labEndFailVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labTopNotificationVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossCrashVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossGroundEngineVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossAirEngineVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wildBeeHiveVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_warningLightVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_swordInStoneSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_noobLockUpgradeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellThrowCoinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize1Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize2Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize3Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize4Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize5Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize6Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize7Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionEffectEndVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_extraDropFromAIEnemyVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_recallVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_badBowelsVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_typewriterVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cinematicsEndVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_tutorialPodEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_riftDisappearEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringUseToolVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringConnectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringDisconnectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringCancelVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldScreenshotVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeWeatherVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDyingDieCloudVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_otherPlayerDyingDieCloudVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingStartVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishStrikesVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishLostVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingBaitStolenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishRunVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishLandButtonActivatedVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishCaughtVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishPopupWinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishPopupLoseVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishHookVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishRunRemoteVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishLostRemoteVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishSuccessPersonalRecordVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishSuccessWorldRecordVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishSuccessTopTenRecordVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingTournamentTicketEndVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingReelVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingReelDragVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherBossWraithShieldAppearEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherBossWraithShieldDisappearEffectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petTalk1Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petTalk1Pitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_petTalk1PitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_petTalk2Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petTalk2Pitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_petTalk2PitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_petEat1Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petEat1Pitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_petEat1PitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_petAngry1Volume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petAngry1Pitch;

	private static readonly System.IntPtr NativeFieldInfoPtr_petAngry1PitchUpDown;

	private static readonly System.IntPtr NativeFieldInfoPtr_petCleanVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petFreezeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petAdventureStartEndVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_petInteractSuccessVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeLightingVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_activatePortalCrypticVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_deactivatePortalCrypticVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceSawStopVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetCardAppearVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetCardSelectVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetWinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetBadgeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCollectionMoveToDeckVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCollectionAddToDeckVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCollectionRemoveFromDeckVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCollectionDustVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCollectionCraftVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCollectionToInventoryVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardConsumeCardFromInventoryVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackCardRevealVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackCardRevealGoldVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameOpenBoardVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameStartDeckVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameDealFromDeckVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameStartPlayerTurnVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameEndPlayerTurnVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameSelectCardVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardToBoardVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameDuelVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameYouWinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameOpponentWinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameNumericTimerChangeVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameNumericTimerZeroVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameOpenUIVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameMoveCardVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameEffectOrActionImpactVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameDiscardFromDeckVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentWinningStreakWinVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentWinningStreakLoseVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentLeagueReachVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentLastLeagueReachVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentWinningStreakBonusVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameRankUpVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameLegendTierUpVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_soundsHashtable;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerMovementAudioSources;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerMovementAudioSourceIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_sfxAudioSources;

	private static readonly System.IntPtr NativeFieldInfoPtr_sfxAudioSourceIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempVolume;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainMenuMusicAudioSource;

	private static readonly System.IntPtr NativeFieldInfoPtr_musicAudioSource;

	private static readonly System.IntPtr NativeFieldInfoPtr_ambientAudioSources;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitToPlayMusicCoroutine;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldMuteWhenSFXIsMutedVolumeHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldMuteSFX;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_SoundsHelper_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_SoundsHelper_Single_Single_Single_Single_AudioMixerType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithBlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithBlockType_Single_Single_Single_Single_AudioMixerType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithBlockMaterialClass_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithBlockMaterialClass_Single_Single_Single_Single_AudioMixerType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithAIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithAIEnemyType_Single_Single_Single_Single_AudioMixerType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithCardRarity_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithCardRarity_Single_Single_Single_Single_AudioMixerType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithCardType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithCardType_Single_Single_Single_Single_AudioMixerType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAudioClips_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMainMenuMusicName_Private_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateMainMenuMusicVolume_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMainMenuMusicPlaying_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayMainMenuMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FadeOutMainMenuMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopMainMenuMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAmbientVolume_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNormalAmbientVolume_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayAmbient_Public_Void_Il2CppStructArray_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FadeOutAmbient_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopAmbient_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAmbientPlaying_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateMusicVolume_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMusicPlaying_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNormalMusicVolume_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayMusic_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayNextMusic_Public_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayPreviousMusic_Public_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FadeOutMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAndStopWaitingMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMusicName_Public_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsPlayingMusicSameAsWanted_Public_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayEventMusic_Public_Void_Int32_Single_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopEventMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WaitToPlayMusic_Private_IEnumerator_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayButtonClick_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySelectionClick_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_SoundType_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_BlockType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_BlockMaterialClass_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_AIEnemyType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_CardRarity_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_CardType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_BlockType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_BlockMaterialClass_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_AIEnemyType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_CardRarity_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_CardType_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayAudio_Private_Single_AudioClip_Single_Single_Single_Single_AudioMixerType_Single_Fake3DAudioDistance_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMuteAudioActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMuteMusicActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MuteAudio_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UnmuteAudio_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MuteMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UnmuteMusic_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MuteSFX_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetSFXMute_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldMuteSFXByCardGame_Public_Boolean_SoundType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldMuteSeparateSFXByCardGame_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnSceneChange_Public_Void_Scene_LoadSceneMode_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform myTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe string mainMenuNormalMusic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuNormalMusic);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuNormalMusic)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string mainMenuHalloweenMusic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuHalloweenMusic);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuHalloweenMusic)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe float mainMenuMusicVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuMusicVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuMusicVolume)) = num;
		}
	}

	public unsafe Il2CppStringArray musics
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musics);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musics)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStringArray musicNames
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicNames);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicNames)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStringArray ambients
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambients);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambients)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe AudioMixer masterAudioMixer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_masterAudioMixer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioMixer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_masterAudioMixer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioMixer));
		}
	}

	public unsafe AudioMixerGroup sfxAudioMixerGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sfxAudioMixerGroup);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sfxAudioMixerGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioMixerGroup));
		}
	}

	public unsafe AudioMixerSnapshot fadedMusicSnapshot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadedMusicSnapshot);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioMixerSnapshot>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadedMusicSnapshot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioMixerSnapshot));
		}
	}

	public unsafe AudioMixerSnapshot normalMusicSnapshot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalMusicSnapshot);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioMixerSnapshot>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalMusicSnapshot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioMixerSnapshot));
		}
	}

	public unsafe AudioMixerSnapshot fadedAmbientSnapshot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadedAmbientSnapshot);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioMixerSnapshot>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadedAmbientSnapshot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioMixerSnapshot));
		}
	}

	public unsafe AudioMixerSnapshot normalAmbientSnapshot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalAmbientSnapshot);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioMixerSnapshot>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalAmbientSnapshot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioMixerSnapshot));
		}
	}

	public unsafe float delayToStartNormalMusicAfterEvent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayToStartNormalMusicAfterEvent);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayToStartNormalMusicAfterEvent)) = num;
		}
	}

	public unsafe float musicVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicVolume)) = num;
		}
	}

	public unsafe float ambientVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambientVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambientVolume)) = num;
		}
	}

	public unsafe float defaultPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultPitch)) = num;
		}
	}

	public unsafe float defaultPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultPitchUpDown)) = num;
		}
	}

	public unsafe float collectItemEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectVolume)) = num;
		}
	}

	public unsafe float collectItemEffectPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectPitch)) = num;
		}
	}

	public unsafe float collectItemEffectPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectPitchUpDown)) = num;
		}
	}

	public unsafe float collectGemEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectGemEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectGemEffectVolume)) = num;
		}
	}

	public unsafe float collectGemEffectPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectGemEffectPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectGemEffectPitch)) = num;
		}
	}

	public unsafe float collectGemEffectPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectGemEffectPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectGemEffectPitchUpDown)) = num;
		}
	}

	public unsafe float changeWearableVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeWearableVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeWearableVolume)) = num;
		}
	}

	public unsafe float breakBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakBlockVolume)) = num;
		}
	}

	public unsafe float breakBlockPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakBlockPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakBlockPitch)) = num;
		}
	}

	public unsafe float breakBlockPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakBlockPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakBlockPitchUpDown)) = num;
		}
	}

	public unsafe float playerHitVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHitVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHitVolume)) = num;
		}
	}

	public unsafe float playerHitPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHitPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHitPitch)) = num;
		}
	}

	public unsafe float playerHitPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHitPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHitPitchUpDown)) = num;
		}
	}

	public unsafe float playerShootVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerShootVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerShootVolume)) = num;
		}
	}

	public unsafe float playerShootPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerShootPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerShootPitch)) = num;
		}
	}

	public unsafe float playerShootPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerShootPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerShootPitchUpDown)) = num;
		}
	}

	public unsafe float blockTakeHitVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitVolume)) = num;
		}
	}

	public unsafe float blockTakeHitPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitPitch)) = num;
		}
	}

	public unsafe float blockTakeHitPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitPitchUpDown)) = num;
		}
	}

	public unsafe float blockTakeHitWeaponBrokenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitWeaponBrokenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitWeaponBrokenVolume)) = num;
		}
	}

	public unsafe float blockTakeHitWeaponBrokenPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitch)) = num;
		}
	}

	public unsafe float blockTakeHitWeaponBrokenPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitchUpDown)) = num;
		}
	}

	public unsafe float weaponPickaxeBrokenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponPickaxeBrokenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponPickaxeBrokenVolume)) = num;
		}
	}

	public unsafe float weaponPickaxeBrokenPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponPickaxeBrokenPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponPickaxeBrokenPitch)) = num;
		}
	}

	public unsafe float weaponPickaxeBrokenPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponPickaxeBrokenPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponPickaxeBrokenPitchUpDown)) = num;
		}
	}

	public unsafe float createBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_createBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_createBlockVolume)) = num;
		}
	}

	public unsafe float createBlockPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_createBlockPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_createBlockPitch)) = num;
		}
	}

	public unsafe float createBlockPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_createBlockPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_createBlockPitchUpDown)) = num;
		}
	}

	public unsafe float activateBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateBlockVolume)) = num;
		}
	}

	public unsafe float deactivateBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateBlockVolume)) = num;
		}
	}

	public unsafe float enterWaterVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enterWaterVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enterWaterVolume)) = num;
		}
	}

	public unsafe float mountFlyingEngineVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingEngineVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingEngineVolume)) = num;
		}
	}

	public unsafe float exitWaterVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitWaterVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitWaterVolume)) = num;
		}
	}

	public unsafe float buttonClickVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonClickVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonClickVolume)) = num;
		}
	}

	public unsafe float trapDoActionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trapDoActionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trapDoActionVolume)) = num;
		}
	}

	public unsafe float gotHitFromBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotHitFromBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotHitFromBlockVolume)) = num;
		}
	}

	public unsafe float playerDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingVolume)) = num;
		}
	}

	public unsafe float otherPlayerDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerDyingVolume)) = num;
		}
	}

	public unsafe float playerDyingExplosionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingExplosionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingExplosionVolume)) = num;
		}
	}

	public unsafe float playerDyingFlyingMountExplosionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingFlyingMountExplosionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingFlyingMountExplosionVolume)) = num;
		}
	}

	public unsafe float goInPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goInPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goInPortalVolume)) = num;
		}
	}

	public unsafe float goOutPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goOutPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goOutPortalVolume)) = num;
		}
	}

	public unsafe float playerBounceVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceVolume)) = num;
		}
	}

	public unsafe float playerBouncePitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBouncePitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBouncePitch)) = num;
		}
	}

	public unsafe float playerBouncePitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBouncePitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBouncePitchUpDown)) = num;
		}
	}

	public unsafe float playerBounceWithJumpVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceWithJumpVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceWithJumpVolume)) = num;
		}
	}

	public unsafe float playerBounceWithJumpPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceWithJumpPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceWithJumpPitch)) = num;
		}
	}

	public unsafe float playerBounceWithJumpPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceWithJumpPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBounceWithJumpPitchUpDown)) = num;
		}
	}

	public unsafe float playerJumpVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpVolume)) = num;
		}
	}

	public unsafe float playerJumpPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpPitch)) = num;
		}
	}

	public unsafe float playerJumpPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpPitchUpDown)) = num;
		}
	}

	public unsafe float playerLandingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingVolume)) = num;
		}
	}

	public unsafe float playerLandingPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingPitch)) = num;
		}
	}

	public unsafe float playerLandingPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingPitchUpDown)) = num;
		}
	}

	public unsafe float playerStepVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepVolume)) = num;
		}
	}

	public unsafe float playerStepPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepPitch)) = num;
		}
	}

	public unsafe float playerStepPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepPitchUpDown)) = num;
		}
	}

	public unsafe float goInToVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goInToVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goInToVolume)) = num;
		}
	}

	public unsafe float goOutFromVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goOutFromVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goOutFromVolume)) = num;
		}
	}

	public unsafe float lotteryChangeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryChangeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryChangeVolume)) = num;
		}
	}

	public unsafe float lotteryChangePitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryChangePitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryChangePitch)) = num;
		}
	}

	public unsafe float lotteryChangePitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryChangePitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryChangePitchUpDown)) = num;
		}
	}

	public unsafe float lotteryResultVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryResultVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lotteryResultVolume)) = num;
		}
	}

	public unsafe float levelUpPlayerVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpPlayerVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpPlayerVolume)) = num;
		}
	}

	public unsafe float levelUpClanVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpClanVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpClanVolume)) = num;
		}
	}

	public unsafe float changeBackgroundVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeBackgroundVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeBackgroundVolume)) = num;
		}
	}

	public unsafe float playerWingsVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWingsVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWingsVolume)) = num;
		}
	}

	public unsafe float playerWingsPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWingsPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWingsPitch)) = num;
		}
	}

	public unsafe float playerWingsPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWingsPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWingsPitchUpDown)) = num;
		}
	}

	public unsafe float openWrenchMenuVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_openWrenchMenuVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_openWrenchMenuVolume)) = num;
		}
	}

	public unsafe float closeWrenchMenuVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_closeWrenchMenuVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_closeWrenchMenuVolume)) = num;
		}
	}

	public unsafe float moveItemToContainerVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveItemToContainerVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveItemToContainerVolume)) = num;
		}
	}

	public unsafe float takeItemFromContainerVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_takeItemFromContainerVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_takeItemFromContainerVolume)) = num;
		}
	}

	public unsafe float plantSeedVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantSeedVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantSeedVolume)) = num;
		}
	}

	public unsafe float plantSeedPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantSeedPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantSeedPitch)) = num;
		}
	}

	public unsafe float plantSeedPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantSeedPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantSeedPitchUpDown)) = num;
		}
	}

	public unsafe float crossbreedSeedVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossbreedSeedVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossbreedSeedVolume)) = num;
		}
	}

	public unsafe float crossbreedSeedPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossbreedSeedPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossbreedSeedPitch)) = num;
		}
	}

	public unsafe float crossbreedSeedPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossbreedSeedPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossbreedSeedPitchUpDown)) = num;
		}
	}

	public unsafe float gotHitFromOtherPlayerVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotHitFromOtherPlayerVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotHitFromOtherPlayerVolume)) = num;
		}
	}

	public unsafe float tradeAcceptVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeAcceptVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeAcceptVolume)) = num;
		}
	}

	public unsafe float tradePopupVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradePopupVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradePopupVolume)) = num;
		}
	}

	public unsafe float tradeWarningVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeWarningVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeWarningVolume)) = num;
		}
	}

	public unsafe float tradeSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeSuccessVolume)) = num;
		}
	}

	public unsafe float tradeAddItemToSlotVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeAddItemToSlotVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeAddItemToSlotVolume)) = num;
		}
	}

	public unsafe float tradeTakeItemFromSlotVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeTakeItemFromSlotVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeTakeItemFromSlotVolume)) = num;
		}
	}

	public unsafe float otherPlayerEnterWorldVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerEnterWorldVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerEnterWorldVolume)) = num;
		}
	}

	public unsafe float otherPlayerExitWorldVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerExitWorldVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerExitWorldVolume)) = num;
		}
	}

	public unsafe float friendRequestSentVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_friendRequestSentVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_friendRequestSentVolume)) = num;
		}
	}

	public unsafe float selectionClickVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectionClickVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectionClickVolume)) = num;
		}
	}

	public unsafe float purchaseSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_purchaseSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_purchaseSuccessVolume)) = num;
		}
	}

	public unsafe float purchaseFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_purchaseFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_purchaseFailVolume)) = num;
		}
	}

	public unsafe float claimNormalPrizeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimNormalPrizeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimNormalPrizeVolume)) = num;
		}
	}

	public unsafe float claimMainPrizeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimMainPrizeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimMainPrizeVolume)) = num;
		}
	}

	public unsafe float bonusRaffleVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bonusRaffleVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bonusRaffleVolume)) = num;
		}
	}

	public unsafe float shopFlipCardVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shopFlipCardVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shopFlipCardVolume)) = num;
		}
	}

	public unsafe float throwBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_throwBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_throwBlockVolume)) = num;
		}
	}

	public unsafe float throwBlockPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_throwBlockPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_throwBlockPitch)) = num;
		}
	}

	public unsafe float throwBlockPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_throwBlockPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_throwBlockPitchUpDown)) = num;
		}
	}

	public unsafe float achievementNotifyVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achievementNotifyVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achievementNotifyVolume)) = num;
		}
	}

	public unsafe float starHitVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starHitVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starHitVolume)) = num;
		}
	}

	public unsafe float potsOfGemsEventStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potsOfGemsEventStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potsOfGemsEventStartVolume)) = num;
		}
	}

	public unsafe float potsOfGemsEventFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potsOfGemsEventFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potsOfGemsEventFailVolume)) = num;
		}
	}

	public unsafe float potsOfGemsEventSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potsOfGemsEventSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potsOfGemsEventSuccessVolume)) = num;
		}
	}

	public unsafe float privateMessageNotificationVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_privateMessageNotificationVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_privateMessageNotificationVolume)) = num;
		}
	}

	public unsafe float lockCompressVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockCompressVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockCompressVolume)) = num;
		}
	}

	public unsafe float playerSwimVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSwimVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSwimVolume)) = num;
		}
	}

	public unsafe float playerUseRocketVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerUseRocketVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerUseRocketVolume)) = num;
		}
	}

	public unsafe float playerRocketEmptyVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRocketEmptyVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRocketEmptyVolume)) = num;
		}
	}

	public unsafe float blockTakeHitExtraAudioVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitExtraAudioVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitExtraAudioVolume)) = num;
		}
	}

	public unsafe float blockTakeHitExtraAudioPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitExtraAudioPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitExtraAudioPitch)) = num;
		}
	}

	public unsafe float blockTakeHitExtraAudioPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitExtraAudioPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTakeHitExtraAudioPitchUpDown)) = num;
		}
	}

	public unsafe float deathByBlockVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deathByBlockVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deathByBlockVolume)) = num;
		}
	}

	public unsafe float collectItemFromGiftBoxVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemFromGiftBoxVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemFromGiftBoxVolume)) = num;
		}
	}

	public unsafe float dailyQuestCompletedNotificationVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dailyQuestCompletedNotificationVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dailyQuestCompletedNotificationVolume)) = num;
		}
	}

	public unsafe float fertilizedTreeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fertilizedTreeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fertilizedTreeVolume)) = num;
		}
	}

	public unsafe float summonAppearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonAppearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonAppearVolume)) = num;
		}
	}

	public unsafe float summonDisappearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonDisappearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonDisappearVolume)) = num;
		}
	}

	public unsafe float summerEventStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summerEventStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summerEventStartVolume)) = num;
		}
	}

	public unsafe float summerEventFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summerEventFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summerEventFailVolume)) = num;
		}
	}

	public unsafe float summerEventSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summerEventSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summerEventSuccessVolume)) = num;
		}
	}

	public unsafe float playerStepExtraVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepExtraVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepExtraVolume)) = num;
		}
	}

	public unsafe float playerStepExtraPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepExtraPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepExtraPitch)) = num;
		}
	}

	public unsafe float playerStepExtraPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepExtraPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStepExtraPitchUpDown)) = num;
		}
	}

	public unsafe float playerJumpExtraVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpExtraVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpExtraVolume)) = num;
		}
	}

	public unsafe float playerJumpExtraPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpExtraPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpExtraPitch)) = num;
		}
	}

	public unsafe float playerJumpExtraPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpExtraPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerJumpExtraPitchUpDown)) = num;
		}
	}

	public unsafe float playerLandingExtraVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingExtraVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingExtraVolume)) = num;
		}
	}

	public unsafe float playerLandingExtraPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingExtraPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingExtraPitch)) = num;
		}
	}

	public unsafe float playerLandingExtraPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingExtraPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLandingExtraPitchUpDown)) = num;
		}
	}

	public unsafe float changeFamiliarVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeFamiliarVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeFamiliarVolume)) = num;
		}
	}

	public unsafe float puzzleDragVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleDragVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleDragVolume)) = num;
		}
	}

	public unsafe float puzzleSolvedVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleSolvedVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleSolvedVolume)) = num;
		}
	}

	public unsafe float puzzleFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleFailVolume)) = num;
		}
	}

	public unsafe float battleOnVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleOnVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleOnVolume)) = num;
		}
	}

	public unsafe float battleOffVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleOffVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleOffVolume)) = num;
		}
	}

	public unsafe float battleKillVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleKillVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleKillVolume)) = num;
		}
	}

	public unsafe float battleCritVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleCritVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleCritVolume)) = num;
		}
	}

	public unsafe float spiritAppearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritAppearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritAppearVolume)) = num;
		}
	}

	public unsafe float spiritDisappearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritDisappearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritDisappearVolume)) = num;
		}
	}

	public unsafe float spiritDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritDyingVolume)) = num;
		}
	}

	public unsafe float spiritVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spiritVolume)) = num;
		}
	}

	public unsafe float xmasSnowflakeDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xmasSnowflakeDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xmasSnowflakeDyingVolume)) = num;
		}
	}

	public unsafe float changePlayerCostumeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changePlayerCostumeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changePlayerCostumeVolume)) = num;
		}
	}

	public unsafe float resetPlayerCostumeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_resetPlayerCostumeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_resetPlayerCostumeVolume)) = num;
		}
	}

	public unsafe float playerCostumeWerewolfBodyExpressionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCostumeWerewolfBodyExpressionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCostumeWerewolfBodyExpressionVolume)) = num;
		}
	}

	public unsafe float halloweenTowerStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerStartVolume)) = num;
		}
	}

	public unsafe float halloweenTowerEndVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerEndVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerEndVolume)) = num;
		}
	}

	public unsafe float halloweenTowerCounterVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerCounterVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerCounterVolume)) = num;
		}
	}

	public unsafe float halloweenTowerDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenTowerDyingVolume)) = num;
		}
	}

	public unsafe float halloweenLavaVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenLavaVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_halloweenLavaVolume)) = num;
		}
	}

	public unsafe float jetRaceStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceStartVolume)) = num;
		}
	}

	public unsafe float jetRaceEndVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceEndVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceEndVolume)) = num;
		}
	}

	public unsafe float jetRaceCounterVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCounterVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCounterVolume)) = num;
		}
	}

	public unsafe float jetRaceDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceDyingVolume)) = num;
		}
	}

	public unsafe float jetRaceSawVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceSawVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceSawVolume)) = num;
		}
	}

	public unsafe float costumeDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeDyingVolume)) = num;
		}
	}

	public unsafe float gotHitFromAIEnemyVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotHitFromAIEnemyVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotHitFromAIEnemyVolume)) = num;
		}
	}

	public unsafe float aiEnemyGemBurstVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemBurstVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemBurstVolume)) = num;
		}
	}

	public unsafe float aiEnemyPreChargeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyPreChargeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyPreChargeVolume)) = num;
		}
	}

	public unsafe float aiEnemyStepVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStepVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStepVolume)) = num;
		}
	}

	public unsafe float aiEnemyStepPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStepPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStepPitch)) = num;
		}
	}

	public unsafe float aiEnemyStepPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStepPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStepPitchUpDown)) = num;
		}
	}

	public unsafe float aiEnemyShootVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyShootVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyShootVolume)) = num;
		}
	}

	public unsafe float aiEnemyDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyDyingVolume)) = num;
		}
	}

	public unsafe float aiEnemyChargeStepVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyChargeStepVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyChargeStepVolume)) = num;
		}
	}

	public unsafe float aiEnemyChargeStepPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyChargeStepPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyChargeStepPitch)) = num;
		}
	}

	public unsafe float aiEnemyChargeStepPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyChargeStepPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyChargeStepPitchUpDown)) = num;
		}
	}

	public unsafe float aiEnemySelfDestructionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySelfDestructionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySelfDestructionVolume)) = num;
		}
	}

	public unsafe float aiEnemySpawnVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnVolume)) = num;
		}
	}

	public unsafe float aiEnemyDisappearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyDisappearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyDisappearVolume)) = num;
		}
	}

	public unsafe float miningStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miningStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miningStartVolume)) = num;
		}
	}

	public unsafe float pickaxeRepairVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pickaxeRepairVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pickaxeRepairVolume)) = num;
		}
	}

	public unsafe float pickaxeUpgradeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pickaxeUpgradeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pickaxeUpgradeVolume)) = num;
		}
	}

	public unsafe float insertCoinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_insertCoinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_insertCoinVolume)) = num;
		}
	}

	public unsafe float insertCoin2Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_insertCoin2Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_insertCoin2Volume)) = num;
		}
	}

	public unsafe float rouletteSpinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rouletteSpinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rouletteSpinVolume)) = num;
		}
	}

	public unsafe float roulettePrizeOneStarVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeOneStarVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeOneStarVolume)) = num;
		}
	}

	public unsafe float roulettePrizeTwoStarVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeTwoStarVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeTwoStarVolume)) = num;
		}
	}

	public unsafe float roulettePrizeThreeStarVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeThreeStarVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeThreeStarVolume)) = num;
		}
	}

	public unsafe float roulettePrizeFourStarVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeFourStarVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeFourStarVolume)) = num;
		}
	}

	public unsafe float roulettePrizeFiveStarVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeFiveStarVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrizeFiveStarVolume)) = num;
		}
	}

	public unsafe float netherStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherStartVolume)) = num;
		}
	}

	public unsafe float netherExitOpenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherExitOpenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherExitOpenVolume)) = num;
		}
	}

	public unsafe float collectItemWithSpecialAudioVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemWithSpecialAudioVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemWithSpecialAudioVolume)) = num;
		}
	}

	public unsafe float netherEndSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherEndSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherEndSuccessVolume)) = num;
		}
	}

	public unsafe float netherEndFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherEndFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherEndFailVolume)) = num;
		}
	}

	public unsafe float netherWorldNotificationVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherWorldNotificationVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherWorldNotificationVolume)) = num;
		}
	}

	public unsafe float fireworksLaunchVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLaunchVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLaunchVolume)) = num;
		}
	}

	public unsafe float fireworksLaunchPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLaunchPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLaunchPitch)) = num;
		}
	}

	public unsafe float fireworksLaunchPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLaunchPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLaunchPitchUpDown)) = num;
		}
	}

	public unsafe float fireworksExplosionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksExplosionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksExplosionVolume)) = num;
		}
	}

	public unsafe float fireworksExplosionPitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksExplosionPitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksExplosionPitch)) = num;
		}
	}

	public unsafe float fireworksExplosionPitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksExplosionPitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksExplosionPitchUpDown)) = num;
		}
	}

	public unsafe float fireworksCrackleVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksCrackleVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksCrackleVolume)) = num;
		}
	}

	public unsafe float fireworksCracklePitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksCracklePitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksCracklePitch)) = num;
		}
	}

	public unsafe float fireworksCracklePitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksCracklePitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksCracklePitchUpDown)) = num;
		}
	}

	public unsafe float useSrollEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useSrollEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useSrollEffectVolume)) = num;
		}
	}

	public unsafe float deepNetherExitOpenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherExitOpenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherExitOpenVolume)) = num;
		}
	}

	public unsafe float deepNetherStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherStartVolume)) = num;
		}
	}

	public unsafe float deepNetherEndSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherEndSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherEndSuccessVolume)) = num;
		}
	}

	public unsafe float deepNetherEndFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherEndFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherEndFailVolume)) = num;
		}
	}

	public unsafe float deepNetherNotificationVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherNotificationVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deepNetherNotificationVolume)) = num;
		}
	}

	public unsafe float aiEnemyEnemyDieBurstVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyEnemyDieBurstVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyEnemyDieBurstVolume)) = num;
		}
	}

	public unsafe float valentinesDayHeartDyingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_valentinesDayHeartDyingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_valentinesDayHeartDyingVolume)) = num;
		}
	}

	public unsafe float butterflyDisappearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_butterflyDisappearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_butterflyDisappearVolume)) = num;
		}
	}

	public unsafe float easterEggAppearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_easterEggAppearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_easterEggAppearVolume)) = num;
		}
	}

	public unsafe float easterEggDisappearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_easterEggDisappearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_easterEggDisappearVolume)) = num;
		}
	}

	public unsafe float blueParticleAppear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueParticleAppear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueParticleAppear)) = num;
		}
	}

	public unsafe float blueParticleDisappear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueParticleDisappear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueParticleDisappear)) = num;
		}
	}

	public unsafe float blueParticleDying
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueParticleDying);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueParticleDying)) = num;
		}
	}

	public unsafe float activateNetherGroupPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateNetherGroupPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateNetherGroupPortalVolume)) = num;
		}
	}

	public unsafe float deactivateNetherGroupPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateNetherGroupPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateNetherGroupPortalVolume)) = num;
		}
	}

	public unsafe float activateJetRaceGroupPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateJetRaceGroupPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateJetRaceGroupPortalVolume)) = num;
		}
	}

	public unsafe float deactivateJetRaceGroupPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateJetRaceGroupPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateJetRaceGroupPortalVolume)) = num;
		}
	}

	public unsafe float useRecyclerVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useRecyclerVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useRecyclerVolume)) = num;
		}
	}

	public unsafe float activateBluePortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateBluePortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateBluePortalVolume)) = num;
		}
	}

	public unsafe float deactivateBluePortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateBluePortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateBluePortalVolume)) = num;
		}
	}

	public unsafe float activateLabExitPortalVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateLabExitPortalVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activateLabExitPortalVolume)) = num;
		}
	}

	public unsafe float labBossRoomDoorOpenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossRoomDoorOpenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossRoomDoorOpenVolume)) = num;
		}
	}

	public unsafe float labBossJetStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossJetStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossJetStartVolume)) = num;
		}
	}

	public unsafe float aiEnemyActivateAnimationVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyActivateAnimationVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyActivateAnimationVolume)) = num;
		}
	}

	public unsafe float aiEnemyPreStompVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyPreStompVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyPreStompVolume)) = num;
		}
	}

	public unsafe float aiEnemyStompVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStompVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStompVolume)) = num;
		}
	}

	public unsafe float bossDyingSmallExplosionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bossDyingSmallExplosionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bossDyingSmallExplosionVolume)) = num;
		}
	}

	public unsafe float bossDyingLargeExplosionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bossDyingLargeExplosionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bossDyingLargeExplosionVolume)) = num;
		}
	}

	public unsafe float labStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labStartVolume)) = num;
		}
	}

	public unsafe float defeatTheBossVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatTheBossVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatTheBossVolume)) = num;
		}
	}

	public unsafe float labEndSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labEndSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labEndSuccessVolume)) = num;
		}
	}

	public unsafe float labEndFailVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labEndFailVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labEndFailVolume)) = num;
		}
	}

	public unsafe float labTopNotificationVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labTopNotificationVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labTopNotificationVolume)) = num;
		}
	}

	public unsafe float labBossCrashVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossCrashVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossCrashVolume)) = num;
		}
	}

	public unsafe float labBossGroundEngineVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossGroundEngineVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossGroundEngineVolume)) = num;
		}
	}

	public unsafe float labBossAirEngineVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossAirEngineVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossAirEngineVolume)) = num;
		}
	}

	public unsafe float wildBeeHiveVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wildBeeHiveVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wildBeeHiveVolume)) = num;
		}
	}

	public unsafe float warningLightVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_warningLightVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_warningLightVolume)) = num;
		}
	}

	public unsafe float swordInStoneSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_swordInStoneSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_swordInStoneSuccessVolume)) = num;
		}
	}

	public unsafe float noobLockUpgradeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noobLockUpgradeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noobLockUpgradeVolume)) = num;
		}
	}

	public unsafe float wishingWellThrowCoinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellThrowCoinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellThrowCoinVolume)) = num;
		}
	}

	public unsafe float wishingWellPrize1Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize1Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize1Volume)) = num;
		}
	}

	public unsafe float wishingWellPrize2Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize2Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize2Volume)) = num;
		}
	}

	public unsafe float wishingWellPrize3Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize3Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize3Volume)) = num;
		}
	}

	public unsafe float wishingWellPrize4Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize4Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize4Volume)) = num;
		}
	}

	public unsafe float wishingWellPrize5Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize5Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize5Volume)) = num;
		}
	}

	public unsafe float wishingWellPrize6Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize6Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize6Volume)) = num;
		}
	}

	public unsafe float wishingWellPrize7Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize7Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize7Volume)) = num;
		}
	}

	public unsafe float usePotionVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionVolume)) = num;
		}
	}

	public unsafe float potionEffectEndVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionEffectEndVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionEffectEndVolume)) = num;
		}
	}

	public unsafe float extraDropFromAIEnemyVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraDropFromAIEnemyVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraDropFromAIEnemyVolume)) = num;
		}
	}

	public unsafe float recallVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_recallVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_recallVolume)) = num;
		}
	}

	public unsafe float badBowelsVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_badBowelsVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_badBowelsVolume)) = num;
		}
	}

	public unsafe float typewriterVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typewriterVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typewriterVolume)) = num;
		}
	}

	public unsafe float cinematicsEndVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cinematicsEndVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cinematicsEndVolume)) = num;
		}
	}

	public unsafe float tutorialPodEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tutorialPodEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tutorialPodEffectVolume)) = num;
		}
	}

	public unsafe float riftDisappearEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_riftDisappearEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_riftDisappearEffectVolume)) = num;
		}
	}

	public unsafe float wiringUseToolVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringUseToolVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringUseToolVolume)) = num;
		}
	}

	public unsafe float wiringConnectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringConnectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringConnectVolume)) = num;
		}
	}

	public unsafe float wiringDisconnectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringDisconnectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringDisconnectVolume)) = num;
		}
	}

	public unsafe float wiringCancelVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringCancelVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringCancelVolume)) = num;
		}
	}

	public unsafe float worldScreenshotVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldScreenshotVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldScreenshotVolume)) = num;
		}
	}

	public unsafe float changeWeatherVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeWeatherVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeWeatherVolume)) = num;
		}
	}

	public unsafe float playerDyingDieCloudVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingDieCloudVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingDieCloudVolume)) = num;
		}
	}

	public unsafe float otherPlayerDyingDieCloudVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerDyingDieCloudVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherPlayerDyingDieCloudVolume)) = num;
		}
	}

	public unsafe float fishingStartVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingStartVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingStartVolume)) = num;
		}
	}

	public unsafe float fishStrikesVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishStrikesVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishStrikesVolume)) = num;
		}
	}

	public unsafe float fishLostVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishLostVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishLostVolume)) = num;
		}
	}

	public unsafe float fishingBaitStolenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingBaitStolenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingBaitStolenVolume)) = num;
		}
	}

	public unsafe float fishRunVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishRunVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishRunVolume)) = num;
		}
	}

	public unsafe float fishLandButtonActivatedVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishLandButtonActivatedVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishLandButtonActivatedVolume)) = num;
		}
	}

	public unsafe float fishCaughtVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishCaughtVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishCaughtVolume)) = num;
		}
	}

	public unsafe float fishPopupWinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishPopupWinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishPopupWinVolume)) = num;
		}
	}

	public unsafe float fishPopupLoseVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishPopupLoseVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishPopupLoseVolume)) = num;
		}
	}

	public unsafe float fishSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessVolume)) = num;
		}
	}

	public unsafe float fishHookVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishHookVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishHookVolume)) = num;
		}
	}

	public unsafe float fishRunRemoteVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishRunRemoteVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishRunRemoteVolume)) = num;
		}
	}

	public unsafe float fishLostRemoteVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishLostRemoteVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishLostRemoteVolume)) = num;
		}
	}

	public unsafe float fishSuccessPersonalRecordVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessPersonalRecordVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessPersonalRecordVolume)) = num;
		}
	}

	public unsafe float fishSuccessWorldRecordVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessWorldRecordVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessWorldRecordVolume)) = num;
		}
	}

	public unsafe float fishSuccessTopTenRecordVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessTopTenRecordVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishSuccessTopTenRecordVolume)) = num;
		}
	}

	public unsafe float fishingTournamentTicketEndVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingTournamentTicketEndVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingTournamentTicketEndVolume)) = num;
		}
	}

	public unsafe float fishingReelVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingReelVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingReelVolume)) = num;
		}
	}

	public unsafe float fishingReelDragVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingReelDragVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fishingReelDragVolume)) = num;
		}
	}

	public unsafe float netherBossWraithShieldAppearEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherBossWraithShieldAppearEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherBossWraithShieldAppearEffectVolume)) = num;
		}
	}

	public unsafe float netherBossWraithShieldDisappearEffectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherBossWraithShieldDisappearEffectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherBossWraithShieldDisappearEffectVolume)) = num;
		}
	}

	public unsafe float petTalk1Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk1Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk1Volume)) = num;
		}
	}

	public unsafe float petTalk1Pitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk1Pitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk1Pitch)) = num;
		}
	}

	public unsafe float petTalk1PitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk1PitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk1PitchUpDown)) = num;
		}
	}

	public unsafe float petTalk2Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk2Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk2Volume)) = num;
		}
	}

	public unsafe float petTalk2Pitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk2Pitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk2Pitch)) = num;
		}
	}

	public unsafe float petTalk2PitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk2PitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petTalk2PitchUpDown)) = num;
		}
	}

	public unsafe float petEat1Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petEat1Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petEat1Volume)) = num;
		}
	}

	public unsafe float petEat1Pitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petEat1Pitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petEat1Pitch)) = num;
		}
	}

	public unsafe float petEat1PitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petEat1PitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petEat1PitchUpDown)) = num;
		}
	}

	public unsafe float petAngry1Volume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAngry1Volume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAngry1Volume)) = num;
		}
	}

	public unsafe float petAngry1Pitch
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAngry1Pitch);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAngry1Pitch)) = num;
		}
	}

	public unsafe float petAngry1PitchUpDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAngry1PitchUpDown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAngry1PitchUpDown)) = num;
		}
	}

	public unsafe float petCleanVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanVolume)) = num;
		}
	}

	public unsafe float petFreezeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petFreezeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petFreezeVolume)) = num;
		}
	}

	public unsafe float petAdventureStartEndVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAdventureStartEndVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petAdventureStartEndVolume)) = num;
		}
	}

	public unsafe float petInteractSuccessVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petInteractSuccessVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petInteractSuccessVolume)) = num;
		}
	}

	public unsafe float changeLightingVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeLightingVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeLightingVolume)) = num;
		}
	}

	public unsafe float activatePortalCrypticVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activatePortalCrypticVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activatePortalCrypticVolume)) = num;
		}
	}

	public unsafe float deactivatePortalCrypticVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivatePortalCrypticVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivatePortalCrypticVolume)) = num;
		}
	}

	public unsafe float playerActivatedJetRaceAwardGateVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateVolume)) = num;
		}
	}

	public unsafe float jetRaceSawStopVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceSawStopVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceSawStopVolume)) = num;
		}
	}

	public unsafe float bestSetCardAppearVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetCardAppearVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetCardAppearVolume)) = num;
		}
	}

	public unsafe float bestSetCardSelectVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetCardSelectVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetCardSelectVolume)) = num;
		}
	}

	public unsafe float bestSetWinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetWinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetWinVolume)) = num;
		}
	}

	public unsafe float bestSetBadgeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetBadgeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetBadgeVolume)) = num;
		}
	}

	public unsafe float cardCollectionMoveToDeckVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionMoveToDeckVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionMoveToDeckVolume)) = num;
		}
	}

	public unsafe float cardCollectionAddToDeckVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionAddToDeckVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionAddToDeckVolume)) = num;
		}
	}

	public unsafe float cardCollectionRemoveFromDeckVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionRemoveFromDeckVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionRemoveFromDeckVolume)) = num;
		}
	}

	public unsafe float cardCollectionDustVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionDustVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionDustVolume)) = num;
		}
	}

	public unsafe float cardCollectionCraftVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionCraftVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionCraftVolume)) = num;
		}
	}

	public unsafe float cardCollectionToInventoryVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionToInventoryVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardCollectionToInventoryVolume)) = num;
		}
	}

	public unsafe float cardConsumeCardFromInventoryVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardConsumeCardFromInventoryVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardConsumeCardFromInventoryVolume)) = num;
		}
	}

	public unsafe float cardPackOpenVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenVolume)) = num;
		}
	}

	public unsafe float cardPackCardRevealVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackCardRevealVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackCardRevealVolume)) = num;
		}
	}

	public unsafe float cardPackCardRevealGoldVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackCardRevealGoldVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackCardRevealGoldVolume)) = num;
		}
	}

	public unsafe float cardGameOpenBoardVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameOpenBoardVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameOpenBoardVolume)) = num;
		}
	}

	public unsafe float cardGameStartDeckVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameStartDeckVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameStartDeckVolume)) = num;
		}
	}

	public unsafe float cardGameDealFromDeckVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDealFromDeckVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDealFromDeckVolume)) = num;
		}
	}

	public unsafe float cardGameStartPlayerTurnVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameStartPlayerTurnVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameStartPlayerTurnVolume)) = num;
		}
	}

	public unsafe float cardGameEndPlayerTurnVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameEndPlayerTurnVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameEndPlayerTurnVolume)) = num;
		}
	}

	public unsafe float cardGameSelectCardVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameSelectCardVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameSelectCardVolume)) = num;
		}
	}

	public unsafe float cardGameCardToBoardVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardToBoardVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardToBoardVolume)) = num;
		}
	}

	public unsafe float cardGameDuelVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDuelVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDuelVolume)) = num;
		}
	}

	public unsafe float cardGameYouWinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameYouWinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameYouWinVolume)) = num;
		}
	}

	public unsafe float cardGameOpponentWinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameOpponentWinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameOpponentWinVolume)) = num;
		}
	}

	public unsafe float cardGameNumericTimerChangeVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameNumericTimerChangeVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameNumericTimerChangeVolume)) = num;
		}
	}

	public unsafe float cardGameNumericTimerZeroVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameNumericTimerZeroVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameNumericTimerZeroVolume)) = num;
		}
	}

	public unsafe float cardGameOpenUIVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameOpenUIVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameOpenUIVolume)) = num;
		}
	}

	public unsafe float cardGameMoveCardVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameMoveCardVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameMoveCardVolume)) = num;
		}
	}

	public unsafe float cardGameEffectOrActionImpactVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameEffectOrActionImpactVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameEffectOrActionImpactVolume)) = num;
		}
	}

	public unsafe float cardGameDiscardFromDeckVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDiscardFromDeckVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDiscardFromDeckVolume)) = num;
		}
	}

	public unsafe float cardGameTournamentWinningStreakWinVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentWinningStreakWinVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentWinningStreakWinVolume)) = num;
		}
	}

	public unsafe float cardGameTournamentWinningStreakLoseVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentWinningStreakLoseVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentWinningStreakLoseVolume)) = num;
		}
	}

	public unsafe float cardGameTournamentLeagueReachVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentLeagueReachVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentLeagueReachVolume)) = num;
		}
	}

	public unsafe float cardGameTournamentLastLeagueReachVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentLastLeagueReachVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentLastLeagueReachVolume)) = num;
		}
	}

	public unsafe float cardGameTournamentWinningStreakBonusVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentWinningStreakBonusVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTournamentWinningStreakBonusVolume)) = num;
		}
	}

	public unsafe float cardGameRankUpVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameRankUpVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameRankUpVolume)) = num;
		}
	}

	public unsafe float cardGameLegendTierUpVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameLegendTierUpVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameLegendTierUpVolume)) = num;
		}
	}

	public unsafe Hashtable soundsHashtable
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soundsHashtable);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Hashtable>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soundsHashtable)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hashtable));
		}
	}

	public unsafe Il2CppReferenceArray<AudioSource> playerMovementAudioSources
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerMovementAudioSources);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioSource>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerMovementAudioSources)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerMovementAudioSourceIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerMovementAudioSourceIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerMovementAudioSourceIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<AudioSource> sfxAudioSources
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sfxAudioSources);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioSource>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sfxAudioSources)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int sfxAudioSourceIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sfxAudioSourceIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sfxAudioSourceIndex)) = num;
		}
	}

	public unsafe float tempVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempVolume)) = num;
		}
	}

	public unsafe AudioSource mainMenuMusicAudioSource
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuMusicAudioSource);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioSource>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuMusicAudioSource)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioSource));
		}
	}

	public unsafe AudioSource musicAudioSource
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicAudioSource);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioSource>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicAudioSource)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioSource));
		}
	}

	public unsafe Il2CppReferenceArray<AudioSource> ambientAudioSources
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambientAudioSources);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioSource>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambientAudioSources)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe IEnumerator waitToPlayMusicCoroutine
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitToPlayMusicCoroutine);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitToPlayMusicCoroutine)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)enumerator));
		}
	}

	public unsafe float shouldMuteWhenSFXIsMutedVolumeHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldMuteWhenSFXIsMutedVolumeHelper);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldMuteWhenSFXIsMutedVolumeHelper)) = num;
		}
	}

	public unsafe bool shouldMuteSFX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldMuteSFX);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldMuteSFX)) = flag;
		}
	}

	static AudioManager()
	{
		Il2CppClassPointerStore<AudioManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AudioManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioManager>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_mainMenuNormalMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "mainMenuNormalMusic");
		NativeFieldInfoPtr_mainMenuHalloweenMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "mainMenuHalloweenMusic");
		NativeFieldInfoPtr_mainMenuMusicVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "mainMenuMusicVolume");
		NativeFieldInfoPtr_musics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "musics");
		NativeFieldInfoPtr_musicNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "musicNames");
		NativeFieldInfoPtr_ambients = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "ambients");
		NativeFieldInfoPtr_masterAudioMixer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "masterAudioMixer");
		NativeFieldInfoPtr_sfxAudioMixerGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "sfxAudioMixerGroup");
		NativeFieldInfoPtr_fadedMusicSnapshot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fadedMusicSnapshot");
		NativeFieldInfoPtr_normalMusicSnapshot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "normalMusicSnapshot");
		NativeFieldInfoPtr_fadedAmbientSnapshot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fadedAmbientSnapshot");
		NativeFieldInfoPtr_normalAmbientSnapshot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "normalAmbientSnapshot");
		NativeFieldInfoPtr_delayToStartNormalMusicAfterEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "delayToStartNormalMusicAfterEvent");
		NativeFieldInfoPtr_musicVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "musicVolume");
		NativeFieldInfoPtr_ambientVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "ambientVolume");
		NativeFieldInfoPtr_defaultPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "defaultPitch");
		NativeFieldInfoPtr_defaultPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "defaultPitchUpDown");
		NativeFieldInfoPtr_collectItemEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectItemEffectVolume");
		NativeFieldInfoPtr_collectItemEffectPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectItemEffectPitch");
		NativeFieldInfoPtr_collectItemEffectPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectItemEffectPitchUpDown");
		NativeFieldInfoPtr_collectGemEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectGemEffectVolume");
		NativeFieldInfoPtr_collectGemEffectPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectGemEffectPitch");
		NativeFieldInfoPtr_collectGemEffectPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectGemEffectPitchUpDown");
		NativeFieldInfoPtr_changeWearableVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "changeWearableVolume");
		NativeFieldInfoPtr_breakBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "breakBlockVolume");
		NativeFieldInfoPtr_breakBlockPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "breakBlockPitch");
		NativeFieldInfoPtr_breakBlockPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "breakBlockPitchUpDown");
		NativeFieldInfoPtr_playerHitVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerHitVolume");
		NativeFieldInfoPtr_playerHitPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerHitPitch");
		NativeFieldInfoPtr_playerHitPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerHitPitchUpDown");
		NativeFieldInfoPtr_playerShootVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerShootVolume");
		NativeFieldInfoPtr_playerShootPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerShootPitch");
		NativeFieldInfoPtr_playerShootPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerShootPitchUpDown");
		NativeFieldInfoPtr_blockTakeHitVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitVolume");
		NativeFieldInfoPtr_blockTakeHitPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitPitch");
		NativeFieldInfoPtr_blockTakeHitPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitPitchUpDown");
		NativeFieldInfoPtr_blockTakeHitWeaponBrokenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitWeaponBrokenVolume");
		NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitWeaponBrokenPitch");
		NativeFieldInfoPtr_blockTakeHitWeaponBrokenPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitWeaponBrokenPitchUpDown");
		NativeFieldInfoPtr_weaponPickaxeBrokenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "weaponPickaxeBrokenVolume");
		NativeFieldInfoPtr_weaponPickaxeBrokenPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "weaponPickaxeBrokenPitch");
		NativeFieldInfoPtr_weaponPickaxeBrokenPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "weaponPickaxeBrokenPitchUpDown");
		NativeFieldInfoPtr_createBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "createBlockVolume");
		NativeFieldInfoPtr_createBlockPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "createBlockPitch");
		NativeFieldInfoPtr_createBlockPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "createBlockPitchUpDown");
		NativeFieldInfoPtr_activateBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "activateBlockVolume");
		NativeFieldInfoPtr_deactivateBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deactivateBlockVolume");
		NativeFieldInfoPtr_enterWaterVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "enterWaterVolume");
		NativeFieldInfoPtr_mountFlyingEngineVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "mountFlyingEngineVolume");
		NativeFieldInfoPtr_exitWaterVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "exitWaterVolume");
		NativeFieldInfoPtr_buttonClickVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "buttonClickVolume");
		NativeFieldInfoPtr_trapDoActionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "trapDoActionVolume");
		NativeFieldInfoPtr_gotHitFromBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "gotHitFromBlockVolume");
		NativeFieldInfoPtr_playerDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerDyingVolume");
		NativeFieldInfoPtr_otherPlayerDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "otherPlayerDyingVolume");
		NativeFieldInfoPtr_playerDyingExplosionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerDyingExplosionVolume");
		NativeFieldInfoPtr_playerDyingFlyingMountExplosionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerDyingFlyingMountExplosionVolume");
		NativeFieldInfoPtr_goInPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "goInPortalVolume");
		NativeFieldInfoPtr_goOutPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "goOutPortalVolume");
		NativeFieldInfoPtr_playerBounceVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerBounceVolume");
		NativeFieldInfoPtr_playerBouncePitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerBouncePitch");
		NativeFieldInfoPtr_playerBouncePitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerBouncePitchUpDown");
		NativeFieldInfoPtr_playerBounceWithJumpVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerBounceWithJumpVolume");
		NativeFieldInfoPtr_playerBounceWithJumpPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerBounceWithJumpPitch");
		NativeFieldInfoPtr_playerBounceWithJumpPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerBounceWithJumpPitchUpDown");
		NativeFieldInfoPtr_playerJumpVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerJumpVolume");
		NativeFieldInfoPtr_playerJumpPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerJumpPitch");
		NativeFieldInfoPtr_playerJumpPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerJumpPitchUpDown");
		NativeFieldInfoPtr_playerLandingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerLandingVolume");
		NativeFieldInfoPtr_playerLandingPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerLandingPitch");
		NativeFieldInfoPtr_playerLandingPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerLandingPitchUpDown");
		NativeFieldInfoPtr_playerStepVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerStepVolume");
		NativeFieldInfoPtr_playerStepPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerStepPitch");
		NativeFieldInfoPtr_playerStepPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerStepPitchUpDown");
		NativeFieldInfoPtr_goInToVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "goInToVolume");
		NativeFieldInfoPtr_goOutFromVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "goOutFromVolume");
		NativeFieldInfoPtr_lotteryChangeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "lotteryChangeVolume");
		NativeFieldInfoPtr_lotteryChangePitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "lotteryChangePitch");
		NativeFieldInfoPtr_lotteryChangePitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "lotteryChangePitchUpDown");
		NativeFieldInfoPtr_lotteryResultVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "lotteryResultVolume");
		NativeFieldInfoPtr_levelUpPlayerVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "levelUpPlayerVolume");
		NativeFieldInfoPtr_levelUpClanVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "levelUpClanVolume");
		NativeFieldInfoPtr_changeBackgroundVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "changeBackgroundVolume");
		NativeFieldInfoPtr_playerWingsVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerWingsVolume");
		NativeFieldInfoPtr_playerWingsPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerWingsPitch");
		NativeFieldInfoPtr_playerWingsPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerWingsPitchUpDown");
		NativeFieldInfoPtr_openWrenchMenuVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "openWrenchMenuVolume");
		NativeFieldInfoPtr_closeWrenchMenuVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "closeWrenchMenuVolume");
		NativeFieldInfoPtr_moveItemToContainerVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "moveItemToContainerVolume");
		NativeFieldInfoPtr_takeItemFromContainerVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "takeItemFromContainerVolume");
		NativeFieldInfoPtr_plantSeedVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "plantSeedVolume");
		NativeFieldInfoPtr_plantSeedPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "plantSeedPitch");
		NativeFieldInfoPtr_plantSeedPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "plantSeedPitchUpDown");
		NativeFieldInfoPtr_crossbreedSeedVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "crossbreedSeedVolume");
		NativeFieldInfoPtr_crossbreedSeedPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "crossbreedSeedPitch");
		NativeFieldInfoPtr_crossbreedSeedPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "crossbreedSeedPitchUpDown");
		NativeFieldInfoPtr_gotHitFromOtherPlayerVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "gotHitFromOtherPlayerVolume");
		NativeFieldInfoPtr_tradeAcceptVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tradeAcceptVolume");
		NativeFieldInfoPtr_tradePopupVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tradePopupVolume");
		NativeFieldInfoPtr_tradeWarningVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tradeWarningVolume");
		NativeFieldInfoPtr_tradeSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tradeSuccessVolume");
		NativeFieldInfoPtr_tradeAddItemToSlotVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tradeAddItemToSlotVolume");
		NativeFieldInfoPtr_tradeTakeItemFromSlotVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tradeTakeItemFromSlotVolume");
		NativeFieldInfoPtr_otherPlayerEnterWorldVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "otherPlayerEnterWorldVolume");
		NativeFieldInfoPtr_otherPlayerExitWorldVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "otherPlayerExitWorldVolume");
		NativeFieldInfoPtr_friendRequestSentVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "friendRequestSentVolume");
		NativeFieldInfoPtr_selectionClickVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "selectionClickVolume");
		NativeFieldInfoPtr_purchaseSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "purchaseSuccessVolume");
		NativeFieldInfoPtr_purchaseFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "purchaseFailVolume");
		NativeFieldInfoPtr_claimNormalPrizeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "claimNormalPrizeVolume");
		NativeFieldInfoPtr_claimMainPrizeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "claimMainPrizeVolume");
		NativeFieldInfoPtr_bonusRaffleVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bonusRaffleVolume");
		NativeFieldInfoPtr_shopFlipCardVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "shopFlipCardVolume");
		NativeFieldInfoPtr_throwBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "throwBlockVolume");
		NativeFieldInfoPtr_throwBlockPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "throwBlockPitch");
		NativeFieldInfoPtr_throwBlockPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "throwBlockPitchUpDown");
		NativeFieldInfoPtr_achievementNotifyVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "achievementNotifyVolume");
		NativeFieldInfoPtr_starHitVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "starHitVolume");
		NativeFieldInfoPtr_potsOfGemsEventStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "potsOfGemsEventStartVolume");
		NativeFieldInfoPtr_potsOfGemsEventFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "potsOfGemsEventFailVolume");
		NativeFieldInfoPtr_potsOfGemsEventSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "potsOfGemsEventSuccessVolume");
		NativeFieldInfoPtr_privateMessageNotificationVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "privateMessageNotificationVolume");
		NativeFieldInfoPtr_lockCompressVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "lockCompressVolume");
		NativeFieldInfoPtr_playerSwimVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerSwimVolume");
		NativeFieldInfoPtr_playerUseRocketVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerUseRocketVolume");
		NativeFieldInfoPtr_playerRocketEmptyVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerRocketEmptyVolume");
		NativeFieldInfoPtr_blockTakeHitExtraAudioVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitExtraAudioVolume");
		NativeFieldInfoPtr_blockTakeHitExtraAudioPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitExtraAudioPitch");
		NativeFieldInfoPtr_blockTakeHitExtraAudioPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blockTakeHitExtraAudioPitchUpDown");
		NativeFieldInfoPtr_deathByBlockVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deathByBlockVolume");
		NativeFieldInfoPtr_collectItemFromGiftBoxVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectItemFromGiftBoxVolume");
		NativeFieldInfoPtr_dailyQuestCompletedNotificationVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "dailyQuestCompletedNotificationVolume");
		NativeFieldInfoPtr_fertilizedTreeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fertilizedTreeVolume");
		NativeFieldInfoPtr_summonAppearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "summonAppearVolume");
		NativeFieldInfoPtr_summonDisappearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "summonDisappearVolume");
		NativeFieldInfoPtr_summerEventStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "summerEventStartVolume");
		NativeFieldInfoPtr_summerEventFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "summerEventFailVolume");
		NativeFieldInfoPtr_summerEventSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "summerEventSuccessVolume");
		NativeFieldInfoPtr_playerStepExtraVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerStepExtraVolume");
		NativeFieldInfoPtr_playerStepExtraPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerStepExtraPitch");
		NativeFieldInfoPtr_playerStepExtraPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerStepExtraPitchUpDown");
		NativeFieldInfoPtr_playerJumpExtraVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerJumpExtraVolume");
		NativeFieldInfoPtr_playerJumpExtraPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerJumpExtraPitch");
		NativeFieldInfoPtr_playerJumpExtraPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerJumpExtraPitchUpDown");
		NativeFieldInfoPtr_playerLandingExtraVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerLandingExtraVolume");
		NativeFieldInfoPtr_playerLandingExtraPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerLandingExtraPitch");
		NativeFieldInfoPtr_playerLandingExtraPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerLandingExtraPitchUpDown");
		NativeFieldInfoPtr_changeFamiliarVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "changeFamiliarVolume");
		NativeFieldInfoPtr_puzzleDragVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "puzzleDragVolume");
		NativeFieldInfoPtr_puzzleSolvedVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "puzzleSolvedVolume");
		NativeFieldInfoPtr_puzzleFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "puzzleFailVolume");
		NativeFieldInfoPtr_battleOnVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "battleOnVolume");
		NativeFieldInfoPtr_battleOffVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "battleOffVolume");
		NativeFieldInfoPtr_battleKillVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "battleKillVolume");
		NativeFieldInfoPtr_battleCritVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "battleCritVolume");
		NativeFieldInfoPtr_spiritAppearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "spiritAppearVolume");
		NativeFieldInfoPtr_spiritDisappearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "spiritDisappearVolume");
		NativeFieldInfoPtr_spiritDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "spiritDyingVolume");
		NativeFieldInfoPtr_spiritVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "spiritVolume");
		NativeFieldInfoPtr_xmasSnowflakeDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "xmasSnowflakeDyingVolume");
		NativeFieldInfoPtr_changePlayerCostumeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "changePlayerCostumeVolume");
		NativeFieldInfoPtr_resetPlayerCostumeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "resetPlayerCostumeVolume");
		NativeFieldInfoPtr_playerCostumeWerewolfBodyExpressionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerCostumeWerewolfBodyExpressionVolume");
		NativeFieldInfoPtr_halloweenTowerStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "halloweenTowerStartVolume");
		NativeFieldInfoPtr_halloweenTowerEndVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "halloweenTowerEndVolume");
		NativeFieldInfoPtr_halloweenTowerCounterVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "halloweenTowerCounterVolume");
		NativeFieldInfoPtr_halloweenTowerDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "halloweenTowerDyingVolume");
		NativeFieldInfoPtr_halloweenLavaVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "halloweenLavaVolume");
		NativeFieldInfoPtr_jetRaceStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "jetRaceStartVolume");
		NativeFieldInfoPtr_jetRaceEndVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "jetRaceEndVolume");
		NativeFieldInfoPtr_jetRaceCounterVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "jetRaceCounterVolume");
		NativeFieldInfoPtr_jetRaceDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "jetRaceDyingVolume");
		NativeFieldInfoPtr_jetRaceSawVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "jetRaceSawVolume");
		NativeFieldInfoPtr_costumeDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "costumeDyingVolume");
		NativeFieldInfoPtr_gotHitFromAIEnemyVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "gotHitFromAIEnemyVolume");
		NativeFieldInfoPtr_aiEnemyGemBurstVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyGemBurstVolume");
		NativeFieldInfoPtr_aiEnemyPreChargeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyPreChargeVolume");
		NativeFieldInfoPtr_aiEnemyStepVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyStepVolume");
		NativeFieldInfoPtr_aiEnemyStepPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyStepPitch");
		NativeFieldInfoPtr_aiEnemyStepPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyStepPitchUpDown");
		NativeFieldInfoPtr_aiEnemyShootVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyShootVolume");
		NativeFieldInfoPtr_aiEnemyDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyDyingVolume");
		NativeFieldInfoPtr_aiEnemyChargeStepVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyChargeStepVolume");
		NativeFieldInfoPtr_aiEnemyChargeStepPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyChargeStepPitch");
		NativeFieldInfoPtr_aiEnemyChargeStepPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyChargeStepPitchUpDown");
		NativeFieldInfoPtr_aiEnemySelfDestructionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemySelfDestructionVolume");
		NativeFieldInfoPtr_aiEnemySpawnVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemySpawnVolume");
		NativeFieldInfoPtr_aiEnemyDisappearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyDisappearVolume");
		NativeFieldInfoPtr_miningStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "miningStartVolume");
		NativeFieldInfoPtr_pickaxeRepairVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "pickaxeRepairVolume");
		NativeFieldInfoPtr_pickaxeUpgradeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "pickaxeUpgradeVolume");
		NativeFieldInfoPtr_insertCoinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "insertCoinVolume");
		NativeFieldInfoPtr_insertCoin2Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "insertCoin2Volume");
		NativeFieldInfoPtr_rouletteSpinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "rouletteSpinVolume");
		NativeFieldInfoPtr_roulettePrizeOneStarVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "roulettePrizeOneStarVolume");
		NativeFieldInfoPtr_roulettePrizeTwoStarVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "roulettePrizeTwoStarVolume");
		NativeFieldInfoPtr_roulettePrizeThreeStarVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "roulettePrizeThreeStarVolume");
		NativeFieldInfoPtr_roulettePrizeFourStarVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "roulettePrizeFourStarVolume");
		NativeFieldInfoPtr_roulettePrizeFiveStarVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "roulettePrizeFiveStarVolume");
		NativeFieldInfoPtr_netherStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherStartVolume");
		NativeFieldInfoPtr_netherExitOpenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherExitOpenVolume");
		NativeFieldInfoPtr_collectItemWithSpecialAudioVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "collectItemWithSpecialAudioVolume");
		NativeFieldInfoPtr_netherEndSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherEndSuccessVolume");
		NativeFieldInfoPtr_netherEndFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherEndFailVolume");
		NativeFieldInfoPtr_netherWorldNotificationVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherWorldNotificationVolume");
		NativeFieldInfoPtr_fireworksLaunchVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksLaunchVolume");
		NativeFieldInfoPtr_fireworksLaunchPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksLaunchPitch");
		NativeFieldInfoPtr_fireworksLaunchPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksLaunchPitchUpDown");
		NativeFieldInfoPtr_fireworksExplosionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksExplosionVolume");
		NativeFieldInfoPtr_fireworksExplosionPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksExplosionPitch");
		NativeFieldInfoPtr_fireworksExplosionPitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksExplosionPitchUpDown");
		NativeFieldInfoPtr_fireworksCrackleVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksCrackleVolume");
		NativeFieldInfoPtr_fireworksCracklePitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksCracklePitch");
		NativeFieldInfoPtr_fireworksCracklePitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fireworksCracklePitchUpDown");
		NativeFieldInfoPtr_useSrollEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "useSrollEffectVolume");
		NativeFieldInfoPtr_deepNetherExitOpenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deepNetherExitOpenVolume");
		NativeFieldInfoPtr_deepNetherStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deepNetherStartVolume");
		NativeFieldInfoPtr_deepNetherEndSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deepNetherEndSuccessVolume");
		NativeFieldInfoPtr_deepNetherEndFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deepNetherEndFailVolume");
		NativeFieldInfoPtr_deepNetherNotificationVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deepNetherNotificationVolume");
		NativeFieldInfoPtr_aiEnemyEnemyDieBurstVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyEnemyDieBurstVolume");
		NativeFieldInfoPtr_valentinesDayHeartDyingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "valentinesDayHeartDyingVolume");
		NativeFieldInfoPtr_butterflyDisappearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "butterflyDisappearVolume");
		NativeFieldInfoPtr_easterEggAppearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "easterEggAppearVolume");
		NativeFieldInfoPtr_easterEggDisappearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "easterEggDisappearVolume");
		NativeFieldInfoPtr_blueParticleAppear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blueParticleAppear");
		NativeFieldInfoPtr_blueParticleDisappear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blueParticleDisappear");
		NativeFieldInfoPtr_blueParticleDying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "blueParticleDying");
		NativeFieldInfoPtr_activateNetherGroupPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "activateNetherGroupPortalVolume");
		NativeFieldInfoPtr_deactivateNetherGroupPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deactivateNetherGroupPortalVolume");
		NativeFieldInfoPtr_activateJetRaceGroupPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "activateJetRaceGroupPortalVolume");
		NativeFieldInfoPtr_deactivateJetRaceGroupPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deactivateJetRaceGroupPortalVolume");
		NativeFieldInfoPtr_useRecyclerVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "useRecyclerVolume");
		NativeFieldInfoPtr_activateBluePortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "activateBluePortalVolume");
		NativeFieldInfoPtr_deactivateBluePortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deactivateBluePortalVolume");
		NativeFieldInfoPtr_activateLabExitPortalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "activateLabExitPortalVolume");
		NativeFieldInfoPtr_labBossRoomDoorOpenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labBossRoomDoorOpenVolume");
		NativeFieldInfoPtr_labBossJetStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labBossJetStartVolume");
		NativeFieldInfoPtr_aiEnemyActivateAnimationVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyActivateAnimationVolume");
		NativeFieldInfoPtr_aiEnemyPreStompVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyPreStompVolume");
		NativeFieldInfoPtr_aiEnemyStompVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "aiEnemyStompVolume");
		NativeFieldInfoPtr_bossDyingSmallExplosionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bossDyingSmallExplosionVolume");
		NativeFieldInfoPtr_bossDyingLargeExplosionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bossDyingLargeExplosionVolume");
		NativeFieldInfoPtr_labStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labStartVolume");
		NativeFieldInfoPtr_defeatTheBossVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "defeatTheBossVolume");
		NativeFieldInfoPtr_labEndSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labEndSuccessVolume");
		NativeFieldInfoPtr_labEndFailVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labEndFailVolume");
		NativeFieldInfoPtr_labTopNotificationVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labTopNotificationVolume");
		NativeFieldInfoPtr_labBossCrashVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labBossCrashVolume");
		NativeFieldInfoPtr_labBossGroundEngineVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labBossGroundEngineVolume");
		NativeFieldInfoPtr_labBossAirEngineVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "labBossAirEngineVolume");
		NativeFieldInfoPtr_wildBeeHiveVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wildBeeHiveVolume");
		NativeFieldInfoPtr_warningLightVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "warningLightVolume");
		NativeFieldInfoPtr_swordInStoneSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "swordInStoneSuccessVolume");
		NativeFieldInfoPtr_noobLockUpgradeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "noobLockUpgradeVolume");
		NativeFieldInfoPtr_wishingWellThrowCoinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellThrowCoinVolume");
		NativeFieldInfoPtr_wishingWellPrize1Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize1Volume");
		NativeFieldInfoPtr_wishingWellPrize2Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize2Volume");
		NativeFieldInfoPtr_wishingWellPrize3Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize3Volume");
		NativeFieldInfoPtr_wishingWellPrize4Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize4Volume");
		NativeFieldInfoPtr_wishingWellPrize5Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize5Volume");
		NativeFieldInfoPtr_wishingWellPrize6Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize6Volume");
		NativeFieldInfoPtr_wishingWellPrize7Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wishingWellPrize7Volume");
		NativeFieldInfoPtr_usePotionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "usePotionVolume");
		NativeFieldInfoPtr_potionEffectEndVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "potionEffectEndVolume");
		NativeFieldInfoPtr_extraDropFromAIEnemyVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "extraDropFromAIEnemyVolume");
		NativeFieldInfoPtr_recallVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "recallVolume");
		NativeFieldInfoPtr_badBowelsVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "badBowelsVolume");
		NativeFieldInfoPtr_typewriterVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "typewriterVolume");
		NativeFieldInfoPtr_cinematicsEndVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cinematicsEndVolume");
		NativeFieldInfoPtr_tutorialPodEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tutorialPodEffectVolume");
		NativeFieldInfoPtr_riftDisappearEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "riftDisappearEffectVolume");
		NativeFieldInfoPtr_wiringUseToolVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wiringUseToolVolume");
		NativeFieldInfoPtr_wiringConnectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wiringConnectVolume");
		NativeFieldInfoPtr_wiringDisconnectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wiringDisconnectVolume");
		NativeFieldInfoPtr_wiringCancelVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "wiringCancelVolume");
		NativeFieldInfoPtr_worldScreenshotVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "worldScreenshotVolume");
		NativeFieldInfoPtr_changeWeatherVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "changeWeatherVolume");
		NativeFieldInfoPtr_playerDyingDieCloudVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerDyingDieCloudVolume");
		NativeFieldInfoPtr_otherPlayerDyingDieCloudVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "otherPlayerDyingDieCloudVolume");
		NativeFieldInfoPtr_fishingStartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishingStartVolume");
		NativeFieldInfoPtr_fishStrikesVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishStrikesVolume");
		NativeFieldInfoPtr_fishLostVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishLostVolume");
		NativeFieldInfoPtr_fishingBaitStolenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishingBaitStolenVolume");
		NativeFieldInfoPtr_fishRunVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishRunVolume");
		NativeFieldInfoPtr_fishLandButtonActivatedVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishLandButtonActivatedVolume");
		NativeFieldInfoPtr_fishCaughtVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishCaughtVolume");
		NativeFieldInfoPtr_fishPopupWinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishPopupWinVolume");
		NativeFieldInfoPtr_fishPopupLoseVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishPopupLoseVolume");
		NativeFieldInfoPtr_fishSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishSuccessVolume");
		NativeFieldInfoPtr_fishHookVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishHookVolume");
		NativeFieldInfoPtr_fishRunRemoteVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishRunRemoteVolume");
		NativeFieldInfoPtr_fishLostRemoteVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishLostRemoteVolume");
		NativeFieldInfoPtr_fishSuccessPersonalRecordVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishSuccessPersonalRecordVolume");
		NativeFieldInfoPtr_fishSuccessWorldRecordVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishSuccessWorldRecordVolume");
		NativeFieldInfoPtr_fishSuccessTopTenRecordVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishSuccessTopTenRecordVolume");
		NativeFieldInfoPtr_fishingTournamentTicketEndVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishingTournamentTicketEndVolume");
		NativeFieldInfoPtr_fishingReelVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishingReelVolume");
		NativeFieldInfoPtr_fishingReelDragVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "fishingReelDragVolume");
		NativeFieldInfoPtr_netherBossWraithShieldAppearEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherBossWraithShieldAppearEffectVolume");
		NativeFieldInfoPtr_netherBossWraithShieldDisappearEffectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "netherBossWraithShieldDisappearEffectVolume");
		NativeFieldInfoPtr_petTalk1Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petTalk1Volume");
		NativeFieldInfoPtr_petTalk1Pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petTalk1Pitch");
		NativeFieldInfoPtr_petTalk1PitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petTalk1PitchUpDown");
		NativeFieldInfoPtr_petTalk2Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petTalk2Volume");
		NativeFieldInfoPtr_petTalk2Pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petTalk2Pitch");
		NativeFieldInfoPtr_petTalk2PitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petTalk2PitchUpDown");
		NativeFieldInfoPtr_petEat1Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petEat1Volume");
		NativeFieldInfoPtr_petEat1Pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petEat1Pitch");
		NativeFieldInfoPtr_petEat1PitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petEat1PitchUpDown");
		NativeFieldInfoPtr_petAngry1Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petAngry1Volume");
		NativeFieldInfoPtr_petAngry1Pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petAngry1Pitch");
		NativeFieldInfoPtr_petAngry1PitchUpDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petAngry1PitchUpDown");
		NativeFieldInfoPtr_petCleanVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petCleanVolume");
		NativeFieldInfoPtr_petFreezeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petFreezeVolume");
		NativeFieldInfoPtr_petAdventureStartEndVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petAdventureStartEndVolume");
		NativeFieldInfoPtr_petInteractSuccessVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "petInteractSuccessVolume");
		NativeFieldInfoPtr_changeLightingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "changeLightingVolume");
		NativeFieldInfoPtr_activatePortalCrypticVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "activatePortalCrypticVolume");
		NativeFieldInfoPtr_deactivatePortalCrypticVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "deactivatePortalCrypticVolume");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateVolume");
		NativeFieldInfoPtr_jetRaceSawStopVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "jetRaceSawStopVolume");
		NativeFieldInfoPtr_bestSetCardAppearVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bestSetCardAppearVolume");
		NativeFieldInfoPtr_bestSetCardSelectVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bestSetCardSelectVolume");
		NativeFieldInfoPtr_bestSetWinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bestSetWinVolume");
		NativeFieldInfoPtr_bestSetBadgeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "bestSetBadgeVolume");
		NativeFieldInfoPtr_cardCollectionMoveToDeckVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardCollectionMoveToDeckVolume");
		NativeFieldInfoPtr_cardCollectionAddToDeckVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardCollectionAddToDeckVolume");
		NativeFieldInfoPtr_cardCollectionRemoveFromDeckVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardCollectionRemoveFromDeckVolume");
		NativeFieldInfoPtr_cardCollectionDustVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardCollectionDustVolume");
		NativeFieldInfoPtr_cardCollectionCraftVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardCollectionCraftVolume");
		NativeFieldInfoPtr_cardCollectionToInventoryVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardCollectionToInventoryVolume");
		NativeFieldInfoPtr_cardConsumeCardFromInventoryVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardConsumeCardFromInventoryVolume");
		NativeFieldInfoPtr_cardPackOpenVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardPackOpenVolume");
		NativeFieldInfoPtr_cardPackCardRevealVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardPackCardRevealVolume");
		NativeFieldInfoPtr_cardPackCardRevealGoldVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardPackCardRevealGoldVolume");
		NativeFieldInfoPtr_cardGameOpenBoardVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameOpenBoardVolume");
		NativeFieldInfoPtr_cardGameStartDeckVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameStartDeckVolume");
		NativeFieldInfoPtr_cardGameDealFromDeckVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameDealFromDeckVolume");
		NativeFieldInfoPtr_cardGameStartPlayerTurnVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameStartPlayerTurnVolume");
		NativeFieldInfoPtr_cardGameEndPlayerTurnVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameEndPlayerTurnVolume");
		NativeFieldInfoPtr_cardGameSelectCardVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameSelectCardVolume");
		NativeFieldInfoPtr_cardGameCardToBoardVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameCardToBoardVolume");
		NativeFieldInfoPtr_cardGameDuelVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameDuelVolume");
		NativeFieldInfoPtr_cardGameYouWinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameYouWinVolume");
		NativeFieldInfoPtr_cardGameOpponentWinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameOpponentWinVolume");
		NativeFieldInfoPtr_cardGameNumericTimerChangeVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameNumericTimerChangeVolume");
		NativeFieldInfoPtr_cardGameNumericTimerZeroVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameNumericTimerZeroVolume");
		NativeFieldInfoPtr_cardGameOpenUIVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameOpenUIVolume");
		NativeFieldInfoPtr_cardGameMoveCardVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameMoveCardVolume");
		NativeFieldInfoPtr_cardGameEffectOrActionImpactVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameEffectOrActionImpactVolume");
		NativeFieldInfoPtr_cardGameDiscardFromDeckVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameDiscardFromDeckVolume");
		NativeFieldInfoPtr_cardGameTournamentWinningStreakWinVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameTournamentWinningStreakWinVolume");
		NativeFieldInfoPtr_cardGameTournamentWinningStreakLoseVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameTournamentWinningStreakLoseVolume");
		NativeFieldInfoPtr_cardGameTournamentLeagueReachVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameTournamentLeagueReachVolume");
		NativeFieldInfoPtr_cardGameTournamentLastLeagueReachVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameTournamentLastLeagueReachVolume");
		NativeFieldInfoPtr_cardGameTournamentWinningStreakBonusVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameTournamentWinningStreakBonusVolume");
		NativeFieldInfoPtr_cardGameRankUpVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameRankUpVolume");
		NativeFieldInfoPtr_cardGameLegendTierUpVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "cardGameLegendTierUpVolume");
		NativeFieldInfoPtr_soundsHashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "soundsHashtable");
		NativeFieldInfoPtr_playerMovementAudioSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerMovementAudioSources");
		NativeFieldInfoPtr_playerMovementAudioSourceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "playerMovementAudioSourceIndex");
		NativeFieldInfoPtr_sfxAudioSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "sfxAudioSources");
		NativeFieldInfoPtr_sfxAudioSourceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "sfxAudioSourceIndex");
		NativeFieldInfoPtr_tempVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "tempVolume");
		NativeFieldInfoPtr_mainMenuMusicAudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "mainMenuMusicAudioSource");
		NativeFieldInfoPtr_musicAudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "musicAudioSource");
		NativeFieldInfoPtr_ambientAudioSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "ambientAudioSources");
		NativeFieldInfoPtr_waitToPlayMusicCoroutine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "waitToPlayMusicCoroutine");
		NativeFieldInfoPtr_shouldMuteWhenSFXIsMutedVolumeHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "shouldMuteWhenSFXIsMutedVolumeHelper");
		NativeFieldInfoPtr_shouldMuteSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, "shouldMuteSFX");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666079);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666080);
		NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_SoundsHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666081);
		NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_SoundsHelper_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666082);
		NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithBlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666083);
		NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithBlockType_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666084);
		NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithBlockMaterialClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666085);
		NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithBlockMaterialClass_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666086);
		NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithAIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666087);
		NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithAIEnemyType_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666088);
		NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithCardRarity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666089);
		NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithCardRarity_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666090);
		NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithCardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666091);
		NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithCardType_Single_Single_Single_Single_AudioMixerType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666092);
		NativeMethodInfoPtr_InitAudioClips_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666093);
		NativeMethodInfoPtr_GetMainMenuMusicName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666094);
		NativeMethodInfoPtr_UpdateMainMenuMusicVolume_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666095);
		NativeMethodInfoPtr_IsMainMenuMusicPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666096);
		NativeMethodInfoPtr_PlayMainMenuMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666097);
		NativeMethodInfoPtr_FadeOutMainMenuMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666098);
		NativeMethodInfoPtr_StopMainMenuMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666099);
		NativeMethodInfoPtr_UpdateAmbientVolume_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666100);
		NativeMethodInfoPtr_GetNormalAmbientVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666101);
		NativeMethodInfoPtr_PlayAmbient_Public_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666102);
		NativeMethodInfoPtr_FadeOutAmbient_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666103);
		NativeMethodInfoPtr_StopAmbient_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666104);
		NativeMethodInfoPtr_IsAmbientPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666105);
		NativeMethodInfoPtr_UpdateMusicVolume_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666106);
		NativeMethodInfoPtr_IsMusicPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666107);
		NativeMethodInfoPtr_GetNormalMusicVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666108);
		NativeMethodInfoPtr_PlayMusic_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666109);
		NativeMethodInfoPtr_PlayNextMusic_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666110);
		NativeMethodInfoPtr_PlayPreviousMusic_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666111);
		NativeMethodInfoPtr_FadeOutMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666112);
		NativeMethodInfoPtr_StopMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666113);
		NativeMethodInfoPtr_ClearAndStopWaitingMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666114);
		NativeMethodInfoPtr_GetMusicName_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666115);
		NativeMethodInfoPtr_IsPlayingMusicSameAsWanted_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666116);
		NativeMethodInfoPtr_PlayEventMusic_Public_Void_Int32_Single_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666117);
		NativeMethodInfoPtr_StopEventMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666118);
		NativeMethodInfoPtr_WaitToPlayMusic_Private_IEnumerator_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666119);
		NativeMethodInfoPtr_PlayButtonClick_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666120);
		NativeMethodInfoPtr_PlaySelectionClick_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666121);
		NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_SoundType_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666122);
		NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666123);
		NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_BlockType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666124);
		NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_BlockMaterialClass_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666125);
		NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_AIEnemyType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666126);
		NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_CardRarity_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666127);
		NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_CardType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666128);
		NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_BlockType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666129);
		NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_BlockMaterialClass_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666130);
		NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_AIEnemyType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666131);
		NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_CardRarity_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666132);
		NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_CardType_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666133);
		NativeMethodInfoPtr_PlayAudio_Private_Single_AudioClip_Single_Single_Single_Single_AudioMixerType_Single_Fake3DAudioDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666134);
		NativeMethodInfoPtr_IsMuteAudioActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666135);
		NativeMethodInfoPtr_IsMuteMusicActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666136);
		NativeMethodInfoPtr_MuteAudio_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666137);
		NativeMethodInfoPtr_UnmuteAudio_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666138);
		NativeMethodInfoPtr_MuteMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666139);
		NativeMethodInfoPtr_UnmuteMusic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666140);
		NativeMethodInfoPtr_MuteSFX_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666141);
		NativeMethodInfoPtr_ResetSFXMute_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666142);
		NativeMethodInfoPtr_ShouldMuteSFXByCardGame_Public_Boolean_SoundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666143);
		NativeMethodInfoPtr_ShouldMuteSeparateSFXByCardGame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666144);
		NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666145);
		NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666146);
		NativeMethodInfoPtr_OnSceneChange_Public_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666147);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioManager>.NativeClassPtr, 100666148);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36021, XrefRangeEnd = 36053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36053, XrefRangeEnd = 36054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(191)]
	[CachedScanResults(RefRangeStart = 36059, RefRangeEnd = 36250, XrefRangeStart = 36054, XrefRangeEnd = 36059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClipsHelper(SoundType soundType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted, SoundsHelper soundsHelper)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelper);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_SoundsHelper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36284, RefRangeEnd = 36285, XrefRangeStart = 36250, XrefRangeEnd = 36284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sounds InitAudioClipsHelperHelper(SoundsHelper soundsHelper, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelper);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_SoundsHelper_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sounds>(intPtr) : null;
	}

	[CallerCount(60)]
	[CachedScanResults(RefRangeStart = 36290, RefRangeEnd = 36350, XrefRangeStart = 36285, XrefRangeEnd = 36290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClipsHelper(SoundType soundType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted, Il2CppReferenceArray<SoundsHelperWithBlockType> soundsHelperWithBlockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelperWithBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithBlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36380, RefRangeEnd = 36381, XrefRangeStart = 36350, XrefRangeEnd = 36380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sounds InitAudioClipsHelperHelper(Il2CppReferenceArray<SoundsHelperWithBlockType> soundsHelpersWithBlockType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelpersWithBlockType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithBlockType_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sounds>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 36386, RefRangeEnd = 36391, XrefRangeStart = 36381, XrefRangeEnd = 36386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClipsHelper(SoundType soundType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted, Il2CppReferenceArray<SoundsHelperWithBlockMaterialClass> soundsHelperWithBlockMaterialClass)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelperWithBlockMaterialClass);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithBlockMaterialClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36421, RefRangeEnd = 36422, XrefRangeStart = 36391, XrefRangeEnd = 36421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sounds InitAudioClipsHelperHelper(Il2CppReferenceArray<SoundsHelperWithBlockMaterialClass> soundsHelpersWithBlockMaterialClass, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelpersWithBlockMaterialClass);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithBlockMaterialClass_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sounds>(intPtr) : null;
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 36427, RefRangeEnd = 36441, XrefRangeStart = 36422, XrefRangeEnd = 36427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClipsHelper(SoundType soundType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted, Il2CppReferenceArray<SoundsHelperWithAIEnemyType> soundsHelperWithAIEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelperWithAIEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithAIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36471, RefRangeEnd = 36472, XrefRangeStart = 36441, XrefRangeEnd = 36471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sounds InitAudioClipsHelperHelper(Il2CppReferenceArray<SoundsHelperWithAIEnemyType> soundsHelpersWithAIEnemyType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelpersWithAIEnemyType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithAIEnemyType_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sounds>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36477, RefRangeEnd = 36478, XrefRangeStart = 36472, XrefRangeEnd = 36477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClipsHelper(SoundType soundType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted, Il2CppReferenceArray<SoundsHelperWithCardRarity> soundsHelperWithCardRarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelperWithCardRarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithCardRarity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36508, RefRangeEnd = 36509, XrefRangeStart = 36478, XrefRangeEnd = 36508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sounds InitAudioClipsHelperHelper(Il2CppReferenceArray<SoundsHelperWithCardRarity> soundsHelpersWithCardRarity, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelpersWithCardRarity);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithCardRarity_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sounds>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36514, RefRangeEnd = 36515, XrefRangeStart = 36509, XrefRangeEnd = 36514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClipsHelper(SoundType soundType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted, Il2CppReferenceArray<SoundsHelperWithCardType> soundsHelperWithCardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelperWithCardType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelper_Private_Void_SoundType_Single_Single_Single_Single_AudioMixerType_Boolean_Il2CppReferenceArray_1_SoundsHelperWithCardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36545, RefRangeEnd = 36546, XrefRangeStart = 36515, XrefRangeEnd = 36545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sounds InitAudioClipsHelperHelper(Il2CppReferenceArray<SoundsHelperWithCardType> soundsHelpersWithCardType, float canPlaySoundTime, float volume, float pitch, float pitchUpDown, AudioMixerType audioMixerType, bool shouldMuteWhenSFXIsMuted)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)soundsHelpersWithCardType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &canPlaySoundTime;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(bool**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldMuteWhenSFXIsMuted;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClipsHelperHelper_Private_Sounds_Il2CppReferenceArray_1_SoundsHelperWithCardType_Single_Single_Single_Single_AudioMixerType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sounds>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 53585, RefRangeEnd = 53586, XrefRangeStart = 36546, XrefRangeEnd = 53585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAudioClips()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAudioClips_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53586, XrefRangeEnd = 53590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetMainMenuMusicName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMainMenuMusicName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53590, XrefRangeEnd = 53604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateMainMenuMusicVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateMainMenuMusicVolume_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 53614, RefRangeEnd = 53616, XrefRangeStart = 53604, XrefRangeEnd = 53614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMainMenuMusicPlaying()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMainMenuMusicPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 53673, RefRangeEnd = 53675, XrefRangeStart = 53616, XrefRangeEnd = 53673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayMainMenuMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayMainMenuMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 53698, RefRangeEnd = 53699, XrefRangeStart = 53675, XrefRangeEnd = 53698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FadeOutMainMenuMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FadeOutMainMenuMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 53709, RefRangeEnd = 53711, XrefRangeStart = 53699, XrefRangeEnd = 53709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopMainMenuMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopMainMenuMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53711, XrefRangeEnd = 53719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateAmbientVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAmbientVolume_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 53731, RefRangeEnd = 53732, XrefRangeStart = 53719, XrefRangeEnd = 53731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNormalAmbientVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNormalAmbientVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 53769, RefRangeEnd = 53776, XrefRangeStart = 53732, XrefRangeEnd = 53769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayAmbient(Il2CppStructArray<int> index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayAmbient_Public_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53776, XrefRangeEnd = 53791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FadeOutAmbient()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FadeOutAmbient_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 53795, RefRangeEnd = 53802, XrefRangeStart = 53791, XrefRangeEnd = 53795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopAmbient()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopAmbient_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53802, XrefRangeEnd = 53807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsAmbientPlaying()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAmbientPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 53833, RefRangeEnd = 53834, XrefRangeStart = 53807, XrefRangeEnd = 53833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateMusicVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateMusicVolume_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 53841, RefRangeEnd = 53845, XrefRangeStart = 53834, XrefRangeEnd = 53841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMusicPlaying()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMusicPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53845, XrefRangeEnd = 53857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNormalMusicVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNormalMusicVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 53903, RefRangeEnd = 53925, XrefRangeStart = 53857, XrefRangeEnd = 53903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayMusic(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayMusic_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53925, XrefRangeEnd = 53953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int PlayNextMusic(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayNextMusic_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53953, XrefRangeEnd = 53978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int PlayPreviousMusic(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayPreviousMusic_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 54008, RefRangeEnd = 54019, XrefRangeStart = 53978, XrefRangeEnd = 54008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FadeOutMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FadeOutMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 54029, RefRangeEnd = 54043, XrefRangeStart = 54019, XrefRangeEnd = 54029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 54046, RefRangeEnd = 54048, XrefRangeStart = 54043, XrefRangeEnd = 54046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearAndStopWaitingMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAndStopWaitingMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 54056, RefRangeEnd = 54059, XrefRangeStart = 54048, XrefRangeEnd = 54056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetMusicName(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMusicName_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 54096, RefRangeEnd = 54100, XrefRangeStart = 54059, XrefRangeEnd = 54096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsPlayingMusicSameAsWanted(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsPlayingMusicSameAsWanted_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 54103, RefRangeEnd = 54104, XrefRangeStart = 54100, XrefRangeEnd = 54103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayEventMusic(int index, float eventStartAudioLength, WorldRandomEventType worldRandomEventType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&index);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &eventStartAudioLength;
		*(WorldRandomEventType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &worldRandomEventType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayEventMusic_Public_Void_Int32_Single_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 54110, RefRangeEnd = 54115, XrefRangeStart = 54104, XrefRangeEnd = 54110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopEventMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopEventMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 54118, RefRangeEnd = 54120, XrefRangeStart = 54115, XrefRangeEnd = 54118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator WaitToPlayMusic(float seconds, int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&seconds);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WaitToPlayMusic_Private_IEnumerator_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 54121, RefRangeEnd = 54123, XrefRangeStart = 54120, XrefRangeEnd = 54121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayButtonClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayButtonClick_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54123, XrefRangeEnd = 54124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlaySelectionClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySelectionClick_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 54142, RefRangeEnd = 54143, XrefRangeStart = 54124, XrefRangeEnd = 54142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip GetAudioClip(SoundType soundType, World.BlockType blockType, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&soundType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_SoundType_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioClip>(intPtr) : null;
	}

	[CallerCount(1392)]
	[CachedScanResults(RefRangeStart = 54151, RefRangeEnd = 55543, XrefRangeStart = 54143, XrefRangeEnd = 54151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFX(SoundType soundType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&soundType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(89)]
	[CachedScanResults(RefRangeStart = 55551, RefRangeEnd = 55640, XrefRangeStart = 55543, XrefRangeEnd = 55551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFX(SoundType soundType, World.BlockType blockType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&soundType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_BlockType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 55648, RefRangeEnd = 55659, XrefRangeStart = 55640, XrefRangeEnd = 55648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFX(SoundType soundType, World.BlockMaterialClass blockMaterialClass, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&soundType);
		*(World.BlockMaterialClass**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockMaterialClass;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_BlockMaterialClass_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(51)]
	[CachedScanResults(RefRangeStart = 55667, RefRangeEnd = 55718, XrefRangeStart = 55659, XrefRangeEnd = 55667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFX(SoundType soundType, AIEnemyType aiEnemyType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&soundType);
		*(AIEnemyType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiEnemyType;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_AIEnemyType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55718, XrefRangeEnd = 55726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFX(SoundType soundType, CardRarity cardRarity, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&soundType);
		*(CardRarity**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardRarity;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_CardRarity_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55726, XrefRangeEnd = 55734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFX(SoundType soundType, CardType cardType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&soundType);
		*(CardType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardType;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFX_Public_Single_SoundType_CardType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 55755, RefRangeEnd = 55757, XrefRangeStart = 55734, XrefRangeEnd = 55755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFXHelper(Sounds sounds, SoundType soundType, World.BlockType blockType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sounds);
		*(SoundType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soundType;
		*(World.BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_BlockType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 55778, RefRangeEnd = 55779, XrefRangeStart = 55757, XrefRangeEnd = 55778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFXHelper(Sounds sounds, SoundType soundType, World.BlockMaterialClass blockMaterialClass, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sounds);
		*(SoundType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soundType;
		*(World.BlockMaterialClass**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockMaterialClass;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_BlockMaterialClass_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 55800, RefRangeEnd = 55801, XrefRangeStart = 55779, XrefRangeEnd = 55800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFXHelper(Sounds sounds, SoundType soundType, AIEnemyType aiEnemyType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sounds);
		*(SoundType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soundType;
		*(AIEnemyType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiEnemyType;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_AIEnemyType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 55822, RefRangeEnd = 55823, XrefRangeStart = 55801, XrefRangeEnd = 55822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFXHelper(Sounds sounds, SoundType soundType, CardRarity cardRarity, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sounds);
		*(SoundType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soundType;
		*(CardRarity**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardRarity;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_CardRarity_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 55844, RefRangeEnd = 55846, XrefRangeStart = 55823, XrefRangeEnd = 55844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlaySFXHelper(Sounds sounds, SoundType soundType, CardType cardType, float distance = 0f, int audioIndex = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sounds);
		*(SoundType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soundType;
		*(CardType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardType;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlaySFXHelper_Private_Single_Sounds_SoundType_CardType_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 55908, RefRangeEnd = 55913, XrefRangeStart = 55846, XrefRangeEnd = 55908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PlayAudio(AudioClip audioClip, float volume, float pitch, float pitchUpDown, float distance, AudioMixerType audioMixerType, float sfxVolumeByShouldMuteSFX, Fake3DAudioDistance fake3DAudioDistance)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioClip);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &volume;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitch;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &pitchUpDown;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		*(AudioMixerType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioMixerType;
		*(float**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &sfxVolumeByShouldMuteSFX;
		*(Fake3DAudioDistance**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &fake3DAudioDistance;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayAudio_Private_Single_AudioClip_Single_Single_Single_Single_AudioMixerType_Single_Fake3DAudioDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 55924, RefRangeEnd = 55943, XrefRangeStart = 55913, XrefRangeEnd = 55924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMuteAudioActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMuteAudioActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55943, XrefRangeEnd = 55947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMuteMusicActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMuteMusicActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 55961, RefRangeEnd = 55963, XrefRangeStart = 55947, XrefRangeEnd = 55961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MuteAudio()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MuteAudio_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 55977, RefRangeEnd = 55979, XrefRangeStart = 55963, XrefRangeEnd = 55977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UnmuteAudio()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnmuteAudio_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 55993, RefRangeEnd = 55995, XrefRangeStart = 55979, XrefRangeEnd = 55993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MuteMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MuteMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 56009, RefRangeEnd = 56011, XrefRangeStart = 55995, XrefRangeEnd = 56009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UnmuteMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnmuteMusic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void MuteSFX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MuteSFX_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ResetSFXMute()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetSFXMute_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool ShouldMuteSFXByCardGame(SoundType soundType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&soundType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldMuteSFXByCardGame_Public_Boolean_SoundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 56011, XrefRangeEnd = 56018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldMuteSeparateSFXByCardGame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldMuteSeparateSFXByCardGame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 56018, XrefRangeEnd = 56028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 56028, XrefRangeEnd = 56038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDisable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 56038, XrefRangeEnd = 56063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnSceneChange(Scene scene, LoadSceneMode mode)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&scene);
		*(LoadSceneMode**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mode;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnSceneChange_Public_Void_Scene_LoadSceneMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 56063, XrefRangeEnd = 56255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioManager()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioManager>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AudioManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
