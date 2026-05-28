using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using TMPro;
using UnityEngine;

public class NotificationController : MonoBehaviour
{
	public enum NotificationType
	{
		InventoryFull,
		InventoryFullWhenTakingLockWorldKey,
		InvalidDropPosition,
		BackgroundChangeFailedNoRights,
		NoRights,
		StackFull,
		CrossBreed,
		LockWorldPlayerGotRights,
		LockWorldPlayerLoseRights,
		LockSmallPlayerGotRights,
		LockSmallPlayerLoseRights,
		ValidateError,
		MaintenanceStarting,
		NotValidWorldName,
		TooManyPlayersInServer,
		TooManyPlayersInWorld,
		UserIsBanned,
		Owner,
		WearablesOnly,
		ItemInUse,
		MustBeEmpty,
		ItemLimitReached,
		TryingToMessWithAnAdmin,
		ReportedPlayerIsInMenus,
		ReportedPlayerIsOffline,
		ReportedPlayerIsInSameWorld,
		ReportLocationIsInSameWorld,
		AdminLockedWorld,
		LockRightsAmountLimitReached,
		FriendsAlready,
		FriendAlreadyRequested,
		FriendRequestsFullOtherPlayer,
		FriendListFull,
		FriendListFullOtherPlayer,
		FriendCounterRequest,
		FriendRequestMissing,
		WorldLockTradeYourExperienceLevelTooLow,
		WorldLockTradePlayerExperienceLevelTooLow,
		ItemLimitReachedInMapPoint,
		Error,
		LivesLeft,
		OutOfLives,
		GiftBoxItemTaken,
		GiftBoxEmpty,
		WorldRatingYourExperienceLevelTooLow,
		RatingBoardWarning,
		RaceStart,
		RaceTime,
		Disqualified,
		SpeedHack,
		Debug,
		Fertilized,
		InvalidName,
		WorldUnavailable,
		FossilWarning,
		CriticalDamage,
		UnableToChangeClothes,
		UnableToChangeWeapon,
		DroppingIsNotAllowed,
		CanNotAccessNow,
		CanNotRespawnNow,
		WorldRulesChanged,
		AIEnemyGemsCollected,
		CantBeUsedHere,
		FindAllKeys,
		NormalDamage,
		TooManyFireworks,
		CannotUseNow,
		CannotWarp,
		KillAllEnemies,
		MustSelectSomething,
		CantAffordDeposit,
		CantAffordOrder,
		PriceTooLow,
		InvalidInput,
		YouNeedRedScroll,
		RecyclerWarning,
		YouNeedBlueParticle,
		NoUntradeables,
		ItemCantBeTraded,
		OnlyUntradeables,
		DroppingUntradeableIsNotAllowed,
		RemoveUntradeableItems,
		SwordInStoneFail,
		SwordInStoneSuccess,
		ComeBackLater,
		YouWonByteCoins,
		YouDidNotWinAnything,
		YouNeedByteCoin,
		CannotPlaceBlock,
		CannotTrashItem,
		CannotUsePotion,
		CannotWearCostume,
		NotAllowedToUseNow,
		HealthAlreadyFull,
		GenericExperienceLevelTooLow,
		RandomHitText,
		FishTrophyWarning,
		BaitLost,
		BaitStolen,
		MissingRod,
		FishSpotTaken,
		PlayerNotFound,
		GemsCollected,
		CantEditWiringConnectedItem,
		WiringNoFreeInputs,
		WiringAlreadyConnected,
		WiringNoConnection,
		WiringNoFreeOutputs,
		WiringNoOutputs,
		Custom,
		BackgroundAlreadyInUse,
		WeatherAlreadyInUse,
		WrongPassword,
		LockedBy,
		WorldLockRequired,
		LowMemory,
		ThankYouForDonation,
		ItemTaken,
		CantBeEmpty,
		PetStatsUpdateHealth,
		PetStatsUpdateHunger,
		PetStatsUpdateHappiness,
		PetStatsUpdateHygiene,
		PetStatsUpdateObedience,
		PetFull,
		PetNotSick,
		WaitPetAdventureEnd,
		LightingAlreadyInUse,
		WeaponBroken,
		DurabilityAtMax,
		GenericItemRequired,
		OutOfOrder,
		UnableToChangeFlyingMounts,
		HurryUp,
		RemoveMount,
		MustTakeAll,
		LevelXRequired,
		LevelTooLow,
		END_OF_ENUM
	}

