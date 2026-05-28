using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISpriteStorage : MonoBehaviour
{
	public enum ButtonIconSprites
	{
		None,
		AddFriend,
		Ban,
		ChatRelated,
		Combine,
		Convert,
		Dismantle,
		Drop,
		Familiar,
		Fuse,
		Info,
		Inspect,
		Kick,
		Mute,
		RemoveFriend,
		Report,
		Restore,
		Summon,
		Trade,
		Trash,
		Unmute,
		WarpToWorld,
		ClanInvite,
		ClanKick,
		ClanPromote,
		ClanDemote,
		Repair,
		Challenge
	}

	public enum ButtonSprites
	{
		BasicButton,
		AcceptButton,
		DeclineButton,
		InactiveButton,
		OrangeButtonFloat,
		InactiveButtonFloat,
		NegativeButtonFloat,
		GreenButton,
		BlueButton,
		PinkButton,
		SmallLightBlueButton,
		SmallRedButton,
		SmallBlueButton,
		SmallGreenButton,
		SmallOrangeButton,
		PurpleButton,
		GoldenButton,
		InactiveButtonSmall,
		BlueButtonHeavy
	}

	public enum ArrowSprites
	{
		ArrowWhite,
		ArrowActiveOrange
	}

	public enum MiscSprites
	{
		ScaleIcon,
		TradeIconConfirmed,
		TradeIconError,
		ItemDarkBG,
		ItemDarkBGRed,
		Available,
		Unavailable,
		LifeSkullEmpty,
		LifeSkullFilled,
		RedChest,
		ExitIcon,
		HalfPresentActive,
		HalfPresentInactive,
		CrownIconGold,
		CrownIconSilver,
		CrownIconBronze,
		LockLockedSmall,
		LockOpenSmall,
		ExpressionSlot,
		ExpressionSlotSettings,
		MonsterIcon,
		DailyBonusGem,
		GlobalMessageMenuIcon,
		EliminatedIcon,
		RefreshIcon,
		CardTrue,
		CardFalse,
		HalfGiftChestActive,
		HalfGiftChestInactive
	}

	public enum StoreSprites
	{
		Gem,
		VIP_BRONZE,
		VIP_SILVER,
		VIP_GOLD,
		VIP_RUBY,
		VIP_DIAMOND,
		DailyBonus,
		ByteCoins
	}

	public enum AchievementSprite
	{
		StarEmpty,
		StarGold,
		RewardIconVIP,
		RewardIconXP,
		RewardIconItem,
		RewardIconGem,
		RewardIconByteCoin,
		RewardIconByteCoinBig,
		ByteCoin_Grey,
		XP_Big,
		RewardIconHitPoints
	}

	public enum UIElement
	{
		TabLightBlue_Active,
		TabLightBlue_Inactive,
		TabWhite_Active,
		TabWhite_Inactive,
		TabWhiteEdge_Active,
		TabWhiteEdge_Inactive,
		ContainerEdge_LightBlue,
		ContainerEdge_Orange,
		ContainerEdge_Green,
		ContainerEdge_Purple,
		TabBeige_Active,
		TabBeige_Inactive,
		TabBeigeEdge_Active,
		TabBeigeEdge_Inactive
	}

	[System.Serializable]
	public class TagSpriteContainer : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_tag;

		private static readonly System.IntPtr NativeFieldInfoPtr_sprite;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe WorldTag tag
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tag);
				return *(WorldTag*)num;
			}
			set
			{
				*(WorldTag*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tag)) = worldTag;
			}
		}

		public unsafe Sprite sprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		static TagSpriteContainer()
		{
			Il2CppClassPointerStore<TagSpriteContainer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "TagSpriteContainer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TagSpriteContainer>.NativeClassPtr);
			NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TagSpriteContainer>.NativeClassPtr, "tag");
			NativeFieldInfoPtr_sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TagSpriteContainer>.NativeClassPtr, "sprite");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TagSpriteContainer>.NativeClassPtr, 100692838);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TagSpriteContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TagSpriteContainer>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public TagSpriteContainer(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[System.Serializable]
	public class QuestWaveRibbonSprites : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_ribbonLeft;

		private static readonly System.IntPtr NativeFieldInfoPtr_ribbonMiddle;

		private static readonly System.IntPtr NativeFieldInfoPtr_ribbonRight;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe Sprite ribbonLeft
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ribbonLeft);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ribbonLeft)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite ribbonMiddle
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ribbonMiddle);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ribbonMiddle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite ribbonRight
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ribbonRight);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ribbonRight)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		static QuestWaveRibbonSprites()
		{
			Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "QuestWaveRibbonSprites");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr);
			NativeFieldInfoPtr_ribbonLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr, "ribbonLeft");
			NativeFieldInfoPtr_ribbonMiddle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr, "ribbonMiddle");
			NativeFieldInfoPtr_ribbonRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr, "ribbonRight");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr, 100692839);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuestWaveRibbonSprites()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuestWaveRibbonSprites>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public QuestWaveRibbonSprites(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public enum DailyQuestIcon
	{
		Default,
		Tutorial,
		Blocks,
		Breaking,
		CrossBreed,
		Friends,
		Gift,
		Gems,
		Locks,
		Messaging,
		Wings,
		Props,
		Trees,
		Visit,
		Trade,
		Dead,
		ByteCoin,
		PWE,
		Recycle,
		XP,
		Fishing
	}

	public enum EventQuestIcon
	{
		StPatricks,
		Summer,
		Butterfly,
		SuperHero
	}

	public enum PetMiscSprite
	{
		HealthRed,
		GenderFemale,
		GenderMale,
		InfoLevelUp,
		AdventureReady,
		Unfreeze,
		PetPetActive,
		TrainActive
	}

	public enum MiningUIIcon
	{
		NuggetBronze,
		NuggetSilver,
		NuggetGold,
		NuggetPlatinum,
		NuggetDark,
		GemstoneTopaz,
		GemstoneEmerald,
		GemstoneSapphire,
		GemstoneRuby,
		GemstoneDiamond,
		GemstoneGeneric
	}

	[System.Serializable]
	public class DailyQuestIconHolder : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_iconEnum;

		private static readonly System.IntPtr NativeFieldInfoPtr_sprite;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe DailyQuestIcon iconEnum
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_iconEnum);
				return *(DailyQuestIcon*)num;
			}
			set
			{
				*(DailyQuestIcon*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_iconEnum)) = dailyQuestIcon;
			}
		}

		public unsafe Sprite sprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		static DailyQuestIconHolder()
		{
			Il2CppClassPointerStore<DailyQuestIconHolder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "DailyQuestIconHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DailyQuestIconHolder>.NativeClassPtr);
			NativeFieldInfoPtr_iconEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyQuestIconHolder>.NativeClassPtr, "iconEnum");
			NativeFieldInfoPtr_sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyQuestIconHolder>.NativeClassPtr, "sprite");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestIconHolder>.NativeClassPtr, 100692840);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DailyQuestIconHolder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DailyQuestIconHolder>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public DailyQuestIconHolder(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[System.Serializable]
	public class VendorFrameHolder : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_vendor;

		private static readonly System.IntPtr NativeFieldInfoPtr_frames;

		private static readonly System.IntPtr NativeFieldInfoPtr_frameTime;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe VendorNPCVisualLookType vendor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendor);
				return *(VendorNPCVisualLookType*)num;
			}
			set
			{
				*(VendorNPCVisualLookType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendor)) = vendorNPCVisualLookType;
			}
		}

		public unsafe Il2CppReferenceArray<Sprite> frames
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frames);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frames)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe float frameTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameTime);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameTime)) = num;
			}
		}

		static VendorFrameHolder()
		{
			Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "VendorFrameHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr);
			NativeFieldInfoPtr_vendor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr, "vendor");
			NativeFieldInfoPtr_frames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr, "frames");
			NativeFieldInfoPtr_frameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr, "frameTime");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr, 100692841);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorFrameHolder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorFrameHolder>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public VendorFrameHolder(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[System.Serializable]
	public class BuffIconHolder : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_buffType;

		private static readonly System.IntPtr NativeFieldInfoPtr_buffIcon;

		private static readonly System.IntPtr NativeFieldInfoPtr_buffEffectColor;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe World.BlockType buffType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffType)) = blockType;
			}
		}

		public unsafe Sprite buffIcon
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffIcon);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffIcon)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Color buffEffectColor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffEffectColor);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffEffectColor)) = color;
			}
		}

		static BuffIconHolder()
		{
			Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "BuffIconHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr);
			NativeFieldInfoPtr_buffType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr, "buffType");
			NativeFieldInfoPtr_buffIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr, "buffIcon");
			NativeFieldInfoPtr_buffEffectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr, "buffEffectColor");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr, 100692842);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BuffIconHolder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BuffIconHolder>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public BuffIconHolder(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[System.Serializable]
	public class CostumeIconHolder : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_costumeType;

		private static readonly System.IntPtr NativeFieldInfoPtr_costumeIcon;

		private static readonly System.IntPtr NativeFieldInfoPtr_costumeEffectColor;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe PlayerCostumeType costumeType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeType);
				return *(PlayerCostumeType*)num;
			}
			set
			{
				*(PlayerCostumeType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeType)) = playerCostumeType;
			}
		}

		public unsafe Sprite costumeIcon
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeIcon);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeIcon)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Color costumeEffectColor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeEffectColor);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeEffectColor)) = color;
			}
		}

		static CostumeIconHolder()
		{
			Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "CostumeIconHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr);
			NativeFieldInfoPtr_costumeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr, "costumeType");
			NativeFieldInfoPtr_costumeIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr, "costumeIcon");
			NativeFieldInfoPtr_costumeEffectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr, "costumeEffectColor");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr, 100692843);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CostumeIconHolder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CostumeIconHolder>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public CostumeIconHolder(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public enum ClanPerkIcon
	{
		Gem,
		XP,
		Expression,
		Item,
		Fish,
		PWE,
		Nether,
		Tree,
		Perk,
		Member
	}

	public enum SignBubbleVisualLookType
	{
		Default,
		Speech,
		TombStone,
		Butterfly,
		Diploma,
		Heart,
		Lore,
		RESET_VALUE
	}

	public enum SpeechBubbleVisualLookType
	{
		Default,
		Dark,
		ValentinesDay,
		Elf,
		Orc,
		Santa,
		DefaultItalic,
		Gold,
		CrescentTongue,
		RESET_VALUE
	}

	public enum WorldButtonBubbleVisualLookType
	{
		Default,
		Nether,
		GroupPortal,
		RESET_VALUE
	}

	[ObfuscatedName("UISpriteStorage+<>c__DisplayClass77_0")]
	public sealed class __c__DisplayClass77_0 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_search;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__GetExpression_b__0_Internal_Boolean_Sprite_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__GetExpression_b__1_Internal_Boolean_Sprite_0;

		public unsafe string search
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_search);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_search)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		static __c__DisplayClass77_0()
		{
			Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "<>c__DisplayClass77_0");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr);
			NativeFieldInfoPtr_search = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr, "search");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr, 100692844);
			NativeMethodInfoPtr__GetExpression_b__0_Internal_Boolean_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr, 100692845);
			NativeMethodInfoPtr__GetExpression_b__1_Internal_Boolean_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr, 100692846);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __c__DisplayClass77_0()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass77_0>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538620, XrefRangeEnd = 538623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _GetExpression_b__0(Sprite element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)element);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__GetExpression_b__0_Internal_Boolean_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _GetExpression_b__1(Sprite element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)element);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__GetExpression_b__1_Internal_Boolean_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public __c__DisplayClass77_0(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[ObfuscatedName("UISpriteStorage+<>c__DisplayClass90_0")]
	public sealed class __c__DisplayClass90_0 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_searchString;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__GetFullFlag_b__0_Internal_Boolean_String_0;

		public unsafe string searchString
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_searchString);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_searchString)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		static __c__DisplayClass90_0()
		{
			Il2CppClassPointerStore<__c__DisplayClass90_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "<>c__DisplayClass90_0");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass90_0>.NativeClassPtr);
			NativeFieldInfoPtr_searchString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass90_0>.NativeClassPtr, "searchString");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass90_0>.NativeClassPtr, 100692847);
			NativeMethodInfoPtr__GetFullFlag_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass90_0>.NativeClassPtr, 100692848);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __c__DisplayClass90_0()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass90_0>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538623, XrefRangeEnd = 538625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _GetFullFlag_b__0(string element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(element);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__GetFullFlag_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public __c__DisplayClass90_0(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyExpressions;

	private static readonly System.IntPtr NativeFieldInfoPtr_faceExpressions;

	private static readonly System.IntPtr NativeFieldInfoPtr_smallHudButton;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatSmallHudButton;

	private static readonly System.IntPtr NativeFieldInfoPtr_expressionsSmallHudButton;

	private static readonly System.IntPtr NativeFieldInfoPtr_buyMoreSlots;

	private static readonly System.IntPtr NativeFieldInfoPtr_buyMoreSlotsHighlight;

	private static readonly System.IntPtr NativeFieldInfoPtr_expressionsLockClosedSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_expressionsLockOpenSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_inventorySlotBGs;

	private static readonly System.IntPtr NativeFieldInfoPtr_usageSymbols;

	private static readonly System.IntPtr NativeFieldInfoPtr_toolSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_toggleSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_onlineToggleSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_scrollElementsBGBeigeAndBrown;

	private static readonly System.IntPtr NativeFieldInfoPtr_genericButtonSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_buttonIconSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_buttonIconInactiveMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_fullFlagNames;

	private static readonly System.IntPtr NativeFieldInfoPtr_arrowSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_achievementSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_achievementIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_perkSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanPerkSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_miscSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_tagSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyQuestIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanQuestIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_eventQuestIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_customItemSpritesForUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningUIIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_leagueSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRankSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_spriteHSVMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_storeImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_QuestWaveRibbons;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemRaritySlots;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemRarityBadges;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemRarityGlows;

	private static readonly System.IntPtr NativeFieldInfoPtr_rarityBadgeColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_uiElements;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorIdleFrames;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorTalkFrames;

	private static readonly System.IntPtr NativeFieldInfoPtr_buffIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_costumeIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScrollMainIconSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScrollTrainIconSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_petMiscSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalExpressionCacheDict;

	private static readonly System.IntPtr NativeFieldInfoPtr_lockedExpressionCacheDict;

	private static readonly System.IntPtr NativeFieldInfoPtr_tagSpriteDictionary;

	private static readonly System.IntPtr NativeFieldInfoPtr_dailyQuestIconsDictionary;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanQuestPersonalIconsDictionary;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbles;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleArrows;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleTextColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleLocalPositions;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleScales;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleArrowSizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleTextMargins;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleFontSizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleUseBoldText;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleUseItalicText;

	private static readonly System.IntPtr NativeFieldInfoPtr_signBubbleFontNames;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbles;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleArrows;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleTextColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleLocalPositions;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleScales;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleArrowSizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleTextMargins;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleFontSizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleUseBoldText;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleUseItalicText;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldButtonBubbles;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldButtonBubbleTextColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldButtonBubbleTextMargin;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardBackgrounds;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardRulesTextArea;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardCharacterSideBadge;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardCharacterBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardCharacterGoldBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardActionBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardActionGoldBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardEffectBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardEffectGoldBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardRarityBadges;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardEditionBadges;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardElementBadges;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardAmountBadges;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardNameRibbonMiddle;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardNameRibbonLeftAndRight;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardHeaderImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardOverlay;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardBacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameDeckCardBorders;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameDeckCardBackgrounds;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDailyQuestSprite_Public_Sprite_DailyQuestIcon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanQuestPersonalSprite_Public_Sprite_DailyQuestIcon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventQuestSprite_Public_Sprite_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventQuestSprite_Public_Sprite_EventQuestIcon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetExpression_Public_Sprite_AnimationNames_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTagSprite_Public_Sprite_WorldTag_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEmptySlotGraphic_Public_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTradeStatusSlotSprite_Public_Sprite_Boolean_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInventoryButtonSpriteBasedOnBlockUsageType_Public_Sprite_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInventoryUsageSymbol_Public_Sprite_InventoryKey_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetToolSlotIcon_Public_Sprite_SelectedTool_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetToggleIcon_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOnlineToggleIcon_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetScrollElementsBG_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGenericButtonSprite_Public_Sprite_ButtonSprites_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetButtonIconSprite_Public_Sprite_ButtonIconSprites_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFullFlagSpriteFromResources_Private_Sprite_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFullFlag_Public_Sprite_Int16_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCountryCodesAndFullFlags_Public_Dictionary_2_Int16_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCountryName_Public_String_Int16_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FlagComparison_Public_Static_Int32_KeyValuePair_2_Int16_Sprite_KeyValuePair_2_Int16_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetArrowSprite_Public_Sprite_ArrowSprites_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAchievementSprite_Public_Sprite_AchievementSprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAchievementIcon_Public_Sprite_Achievement_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPerkSprite_Public_Sprite_PerksType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEmptyPerkSlotHalf_Public_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultPerkSlotHalf_Public_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLockedPerkSlotHalf_Public_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPerkSlotSelectionHalf_Public_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPerkSlotPlus_Public_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanPerkSprite_Public_Sprite_ClanPerkIcon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMiscSprite_Public_Sprite_MiscSprites_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetStoreImages_Public_Image_StoreSprites_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVIPBadgeTypeFromDays_Public_StoreSprites_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetUIElement_Public_Sprite_UIElement_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetQuestWaveRibbonSprites_Public_QuestWaveRibbonSprites_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMiddleRibbonSprite_Public_Sprite_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCustomItemSpriteForUI_Public_Sprite_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMiningUIIcon_Public_Sprite_MiningUIIcon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRaritySlot_Public_Sprite_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRaritySlotMaterial_Public_Material_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRarityBadge_Public_Sprite_ItemRollValuation_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRarityGlow_Public_Sprite_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRarityColor_Public_Color_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRarityBadgeColor_Public_Color_ItemRollValuation_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRarityHSLColor_Public_Color_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorIdleFrames_Public_Il2CppReferenceArray_1_Sprite_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorIdleFrameTime_Public_Single_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorTalkFrames_Public_Il2CppReferenceArray_1_Sprite_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorTalkFrameTime_Public_Single_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBuffIcon_Public_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBuffColor_Public_Color_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCostumeIcon_Public_Sprite_PlayerCostumeType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCostumeColor_Public_Color_PlayerCostumeType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleSprite_Public_Sprite_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleArrowSprite_Public_Sprite_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleTextColor_Public_Color_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleLocalPosition_Public_Vector3_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleScales_Public_Vector3_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleArrowSize_Public_Vector2_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleTextMargin_Public_Vector4_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleFontSizes_Public_Int32_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShouldSignBubbleUseBoldText_Public_Boolean_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShouldSignBubbleUseItalicText_Public_Boolean_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignBubbleFontNames_Public_String_SignBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleSprite_Public_Sprite_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleArrowSprite_Public_Sprite_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleTextColor_Public_Color_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleLocalPosition_Public_Vector3_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleScales_Public_Vector3_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleArrowSize_Public_Vector2_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleTextMargin_Public_Vector4_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleFontSizes_Public_Int32_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShoulSpeechBubbleUseBoldText_Public_Boolean_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShoulSpeechBubbleUseItalicText_Public_Boolean_SpeechBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldButtonBubbleSprite_Public_Sprite_WorldButtonBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldButtonBubbleTextColor_Public_Color_WorldButtonBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldButtonBubbleTextMargin_Public_Vector4_WorldButtonBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetScrollMainIcon_Public_Sprite_MainViewButtonType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetScrollTrainIcon_Public_Sprite_AIPetTrainingType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetMiscSprite_Public_Sprite_PetMiscSprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardBackground_Public_Sprite_CardType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardRulesTextArea_Public_Sprite_CardType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardHeaderImage_Public_Sprite_CardType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardCharacterSideBadge_Public_Sprite_CardCharacterSide_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardBorder_Public_Sprite_CardType_CardRarity_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardRarityBadge_Public_Sprite_CardRarity_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardEditionBadge_Public_Sprite_CardEdition_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardElementalBadge_Public_Sprite_CardElement_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardAmountBadge_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardNameRibbonMiddle_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardNameRibbonLeftAndRight_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardOverlay_Public_Sprite_CardType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameCardBack_Public_Sprite_CardBacks_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameDeckCardBorder_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameDeckCardBackground_Public_Sprite_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLeagueSprite_Public_Sprite_CardLeagues_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerRankSprite_Public_Sprite_PlayerRanks_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppReferenceArray<Sprite> bodyExpressions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpressions);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpressions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> faceExpressions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faceExpressions);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faceExpressions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Sprite smallHudButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallHudButton);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallHudButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite chatSmallHudButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_chatSmallHudButton);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_chatSmallHudButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite expressionsSmallHudButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsSmallHudButton);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsSmallHudButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite buyMoreSlots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buyMoreSlots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buyMoreSlots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite buyMoreSlotsHighlight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buyMoreSlotsHighlight);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buyMoreSlotsHighlight)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite expressionsLockClosedSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsLockClosedSprite);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsLockClosedSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite expressionsLockOpenSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsLockOpenSprite);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsLockOpenSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> inventorySlotBGs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventorySlotBGs);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventorySlotBGs)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> usageSymbols
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usageSymbols);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usageSymbols)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> toolSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_toolSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_toolSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> toggleSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_toggleSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_toggleSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> onlineToggleSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onlineToggleSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onlineToggleSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> scrollElementsBGBeigeAndBrown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scrollElementsBGBeigeAndBrown);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scrollElementsBGBeigeAndBrown)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> genericButtonSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_genericButtonSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_genericButtonSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> buttonIconSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonIconSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonIconSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Material buttonIconInactiveMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonIconInactiveMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonIconInactiveMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Il2CppStringArray fullFlagNames
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fullFlagNames);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fullFlagNames)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> arrowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_arrowSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_arrowSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> achievementSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achievementSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achievementSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> achievementIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achievementIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achievementIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> perkSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_perkSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_perkSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> clanPerkSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanPerkSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanPerkSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> miscSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miscSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miscSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TagSpriteContainer> tagSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tagSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TagSpriteContainer>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tagSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DailyQuestIconHolder> dailyQuestIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dailyQuestIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DailyQuestIconHolder>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dailyQuestIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DailyQuestIconHolder> clanQuestIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanQuestIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DailyQuestIconHolder>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanQuestIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> eventQuestIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventQuestIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventQuestIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> customItemSpritesForUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_customItemSpritesForUI);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_customItemSpritesForUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> miningUIIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miningUIIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miningUIIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> leagueSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_leagueSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_leagueSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> playerRankSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Material spriteHSVMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteHSVMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteHSVMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Il2CppReferenceArray<Image> storeImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storeImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storeImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<QuestWaveRibbonSprites> QuestWaveRibbons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_QuestWaveRibbons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<QuestWaveRibbonSprites>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_QuestWaveRibbons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> itemRaritySlots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRaritySlots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRaritySlots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> itemRarityBadges
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRarityBadges);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRarityBadges)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> itemRarityGlows
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRarityGlows);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRarityGlows)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color> rarityBadgeColors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeColors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeColors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> uiElements
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiElements);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiElements)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<VendorFrameHolder> vendorIdleFrames
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorIdleFrames);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VendorFrameHolder>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorIdleFrames)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<VendorFrameHolder> vendorTalkFrames
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorTalkFrames);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VendorFrameHolder>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorTalkFrames)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<BuffIconHolder> buffIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BuffIconHolder>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<CostumeIconHolder> costumeIcons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeIcons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CostumeIconHolder>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeIcons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> petScrollMainIconSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollMainIconSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollMainIconSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> petScrollTrainIconSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollTrainIconSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollTrainIconSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> petMiscSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petMiscSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petMiscSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Dictionary<AnimationNames, Sprite> normalExpressionCacheDict
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalExpressionCacheDict);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<AnimationNames, Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalExpressionCacheDict)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Dictionary<AnimationNames, Sprite> lockedExpressionCacheDict
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockedExpressionCacheDict);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<AnimationNames, Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockedExpressionCacheDict)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Dictionary<WorldTag, Sprite> tagSpriteDictionary
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tagSpriteDictionary);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<WorldTag, Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tagSpriteDictionary)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Dictionary<DailyQuestIcon, Sprite> dailyQuestIconsDictionary
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dailyQuestIconsDictionary);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<DailyQuestIcon, Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dailyQuestIconsDictionary)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Dictionary<DailyQuestIcon, Sprite> clanQuestPersonalIconsDictionary
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanQuestPersonalIconsDictionary);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<DailyQuestIcon, Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanQuestPersonalIconsDictionary)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> signBubbles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbles);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbles)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> signBubbleArrows
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleArrows);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleArrows)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color32> signBubbleTextColors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleTextColors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleTextColors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector3> signBubbleLocalPositions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleLocalPositions);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleLocalPositions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector3> signBubbleScales
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleScales);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleScales)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> signBubbleArrowSizes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleArrowSizes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleArrowSizes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector4> signBubbleTextMargins
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleTextMargins);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleTextMargins)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> signBubbleFontSizes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleFontSizes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleFontSizes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> signBubbleUseBoldText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleUseBoldText);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleUseBoldText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> signBubbleUseItalicText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleUseItalicText);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleUseItalicText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStringArray signBubbleFontNames
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleFontNames);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubbleFontNames)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> speechBubbles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbles);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbles)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> speechBubbleArrows
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleArrows);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleArrows)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color32> speechBubbleTextColors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleTextColors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleTextColors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector3> speechBubbleLocalPositions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleLocalPositions);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleLocalPositions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector3> speechBubbleScales
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleScales);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleScales)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> speechBubbleArrowSizes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleArrowSizes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleArrowSizes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector4> speechBubbleTextMargins
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleTextMargins);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleTextMargins)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> speechBubbleFontSizes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleFontSizes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleFontSizes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> speechBubbleUseBoldText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleUseBoldText);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleUseBoldText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> speechBubbleUseItalicText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleUseItalicText);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubbleUseItalicText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> worldButtonBubbles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldButtonBubbles);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldButtonBubbles)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color32> worldButtonBubbleTextColors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldButtonBubbleTextColors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldButtonBubbleTextColors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector4> worldButtonBubbleTextMargin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldButtonBubbleTextMargin);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldButtonBubbleTextMargin)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardBackgrounds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardBackgrounds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardBackgrounds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardRulesTextArea
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardRulesTextArea);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardRulesTextArea)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardCharacterSideBadge
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardCharacterSideBadge);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardCharacterSideBadge)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardCharacterBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardCharacterBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardCharacterBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardCharacterGoldBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardCharacterGoldBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardCharacterGoldBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardActionBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardActionBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardActionBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardActionGoldBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardActionGoldBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardActionGoldBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardEffectBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardEffectBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardEffectBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardEffectGoldBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardEffectGoldBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardEffectGoldBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardRarityBadges
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardRarityBadges);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardRarityBadges)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardEditionBadges
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardEditionBadges);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardEditionBadges)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardElementBadges
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardElementBadges);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardElementBadges)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardAmountBadges
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAmountBadges);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAmountBadges)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardNameRibbonMiddle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardNameRibbonMiddle);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardNameRibbonMiddle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardNameRibbonLeftAndRight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardNameRibbonLeftAndRight);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardNameRibbonLeftAndRight)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardHeaderImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardHeaderImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardHeaderImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardOverlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardOverlay);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardOverlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameCardBacks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardBacks);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardBacks)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameDeckCardBorders
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardBorders);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardBorders)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cardGameDeckCardBackgrounds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardBackgrounds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardBackgrounds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static UISpriteStorage()
	{
		Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "UISpriteStorage");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr);
		NativeFieldInfoPtr_bodyExpressions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "bodyExpressions");
		NativeFieldInfoPtr_faceExpressions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "faceExpressions");
		NativeFieldInfoPtr_smallHudButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "smallHudButton");
		NativeFieldInfoPtr_chatSmallHudButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "chatSmallHudButton");
		NativeFieldInfoPtr_expressionsSmallHudButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "expressionsSmallHudButton");
		NativeFieldInfoPtr_buyMoreSlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "buyMoreSlots");
		NativeFieldInfoPtr_buyMoreSlotsHighlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "buyMoreSlotsHighlight");
		NativeFieldInfoPtr_expressionsLockClosedSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "expressionsLockClosedSprite");
		NativeFieldInfoPtr_expressionsLockOpenSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "expressionsLockOpenSprite");
		NativeFieldInfoPtr_inventorySlotBGs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "inventorySlotBGs");
		NativeFieldInfoPtr_usageSymbols = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "usageSymbols");
		NativeFieldInfoPtr_toolSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "toolSprites");
		NativeFieldInfoPtr_toggleSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "toggleSprites");
		NativeFieldInfoPtr_onlineToggleSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "onlineToggleSprites");
		NativeFieldInfoPtr_scrollElementsBGBeigeAndBrown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "scrollElementsBGBeigeAndBrown");
		NativeFieldInfoPtr_genericButtonSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "genericButtonSprites");
		NativeFieldInfoPtr_buttonIconSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "buttonIconSprites");
		NativeFieldInfoPtr_buttonIconInactiveMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "buttonIconInactiveMaterial");
		NativeFieldInfoPtr_fullFlagNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "fullFlagNames");
		NativeFieldInfoPtr_arrowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "arrowSprites");
		NativeFieldInfoPtr_achievementSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "achievementSprites");
		NativeFieldInfoPtr_achievementIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "achievementIcons");
		NativeFieldInfoPtr_perkSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "perkSprites");
		NativeFieldInfoPtr_clanPerkSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "clanPerkSprites");
		NativeFieldInfoPtr_miscSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "miscSprites");
		NativeFieldInfoPtr_tagSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "tagSprites");
		NativeFieldInfoPtr_dailyQuestIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "dailyQuestIcons");
		NativeFieldInfoPtr_clanQuestIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "clanQuestIcons");
		NativeFieldInfoPtr_eventQuestIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "eventQuestIcons");
		NativeFieldInfoPtr_customItemSpritesForUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "customItemSpritesForUI");
		NativeFieldInfoPtr_miningUIIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "miningUIIcons");
		NativeFieldInfoPtr_leagueSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "leagueSprites");
		NativeFieldInfoPtr_playerRankSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "playerRankSprites");
		NativeFieldInfoPtr_spriteHSVMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "spriteHSVMaterial");
		NativeFieldInfoPtr_storeImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "storeImages");
		NativeFieldInfoPtr_QuestWaveRibbons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "QuestWaveRibbons");
		NativeFieldInfoPtr_itemRaritySlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "itemRaritySlots");
		NativeFieldInfoPtr_itemRarityBadges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "itemRarityBadges");
		NativeFieldInfoPtr_itemRarityGlows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "itemRarityGlows");
		NativeFieldInfoPtr_rarityBadgeColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "rarityBadgeColors");
		NativeFieldInfoPtr_uiElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "uiElements");
		NativeFieldInfoPtr_vendorIdleFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "vendorIdleFrames");
		NativeFieldInfoPtr_vendorTalkFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "vendorTalkFrames");
		NativeFieldInfoPtr_buffIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "buffIcons");
		NativeFieldInfoPtr_costumeIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "costumeIcons");
		NativeFieldInfoPtr_petScrollMainIconSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "petScrollMainIconSprites");
		NativeFieldInfoPtr_petScrollTrainIconSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "petScrollTrainIconSprites");
		NativeFieldInfoPtr_petMiscSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "petMiscSprites");
		NativeFieldInfoPtr_normalExpressionCacheDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "normalExpressionCacheDict");
		NativeFieldInfoPtr_lockedExpressionCacheDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "lockedExpressionCacheDict");
		NativeFieldInfoPtr_tagSpriteDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "tagSpriteDictionary");
		NativeFieldInfoPtr_dailyQuestIconsDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "dailyQuestIconsDictionary");
		NativeFieldInfoPtr_clanQuestPersonalIconsDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "clanQuestPersonalIconsDictionary");
		NativeFieldInfoPtr_signBubbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbles");
		NativeFieldInfoPtr_signBubbleArrows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleArrows");
		NativeFieldInfoPtr_signBubbleTextColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleTextColors");
		NativeFieldInfoPtr_signBubbleLocalPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleLocalPositions");
		NativeFieldInfoPtr_signBubbleScales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleScales");
		NativeFieldInfoPtr_signBubbleArrowSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleArrowSizes");
		NativeFieldInfoPtr_signBubbleTextMargins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleTextMargins");
		NativeFieldInfoPtr_signBubbleFontSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleFontSizes");
		NativeFieldInfoPtr_signBubbleUseBoldText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleUseBoldText");
		NativeFieldInfoPtr_signBubbleUseItalicText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleUseItalicText");
		NativeFieldInfoPtr_signBubbleFontNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "signBubbleFontNames");
		NativeFieldInfoPtr_speechBubbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbles");
		NativeFieldInfoPtr_speechBubbleArrows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleArrows");
		NativeFieldInfoPtr_speechBubbleTextColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleTextColors");
		NativeFieldInfoPtr_speechBubbleLocalPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleLocalPositions");
		NativeFieldInfoPtr_speechBubbleScales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleScales");
		NativeFieldInfoPtr_speechBubbleArrowSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleArrowSizes");
		NativeFieldInfoPtr_speechBubbleTextMargins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleTextMargins");
		NativeFieldInfoPtr_speechBubbleFontSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleFontSizes");
		NativeFieldInfoPtr_speechBubbleUseBoldText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleUseBoldText");
		NativeFieldInfoPtr_speechBubbleUseItalicText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "speechBubbleUseItalicText");
		NativeFieldInfoPtr_worldButtonBubbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "worldButtonBubbles");
		NativeFieldInfoPtr_worldButtonBubbleTextColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "worldButtonBubbleTextColors");
		NativeFieldInfoPtr_worldButtonBubbleTextMargin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "worldButtonBubbleTextMargin");
		NativeFieldInfoPtr_cardGameCardBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardBackgrounds");
		NativeFieldInfoPtr_cardGameCardRulesTextArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardRulesTextArea");
		NativeFieldInfoPtr_cardGameCardCharacterSideBadge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardCharacterSideBadge");
		NativeFieldInfoPtr_cardGameCardCharacterBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardCharacterBorders");
		NativeFieldInfoPtr_cardGameCardCharacterGoldBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardCharacterGoldBorders");
		NativeFieldInfoPtr_cardGameCardActionBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardActionBorders");
		NativeFieldInfoPtr_cardGameCardActionGoldBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardActionGoldBorders");
		NativeFieldInfoPtr_cardGameCardEffectBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardEffectBorders");
		NativeFieldInfoPtr_cardGameCardEffectGoldBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardEffectGoldBorders");
		NativeFieldInfoPtr_cardGameCardRarityBadges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardRarityBadges");
		NativeFieldInfoPtr_cardGameCardEditionBadges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardEditionBadges");
		NativeFieldInfoPtr_cardGameCardElementBadges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardElementBadges");
		NativeFieldInfoPtr_cardGameCardAmountBadges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardAmountBadges");
		NativeFieldInfoPtr_cardGameCardNameRibbonMiddle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardNameRibbonMiddle");
		NativeFieldInfoPtr_cardGameCardNameRibbonLeftAndRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardNameRibbonLeftAndRight");
		NativeFieldInfoPtr_cardGameCardHeaderImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardHeaderImages");
		NativeFieldInfoPtr_cardGameCardOverlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardOverlay");
		NativeFieldInfoPtr_cardGameCardBacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameCardBacks");
		NativeFieldInfoPtr_cardGameDeckCardBorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameDeckCardBorders");
		NativeFieldInfoPtr_cardGameDeckCardBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, "cardGameDeckCardBackgrounds");
		NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692738);
		NativeMethodInfoPtr_GetDailyQuestSprite_Public_Sprite_DailyQuestIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692739);
		NativeMethodInfoPtr_GetClanQuestPersonalSprite_Public_Sprite_DailyQuestIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692740);
		NativeMethodInfoPtr_GetEventQuestSprite_Public_Sprite_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692741);
		NativeMethodInfoPtr_GetEventQuestSprite_Public_Sprite_EventQuestIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692742);
		NativeMethodInfoPtr_GetExpression_Public_Sprite_AnimationNames_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692743);
		NativeMethodInfoPtr_GetTagSprite_Public_Sprite_WorldTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692744);
		NativeMethodInfoPtr_GetEmptySlotGraphic_Public_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692745);
		NativeMethodInfoPtr_GetTradeStatusSlotSprite_Public_Sprite_Boolean_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692746);
		NativeMethodInfoPtr_GetInventoryButtonSpriteBasedOnBlockUsageType_Public_Sprite_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692747);
		NativeMethodInfoPtr_GetInventoryUsageSymbol_Public_Sprite_InventoryKey_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692748);
		NativeMethodInfoPtr_GetToolSlotIcon_Public_Sprite_SelectedTool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692749);
		NativeMethodInfoPtr_GetToggleIcon_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692750);
		NativeMethodInfoPtr_GetOnlineToggleIcon_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692751);
		NativeMethodInfoPtr_GetScrollElementsBG_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692752);
		NativeMethodInfoPtr_GetGenericButtonSprite_Public_Sprite_ButtonSprites_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692753);
		NativeMethodInfoPtr_GetButtonIconSprite_Public_Sprite_ButtonIconSprites_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692754);
		NativeMethodInfoPtr_GetFullFlagSpriteFromResources_Private_Sprite_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692755);
		NativeMethodInfoPtr_GetFullFlag_Public_Sprite_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692756);
		NativeMethodInfoPtr_GetCountryCodesAndFullFlags_Public_Dictionary_2_Int16_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692757);
		NativeMethodInfoPtr_GetCountryName_Public_String_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692758);
		NativeMethodInfoPtr_FlagComparison_Public_Static_Int32_KeyValuePair_2_Int16_Sprite_KeyValuePair_2_Int16_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692759);
		NativeMethodInfoPtr_GetArrowSprite_Public_Sprite_ArrowSprites_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692760);
		NativeMethodInfoPtr_GetAchievementSprite_Public_Sprite_AchievementSprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692761);
		NativeMethodInfoPtr_GetAchievementIcon_Public_Sprite_Achievement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692762);
		NativeMethodInfoPtr_GetPerkSprite_Public_Sprite_PerksType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692763);
		NativeMethodInfoPtr_GetEmptyPerkSlotHalf_Public_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692764);
		NativeMethodInfoPtr_GetDefaultPerkSlotHalf_Public_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692765);
		NativeMethodInfoPtr_GetLockedPerkSlotHalf_Public_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692766);
		NativeMethodInfoPtr_GetPerkSlotSelectionHalf_Public_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692767);
		NativeMethodInfoPtr_GetPerkSlotPlus_Public_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692768);
		NativeMethodInfoPtr_GetClanPerkSprite_Public_Sprite_ClanPerkIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692769);
		NativeMethodInfoPtr_GetMiscSprite_Public_Sprite_MiscSprites_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692770);
		NativeMethodInfoPtr_GetStoreImages_Public_Image_StoreSprites_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692771);
		NativeMethodInfoPtr_GetVIPBadgeTypeFromDays_Public_StoreSprites_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692772);
		NativeMethodInfoPtr_GetUIElement_Public_Sprite_UIElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692773);
		NativeMethodInfoPtr_GetQuestWaveRibbonSprites_Public_QuestWaveRibbonSprites_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692774);
		NativeMethodInfoPtr_GetMiddleRibbonSprite_Public_Sprite_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692775);
		NativeMethodInfoPtr_GetCustomItemSpriteForUI_Public_Sprite_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692776);
		NativeMethodInfoPtr_GetMiningUIIcon_Public_Sprite_MiningUIIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692777);
		NativeMethodInfoPtr_GetItemRaritySlot_Public_Sprite_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692778);
		NativeMethodInfoPtr_GetItemRaritySlotMaterial_Public_Material_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692779);
		NativeMethodInfoPtr_GetItemRarityBadge_Public_Sprite_ItemRollValuation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692780);
		NativeMethodInfoPtr_GetItemRarityGlow_Public_Sprite_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692781);
		NativeMethodInfoPtr_GetItemRarityColor_Public_Color_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692782);
		NativeMethodInfoPtr_GetItemRarityBadgeColor_Public_Color_ItemRollValuation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692783);
		NativeMethodInfoPtr_GetItemRarityHSLColor_Public_Color_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692784);
		NativeMethodInfoPtr_GetVendorIdleFrames_Public_Il2CppReferenceArray_1_Sprite_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692785);
		NativeMethodInfoPtr_GetVendorIdleFrameTime_Public_Single_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692786);
		NativeMethodInfoPtr_GetVendorTalkFrames_Public_Il2CppReferenceArray_1_Sprite_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692787);
		NativeMethodInfoPtr_GetVendorTalkFrameTime_Public_Single_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692788);
		NativeMethodInfoPtr_GetBuffIcon_Public_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692789);
		NativeMethodInfoPtr_GetBuffColor_Public_Color_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692790);
		NativeMethodInfoPtr_GetCostumeIcon_Public_Sprite_PlayerCostumeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692791);
		NativeMethodInfoPtr_GetCostumeColor_Public_Color_PlayerCostumeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692792);
		NativeMethodInfoPtr_GetSignBubbleSprite_Public_Sprite_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692793);
		NativeMethodInfoPtr_GetSignBubbleArrowSprite_Public_Sprite_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692794);
		NativeMethodInfoPtr_GetSignBubbleTextColor_Public_Color_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692795);
		NativeMethodInfoPtr_GetSignBubbleLocalPosition_Public_Vector3_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692796);
		NativeMethodInfoPtr_GetSignBubbleScales_Public_Vector3_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692797);
		NativeMethodInfoPtr_GetSignBubbleArrowSize_Public_Vector2_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692798);
		NativeMethodInfoPtr_GetSignBubbleTextMargin_Public_Vector4_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692799);
		NativeMethodInfoPtr_GetSignBubbleFontSizes_Public_Int32_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692800);
		NativeMethodInfoPtr_GetShouldSignBubbleUseBoldText_Public_Boolean_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692801);
		NativeMethodInfoPtr_GetShouldSignBubbleUseItalicText_Public_Boolean_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692802);
		NativeMethodInfoPtr_GetSignBubbleFontNames_Public_String_SignBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692803);
		NativeMethodInfoPtr_GetSpeechBubbleSprite_Public_Sprite_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692804);
		NativeMethodInfoPtr_GetSpeechBubbleArrowSprite_Public_Sprite_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692805);
		NativeMethodInfoPtr_GetSpeechBubbleTextColor_Public_Color_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692806);
		NativeMethodInfoPtr_GetSpeechBubbleLocalPosition_Public_Vector3_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692807);
		NativeMethodInfoPtr_GetSpeechBubbleScales_Public_Vector3_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692808);
		NativeMethodInfoPtr_GetSpeechBubbleArrowSize_Public_Vector2_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692809);
		NativeMethodInfoPtr_GetSpeechBubbleTextMargin_Public_Vector4_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692810);
		NativeMethodInfoPtr_GetSpeechBubbleFontSizes_Public_Int32_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692811);
		NativeMethodInfoPtr_GetShoulSpeechBubbleUseBoldText_Public_Boolean_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692812);
		NativeMethodInfoPtr_GetShoulSpeechBubbleUseItalicText_Public_Boolean_SpeechBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692813);
		NativeMethodInfoPtr_GetWorldButtonBubbleSprite_Public_Sprite_WorldButtonBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692814);
		NativeMethodInfoPtr_GetWorldButtonBubbleTextColor_Public_Color_WorldButtonBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692815);
		NativeMethodInfoPtr_GetWorldButtonBubbleTextMargin_Public_Vector4_WorldButtonBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692816);
		NativeMethodInfoPtr_GetPetScrollMainIcon_Public_Sprite_MainViewButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692817);
		NativeMethodInfoPtr_GetPetScrollTrainIcon_Public_Sprite_AIPetTrainingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692818);
		NativeMethodInfoPtr_GetPetMiscSprite_Public_Sprite_PetMiscSprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692819);
		NativeMethodInfoPtr_GetCardGameCardBackground_Public_Sprite_CardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692820);
		NativeMethodInfoPtr_GetCardGameCardRulesTextArea_Public_Sprite_CardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692821);
		NativeMethodInfoPtr_GetCardGameCardHeaderImage_Public_Sprite_CardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692822);
		NativeMethodInfoPtr_GetCardGameCardCharacterSideBadge_Public_Sprite_CardCharacterSide_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692823);
		NativeMethodInfoPtr_GetCardGameCardBorder_Public_Sprite_CardType_CardRarity_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692824);
		NativeMethodInfoPtr_GetCardGameCardRarityBadge_Public_Sprite_CardRarity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692825);
		NativeMethodInfoPtr_GetCardGameCardEditionBadge_Public_Sprite_CardEdition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692826);
		NativeMethodInfoPtr_GetCardGameCardElementalBadge_Public_Sprite_CardElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692827);
		NativeMethodInfoPtr_GetCardGameCardAmountBadge_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692828);
		NativeMethodInfoPtr_GetCardGameCardNameRibbonMiddle_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692829);
		NativeMethodInfoPtr_GetCardGameCardNameRibbonLeftAndRight_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692830);
		NativeMethodInfoPtr_GetCardGameCardOverlay_Public_Sprite_CardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692831);
		NativeMethodInfoPtr_GetCardGameCardBack_Public_Sprite_CardBacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692832);
		NativeMethodInfoPtr_GetCardGameDeckCardBorder_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692833);
		NativeMethodInfoPtr_GetCardGameDeckCardBackground_Public_Sprite_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692834);
		NativeMethodInfoPtr_GetLeagueSprite_Public_Sprite_CardLeagues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692835);
		NativeMethodInfoPtr_GetPlayerRankSprite_Public_Sprite_PlayerRanks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692836);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr, 100692837);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538625, XrefRangeEnd = 538645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 538649, RefRangeEnd = 538651, XrefRangeStart = 538645, XrefRangeEnd = 538649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetDailyQuestSprite(DailyQuestIcon icon)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&icon);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDailyQuestSprite_Public_Sprite_DailyQuestIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 538657, RefRangeEnd = 538659, XrefRangeStart = 538651, XrefRangeEnd = 538657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetClanQuestPersonalSprite(DailyQuestIcon icon)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&icon);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanQuestPersonalSprite_Public_Sprite_DailyQuestIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 538671, RefRangeEnd = 538672, XrefRangeStart = 538659, XrefRangeEnd = 538671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetEventQuestSprite(string eventID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventQuestSprite_Public_Sprite_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetEventQuestSprite(EventQuestIcon icon)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&icon);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventQuestSprite_Public_Sprite_EventQuestIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 538758, RefRangeEnd = 538767, XrefRangeStart = 538672, XrefRangeEnd = 538758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetExpression(AnimationNames expression, bool isLocked)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&expression);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isLocked;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExpression_Public_Sprite_AnimationNames_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 538771, RefRangeEnd = 538778, XrefRangeStart = 538767, XrefRangeEnd = 538771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTagSprite(WorldTag tag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&tag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTagSprite_Public_Sprite_WorldTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetEmptySlotGraphic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEmptySlotGraphic_Public_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetTradeStatusSlotSprite(bool confirmed, PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&confirmed);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &ik;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTradeStatusSlotSprite_Public_Sprite_Boolean_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(26)]
	[CachedScanResults(RefRangeStart = 538778, RefRangeEnd = 538804, XrefRangeStart = 538778, XrefRangeEnd = 538778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetInventoryButtonSpriteBasedOnBlockUsageType(PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventoryButtonSpriteBasedOnBlockUsageType_Public_Sprite_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetInventoryUsageSymbol(PlayerData.InventoryKey ik, bool isWearingOrOn)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&ik);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWearingOrOn;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventoryUsageSymbol_Public_Sprite_InventoryKey_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetToolSlotIcon(WorldController.SelectedTool tool)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&tool);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetToolSlotIcon_Public_Sprite_SelectedTool_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetToggleIcon(bool isTrue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isTrue);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetToggleIcon_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetOnlineToggleIcon(bool isTrue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isTrue);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOnlineToggleIcon_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetScrollElementsBG(bool wantBeige)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wantBeige);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetScrollElementsBG_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 538804, RefRangeEnd = 538806, XrefRangeStart = 538804, XrefRangeEnd = 538804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetGenericButtonSprite(ButtonSprites buttonType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&buttonType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGenericButtonSprite_Public_Sprite_ButtonSprites_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetButtonIconSprite(ButtonIconSprites buttonIconSprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&buttonIconSprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonIconSprite_Public_Sprite_ButtonIconSprites_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538806, XrefRangeEnd = 538812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetFullFlagSpriteFromResources(string flagName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(flagName);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFullFlagSpriteFromResources_Private_Sprite_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538812, XrefRangeEnd = 538846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetFullFlag(short iso3166_1Code)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&iso3166_1Code);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFullFlag_Public_Sprite_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 538899, RefRangeEnd = 538903, XrefRangeStart = 538846, XrefRangeEnd = 538899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Dictionary<short, Sprite> GetCountryCodesAndFullFlags()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCountryCodesAndFullFlags_Public_Dictionary_2_Int16_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<short, Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 538929, RefRangeEnd = 538933, XrefRangeStart = 538903, XrefRangeEnd = 538929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetCountryName(short countryCode)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&countryCode);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCountryName_Public_String_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538933, XrefRangeEnd = 538958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int FlagComparison(KeyValuePair<short, Sprite> lhs, KeyValuePair<short, Sprite> rhs)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)lhs));
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)rhs));
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FlagComparison_Public_Static_Int32_KeyValuePair_2_Int16_Sprite_KeyValuePair_2_Int16_Sprite_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Sprite GetArrowSprite(ArrowSprites sprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetArrowSprite_Public_Sprite_ArrowSprites_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 538958, RefRangeEnd = 538963, XrefRangeStart = 538958, XrefRangeEnd = 538958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAchievementSprite(AchievementSprite sprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAchievementSprite_Public_Sprite_AchievementSprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 538963, RefRangeEnd = 538964, XrefRangeStart = 538963, XrefRangeEnd = 538963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAchievementIcon(PlayerData.Achievement achievement)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&achievement);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAchievementIcon_Public_Sprite_Achievement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 538964, RefRangeEnd = 538965, XrefRangeStart = 538964, XrefRangeEnd = 538964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetPerkSprite(PerksType perk)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&perk);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPerkSprite_Public_Sprite_PerksType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetEmptyPerkSlotHalf()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEmptyPerkSlotHalf_Public_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetDefaultPerkSlotHalf()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultPerkSlotHalf_Public_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetLockedPerkSlotHalf()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLockedPerkSlotHalf_Public_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetPerkSlotSelectionHalf()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPerkSlotSelectionHalf_Public_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetPerkSlotPlus()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPerkSlotPlus_Public_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetClanPerkSprite(ClanPerkIcon perk)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&perk);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanPerkSprite_Public_Sprite_ClanPerkIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 538965, RefRangeEnd = 538966, XrefRangeStart = 538965, XrefRangeEnd = 538965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetMiscSprite(MiscSprites sprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMiscSprite_Public_Sprite_MiscSprites_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 538966, RefRangeEnd = 538967, XrefRangeStart = 538966, XrefRangeEnd = 538966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Image GetStoreImages(StoreSprites sprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStoreImages_Public_Image_StoreSprites_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe StoreSprites GetVIPBadgeTypeFromDays(int vipAmount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&vipAmount);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVIPBadgeTypeFromDays_Public_StoreSprites_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(StoreSprites*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Sprite GetUIElement(UIElement element)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&element);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetUIElement_Public_Sprite_UIElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 538967, RefRangeEnd = 538971, XrefRangeStart = 538967, XrefRangeEnd = 538967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe QuestWaveRibbonSprites GetQuestWaveRibbonSprites(int wave)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wave);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetQuestWaveRibbonSprites_Public_QuestWaveRibbonSprites_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<QuestWaveRibbonSprites>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetMiddleRibbonSprite(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMiddleRibbonSprite_Public_Sprite_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 538971, RefRangeEnd = 538972, XrefRangeStart = 538971, XrefRangeEnd = 538971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCustomItemSpriteForUI(PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCustomItemSpriteForUI_Public_Sprite_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetMiningUIIcon(MiningUIIcon icon)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&icon);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMiningUIIcon_Public_Sprite_MiningUIIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 538972, RefRangeEnd = 538975, XrefRangeStart = 538972, XrefRangeEnd = 538972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetItemRaritySlot(ItemRollValuation rarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRaritySlot_Public_Sprite_ItemRollValuation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Material GetItemRaritySlotMaterial(ItemRollValuation rarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRaritySlotMaterial_Public_Material_ItemRollValuation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 538975, RefRangeEnd = 538980, XrefRangeStart = 538975, XrefRangeEnd = 538975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetItemRarityBadge(ItemRollValuation rarity, bool showCommon = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&rarity);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &showCommon;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRarityBadge_Public_Sprite_ItemRollValuation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetItemRarityGlow(ItemRollValuation rarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRarityGlow_Public_Sprite_ItemRollValuation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 538980, RefRangeEnd = 538982, XrefRangeStart = 538980, XrefRangeEnd = 538980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetItemRarityColor(ItemRollValuation rarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRarityColor_Public_Color_ItemRollValuation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Color GetItemRarityBadgeColor(ItemRollValuation rarity, bool showCommon = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&rarity);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &showCommon;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRarityBadgeColor_Public_Color_ItemRollValuation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 538985, RefRangeEnd = 538988, XrefRangeStart = 538982, XrefRangeEnd = 538985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetItemRarityHSLColor(ItemRollValuation rarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRarityHSLColor_Public_Color_ItemRollValuation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Il2CppReferenceArray<Sprite> GetVendorIdleFrames(VendorNPCVisualLookType vendor)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&vendor);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorIdleFrames_Public_Il2CppReferenceArray_1_Sprite_VendorNPCVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe float GetVendorIdleFrameTime(VendorNPCVisualLookType vendor)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&vendor);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorIdleFrameTime_Public_Single_VendorNPCVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Il2CppReferenceArray<Sprite> GetVendorTalkFrames(VendorNPCVisualLookType vendor)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&vendor);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorTalkFrames_Public_Il2CppReferenceArray_1_Sprite_VendorNPCVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe float GetVendorTalkFrameTime(VendorNPCVisualLookType vendor)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&vendor);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorTalkFrameTime_Public_Single_VendorNPCVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538988, XrefRangeEnd = 538989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBuffIcon(World.BlockType potionType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&potionType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBuffIcon_Public_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538989, XrefRangeEnd = 538990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetBuffColor(World.BlockType potionType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&potionType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBuffColor_Public_Color_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538990, XrefRangeEnd = 538991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCostumeIcon(PlayerCostumeType costumeType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&costumeType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCostumeIcon_Public_Sprite_PlayerCostumeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538991, XrefRangeEnd = 538992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetCostumeColor(PlayerCostumeType costumeType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&costumeType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCostumeColor_Public_Color_PlayerCostumeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Sprite GetSignBubbleSprite(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleSprite_Public_Sprite_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetSignBubbleArrowSprite(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleArrowSprite_Public_Sprite_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Color GetSignBubbleTextColor(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleTextColor_Public_Color_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538992, XrefRangeEnd = 538994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 GetSignBubbleLocalPosition(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleLocalPosition_Public_Vector3_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 538996, RefRangeEnd = 538998, XrefRangeStart = 538994, XrefRangeEnd = 538996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 GetSignBubbleScales(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleScales_Public_Vector3_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538998, XrefRangeEnd = 538999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetSignBubbleArrowSize(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleArrowSize_Public_Vector2_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 538999, XrefRangeEnd = 539001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector4 GetSignBubbleTextMargin(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleTextMargin_Public_Vector4_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector4*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetSignBubbleFontSizes(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleFontSizes_Public_Int32_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539001, RefRangeEnd = 539002, XrefRangeStart = 539001, XrefRangeEnd = 539001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetShouldSignBubbleUseBoldText(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShouldSignBubbleUseBoldText_Public_Boolean_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool GetShouldSignBubbleUseItalicText(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShouldSignBubbleUseItalicText_Public_Boolean_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539002, XrefRangeEnd = 539004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetSignBubbleFontNames(SignBubbleVisualLookType signBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&signBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignBubbleFontNames_Public_String_SignBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe Sprite GetSpeechBubbleSprite(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleSprite_Public_Sprite_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetSpeechBubbleArrowSprite(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleArrowSprite_Public_Sprite_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Color GetSpeechBubbleTextColor(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleTextColor_Public_Color_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539004, XrefRangeEnd = 539006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 GetSpeechBubbleLocalPosition(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleLocalPosition_Public_Vector3_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 539008, RefRangeEnd = 539010, XrefRangeStart = 539006, XrefRangeEnd = 539008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 GetSpeechBubbleScales(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleScales_Public_Vector3_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539010, XrefRangeEnd = 539011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetSpeechBubbleArrowSize(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleArrowSize_Public_Vector2_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539011, XrefRangeEnd = 539013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector4 GetSpeechBubbleTextMargin(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleTextMargin_Public_Vector4_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector4*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetSpeechBubbleFontSizes(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleFontSizes_Public_Int32_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539013, RefRangeEnd = 539014, XrefRangeStart = 539013, XrefRangeEnd = 539013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetShoulSpeechBubbleUseBoldText(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShoulSpeechBubbleUseBoldText_Public_Boolean_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool GetShoulSpeechBubbleUseItalicText(SpeechBubbleVisualLookType speechBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&speechBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShoulSpeechBubbleUseItalicText_Public_Boolean_SpeechBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Sprite GetWorldButtonBubbleSprite(WorldButtonBubbleVisualLookType worldButtonBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldButtonBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldButtonBubbleSprite_Public_Sprite_WorldButtonBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Color GetWorldButtonBubbleTextColor(WorldButtonBubbleVisualLookType worldButtonBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldButtonBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldButtonBubbleTextColor_Public_Color_WorldButtonBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539014, XrefRangeEnd = 539016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector4 GetWorldButtonBubbleTextMargin(WorldButtonBubbleVisualLookType worldButtonBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldButtonBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldButtonBubbleTextMargin_Public_Vector4_WorldButtonBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector4*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 539016, RefRangeEnd = 539018, XrefRangeStart = 539016, XrefRangeEnd = 539016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetPetScrollMainIcon(PetScrollButtonDynamic.MainViewButtonType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetScrollMainIcon_Public_Sprite_MainViewButtonType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetPetScrollTrainIcon(AIPetTrainingType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetScrollTrainIcon_Public_Sprite_AIPetTrainingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetPetMiscSprite(PetMiscSprite spriteType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&spriteType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetMiscSprite_Public_Sprite_PetMiscSprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 539018, RefRangeEnd = 539020, XrefRangeStart = 539018, XrefRangeEnd = 539018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardBackground(CardType cardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardBackground_Public_Sprite_CardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539020, RefRangeEnd = 539021, XrefRangeStart = 539020, XrefRangeEnd = 539020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardRulesTextArea(CardType cardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardRulesTextArea_Public_Sprite_CardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 539021, RefRangeEnd = 539023, XrefRangeStart = 539021, XrefRangeEnd = 539021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardHeaderImage(CardType cardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardHeaderImage_Public_Sprite_CardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 539023, RefRangeEnd = 539027, XrefRangeStart = 539023, XrefRangeEnd = 539023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardCharacterSideBadge(CardCharacterSide cardCharacterSide)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardCharacterSide);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardCharacterSideBadge_Public_Sprite_CardCharacterSide_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 539030, RefRangeEnd = 539032, XrefRangeStart = 539027, XrefRangeEnd = 539030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardBorder(CardType cardType, CardRarity cardRarity, bool isGold)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&cardType);
		*(CardRarity**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardRarity;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isGold;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardBorder_Public_Sprite_CardType_CardRarity_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539032, RefRangeEnd = 539033, XrefRangeStart = 539032, XrefRangeEnd = 539032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardRarityBadge(CardRarity cardRarity)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardRarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardRarityBadge_Public_Sprite_CardRarity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539033, RefRangeEnd = 539034, XrefRangeStart = 539033, XrefRangeEnd = 539033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardEditionBadge(CardEdition cardEdition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardEdition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardEditionBadge_Public_Sprite_CardEdition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 539034, RefRangeEnd = 539038, XrefRangeStart = 539034, XrefRangeEnd = 539034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardElementalBadge(CardElement cardElement)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardElement);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardElementalBadge_Public_Sprite_CardElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetCardGameCardAmountBadge(bool isAtCollection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isAtCollection);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardAmountBadge_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539038, RefRangeEnd = 539039, XrefRangeStart = 539038, XrefRangeEnd = 539038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardNameRibbonMiddle(bool isAtGame)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isAtGame);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardNameRibbonMiddle_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 539039, RefRangeEnd = 539041, XrefRangeStart = 539039, XrefRangeEnd = 539039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardNameRibbonLeftAndRight(bool isAtGame)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isAtGame);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardNameRibbonLeftAndRight_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 539041, RefRangeEnd = 539042, XrefRangeStart = 539041, XrefRangeEnd = 539041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCardGameCardOverlay(CardType cardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardOverlay_Public_Sprite_CardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetCardGameCardBack(CardBacks cardBacks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardBacks);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameCardBack_Public_Sprite_CardBacks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetCardGameDeckCardBorder(bool isGold)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isGold);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameDeckCardBorder_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetCardGameDeckCardBackground(bool isGold)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isGold);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameDeckCardBackground_Public_Sprite_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetLeagueSprite(CardLeagues sprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLeagueSprite_Public_Sprite_CardLeagues_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetPlayerRankSprite(PlayerRanks sprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&sprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerRankSprite_Public_Sprite_PlayerRanks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539042, XrefRangeEnd = 539071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe UISpriteStorage()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UISpriteStorage>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public UISpriteStorage(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
