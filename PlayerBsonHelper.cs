using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;
using UnityEngine;

public static class PlayerBsonHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_xFloatKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_yFloatKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_timestampKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_directionKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_teleportKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_hotSpotIndexKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_hotSpotBlockTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_cameFromPortal;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerCostumeTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerCostumeEndTimeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBuffTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBuffEndTimeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerFishingStateKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerClanMemberRankKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerClanFactionKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerClanNameKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerClanTagKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerClanIDKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarBlockTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarNameKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAgeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarLevelKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_isFamiliarMaxLevelKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivePerksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponDurabilityKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_hotSpotKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_audioTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_audioBlockTypeKey;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationFromPlayerBSON_Public_Static_AnimationNames_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseVector3PosFromPlayerBSON_Public_Static_Vector3_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDirectionFromPlayerBSON_Public_Static_Direction_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTeleportFromPlayerBSON_Public_Static_Boolean_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHotSpotsFromFullPlayerBSON_Public_Static_List_1_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWornWeaponDurabilityFromPlayerBSON_Public_Static_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerCostumeTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerCostumeEndTimeFromFullPlayerBSON_Public_Static_Int64_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerActivePerksFromFullPlayerBSON_Public_Static_List_1_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerBuffTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerBuffEndTimeFromFullPlayerBSON_Public_Static_Int64_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerClanMemberRankFromFullPlayerBSON_Public_Static_ClanMemberRank_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerClanFactionFromFullPlayerBSON_Public_Static_ClanFaction_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerClanNameFromFullPlayerBSON_Public_Static_String_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerClanTagFromFullPlayerBSON_Public_Static_String_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerClanIDFromFullPlayerBSON_Public_Static_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerFishingStateFromFullPlayerBSON_Public_Static_FishingState_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarBlockTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarNameFromFullPlayerBSON_Public_Static_String_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIsFamiliarMaxLevelFromFullPlayerBSON_Public_Static_Boolean_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMovementAndTimestampAsBSON_Public_Static_BSONObject_Vector3_DateTime_Int32_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEmptyMovementAndTimestampAsBSON_Public_Static_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWearableOrWeaponChangeAsBSON_Public_Static_BSONObject_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWearableOrWeaponUndressAsBSON_Public_Static_BSONObject_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWearableChangeAsBSON_Public_Static_BSONObject_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWeaponChangeAsBSON_Public_Static_BSONObject_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarChangeAsBSON_Public_Static_BSONObject_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayPlayerAudioAsBSON_Public_Static_BSONObject_Int32_Int32_0;

	public unsafe static string xFloatKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_xFloatKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_xFloatKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string yFloatKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_yFloatKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_yFloatKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string timestampKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_timestampKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_timestampKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string animationKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_animationKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_animationKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string directionKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_directionKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_directionKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string teleportKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_teleportKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_teleportKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string hotSpotIndexKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hotSpotIndexKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hotSpotIndexKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string hotSpotBlockTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hotSpotBlockTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hotSpotBlockTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string cameFromPortal
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cameFromPortal, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cameFromPortal, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerCostumeTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerCostumeTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerCostumeTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerCostumeEndTimeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerCostumeEndTimeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerCostumeEndTimeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerBuffTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerBuffTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerBuffTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerBuffEndTimeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerBuffEndTimeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerBuffEndTimeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerFishingStateKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerFishingStateKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerFishingStateKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerClanMemberRankKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerClanMemberRankKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerClanMemberRankKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerClanFactionKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerClanFactionKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerClanFactionKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerClanNameKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerClanNameKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerClanNameKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerClanTagKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerClanTagKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerClanTagKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerClanIDKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerClanIDKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerClanIDKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string familiarBlockTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiarBlockTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiarBlockTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string familiarNameKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiarNameKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiarNameKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string familiarAgeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiarAgeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiarAgeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string familiarLevelKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiarLevelKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiarLevelKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string isFamiliarMaxLevelKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isFamiliarMaxLevelKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isFamiliarMaxLevelKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string playerActivePerksKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerActivePerksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerActivePerksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string weaponDurabilityKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_weaponDurabilityKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_weaponDurabilityKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string hotSpotKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hotSpotKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hotSpotKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string audioTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_audioTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_audioTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string audioBlockTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_audioBlockTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_audioBlockTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static PlayerBsonHelper()
	{
		Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerBsonHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr);
		NativeFieldInfoPtr_xFloatKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "xFloatKey");
		NativeFieldInfoPtr_yFloatKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "yFloatKey");
		NativeFieldInfoPtr_timestampKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "timestampKey");
		NativeFieldInfoPtr_animationKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "animationKey");
		NativeFieldInfoPtr_directionKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "directionKey");
		NativeFieldInfoPtr_teleportKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "teleportKey");
		NativeFieldInfoPtr_hotSpotIndexKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "hotSpotIndexKey");
		NativeFieldInfoPtr_hotSpotBlockTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "hotSpotBlockTypeKey");
		NativeFieldInfoPtr_cameFromPortal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "cameFromPortal");
		NativeFieldInfoPtr_playerCostumeTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerCostumeTypeKey");
		NativeFieldInfoPtr_playerCostumeEndTimeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerCostumeEndTimeKey");
		NativeFieldInfoPtr_playerBuffTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerBuffTypeKey");
		NativeFieldInfoPtr_playerBuffEndTimeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerBuffEndTimeKey");
		NativeFieldInfoPtr_playerFishingStateKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerFishingStateKey");
		NativeFieldInfoPtr_playerClanMemberRankKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerClanMemberRankKey");
		NativeFieldInfoPtr_playerClanFactionKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerClanFactionKey");
		NativeFieldInfoPtr_playerClanNameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerClanNameKey");
		NativeFieldInfoPtr_playerClanTagKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerClanTagKey");
		NativeFieldInfoPtr_playerClanIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerClanIDKey");
		NativeFieldInfoPtr_familiarBlockTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "familiarBlockTypeKey");
		NativeFieldInfoPtr_familiarNameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "familiarNameKey");
		NativeFieldInfoPtr_familiarAgeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "familiarAgeKey");
		NativeFieldInfoPtr_familiarLevelKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "familiarLevelKey");
		NativeFieldInfoPtr_isFamiliarMaxLevelKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "isFamiliarMaxLevelKey");
		NativeFieldInfoPtr_playerActivePerksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "playerActivePerksKey");
		NativeFieldInfoPtr_weaponDurabilityKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "weaponDurabilityKey");
		NativeFieldInfoPtr_hotSpotKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "hotSpotKey");
		NativeFieldInfoPtr_audioTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "audioTypeKey");
		NativeFieldInfoPtr_audioBlockTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, "audioBlockTypeKey");
		NativeMethodInfoPtr_GetAnimationFromPlayerBSON_Public_Static_AnimationNames_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669888);
		NativeMethodInfoPtr_ParseVector3PosFromPlayerBSON_Public_Static_Vector3_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669889);
		NativeMethodInfoPtr_GetDirectionFromPlayerBSON_Public_Static_Direction_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669890);
		NativeMethodInfoPtr_GetTeleportFromPlayerBSON_Public_Static_Boolean_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669891);
		NativeMethodInfoPtr_GetHotSpotsFromFullPlayerBSON_Public_Static_List_1_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669892);
		NativeMethodInfoPtr_GetWornWeaponDurabilityFromPlayerBSON_Public_Static_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669893);
		NativeMethodInfoPtr_GetPlayerCostumeTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669894);
		NativeMethodInfoPtr_GetPlayerCostumeEndTimeFromFullPlayerBSON_Public_Static_Int64_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669895);
		NativeMethodInfoPtr_GetPlayerActivePerksFromFullPlayerBSON_Public_Static_List_1_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669896);
		NativeMethodInfoPtr_GetPlayerBuffTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669897);
		NativeMethodInfoPtr_GetPlayerBuffEndTimeFromFullPlayerBSON_Public_Static_Int64_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669898);
		NativeMethodInfoPtr_GetPlayerClanMemberRankFromFullPlayerBSON_Public_Static_ClanMemberRank_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669899);
		NativeMethodInfoPtr_GetPlayerClanFactionFromFullPlayerBSON_Public_Static_ClanFaction_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669900);
		NativeMethodInfoPtr_GetPlayerClanNameFromFullPlayerBSON_Public_Static_String_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669901);
		NativeMethodInfoPtr_GetPlayerClanTagFromFullPlayerBSON_Public_Static_String_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669902);
		NativeMethodInfoPtr_GetPlayerClanIDFromFullPlayerBSON_Public_Static_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669903);
		NativeMethodInfoPtr_GetPlayerFishingStateFromFullPlayerBSON_Public_Static_FishingState_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669904);
		NativeMethodInfoPtr_GetFamiliarBlockTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669905);
		NativeMethodInfoPtr_GetFamiliarNameFromFullPlayerBSON_Public_Static_String_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669906);
		NativeMethodInfoPtr_GetIsFamiliarMaxLevelFromFullPlayerBSON_Public_Static_Boolean_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669907);
		NativeMethodInfoPtr_GetMovementAndTimestampAsBSON_Public_Static_BSONObject_Vector3_DateTime_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669908);
		NativeMethodInfoPtr_GetEmptyMovementAndTimestampAsBSON_Public_Static_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669909);
		NativeMethodInfoPtr_GetWearableOrWeaponChangeAsBSON_Public_Static_BSONObject_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669910);
		NativeMethodInfoPtr_GetWearableOrWeaponUndressAsBSON_Public_Static_BSONObject_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669911);
		NativeMethodInfoPtr_GetWearableChangeAsBSON_Public_Static_BSONObject_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669912);
		NativeMethodInfoPtr_GetWeaponChangeAsBSON_Public_Static_BSONObject_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669913);
		NativeMethodInfoPtr_GetFamiliarChangeAsBSON_Public_Static_BSONObject_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669914);
		NativeMethodInfoPtr_GetPlayPlayerAudioAsBSON_Public_Static_BSONObject_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerBsonHelper>.NativeClassPtr, 100669915);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 85503, RefRangeEnd = 85505, XrefRangeStart = 85499, XrefRangeEnd = 85503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AnimationNames GetAnimationFromPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationFromPlayerBSON_Public_Static_AnimationNames_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 85512, RefRangeEnd = 85514, XrefRangeStart = 85505, XrefRangeEnd = 85512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 ParseVector3PosFromPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseVector3PosFromPlayerBSON_Public_Static_Vector3_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 85518, RefRangeEnd = 85520, XrefRangeStart = 85514, XrefRangeEnd = 85518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Player.Direction GetDirectionFromPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDirectionFromPlayerBSON_Public_Static_Direction_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Player.Direction*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85520, XrefRangeEnd = 85524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool GetTeleportFromPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTeleportFromPlayerBSON_Public_Static_Boolean_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85524, XrefRangeEnd = 85530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<int> GetHotSpotsFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHotSpotsFromFullPlayerBSON_Public_Static_List_1_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85530, XrefRangeEnd = 85534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetWornWeaponDurabilityFromPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWornWeaponDurabilityFromPlayerBSON_Public_Static_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85534, XrefRangeEnd = 85538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPlayerCostumeTypeFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerCostumeTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85538, XrefRangeEnd = 85542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetPlayerCostumeEndTimeFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerCostumeEndTimeFromFullPlayerBSON_Public_Static_Int64_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85542, XrefRangeEnd = 85546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<int> GetPlayerActivePerksFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerActivePerksFromFullPlayerBSON_Public_Static_List_1_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85546, XrefRangeEnd = 85550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPlayerBuffTypeFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerBuffTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85550, XrefRangeEnd = 85554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetPlayerBuffEndTimeFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerBuffEndTimeFromFullPlayerBSON_Public_Static_Int64_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85554, XrefRangeEnd = 85558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ClanMemberRank GetPlayerClanMemberRankFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerClanMemberRankFromFullPlayerBSON_Public_Static_ClanMemberRank_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ClanMemberRank*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85558, XrefRangeEnd = 85562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ClanFaction GetPlayerClanFactionFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerClanFactionFromFullPlayerBSON_Public_Static_ClanFaction_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ClanFaction*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85562, XrefRangeEnd = 85568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPlayerClanNameFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerClanNameFromFullPlayerBSON_Public_Static_String_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85568, XrefRangeEnd = 85574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPlayerClanTagFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerClanTagFromFullPlayerBSON_Public_Static_String_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85574, XrefRangeEnd = 85578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPlayerClanIDFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerClanIDFromFullPlayerBSON_Public_Static_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85578, XrefRangeEnd = 85582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingState GetPlayerFishingStateFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerFishingStateFromFullPlayerBSON_Public_Static_FishingState_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85582, XrefRangeEnd = 85588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetFamiliarBlockTypeFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarBlockTypeFromFullPlayerBSON_Public_Static_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85588, XrefRangeEnd = 85594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFamiliarNameFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarNameFromFullPlayerBSON_Public_Static_String_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85594, XrefRangeEnd = 85600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool GetIsFamiliarMaxLevelFromFullPlayerBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsFamiliarMaxLevelFromFullPlayerBSON_Public_Static_Boolean_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 85644, RefRangeEnd = 85645, XrefRangeStart = 85600, XrefRangeEnd = 85644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetMovementAndTimestampAsBSON(Vector3 pos, Il2CppSystem.DateTime timestamp, int animation, int direction, bool teleport)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&pos);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &timestamp;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &animation;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &direction;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &teleport;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMovementAndTimestampAsBSON_Public_Static_BSONObject_Vector3_DateTime_Int32_Int32_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85645, XrefRangeEnd = 85654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetEmptyMovementAndTimestampAsBSON()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEmptyMovementAndTimestampAsBSON_Public_Static_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85654, XrefRangeEnd = 85670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetWearableOrWeaponChangeAsBSON(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWearableOrWeaponChangeAsBSON_Public_Static_BSONObject_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85670, XrefRangeEnd = 85686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetWearableOrWeaponUndressAsBSON(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWearableOrWeaponUndressAsBSON_Public_Static_BSONObject_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85686, XrefRangeEnd = 85706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetWearableChangeAsBSON(int hotSpotIndex, World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&hotSpotIndex);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWearableChangeAsBSON_Public_Static_BSONObject_Int32_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85706, XrefRangeEnd = 85726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetWeaponChangeAsBSON(int hotSpotIndex, World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&hotSpotIndex);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWeaponChangeAsBSON_Public_Static_BSONObject_Int32_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85726, XrefRangeEnd = 85742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetFamiliarChangeAsBSON(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarChangeAsBSON_Public_Static_BSONObject_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 85742, XrefRangeEnd = 85762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject GetPlayPlayerAudioAsBSON(int audioType, int audioBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&audioType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &audioBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayPlayerAudioAsBSON_Public_Static_BSONObject_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	public PlayerBsonHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