	public enum NotificationColor
	{
		Default,
		Red,
		Green
	}

	[System.Serializable]
	public class NotificationColorContainer : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_helper;

		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_colorTopLeft;

		private static readonly System.IntPtr NativeFieldInfoPtr_colorTopRight;

		private static readonly System.IntPtr NativeFieldInfoPtr_colorBottomLeft;

		private static readonly System.IntPtr NativeFieldInfoPtr_colorBottomRight;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string helper
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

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

		public unsafe Color colorTopLeft
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorTopLeft);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorTopLeft)) = color;
			}
		}

		public unsafe Color colorTopRight
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorTopRight);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorTopRight)) = color;
			}
		}

		public unsafe Color colorBottomLeft
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorBottomLeft);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorBottomLeft)) = color;
			}
		}

		public unsafe Color colorBottomRight
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorBottomRight);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorBottomRight)) = color;
			}
		}

		static NotificationColorContainer()
		{
			Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "NotificationColorContainer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr);
			NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, "helper");
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_colorTopLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, "colorTopLeft");
			NativeFieldInfoPtr_colorTopRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, "colorTopRight");
			NativeFieldInfoPtr_colorBottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, "colorBottomLeft");
			NativeFieldInfoPtr_colorBottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, "colorBottomRight");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr, 100673617);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotificationColorContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotificationColorContainer>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public NotificationColorContainer(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct DoNotInstantiate
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_notificationType;

		private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateBeforeThisTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_mapPoint;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_NotificationType_DateTime_Vector2i_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_NotificationType_DateTime_0;

		[FieldOffset(0)]
		public NotificationType notificationType;

		[FieldOffset(8)]
		public Il2CppSystem.DateTime doNotInstantiateBeforeThisTime;

		[FieldOffset(16)]
		public Vector2i mapPoint;

		static DoNotInstantiate()
		{
			Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "DoNotInstantiate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr);
			NativeFieldInfoPtr_notificationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr, "notificationType");
			NativeFieldInfoPtr_doNotInstantiateBeforeThisTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr, "doNotInstantiateBeforeThisTime");
			NativeFieldInfoPtr_mapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr, "mapPoint");
			NativeMethodInfoPtr__ctor_Public_Void_NotificationType_DateTime_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr, 100673618);
			NativeMethodInfoPtr__ctor_Public_Void_NotificationType_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr, 100673619);
		}

		[CallerCount(0)]
		public unsafe DoNotInstantiate(NotificationType notificationType, Il2CppSystem.DateTime doNotInstantiateBeforeThisTime, Vector2i mapPoint)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&notificationType);
			*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotInstantiateBeforeThisTime;
			*(Vector2i**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_NotificationType_DateTime_Vector2i_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128878, XrefRangeEnd = 128881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DoNotInstantiate(NotificationType notificationType, Il2CppSystem.DateTime doNotInstantiateBeforeThisTime)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&notificationType);
			*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotInstantiateBeforeThisTime;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_NotificationType_DateTime_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DoNotInstantiate>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationParameters;

	private static readonly System.IntPtr NativeFieldInfoPtr_largeNotificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_followPlayerLargeNotificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_criticalDamageNotificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalDamageNotificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationUIPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotificationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotificationColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorDefault;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorGreen;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorRed;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiate;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateLarge;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateCriticalDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateNormalDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateAIEnemyGemsCollected;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateRandomHitText;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateDelay;

	private static readonly System.IntPtr NativeFieldInfoPtr_doNotInstantiateDelayRandomHitText;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiate;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiateUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiateLarge;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiateCriticalDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiateNormalDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiateAIEnemyGemsCollected;

	private static readonly System.IntPtr NativeFieldInfoPtr_useDoNotInstantiateRandomHitText;

	private static readonly System.IntPtr NativeFieldInfoPtr_notifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationsIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_largeNotifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_largeNotificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_largeNotificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_largeNotificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_largeNotificationsIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_followPlayerLargeNotifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_followPlayerLargeNotificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_followPlayerNotificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_followPlayerLargeNotificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_followPlayerLargeNotificationsIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_criticalDamageNotifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_criticalDamageNotificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_criticalDamageNotificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_criticalDamageNotificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_criticalDamageNotificationsIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalDamageNotifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalDamageNotificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalDamageNotificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalDamageNotificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalDamageNotificationsIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemsCollectedNotifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotifications;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotificationTextMeshPros;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotificationDestroyTextAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotificationsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomHitTextNotificationsIndex;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetColorGradient_Private_VertexGradient_NotificationColor_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeLargeNotification_Public_Void_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeLargeNotificationAtLocalPlayer_Public_Void_NotificationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeNotification_Public_Void_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeNotification_Public_Void_WorldJoinResult_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeUINotification_Public_Void_WorldJoinResult_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeUINotification_Public_Void_NotificationType_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeUINotification_Public_Void_NotificationType_Transform_Il2CppStringArray_NotificationColor_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeLargeNotification_Public_Void_NotificationType_Vector2i_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeNotification_Public_Void_NotificationType_Vector2i_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeCriticalDamageNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeNormalDamageNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeAIEnemyGemsCollectedNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetParametersAndMakeRandomHitTextNotification_Public_Boolean_Vector2i_Il2CppStringArray_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNotificationText_Private_String_NotificationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoLargeNotification_Private_Void_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoFollowPlayerLargeNotification_Private_Void_NotificationType_Vector2_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoNotification_Private_Void_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoCriticalDamageNotification_Private_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoNormalDamageNotification_Private_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoAIEnemyGemsCollectedNotification_Private_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoRandomHitTextNotification_Private_Void_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoNotificationUI_Private_Void_NotificationType_Transform_Vector3_NotificationColor_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoLargeNotification_Private_Boolean_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoNotification_Private_Boolean_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoCriticalDamageNotification_Private_Boolean_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoNormalDamageNotification_Private_Boolean_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoAIEnemyGemsCollectedNotification_Private_Boolean_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoRandomHitTextNotification_Private_Boolean_NotificationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDoNotificationUI_Private_Boolean_NotificationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe List<string> notificationParameters
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationParameters);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationParameters)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe GameObject largeNotificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject followPlayerLargeNotificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject notificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject criticalDamageNotificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject normalDamageNotificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject aiEnemyGemsCollectedNotificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject notificationUIPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationUIPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationUIPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject randomHitTextNotificationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<NotificationColorContainer> randomHitTextNotificationColors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationColors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<NotificationColorContainer>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationColors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color> colorDefault
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorDefault);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorDefault)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color> colorGreen
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorGreen);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorGreen)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color> colorRed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorRed);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorRed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiate);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiate)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiateUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateUI);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiateLarge
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateLarge);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateLarge)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiateCriticalDamage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateCriticalDamage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateCriticalDamage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiateNormalDamage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateNormalDamage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateNormalDamage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiateAIEnemyGemsCollected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateAIEnemyGemsCollected);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateAIEnemyGemsCollected)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<DoNotInstantiate> doNotInstantiateRandomHitText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateRandomHitText);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DoNotInstantiate>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateRandomHitText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe float doNotInstantiateDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateDelay);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateDelay)) = num;
		}
	}

	public unsafe float doNotInstantiateDelayRandomHitText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateDelayRandomHitText);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doNotInstantiateDelayRandomHitText)) = num;
		}
	}

	public unsafe bool useDoNotInstantiate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiate);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiate)) = flag;
		}
	}

	public unsafe bool useDoNotInstantiateUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateUI);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateUI)) = flag;
		}
	}

	public unsafe bool useDoNotInstantiateLarge
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateLarge);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateLarge)) = flag;
		}
	}

	public unsafe bool useDoNotInstantiateCriticalDamage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateCriticalDamage);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateCriticalDamage)) = flag;
		}
	}

	public unsafe bool useDoNotInstantiateNormalDamage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateNormalDamage);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateNormalDamage)) = flag;
		}
	}

	public unsafe bool useDoNotInstantiateAIEnemyGemsCollected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateAIEnemyGemsCollected);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateAIEnemyGemsCollected)) = flag;
		}
	}

	public unsafe bool useDoNotInstantiateRandomHitText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateRandomHitText);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useDoNotInstantiateRandomHitText)) = flag;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> notifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> notificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> notificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int notificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationsAmount)) = num;
		}
	}

	public unsafe int notificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_notificationsIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> largeNotifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> largeNotificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> largeNotificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int largeNotificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationsAmount)) = num;
		}
	}

	public unsafe int largeNotificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeNotificationsIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> followPlayerLargeNotifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> followPlayerLargeNotificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> followPlayerNotificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerNotificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerNotificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int followPlayerLargeNotificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationsAmount)) = num;
		}
	}

	public unsafe int followPlayerLargeNotificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followPlayerLargeNotificationsIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> criticalDamageNotifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> criticalDamageNotificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> criticalDamageNotificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int criticalDamageNotificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationsAmount)) = num;
		}
	}

	public unsafe int criticalDamageNotificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_criticalDamageNotificationsIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> normalDamageNotifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> normalDamageNotificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> normalDamageNotificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int normalDamageNotificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationsAmount)) = num;
		}
	}

	public unsafe int normalDamageNotificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalDamageNotificationsIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> aiEnemyGemsCollectedNotifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> aiEnemyGemsCollectedNotificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> aiEnemyGemsCollectedNotificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int aiEnemyGemsCollectedNotificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsAmount)) = num;
		}
	}

	public unsafe int aiEnemyGemsCollectedNotificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> randomHitTextNotifications
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotifications);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotifications)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshPro> randomHitTextNotificationTextMeshPros
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationTextMeshPros);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshPro>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationTextMeshPros)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DestroyTextAnimation> randomHitTextNotificationDestroyTextAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationDestroyTextAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DestroyTextAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationDestroyTextAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int randomHitTextNotificationsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationsAmount)) = num;
		}
	}

	public unsafe int randomHitTextNotificationsIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationsIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomHitTextNotificationsIndex)) = num;
		}
	}

	static NotificationController()
	{
		Il2CppClassPointerStore<NotificationController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NotificationController");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotificationController>.NativeClassPtr);
		NativeFieldInfoPtr_notificationParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationParameters");
		NativeFieldInfoPtr_largeNotificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "largeNotificationPrefab");
		NativeFieldInfoPtr_followPlayerLargeNotificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "followPlayerLargeNotificationPrefab");
		NativeFieldInfoPtr_notificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationPrefab");
		NativeFieldInfoPtr_criticalDamageNotificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "criticalDamageNotificationPrefab");
		NativeFieldInfoPtr_normalDamageNotificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "normalDamageNotificationPrefab");
		NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "aiEnemyGemsCollectedNotificationPrefab");
		NativeFieldInfoPtr_notificationUIPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationUIPrefab");
		NativeFieldInfoPtr_randomHitTextNotificationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotificationPrefab");
		NativeFieldInfoPtr_randomHitTextNotificationColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotificationColors");
		NativeFieldInfoPtr_colorDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "colorDefault");
		NativeFieldInfoPtr_colorGreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "colorGreen");
		NativeFieldInfoPtr_colorRed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "colorRed");
		NativeFieldInfoPtr_doNotInstantiate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiate");
		NativeFieldInfoPtr_doNotInstantiateUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateUI");
		NativeFieldInfoPtr_doNotInstantiateLarge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateLarge");
		NativeFieldInfoPtr_doNotInstantiateCriticalDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateCriticalDamage");
		NativeFieldInfoPtr_doNotInstantiateNormalDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateNormalDamage");
		NativeFieldInfoPtr_doNotInstantiateAIEnemyGemsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateAIEnemyGemsCollected");
		NativeFieldInfoPtr_doNotInstantiateRandomHitText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateRandomHitText");
		NativeFieldInfoPtr_doNotInstantiateDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateDelay");
		NativeFieldInfoPtr_doNotInstantiateDelayRandomHitText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "doNotInstantiateDelayRandomHitText");
		NativeFieldInfoPtr_useDoNotInstantiate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiate");
		NativeFieldInfoPtr_useDoNotInstantiateUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiateUI");
		NativeFieldInfoPtr_useDoNotInstantiateLarge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiateLarge");
		NativeFieldInfoPtr_useDoNotInstantiateCriticalDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiateCriticalDamage");
		NativeFieldInfoPtr_useDoNotInstantiateNormalDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiateNormalDamage");
		NativeFieldInfoPtr_useDoNotInstantiateAIEnemyGemsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiateAIEnemyGemsCollected");
		NativeFieldInfoPtr_useDoNotInstantiateRandomHitText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "useDoNotInstantiateRandomHitText");
		NativeFieldInfoPtr_notifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notifications");
		NativeFieldInfoPtr_notificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationTextMeshPros");
		NativeFieldInfoPtr_notificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationDestroyTextAnimation");
		NativeFieldInfoPtr_notificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationsAmount");
		NativeFieldInfoPtr_notificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "notificationsIndex");
		NativeFieldInfoPtr_largeNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "largeNotifications");
		NativeFieldInfoPtr_largeNotificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "largeNotificationTextMeshPros");
		NativeFieldInfoPtr_largeNotificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "largeNotificationDestroyTextAnimation");
		NativeFieldInfoPtr_largeNotificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "largeNotificationsAmount");
		NativeFieldInfoPtr_largeNotificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "largeNotificationsIndex");
		NativeFieldInfoPtr_followPlayerLargeNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "followPlayerLargeNotifications");
		NativeFieldInfoPtr_followPlayerLargeNotificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "followPlayerLargeNotificationTextMeshPros");
		NativeFieldInfoPtr_followPlayerNotificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "followPlayerNotificationDestroyTextAnimation");
		NativeFieldInfoPtr_followPlayerLargeNotificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "followPlayerLargeNotificationsAmount");
		NativeFieldInfoPtr_followPlayerLargeNotificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "followPlayerLargeNotificationsIndex");
		NativeFieldInfoPtr_criticalDamageNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "criticalDamageNotifications");
		NativeFieldInfoPtr_criticalDamageNotificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "criticalDamageNotificationTextMeshPros");
		NativeFieldInfoPtr_criticalDamageNotificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "criticalDamageNotificationDestroyTextAnimation");
		NativeFieldInfoPtr_criticalDamageNotificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "criticalDamageNotificationsAmount");
		NativeFieldInfoPtr_criticalDamageNotificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "criticalDamageNotificationsIndex");
		NativeFieldInfoPtr_normalDamageNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "normalDamageNotifications");
		NativeFieldInfoPtr_normalDamageNotificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "normalDamageNotificationTextMeshPros");
		NativeFieldInfoPtr_normalDamageNotificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "normalDamageNotificationDestroyTextAnimation");
		NativeFieldInfoPtr_normalDamageNotificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "normalDamageNotificationsAmount");
		NativeFieldInfoPtr_normalDamageNotificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "normalDamageNotificationsIndex");
		NativeFieldInfoPtr_aiEnemyGemsCollectedNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "aiEnemyGemsCollectedNotifications");
		NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "aiEnemyGemsCollectedNotificationTextMeshPros");
		NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "aiEnemyGemsCollectedNotificationDestroyTextAnimation");
		NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "aiEnemyGemsCollectedNotificationsAmount");
		NativeFieldInfoPtr_aiEnemyGemsCollectedNotificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "aiEnemyGemsCollectedNotificationsIndex");
		NativeFieldInfoPtr_randomHitTextNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotifications");
		NativeFieldInfoPtr_randomHitTextNotificationTextMeshPros = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotificationTextMeshPros");
		NativeFieldInfoPtr_randomHitTextNotificationDestroyTextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotificationDestroyTextAnimation");
		NativeFieldInfoPtr_randomHitTextNotificationsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotificationsAmount");
		NativeFieldInfoPtr_randomHitTextNotificationsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, "randomHitTextNotificationsIndex");
		NativeMethodInfoPtr_GetColorGradient_Private_VertexGradient_NotificationColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673585);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673586);
		NativeMethodInfoPtr_MakeLargeNotification_Public_Void_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673587);
		NativeMethodInfoPtr_MakeLargeNotificationAtLocalPlayer_Public_Void_NotificationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673588);
		NativeMethodInfoPtr_MakeNotification_Public_Void_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673589);
		NativeMethodInfoPtr_MakeNotification_Public_Void_WorldJoinResult_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673590);
		NativeMethodInfoPtr_MakeUINotification_Public_Void_WorldJoinResult_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673591);
		NativeMethodInfoPtr_MakeUINotification_Public_Void_NotificationType_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673592);
		NativeMethodInfoPtr_SetParametersAndMakeUINotification_Public_Void_NotificationType_Transform_Il2CppStringArray_NotificationColor_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673593);
		NativeMethodInfoPtr_SetParametersAndMakeLargeNotification_Public_Void_NotificationType_Vector2i_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673594);
		NativeMethodInfoPtr_SetParametersAndMakeNotification_Public_Void_NotificationType_Vector2i_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673595);
		NativeMethodInfoPtr_SetParametersAndMakeCriticalDamageNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673596);
		NativeMethodInfoPtr_SetParametersAndMakeNormalDamageNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673597);
		NativeMethodInfoPtr_SetParametersAndMakeAIEnemyGemsCollectedNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673598);
		NativeMethodInfoPtr_SetParametersAndMakeRandomHitTextNotification_Public_Boolean_Vector2i_Il2CppStringArray_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673599);
		NativeMethodInfoPtr_GetNotificationText_Private_String_NotificationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673600);
		NativeMethodInfoPtr_DoLargeNotification_Private_Void_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673601);
		NativeMethodInfoPtr_DoFollowPlayerLargeNotification_Private_Void_NotificationType_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673602);
		NativeMethodInfoPtr_DoNotification_Private_Void_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673603);
		NativeMethodInfoPtr_DoCriticalDamageNotification_Private_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673604);
		NativeMethodInfoPtr_DoNormalDamageNotification_Private_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673605);
		NativeMethodInfoPtr_DoAIEnemyGemsCollectedNotification_Private_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673606);
		NativeMethodInfoPtr_DoRandomHitTextNotification_Private_Void_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673607);
		NativeMethodInfoPtr_DoNotificationUI_Private_Void_NotificationType_Transform_Vector3_NotificationColor_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673608);
		NativeMethodInfoPtr_CheckShouldDoLargeNotification_Private_Boolean_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673609);
		NativeMethodInfoPtr_CheckShouldDoNotification_Private_Boolean_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673610);
		NativeMethodInfoPtr_CheckShouldDoCriticalDamageNotification_Private_Boolean_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673611);
		NativeMethodInfoPtr_CheckShouldDoNormalDamageNotification_Private_Boolean_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673612);
		NativeMethodInfoPtr_CheckShouldDoAIEnemyGemsCollectedNotification_Private_Boolean_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673613);
		NativeMethodInfoPtr_CheckShouldDoRandomHitTextNotification_Private_Boolean_NotificationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673614);
		NativeMethodInfoPtr_CheckShouldDoNotificationUI_Private_Boolean_NotificationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673615);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationController>.NativeClassPtr, 100673616);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128881, XrefRangeEnd = 128882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VertexGradient GetColorGradient(NotificationColor color)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&color);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetColorGradient_Private_VertexGradient_NotificationColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(VertexGradient*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128882, XrefRangeEnd = 128927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 128929, RefRangeEnd = 128930, XrefRangeStart = 128927, XrefRangeEnd = 128929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MakeLargeNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeLargeNotification_Public_Void_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 128960, RefRangeEnd = 128961, XrefRangeStart = 128930, XrefRangeEnd = 128960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MakeLargeNotificationAtLocalPlayer(NotificationType notificationType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&notificationType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeLargeNotificationAtLocalPlayer_Public_Void_NotificationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(18)]
	[CachedScanResults(RefRangeStart = 128963, RefRangeEnd = 128981, XrefRangeStart = 128961, XrefRangeEnd = 128963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MakeNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeNotification_Public_Void_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 128995, RefRangeEnd = 129001, XrefRangeStart = 128981, XrefRangeEnd = 128995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MakeNotification(WorldJoinResult worldJoinResult, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&worldJoinResult);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeNotification_Public_Void_WorldJoinResult_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129001, XrefRangeEnd = 129008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MakeUINotification(WorldJoinResult worldJoinResult, Transform t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&worldJoinResult);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)t);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeUINotification_Public_Void_WorldJoinResult_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(40)]
	[CachedScanResults(RefRangeStart = 129013, RefRangeEnd = 129053, XrefRangeStart = 129008, XrefRangeEnd = 129013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MakeUINotification(NotificationType notificationType, Transform parentTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeUINotification_Public_Void_NotificationType_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 129070, RefRangeEnd = 129079, XrefRangeStart = 129053, XrefRangeEnd = 129070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParametersAndMakeUINotification(NotificationType notificationType, Transform parentTransform, Il2CppStringArray parameters, NotificationColor color = NotificationColor.Default, float speedMultiplier = 1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&notificationType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		*(NotificationColor**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &color;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &speedMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeUINotification_Public_Void_NotificationType_Transform_Il2CppStringArray_NotificationColor_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129092, RefRangeEnd = 129094, XrefRangeStart = 129079, XrefRangeEnd = 129092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParametersAndMakeLargeNotification(NotificationType notificationType, Vector2i mapPoint, Il2CppStringArray parameters)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeLargeNotification_Public_Void_NotificationType_Vector2i_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 129107, RefRangeEnd = 129120, XrefRangeStart = 129094, XrefRangeEnd = 129107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParametersAndMakeNotification(NotificationType notificationType, Vector2i mapPoint, Il2CppStringArray parameters)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeNotification_Public_Void_NotificationType_Vector2i_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129133, RefRangeEnd = 129135, XrefRangeStart = 129120, XrefRangeEnd = 129133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParametersAndMakeCriticalDamageNotification(Vector2i mapPoint, Vector3 worldPoint, Il2CppStringArray parameters)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &worldPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeCriticalDamageNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129148, RefRangeEnd = 129149, XrefRangeStart = 129135, XrefRangeEnd = 129148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParametersAndMakeNormalDamageNotification(Vector2i mapPoint, Vector3 worldPoint, Il2CppStringArray parameters)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &worldPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeNormalDamageNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129162, RefRangeEnd = 129163, XrefRangeStart = 129149, XrefRangeEnd = 129162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParametersAndMakeAIEnemyGemsCollectedNotification(Vector2i mapPoint, Vector3 worldPoint, Il2CppStringArray parameters)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &worldPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeAIEnemyGemsCollectedNotification_Public_Void_Vector2i_Vector3_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129168, RefRangeEnd = 129169, XrefRangeStart = 129163, XrefRangeEnd = 129168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetParametersAndMakeRandomHitTextNotification(Vector2i mapPoint, Il2CppStringArray parameters, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		*(World.BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetParametersAndMakeRandomHitTextNotification_Public_Boolean_Vector2i_Il2CppStringArray_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 129386, RefRangeEnd = 129394, XrefRangeStart = 129169, XrefRangeEnd = 129386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetNotificationText(NotificationType notificationType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&notificationType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNotificationText_Private_String_NotificationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 129456, RefRangeEnd = 129460, XrefRangeStart = 129394, XrefRangeEnd = 129456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoLargeNotification(NotificationType largeNotificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&largeNotificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoLargeNotification_Private_Void_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129521, RefRangeEnd = 129522, XrefRangeStart = 129460, XrefRangeEnd = 129521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoFollowPlayerLargeNotification(NotificationType largeNotificationType, Vector2 position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&largeNotificationType);
		*(Vector2**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoFollowPlayerLargeNotification_Private_Void_NotificationType_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(31)]
	[CachedScanResults(RefRangeStart = 129584, RefRangeEnd = 129615, XrefRangeStart = 129522, XrefRangeEnd = 129584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoNotification_Private_Void_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129665, RefRangeEnd = 129666, XrefRangeStart = 129615, XrefRangeEnd = 129665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoCriticalDamageNotification(Vector3 worldPosition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoCriticalDamageNotification_Private_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129716, RefRangeEnd = 129717, XrefRangeStart = 129666, XrefRangeEnd = 129716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoNormalDamageNotification(Vector3 worldPosition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoNormalDamageNotification_Private_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129767, RefRangeEnd = 129768, XrefRangeStart = 129717, XrefRangeEnd = 129767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoAIEnemyGemsCollectedNotification(Vector3 worldPosition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoAIEnemyGemsCollectedNotification_Private_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129768, XrefRangeEnd = 129827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoRandomHitTextNotification(Vector2i mapPoint, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoRandomHitTextNotification_Private_Void_Vector2i_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129890, RefRangeEnd = 129892, XrefRangeStart = 129827, XrefRangeEnd = 129890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoNotificationUI(NotificationType notificationType, Transform parentTransform, Vector3 position, NotificationColor color = NotificationColor.Default, float speedMultiplier = 1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&notificationType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(Vector3**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(NotificationColor**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &color;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &speedMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoNotificationUI_Private_Void_NotificationType_Transform_Vector3_NotificationColor_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 129897, RefRangeEnd = 129902, XrefRangeStart = 129892, XrefRangeEnd = 129897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoLargeNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoLargeNotification_Private_Boolean_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(47)]
	[CachedScanResults(RefRangeStart = 129907, RefRangeEnd = 129954, XrefRangeStart = 129902, XrefRangeEnd = 129907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoNotification_Private_Boolean_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129959, RefRangeEnd = 129960, XrefRangeStart = 129954, XrefRangeEnd = 129959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoCriticalDamageNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoCriticalDamageNotification_Private_Boolean_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129965, RefRangeEnd = 129966, XrefRangeStart = 129960, XrefRangeEnd = 129965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoNormalDamageNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoNormalDamageNotification_Private_Boolean_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129971, RefRangeEnd = 129972, XrefRangeStart = 129966, XrefRangeEnd = 129971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoAIEnemyGemsCollectedNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoAIEnemyGemsCollectedNotification_Private_Boolean_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129977, RefRangeEnd = 129978, XrefRangeStart = 129972, XrefRangeEnd = 129977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoRandomHitTextNotification(NotificationType notificationType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&notificationType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoRandomHitTextNotification_Private_Boolean_NotificationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129982, RefRangeEnd = 129984, XrefRangeStart = 129978, XrefRangeEnd = 129982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldDoNotificationUI(NotificationType notificationType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&notificationType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDoNotificationUI_Private_Boolean_NotificationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129984, XrefRangeEnd = 130017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NotificationController()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotificationController>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public NotificationController(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
