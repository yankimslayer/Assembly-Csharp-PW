using System;
using System.Runtime.CompilerServices;
using DevToDev.Analytics;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class AnalyticsHelper : Il2CppSystem.Object
{
	public enum UIInteractionButton
	{
		AchievementsMain,
		QuestInfo,
		QuestLog,
		Achievements,
		World,
		Friends,
		Clan,
		UserInfoWorld,
		UserInfoFriend,
		UserInfoClan,
		SocialMain,
		Help,
		HelpBotMain,
		News,
		Worlds,
		ActiveWorlds,
		RecentlyVisitedWorlds,
		TopRatedWorlds,
		FavoriteWorlds,
		Social,
		Shop,
		Events,
		Settings,
		About,
		GameSettings,
		OptionsUIMain,
		PlayerInfo,
		MainMenu,
		Recipes,
		AdjustPerks,
		ShopGems,
		ShopBytes,
		Vip,
		CardCollection
	}

	public enum UIInteractionCategory
	{
		Achievement,
		Social,
		MainMenu,
		Help,
		HelpBot,
		News,
		Events,
		Settings,
		OptionsUI,
		ShopMain,
		PlayerInfo,
		JetRaceStart
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_colorString;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorEndString;

	private static readonly System.IntPtr NativeFieldInfoPtr_analyticsInitAtPlayerDataMessage;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherStartTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherStartTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_secretBaseLaboratoryStartTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningStartTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishWaitStartTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishWaitEndTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherEndDeath;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherEndExitingThroughDoor;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherEndDeath;

	private static readonly System.IntPtr NativeFieldInfoPtr_deepNetherEndExitingThroughPortal;

	private static readonly System.IntPtr NativeFieldInfoPtr_secretBaseLaboratoryEndDeath;

	private static readonly System.IntPtr NativeFieldInfoPtr_secretBaseLaboratoryEndSuccess;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenTowerStartPaymentMethod;

	private static readonly System.IntPtr NativeFieldInfoPtr_recyclerNPCFishing;

	private static readonly System.IntPtr NativeFieldInfoPtr_recyclerNPCMining;

	private static readonly System.IntPtr NativeFieldInfoPtr_butterflyCaptured;

	private static readonly System.IntPtr NativeFieldInfoPtr_butterflyReturned;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetSubmitEntry;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetSubmitUpdate;

	private static readonly System.IntPtr NativeFieldInfoPtr_famFoodCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_famFoodSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_famFoodBuy;

	private static readonly System.IntPtr NativeFieldInfoPtr_famEvolveStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_famEvolveSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_friendsSendRequest;

	private static readonly System.IntPtr NativeFieldInfoPtr_friendsDeclineRequest;

	private static readonly System.IntPtr NativeFieldInfoPtr_friendsAcceptRequest;

	private static readonly System.IntPtr NativeFieldInfoPtr_friendsRemoveFriend;

	private static readonly System.IntPtr NativeFieldInfoPtr_achievementActionCompletion;

	private static readonly System.IntPtr NativeFieldInfoPtr_achievementActionRewardCollected;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeControls;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeStandaloneButtons;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeAudio;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeMusic;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeBackgrounds;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeWeathers;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeShadows;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeSlotsize;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeGameplayUIOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsChangeFPS;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionUse;

	private static readonly System.IntPtr NativeFieldInfoPtr_treasureChestMethodKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_treasureChestMethodGems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerPerksAdd;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerPerksRemove;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyBonusRollNameRegular;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyBonusRollNameVIP;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyBonusRollTypeDaily;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyBonusRollTypeBonus;

	private static readonly System.IntPtr NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockWorld;

	private static readonly System.IntPtr NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockSmall;

	private static readonly System.IntPtr NativeFieldInfoPtr_goIntoNonDynamicWorldWithoutLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldWarpChat;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldWarpFriend;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldWarpWOTW;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldWarpNPC;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldWarpFavoritesHologram;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldFavoriteAdd;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldFavoriteRemove;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyQuestsCompleted;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyQuestsDiscarded;

	private static readonly System.IntPtr NativeFieldInfoPtr_questsCompleted;

	private static readonly System.IntPtr NativeFieldInfoPtr_questsPhaseEnded;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanQuestsCompleted;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanQuestsDiscarded;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentLeaguePromotion;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTournamentLeagueDemotion;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanLeaveLeft;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanLeaveKicked;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningEndDeath;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningEndExit;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatMessageGlobal;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatMessageWorld;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatMessagePrivate;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatMessageFrequency;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatMessageClan;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorOMatCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorOMatSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_ftueButtonChoiceNameOldFisherman;

	private static readonly System.IntPtr NativeFieldInfoPtr_ftueButtonChoiceNameHomeKitPopup;

	private static readonly System.IntPtr NativeFieldInfoPtr_ftueButtonChoiceOpen;

	private static readonly System.IntPtr NativeFieldInfoPtr_ftueButtonChoiceClose;

	private static readonly System.IntPtr NativeFieldInfoPtr_ftueButtonChoiceOpenShop;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemClaimVIP;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemClaimClan;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemClaimBestSetVotePrize;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemClaimBestSetWinPrize;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemClaimFishingTournamentPrize;

	private static readonly System.IntPtr NativeFieldInfoPtr_currencyGemsIncreaseLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_currencyGemsIncrease;

	private static readonly System.IntPtr NativeFieldInfoPtr_currencyGemsDecreaseLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_currencyGemsDecrease;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldSend;

	private static readonly System.IntPtr NativeFieldInfoPtr_addGemsCollectableAmountLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_addGemsCollectableAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyAdTVWatch;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyAdTVClaim;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyAdShopWatch;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyPVPKill;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyLevelUp;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyIAP;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyMiningRoulette;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyJetRaceRoulette;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyWorldPuzzleReward;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyCollectable;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyAchievement;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyGive;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyFishingTournamentPrize;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyNetherGameOver;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyNetherCompleted;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyTreasurePouch;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyXmasCalendar;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyRecycleAllFishes;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyRecycleFish;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyRecycleAllMiningGemstones;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyRecycleMiningGemstone;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyQuest;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyVIPLoginBonus;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyClanDailyReward;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyWonBestSet;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyWonBestSetVotingRaffle;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyRollDailyBonus;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyDailyQuest;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyRecycle;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyTrade;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyVendor;

	private static readonly System.IntPtr NativeFieldInfoPtr_addCurrencyPending;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseFree;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseCurrencyItems;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeByteCoinAtShop;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFishingGearCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeMiningGearCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeColorOMatCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeColorOMatSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFamFoodCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFamFoodSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFamFoodBuy;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypePotionCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypePotionSkip;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseJetRaceEntry;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseMiningRouletteToken;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFlyingMountCraft;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeBuyBankSlots;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeBuyInventorySpace;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeBuyBestSetEntry;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeOpenTreasureChest;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeClanDonate;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeClanReputationLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeFishingRodUpgrade;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeMiningPickaxeUpgrade;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeClanCreate;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeUnlockPlayerExpression;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeUpgradeNoobLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypePetFreeze;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeHalloweenTowerEntry;

	private static readonly System.IntPtr NativeFieldInfoPtr_inAppPurchaseTypeChatGlobalMessage;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldTrackTutorial;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTutorialStepFromSave_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendPurchaseEvent_Public_Static_Void_String_Double_String_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackInAppPurchase_Public_Static_Void_String_String_Int32_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackInAppPurchase_Public_Static_Void_String_String_Int32_Dictionary_2_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendCurrencyCurrentBalanceEvent_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendCurrencyAccrualEvent_Private_Static_Void_String_Int32_String_DTDAccrualType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackCurrencyGems_Public_Static_Void_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackCurrencyGems_Private_Static_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackAddGems_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperSendAddGems_Private_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackAddGemsCollectable_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackAddGemsCollectableClearQueue_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackAddByteCoins_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendLevelUpEvent_Public_Static_Void_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackTutorial_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartWaitFishing_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EndWaitFishing_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_UIInteractionButton_UIInteractionCategory_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_String_UIInteractionCategory_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackPopupShown_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackLanguageSetting_Public_Static_Void_LanguageSelection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackTrade_Public_Static_Void_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackTrade_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetHalloweenTowerStartPaymentMethod_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackHalloweenTowerStart_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Method_Internal_Static_String_Il2CppStructArray_1_InventoryKey_Int32_0;

	public unsafe static string colorString
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_colorString, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_colorString, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string colorEndString
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_colorEndString, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_colorEndString, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool analyticsInitAtPlayerDataMessage
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_analyticsInitAtPlayerDataMessage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_analyticsInitAtPlayerDataMessage, (void*)(&flag));
		}
	}

	public unsafe static long netherStartTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_netherStartTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_netherStartTicks, (void*)(&num));
		}
	}

	public unsafe static long deepNetherStartTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_deepNetherStartTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_deepNetherStartTicks, (void*)(&num));
		}
	}

	public unsafe static long secretBaseLaboratoryStartTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_secretBaseLaboratoryStartTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_secretBaseLaboratoryStartTicks, (void*)(&num));
		}
	}

	public unsafe static long miningStartTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningStartTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningStartTicks, (void*)(&num));
		}
	}

	public unsafe static long fishWaitStartTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishWaitStartTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishWaitStartTicks, (void*)(&num));
		}
	}

	public unsafe static long fishWaitEndTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishWaitEndTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishWaitEndTicks, (void*)(&num));
		}
	}

	public unsafe static string netherEndDeath
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_netherEndDeath, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_netherEndDeath, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string netherEndExitingThroughDoor
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_netherEndExitingThroughDoor, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_netherEndExitingThroughDoor, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string deepNetherEndDeath
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_deepNetherEndDeath, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_deepNetherEndDeath, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string deepNetherEndExitingThroughPortal
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_deepNetherEndExitingThroughPortal, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_deepNetherEndExitingThroughPortal, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string secretBaseLaboratoryEndDeath
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_secretBaseLaboratoryEndDeath, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_secretBaseLaboratoryEndDeath, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string secretBaseLaboratoryEndSuccess
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_secretBaseLaboratoryEndSuccess, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_secretBaseLaboratoryEndSuccess, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string halloweenTowerStartPaymentMethod
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_halloweenTowerStartPaymentMethod, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_halloweenTowerStartPaymentMethod, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string recyclerNPCFishing
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_recyclerNPCFishing, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_recyclerNPCFishing, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string recyclerNPCMining
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_recyclerNPCMining, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_recyclerNPCMining, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string butterflyCaptured
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_butterflyCaptured, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_butterflyCaptured, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string butterflyReturned
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_butterflyReturned, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_butterflyReturned, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string bestSetSubmitEntry
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_bestSetSubmitEntry, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_bestSetSubmitEntry, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string bestSetSubmitUpdate
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_bestSetSubmitUpdate, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_bestSetSubmitUpdate, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string famFoodCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_famFoodCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_famFoodCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string famFoodSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_famFoodSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_famFoodSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string famFoodBuy
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_famFoodBuy, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_famFoodBuy, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string famEvolveStart
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_famEvolveStart, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_famEvolveStart, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string famEvolveSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_famEvolveSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_famEvolveSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string friendsSendRequest
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_friendsSendRequest, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_friendsSendRequest, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string friendsDeclineRequest
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_friendsDeclineRequest, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_friendsDeclineRequest, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string friendsAcceptRequest
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_friendsAcceptRequest, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_friendsAcceptRequest, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string friendsRemoveFriend
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_friendsRemoveFriend, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_friendsRemoveFriend, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string achievementActionCompletion
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_achievementActionCompletion, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_achievementActionCompletion, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string achievementActionRewardCollected
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_achievementActionRewardCollected, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_achievementActionRewardCollected, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeControls
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeControls, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeControls, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeStandaloneButtons
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeStandaloneButtons, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeStandaloneButtons, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeAudio
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeAudio, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeAudio, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeMusic
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeMusic, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeMusic, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeAnimations
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeAnimations, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeAnimations, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeBackgrounds
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeBackgrounds, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeBackgrounds, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeWeathers
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeWeathers, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeWeathers, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeShadows
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeShadows, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeShadows, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeSlotsize
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeSlotsize, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeSlotsize, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeGameplayUIOffset
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeGameplayUIOffset, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeGameplayUIOffset, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string settingsChangeFPS
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_settingsChangeFPS, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_settingsChangeFPS, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potionCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potionCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potionCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potionSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potionSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potionSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potionUse
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potionUse, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potionUse, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string treasureChestMethodKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_treasureChestMethodKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_treasureChestMethodKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string treasureChestMethodGems
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_treasureChestMethodGems, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_treasureChestMethodGems, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerPerksAdd
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerPerksAdd, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerPerksAdd, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerPerksRemove
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerPerksRemove, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerPerksRemove, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dailyBonusRollNameRegular
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dailyBonusRollNameRegular, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dailyBonusRollNameRegular, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dailyBonusRollNameVIP
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dailyBonusRollNameVIP, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dailyBonusRollNameVIP, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dailyBonusRollTypeDaily
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dailyBonusRollTypeDaily, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dailyBonusRollTypeDaily, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dailyBonusRollTypeBonus
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dailyBonusRollTypeBonus, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dailyBonusRollTypeBonus, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string goIntoNonDynamicWorldWithLockWorld
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockWorld, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockWorld, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string goIntoNonDynamicWorldWithLockSmall
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockSmall, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockSmall, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string goIntoNonDynamicWorldWithoutLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_goIntoNonDynamicWorldWithoutLock, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_goIntoNonDynamicWorldWithoutLock, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldWarpChat
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldWarpChat, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldWarpChat, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldWarpFriend
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldWarpFriend, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldWarpFriend, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldWarpWOTW
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldWarpWOTW, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldWarpWOTW, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldWarpNPC
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldWarpNPC, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldWarpNPC, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldWarpFavoritesHologram
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldWarpFavoritesHologram, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldWarpFavoritesHologram, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldFavoriteAdd
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldFavoriteAdd, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldFavoriteAdd, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string worldFavoriteRemove
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldFavoriteRemove, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldFavoriteRemove, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dailyQuestsCompleted
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dailyQuestsCompleted, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dailyQuestsCompleted, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dailyQuestsDiscarded
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dailyQuestsDiscarded, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dailyQuestsDiscarded, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string questsCompleted
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_questsCompleted, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_questsCompleted, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string questsPhaseEnded
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_questsPhaseEnded, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_questsPhaseEnded, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanQuestsCompleted
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanQuestsCompleted, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanQuestsCompleted, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanQuestsDiscarded
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanQuestsDiscarded, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanQuestsDiscarded, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string cardGameTournamentLeaguePromotion
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardGameTournamentLeaguePromotion, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardGameTournamentLeaguePromotion, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string cardGameTournamentLeagueDemotion
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardGameTournamentLeagueDemotion, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardGameTournamentLeagueDemotion, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanLeaveLeft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanLeaveLeft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanLeaveLeft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanLeaveKicked
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanLeaveKicked, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanLeaveKicked, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string miningEndDeath
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningEndDeath, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningEndDeath, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string miningEndExit
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningEndExit, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningEndExit, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chatMessageGlobal
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chatMessageGlobal, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chatMessageGlobal, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chatMessageWorld
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chatMessageWorld, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chatMessageWorld, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chatMessagePrivate
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chatMessagePrivate, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chatMessagePrivate, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chatMessageFrequency
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chatMessageFrequency, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chatMessageFrequency, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chatMessageClan
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chatMessageClan, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chatMessageClan, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string colorOMatCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_colorOMatCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_colorOMatCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string colorOMatSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_colorOMatSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_colorOMatSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ftueButtonChoiceNameOldFisherman
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ftueButtonChoiceNameOldFisherman, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ftueButtonChoiceNameOldFisherman, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ftueButtonChoiceNameHomeKitPopup
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ftueButtonChoiceNameHomeKitPopup, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ftueButtonChoiceNameHomeKitPopup, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ftueButtonChoiceOpen
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ftueButtonChoiceOpen, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ftueButtonChoiceOpen, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ftueButtonChoiceClose
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ftueButtonChoiceClose, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ftueButtonChoiceClose, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ftueButtonChoiceOpenShop
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ftueButtonChoiceOpenShop, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ftueButtonChoiceOpenShop, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string gemClaimVIP
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gemClaimVIP, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gemClaimVIP, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string gemClaimClan
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gemClaimClan, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gemClaimClan, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string gemClaimBestSetVotePrize
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gemClaimBestSetVotePrize, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gemClaimBestSetVotePrize, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string gemClaimBestSetWinPrize
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gemClaimBestSetWinPrize, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gemClaimBestSetWinPrize, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string gemClaimFishingTournamentPrize
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gemClaimFishingTournamentPrize, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gemClaimFishingTournamentPrize, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static int currencyGemsIncreaseLimit
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currencyGemsIncreaseLimit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currencyGemsIncreaseLimit, (void*)(&num));
		}
	}

	public unsafe static int currencyGemsIncrease
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currencyGemsIncrease, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currencyGemsIncrease, (void*)(&num));
		}
	}

	public unsafe static int currencyGemsDecreaseLimit
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currencyGemsDecreaseLimit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currencyGemsDecreaseLimit, (void*)(&num));
		}
	}

	public unsafe static int currencyGemsDecrease
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currencyGemsDecrease, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currencyGemsDecrease, (void*)(&num));
		}
	}

	public unsafe static bool shouldSend
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_shouldSend, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_shouldSend, (void*)(&flag));
		}
	}

	public unsafe static int addGemsCollectableAmountLimit
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addGemsCollectableAmountLimit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addGemsCollectableAmountLimit, (void*)(&num));
		}
	}

	public unsafe static int addGemsCollectableAmount
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addGemsCollectableAmount, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addGemsCollectableAmount, (void*)(&num));
		}
	}

	public unsafe static string addCurrencyAdTVWatch
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyAdTVWatch, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyAdTVWatch, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyAdTVClaim
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyAdTVClaim, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyAdTVClaim, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyAdShopWatch
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyAdShopWatch, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyAdShopWatch, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyPVPKill
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyPVPKill, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyPVPKill, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyLevelUp
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyLevelUp, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyLevelUp, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyIAP
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyIAP, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyIAP, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyMiningRoulette
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyMiningRoulette, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyMiningRoulette, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyJetRaceRoulette
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyJetRaceRoulette, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyJetRaceRoulette, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyWorldPuzzleReward
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyWorldPuzzleReward, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyWorldPuzzleReward, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyCollectable
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyCollectable, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyCollectable, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyAchievement
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyAchievement, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyAchievement, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyGive
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyGive, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyGive, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyFishingTournamentPrize
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyFishingTournamentPrize, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyFishingTournamentPrize, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyNetherGameOver
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyNetherGameOver, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyNetherGameOver, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyNetherCompleted
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyNetherCompleted, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyNetherCompleted, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyTreasurePouch
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyTreasurePouch, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyTreasurePouch, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyXmasCalendar
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyXmasCalendar, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyXmasCalendar, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyRecycleAllFishes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyRecycleAllFishes, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyRecycleAllFishes, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyRecycleFish
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyRecycleFish, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyRecycleFish, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyRecycleAllMiningGemstones
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyRecycleAllMiningGemstones, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyRecycleAllMiningGemstones, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyRecycleMiningGemstone
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyRecycleMiningGemstone, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyRecycleMiningGemstone, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyQuest
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyQuest, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyQuest, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyVIPLoginBonus
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyVIPLoginBonus, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyVIPLoginBonus, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyClanDailyReward
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyClanDailyReward, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyClanDailyReward, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyWonBestSet
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyWonBestSet, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyWonBestSet, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyWonBestSetVotingRaffle
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyWonBestSetVotingRaffle, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyWonBestSetVotingRaffle, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyRollDailyBonus
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyRollDailyBonus, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyRollDailyBonus, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyDailyQuest
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyDailyQuest, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyDailyQuest, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyRecycle
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyRecycle, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyRecycle, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyTrade
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyTrade, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyTrade, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyVendor
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyVendor, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyVendor, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string addCurrencyPending
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_addCurrencyPending, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_addCurrencyPending, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseFree
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseFree, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseFree, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseCurrencyItems
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseCurrencyItems, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseCurrencyItems, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeByteCoinAtShop
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeByteCoinAtShop, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeByteCoinAtShop, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFishingGearCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFishingGearCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFishingGearCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeMiningGearCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeMiningGearCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeMiningGearCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeColorOMatCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeColorOMatCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeColorOMatCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeColorOMatSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeColorOMatSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeColorOMatSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFamFoodCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFamFoodCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFamFoodCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFamFoodSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFamFoodSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFamFoodSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFamFoodBuy
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFamFoodBuy, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFamFoodBuy, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFamEvolveStart
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveStart, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveStart, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFamEvolveSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypePotionCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypePotionCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypePotionCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypePotionSkip
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypePotionSkip, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypePotionSkip, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseJetRaceEntry
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseJetRaceEntry, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseJetRaceEntry, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseMiningRouletteToken
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseMiningRouletteToken, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseMiningRouletteToken, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFlyingMountCraft
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFlyingMountCraft, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFlyingMountCraft, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeBuyBankSlots
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeBuyBankSlots, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeBuyBankSlots, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeBuyInventorySpace
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeBuyInventorySpace, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeBuyInventorySpace, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeBuyBestSetEntry
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeBuyBestSetEntry, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeBuyBestSetEntry, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeOpenTreasureChest
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeOpenTreasureChest, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeOpenTreasureChest, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeClanDonate
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeClanDonate, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeClanDonate, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeClanReputationLevel
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeClanReputationLevel, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeClanReputationLevel, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeFishingRodUpgrade
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeFishingRodUpgrade, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeFishingRodUpgrade, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeMiningPickaxeUpgrade
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeMiningPickaxeUpgrade, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeMiningPickaxeUpgrade, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeClanCreate
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeClanCreate, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeClanCreate, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeUnlockPlayerExpression
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeUnlockPlayerExpression, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeUnlockPlayerExpression, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeUpgradeNoobLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeUpgradeNoobLock, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeUpgradeNoobLock, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypePetFreeze
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypePetFreeze, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypePetFreeze, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeHalloweenTowerEntry
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeHalloweenTowerEntry, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeHalloweenTowerEntry, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inAppPurchaseTypeChatGlobalMessage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inAppPurchaseTypeChatGlobalMessage, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inAppPurchaseTypeChatGlobalMessage, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool shouldTrackTutorial
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_shouldTrackTutorial, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_shouldTrackTutorial, (void*)(&flag));
		}
	}

	static AnalyticsHelper()
	{
		Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AnalyticsHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr);
		NativeFieldInfoPtr_colorString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "colorString");
		NativeFieldInfoPtr_colorEndString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "colorEndString");
		NativeFieldInfoPtr_analyticsInitAtPlayerDataMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "analyticsInitAtPlayerDataMessage");
		NativeFieldInfoPtr_netherStartTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "netherStartTicks");
		NativeFieldInfoPtr_deepNetherStartTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "deepNetherStartTicks");
		NativeFieldInfoPtr_secretBaseLaboratoryStartTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "secretBaseLaboratoryStartTicks");
		NativeFieldInfoPtr_miningStartTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "miningStartTicks");
		NativeFieldInfoPtr_fishWaitStartTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "fishWaitStartTicks");
		NativeFieldInfoPtr_fishWaitEndTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "fishWaitEndTicks");
		NativeFieldInfoPtr_netherEndDeath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "netherEndDeath");
		NativeFieldInfoPtr_netherEndExitingThroughDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "netherEndExitingThroughDoor");
		NativeFieldInfoPtr_deepNetherEndDeath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "deepNetherEndDeath");
		NativeFieldInfoPtr_deepNetherEndExitingThroughPortal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "deepNetherEndExitingThroughPortal");
		NativeFieldInfoPtr_secretBaseLaboratoryEndDeath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "secretBaseLaboratoryEndDeath");
		NativeFieldInfoPtr_secretBaseLaboratoryEndSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "secretBaseLaboratoryEndSuccess");
		NativeFieldInfoPtr_halloweenTowerStartPaymentMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "halloweenTowerStartPaymentMethod");
		NativeFieldInfoPtr_recyclerNPCFishing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "recyclerNPCFishing");
		NativeFieldInfoPtr_recyclerNPCMining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "recyclerNPCMining");
		NativeFieldInfoPtr_butterflyCaptured = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "butterflyCaptured");
		NativeFieldInfoPtr_butterflyReturned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "butterflyReturned");
		NativeFieldInfoPtr_bestSetSubmitEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "bestSetSubmitEntry");
		NativeFieldInfoPtr_bestSetSubmitUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "bestSetSubmitUpdate");
		NativeFieldInfoPtr_famFoodCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "famFoodCraft");
		NativeFieldInfoPtr_famFoodSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "famFoodSkip");
		NativeFieldInfoPtr_famFoodBuy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "famFoodBuy");
		NativeFieldInfoPtr_famEvolveStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "famEvolveStart");
		NativeFieldInfoPtr_famEvolveSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "famEvolveSkip");
		NativeFieldInfoPtr_friendsSendRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "friendsSendRequest");
		NativeFieldInfoPtr_friendsDeclineRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "friendsDeclineRequest");
		NativeFieldInfoPtr_friendsAcceptRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "friendsAcceptRequest");
		NativeFieldInfoPtr_friendsRemoveFriend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "friendsRemoveFriend");
		NativeFieldInfoPtr_achievementActionCompletion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "achievementActionCompletion");
		NativeFieldInfoPtr_achievementActionRewardCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "achievementActionRewardCollected");
		NativeFieldInfoPtr_settingsChangeControls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeControls");
		NativeFieldInfoPtr_settingsChangeStandaloneButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeStandaloneButtons");
		NativeFieldInfoPtr_settingsChangeAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeAudio");
		NativeFieldInfoPtr_settingsChangeMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeMusic");
		NativeFieldInfoPtr_settingsChangeAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeAnimations");
		NativeFieldInfoPtr_settingsChangeBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeBackgrounds");
		NativeFieldInfoPtr_settingsChangeWeathers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeWeathers");
		NativeFieldInfoPtr_settingsChangeShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeShadows");
		NativeFieldInfoPtr_settingsChangeSlotsize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeSlotsize");
		NativeFieldInfoPtr_settingsChangeGameplayUIOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeGameplayUIOffset");
		NativeFieldInfoPtr_settingsChangeFPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "settingsChangeFPS");
		NativeFieldInfoPtr_potionCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "potionCraft");
		NativeFieldInfoPtr_potionSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "potionSkip");
		NativeFieldInfoPtr_potionUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "potionUse");
		NativeFieldInfoPtr_treasureChestMethodKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "treasureChestMethodKey");
		NativeFieldInfoPtr_treasureChestMethodGems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "treasureChestMethodGems");
		NativeFieldInfoPtr_playerPerksAdd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "playerPerksAdd");
		NativeFieldInfoPtr_playerPerksRemove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "playerPerksRemove");
		NativeFieldInfoPtr_dailyBonusRollNameRegular = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "dailyBonusRollNameRegular");
		NativeFieldInfoPtr_dailyBonusRollNameVIP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "dailyBonusRollNameVIP");
		NativeFieldInfoPtr_dailyBonusRollTypeDaily = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "dailyBonusRollTypeDaily");
		NativeFieldInfoPtr_dailyBonusRollTypeBonus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "dailyBonusRollTypeBonus");
		NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "goIntoNonDynamicWorldWithLockWorld");
		NativeFieldInfoPtr_goIntoNonDynamicWorldWithLockSmall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "goIntoNonDynamicWorldWithLockSmall");
		NativeFieldInfoPtr_goIntoNonDynamicWorldWithoutLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "goIntoNonDynamicWorldWithoutLock");
		NativeFieldInfoPtr_worldWarpChat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldWarpChat");
		NativeFieldInfoPtr_worldWarpFriend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldWarpFriend");
		NativeFieldInfoPtr_worldWarpWOTW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldWarpWOTW");
		NativeFieldInfoPtr_worldWarpNPC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldWarpNPC");
		NativeFieldInfoPtr_worldWarpFavoritesHologram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldWarpFavoritesHologram");
		NativeFieldInfoPtr_worldFavoriteAdd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldFavoriteAdd");
		NativeFieldInfoPtr_worldFavoriteRemove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "worldFavoriteRemove");
		NativeFieldInfoPtr_dailyQuestsCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "dailyQuestsCompleted");
		NativeFieldInfoPtr_dailyQuestsDiscarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "dailyQuestsDiscarded");
		NativeFieldInfoPtr_questsCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "questsCompleted");
		NativeFieldInfoPtr_questsPhaseEnded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "questsPhaseEnded");
		NativeFieldInfoPtr_clanQuestsCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "clanQuestsCompleted");
		NativeFieldInfoPtr_clanQuestsDiscarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "clanQuestsDiscarded");
		NativeFieldInfoPtr_cardGameTournamentLeaguePromotion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "cardGameTournamentLeaguePromotion");
		NativeFieldInfoPtr_cardGameTournamentLeagueDemotion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "cardGameTournamentLeagueDemotion");
		NativeFieldInfoPtr_clanLeaveLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "clanLeaveLeft");
		NativeFieldInfoPtr_clanLeaveKicked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "clanLeaveKicked");
		NativeFieldInfoPtr_miningEndDeath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "miningEndDeath");
		NativeFieldInfoPtr_miningEndExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "miningEndExit");
		NativeFieldInfoPtr_chatMessageGlobal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "chatMessageGlobal");
		NativeFieldInfoPtr_chatMessageWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "chatMessageWorld");
		NativeFieldInfoPtr_chatMessagePrivate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "chatMessagePrivate");
		NativeFieldInfoPtr_chatMessageFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "chatMessageFrequency");
		NativeFieldInfoPtr_chatMessageClan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "chatMessageClan");
		NativeFieldInfoPtr_colorOMatCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "colorOMatCraft");
		NativeFieldInfoPtr_colorOMatSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "colorOMatSkip");
		NativeFieldInfoPtr_ftueButtonChoiceNameOldFisherman = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "ftueButtonChoiceNameOldFisherman");
		NativeFieldInfoPtr_ftueButtonChoiceNameHomeKitPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "ftueButtonChoiceNameHomeKitPopup");
		NativeFieldInfoPtr_ftueButtonChoiceOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "ftueButtonChoiceOpen");
		NativeFieldInfoPtr_ftueButtonChoiceClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "ftueButtonChoiceClose");
		NativeFieldInfoPtr_ftueButtonChoiceOpenShop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "ftueButtonChoiceOpenShop");
		NativeFieldInfoPtr_gemClaimVIP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "gemClaimVIP");
		NativeFieldInfoPtr_gemClaimClan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "gemClaimClan");
		NativeFieldInfoPtr_gemClaimBestSetVotePrize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "gemClaimBestSetVotePrize");
		NativeFieldInfoPtr_gemClaimBestSetWinPrize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "gemClaimBestSetWinPrize");
		NativeFieldInfoPtr_gemClaimFishingTournamentPrize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "gemClaimFishingTournamentPrize");
		NativeFieldInfoPtr_currencyGemsIncreaseLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "currencyGemsIncreaseLimit");
		NativeFieldInfoPtr_currencyGemsIncrease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "currencyGemsIncrease");
		NativeFieldInfoPtr_currencyGemsDecreaseLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "currencyGemsDecreaseLimit");
		NativeFieldInfoPtr_currencyGemsDecrease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "currencyGemsDecrease");
		NativeFieldInfoPtr_shouldSend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "shouldSend");
		NativeFieldInfoPtr_addGemsCollectableAmountLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addGemsCollectableAmountLimit");
		NativeFieldInfoPtr_addGemsCollectableAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addGemsCollectableAmount");
		NativeFieldInfoPtr_addCurrencyAdTVWatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyAdTVWatch");
		NativeFieldInfoPtr_addCurrencyAdTVClaim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyAdTVClaim");
		NativeFieldInfoPtr_addCurrencyAdShopWatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyAdShopWatch");
		NativeFieldInfoPtr_addCurrencyPVPKill = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyPVPKill");
		NativeFieldInfoPtr_addCurrencyLevelUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyLevelUp");
		NativeFieldInfoPtr_addCurrencyIAP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyIAP");
		NativeFieldInfoPtr_addCurrencyMiningRoulette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyMiningRoulette");
		NativeFieldInfoPtr_addCurrencyJetRaceRoulette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyJetRaceRoulette");
		NativeFieldInfoPtr_addCurrencyWorldPuzzleReward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyWorldPuzzleReward");
		NativeFieldInfoPtr_addCurrencyCollectable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyCollectable");
		NativeFieldInfoPtr_addCurrencyAchievement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyAchievement");
		NativeFieldInfoPtr_addCurrencyGive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyGive");
		NativeFieldInfoPtr_addCurrencyFishingTournamentPrize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyFishingTournamentPrize");
		NativeFieldInfoPtr_addCurrencyNetherGameOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyNetherGameOver");
		NativeFieldInfoPtr_addCurrencyNetherCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyNetherCompleted");
		NativeFieldInfoPtr_addCurrencyTreasurePouch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyTreasurePouch");
		NativeFieldInfoPtr_addCurrencyXmasCalendar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyXmasCalendar");
		NativeFieldInfoPtr_addCurrencyRecycleAllFishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyRecycleAllFishes");
		NativeFieldInfoPtr_addCurrencyRecycleFish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyRecycleFish");
		NativeFieldInfoPtr_addCurrencyRecycleAllMiningGemstones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyRecycleAllMiningGemstones");
		NativeFieldInfoPtr_addCurrencyRecycleMiningGemstone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyRecycleMiningGemstone");
		NativeFieldInfoPtr_addCurrencyQuest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyQuest");
		NativeFieldInfoPtr_addCurrencyVIPLoginBonus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyVIPLoginBonus");
		NativeFieldInfoPtr_addCurrencyClanDailyReward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyClanDailyReward");
		NativeFieldInfoPtr_addCurrencyWonBestSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyWonBestSet");
		NativeFieldInfoPtr_addCurrencyWonBestSetVotingRaffle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyWonBestSetVotingRaffle");
		NativeFieldInfoPtr_addCurrencyRollDailyBonus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyRollDailyBonus");
		NativeFieldInfoPtr_addCurrencyDailyQuest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyDailyQuest");
		NativeFieldInfoPtr_addCurrencyRecycle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyRecycle");
		NativeFieldInfoPtr_addCurrencyTrade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyTrade");
		NativeFieldInfoPtr_addCurrencyVendor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyVendor");
		NativeFieldInfoPtr_addCurrencyPending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "addCurrencyPending");
		NativeFieldInfoPtr_inAppPurchaseFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseFree");
		NativeFieldInfoPtr_inAppPurchaseCurrencyItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseCurrencyItems");
		NativeFieldInfoPtr_inAppPurchaseTypeByteCoinAtShop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeByteCoinAtShop");
		NativeFieldInfoPtr_inAppPurchaseTypeFishingGearCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFishingGearCraft");
		NativeFieldInfoPtr_inAppPurchaseTypeMiningGearCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeMiningGearCraft");
		NativeFieldInfoPtr_inAppPurchaseTypeColorOMatCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeColorOMatCraft");
		NativeFieldInfoPtr_inAppPurchaseTypeColorOMatSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeColorOMatSkip");
		NativeFieldInfoPtr_inAppPurchaseTypeFamFoodCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFamFoodCraft");
		NativeFieldInfoPtr_inAppPurchaseTypeFamFoodSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFamFoodSkip");
		NativeFieldInfoPtr_inAppPurchaseTypeFamFoodBuy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFamFoodBuy");
		NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFamEvolveStart");
		NativeFieldInfoPtr_inAppPurchaseTypeFamEvolveSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFamEvolveSkip");
		NativeFieldInfoPtr_inAppPurchaseTypePotionCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypePotionCraft");
		NativeFieldInfoPtr_inAppPurchaseTypePotionSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypePotionSkip");
		NativeFieldInfoPtr_inAppPurchaseJetRaceEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseJetRaceEntry");
		NativeFieldInfoPtr_inAppPurchaseMiningRouletteToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseMiningRouletteToken");
		NativeFieldInfoPtr_inAppPurchaseTypeFlyingMountCraft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFlyingMountCraft");
		NativeFieldInfoPtr_inAppPurchaseTypeBuyBankSlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeBuyBankSlots");
		NativeFieldInfoPtr_inAppPurchaseTypeBuyInventorySpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeBuyInventorySpace");
		NativeFieldInfoPtr_inAppPurchaseTypeBuyBestSetEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeBuyBestSetEntry");
		NativeFieldInfoPtr_inAppPurchaseTypeOpenTreasureChest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeOpenTreasureChest");
		NativeFieldInfoPtr_inAppPurchaseTypeClanDonate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeClanDonate");
		NativeFieldInfoPtr_inAppPurchaseTypeClanReputationLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeClanReputationLevel");
		NativeFieldInfoPtr_inAppPurchaseTypeFishingRodUpgrade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeFishingRodUpgrade");
		NativeFieldInfoPtr_inAppPurchaseTypeMiningPickaxeUpgrade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeMiningPickaxeUpgrade");
		NativeFieldInfoPtr_inAppPurchaseTypeClanCreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeClanCreate");
		NativeFieldInfoPtr_inAppPurchaseTypeUnlockPlayerExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeUnlockPlayerExpression");
		NativeFieldInfoPtr_inAppPurchaseTypeUpgradeNoobLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeUpgradeNoobLock");
		NativeFieldInfoPtr_inAppPurchaseTypePetFreeze = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypePetFreeze");
		NativeFieldInfoPtr_inAppPurchaseTypeHalloweenTowerEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeHalloweenTowerEntry");
		NativeFieldInfoPtr_inAppPurchaseTypeChatGlobalMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "inAppPurchaseTypeChatGlobalMessage");
		NativeFieldInfoPtr_shouldTrackTutorial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, "shouldTrackTutorial");
		NativeMethodInfoPtr_GetTutorialStepFromSave_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664794);
		NativeMethodInfoPtr_SendPurchaseEvent_Public_Static_Void_String_Double_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664795);
		NativeMethodInfoPtr_TrackInAppPurchase_Public_Static_Void_String_String_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664796);
		NativeMethodInfoPtr_TrackInAppPurchase_Public_Static_Void_String_String_Int32_Dictionary_2_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664797);
		NativeMethodInfoPtr_SendCurrencyCurrentBalanceEvent_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664798);
		NativeMethodInfoPtr_SendCurrencyAccrualEvent_Private_Static_Void_String_Int32_String_DTDAccrualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664799);
		NativeMethodInfoPtr_TrackCurrencyGems_Public_Static_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664800);
		NativeMethodInfoPtr_TrackCurrencyGems_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664801);
		NativeMethodInfoPtr_TrackAddGems_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664802);
		NativeMethodInfoPtr_HelperSendAddGems_Private_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664803);
		NativeMethodInfoPtr_TrackAddGemsCollectable_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664804);
		NativeMethodInfoPtr_TrackAddGemsCollectableClearQueue_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664805);
		NativeMethodInfoPtr_TrackAddByteCoins_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664806);
		NativeMethodInfoPtr_SendLevelUpEvent_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664807);
		NativeMethodInfoPtr_TrackTutorial_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664808);
		NativeMethodInfoPtr_StartWaitFishing_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664809);
		NativeMethodInfoPtr_EndWaitFishing_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664810);
		NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_UIInteractionButton_UIInteractionCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664811);
		NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_String_UIInteractionCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664812);
		NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664813);
		NativeMethodInfoPtr_TrackPopupShown_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664814);
		NativeMethodInfoPtr_TrackLanguageSetting_Public_Static_Void_LanguageSelection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664815);
		NativeMethodInfoPtr_TrackTrade_Public_Static_Void_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664816);
		NativeMethodInfoPtr_TrackTrade_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664817);
		NativeMethodInfoPtr_SetHalloweenTowerStartPaymentMethod_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664818);
		NativeMethodInfoPtr_TrackHalloweenTowerStart_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664819);
		NativeMethodInfoPtr_Method_Internal_Static_String_Il2CppStructArray_1_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsHelper>.NativeClassPtr, 100664821);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 13142, RefRangeEnd = 13154, XrefRangeStart = 13137, XrefRangeEnd = 13142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetTutorialStepFromSave()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTutorialStepFromSave_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13154, XrefRangeEnd = 13168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendPurchaseEvent(string orderID, double localizedPrice, string storeSpecificId, string isoCurrencyCode, string iapType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(orderID);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &localizedPrice;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(storeSpecificId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(isoCurrencyCode);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(iapType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendPurchaseEvent_Public_Static_Void_String_Double_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(24)]
	[CachedScanResults(RefRangeStart = 13181, RefRangeEnd = 13205, XrefRangeStart = 13168, XrefRangeEnd = 13181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackInAppPurchase(string paymentId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(paymentId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(purchaseType);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &purchaseAmount;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &purchasePrice;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(purchaseCurrency);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackInAppPurchase_Public_Static_Void_String_String_Int32_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 13231, RefRangeEnd = 13240, XrefRangeStart = 13205, XrefRangeEnd = 13231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackInAppPurchase(string paymentId, string purchaseType, int purchaseAmount, Dictionary<string, int> resources)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(paymentId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(purchaseType);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &purchaseAmount;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)resources);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackInAppPurchase_Public_Static_Void_String_String_Int32_Dictionary_2_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13240, XrefRangeEnd = 13259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendCurrencyCurrentBalanceEvent(int gems, int byteCoins)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&gems);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &byteCoins;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendCurrencyCurrentBalanceEvent_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 13264, RefRangeEnd = 13266, XrefRangeStart = 13259, XrefRangeEnd = 13264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendCurrencyAccrualEvent(string currencyName, int currencyAmount, string source, DTDAccrualType dtdAccrualType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(currencyName);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &currencyAmount;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(source);
		*(DTDAccrualType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &dtdAccrualType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendCurrencyAccrualEvent_Private_Static_Void_String_Int32_String_DTDAccrualType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 13303, RefRangeEnd = 13309, XrefRangeStart = 13266, XrefRangeEnd = 13303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackCurrencyGems(bool add, int gems)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&add);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gems;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackCurrencyGems_Public_Static_Void_Boolean_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13309, XrefRangeEnd = 13328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackCurrencyGems(bool add)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&add);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackCurrencyGems_Private_Static_Void_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 13335, RefRangeEnd = 13356, XrefRangeStart = 13328, XrefRangeEnd = 13335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackAddGems(string type, int gems)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gems;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackAddGems_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 13379, RefRangeEnd = 13381, XrefRangeStart = 13356, XrefRangeEnd = 13379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void HelperSendAddGems(string type, int gems)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gems;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperSendAddGems_Private_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13387, RefRangeEnd = 13388, XrefRangeStart = 13381, XrefRangeEnd = 13387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackAddGemsCollectable()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackAddGemsCollectable_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 13394, RefRangeEnd = 13396, XrefRangeStart = 13388, XrefRangeEnd = 13394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackAddGemsCollectableClearQueue()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackAddGemsCollectableClearQueue_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 13407, RefRangeEnd = 13416, XrefRangeStart = 13396, XrefRangeEnd = 13407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackAddByteCoins(string type, int byteCoins)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &byteCoins;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackAddByteCoins_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13458, RefRangeEnd = 13459, XrefRangeStart = 13416, XrefRangeEnd = 13458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendLevelUpEvent(int level, int gems, int byteCoins)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&level);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gems;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &byteCoins;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendLevelUpEvent_Public_Static_Void_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13516, RefRangeEnd = 13517, XrefRangeStart = 13459, XrefRangeEnd = 13516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackTutorial(int tutorialStep)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&tutorialStep);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackTutorial_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13528, RefRangeEnd = 13529, XrefRangeStart = 13517, XrefRangeEnd = 13528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StartWaitFishing()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartWaitFishing_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13529, XrefRangeEnd = 13540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void EndWaitFishing()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EndWaitFishing_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(40)]
	[CachedScanResults(RefRangeStart = 13549, RefRangeEnd = 13589, XrefRangeStart = 13540, XrefRangeEnd = 13549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackUIInteraction(UIInteractionButton buttonName, UIInteractionCategory buttonCategory)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&buttonName);
		*(UIInteractionCategory**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &buttonCategory;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_UIInteractionButton_UIInteractionCategory_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 13595, RefRangeEnd = 13601, XrefRangeStart = 13589, XrefRangeEnd = 13595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackUIInteraction(string buttonName, UIInteractionCategory buttonCategory)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(buttonName);
		*(UIInteractionCategory**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &buttonCategory;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_String_UIInteractionCategory_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackUIInteraction(string buttonName, string buttonCategory)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(buttonName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(buttonCategory);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackUIInteraction_Public_Static_Void_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackPopupShown(string popupTitle)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(popupTitle);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackPopupShown_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackLanguageSetting(TextManager.LanguageSelection languageSelection, bool showLoungeWorldInMainMenu)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&languageSelection);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &showLoungeWorldInMainMenu;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackLanguageSetting_Public_Static_Void_LanguageSelection_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13601, XrefRangeEnd = 13620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackTrade(string actionType, Il2CppStructArray<PlayerData.InventoryKey> newItems, Il2CppStructArray<PlayerData.InventoryKey> tradedItems, int addedBytecoins, int givenBytecoins)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newItems);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tradedItems);
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &addedBytecoins;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &givenBytecoins;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackTrade_Public_Static_Void_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 13630, RefRangeEnd = 13632, XrefRangeStart = 13620, XrefRangeEnd = 13630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackTrade(string actionType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackTrade_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13632, XrefRangeEnd = 13643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetHalloweenTowerStartPaymentMethod(string method)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHalloweenTowerStartPaymentMethod_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13643, XrefRangeEnd = 13706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackHalloweenTowerStart()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackHalloweenTowerStart_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 13710, RefRangeEnd = 13726, XrefRangeStart = 13706, XrefRangeEnd = 13710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Internal_Static_String_Il2CppStructArray_1_InventoryKey_Int32_0(Il2CppStructArray<PlayerData.InventoryKey> arrayToLook, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)arrayToLook);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Method_Internal_Static_String_Il2CppStructArray_1_InventoryKey_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public AnalyticsHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
