using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class StaticPlayer : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_playerName;

	private static readonly System.IntPtr NativeFieldInfoPtr_IsNetworkConnectionOK;

	private static readonly System.IntPtr NativeFieldInfoPtr_email;

	private static readonly System.IntPtr NativeFieldInfoPtr_theRealPlayername;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWotwName;

	private static readonly System.IntPtr NativeFieldInfoPtr_emailVerified;

	private static readonly System.IntPtr NativeFieldInfoPtr_reportToKeep;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldJoinRetryAttemptIsOk;

	private static readonly System.IntPtr NativeFieldInfoPtr_changedServerOnPortalEntry;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastWorldBeforeTeleport;

	private static readonly System.IntPtr NativeFieldInfoPtr_serverChangedDuringTeleport;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastWorldBeforeDisconnect;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWorldRandomEventEndTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWorldRandomEvents;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherWorldEntryPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_dataChanged;

	private static readonly System.IntPtr NativeFieldInfoPtr__playerData;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWotwNotificationRequired_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsNewsNotificationRequired_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsHelpNotificationRequired_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsVerified_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsModOrAdmin_Internal_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetNetworkConnectionState_Public_Static_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_NetworkIsOk_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WorldJoinSuccess_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearLastWorlds_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastWorld_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DisableWorldJoinRetryAttempts_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastWorldBeforeTeleportString_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAndResetLastWorldBeforeTeleport_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetServerChangedDuringTeleport_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLastWorldBeforeTeleport_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Disconnected_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ServerChanged_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GoingFromPortalToAnotherWorld_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DidServerChangeOnPortalFail_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_dataChanged_Private_Static_add_Void_PlayerDataChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_dataChanged_Private_Static_rem_Void_PlayerDataChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_playerData_Public_Static_get_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_set_playerData_Public_Static_set_Void_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddListenerForPlayerDataChanged_Public_Static_Void_PlayerDataChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveListenerFromPlayerDataChanged_Public_Static_Void_PlayerDataChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CallPlayerDataChanged_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearStaticPlayer_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnTournamentTicketExpired_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentBattleState_Public_Static_BattleState_0;

	public unsafe static string playerName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool IsNetworkConnectionOK
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_IsNetworkConnectionOK, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_IsNetworkConnectionOK, (void*)(&flag));
		}
	}

	public unsafe static string email
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_email, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_email, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string theRealPlayername
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_theRealPlayername, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_theRealPlayername, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string currentWotwName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentWotwName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentWotwName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool emailVerified
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_emailVerified, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_emailVerified, (void*)(&flag));
		}
	}

	public unsafe static string reportToKeep
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_reportToKeep, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_reportToKeep, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool worldJoinRetryAttemptIsOk
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldJoinRetryAttemptIsOk, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldJoinRetryAttemptIsOk, (void*)(&flag));
		}
	}

	public unsafe static bool changedServerOnPortalEntry
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_changedServerOnPortalEntry, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_changedServerOnPortalEntry, (void*)(&flag));
		}
	}

	public unsafe static string lastWorldBeforeTeleport
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastWorldBeforeTeleport, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastWorldBeforeTeleport, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool serverChangedDuringTeleport
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_serverChangedDuringTeleport, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_serverChangedDuringTeleport, (void*)(&flag));
		}
	}

	public unsafe static string lastWorldBeforeDisconnect
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastWorldBeforeDisconnect, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastWorldBeforeDisconnect, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppStructArray<Il2CppSystem.DateTime> currentWorldRandomEventEndTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentWorldRandomEventEndTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Il2CppSystem.DateTime>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentWorldRandomEventEndTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<WorldRandomEventType> currentWorldRandomEvents
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentWorldRandomEvents, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<WorldRandomEventType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentWorldRandomEvents, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static NetherWorldEntryPoint netherWorldEntryPoint
	{
		get
		{
			Unsafe.SkipInit(out NetherWorldEntryPoint result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_netherWorldEntryPoint, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_netherWorldEntryPoint, (void*)(&netherWorldEntryPoint));
		}
	}

	public unsafe static PlayerDataChanged dataChanged
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dataChanged, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerDataChanged>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dataChanged, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerDataChanged));
		}
	}

	public unsafe static PlayerData _playerData
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr__playerData, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerData>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr__playerData, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData));
		}
	}

	public unsafe static PlayerData playerData
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153009, XrefRangeEnd = 153013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_playerData_Public_Static_get_PlayerData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerData>(intPtr) : null;
		}
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 153027, RefRangeEnd = 153030, XrefRangeStart = 153013, XrefRangeEnd = 153027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_playerData_Public_Static_set_Void_PlayerData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	static StaticPlayer()
	{
		Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "StaticPlayer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr);
		NativeFieldInfoPtr_playerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "playerName");
		NativeFieldInfoPtr_IsNetworkConnectionOK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "IsNetworkConnectionOK");
		NativeFieldInfoPtr_email = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "email");
		NativeFieldInfoPtr_theRealPlayername = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "theRealPlayername");
		NativeFieldInfoPtr_currentWotwName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "currentWotwName");
		NativeFieldInfoPtr_emailVerified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "emailVerified");
		NativeFieldInfoPtr_reportToKeep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "reportToKeep");
		NativeFieldInfoPtr_worldJoinRetryAttemptIsOk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "worldJoinRetryAttemptIsOk");
		NativeFieldInfoPtr_changedServerOnPortalEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "changedServerOnPortalEntry");
		NativeFieldInfoPtr_lastWorldBeforeTeleport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "lastWorldBeforeTeleport");
		NativeFieldInfoPtr_serverChangedDuringTeleport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "serverChangedDuringTeleport");
		NativeFieldInfoPtr_lastWorldBeforeDisconnect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "lastWorldBeforeDisconnect");
		NativeFieldInfoPtr_currentWorldRandomEventEndTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "currentWorldRandomEventEndTimes");
		NativeFieldInfoPtr_currentWorldRandomEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "currentWorldRandomEvents");
		NativeFieldInfoPtr_netherWorldEntryPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "netherWorldEntryPoint");
		NativeFieldInfoPtr_dataChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "dataChanged");
		NativeFieldInfoPtr__playerData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, "_playerData");
		NativeMethodInfoPtr_IsWotwNotificationRequired_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674433);
		NativeMethodInfoPtr_IsNewsNotificationRequired_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674434);
		NativeMethodInfoPtr_IsHelpNotificationRequired_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674435);
		NativeMethodInfoPtr_IsVerified_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674436);
		NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674437);
		NativeMethodInfoPtr_IsModOrAdmin_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674438);
		NativeMethodInfoPtr_SetNetworkConnectionState_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674439);
		NativeMethodInfoPtr_NetworkIsOk_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674440);
		NativeMethodInfoPtr_WorldJoinSuccess_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674441);
		NativeMethodInfoPtr_ClearLastWorlds_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674442);
		NativeMethodInfoPtr_GetLastWorld_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674443);
		NativeMethodInfoPtr_DisableWorldJoinRetryAttempts_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674444);
		NativeMethodInfoPtr_GetLastWorldBeforeTeleportString_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674445);
		NativeMethodInfoPtr_GetAndResetLastWorldBeforeTeleport_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674446);
		NativeMethodInfoPtr_GetServerChangedDuringTeleport_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674447);
		NativeMethodInfoPtr_SetLastWorldBeforeTeleport_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674448);
		NativeMethodInfoPtr_Disconnected_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674449);
		NativeMethodInfoPtr_ServerChanged_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674450);
		NativeMethodInfoPtr_GoingFromPortalToAnotherWorld_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674451);
		NativeMethodInfoPtr_DidServerChangeOnPortalFail_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674452);
		NativeMethodInfoPtr_add_dataChanged_Private_Static_add_Void_PlayerDataChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674453);
		NativeMethodInfoPtr_remove_dataChanged_Private_Static_rem_Void_PlayerDataChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674454);
		NativeMethodInfoPtr_get_playerData_Public_Static_get_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674455);
		NativeMethodInfoPtr_set_playerData_Public_Static_set_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674456);
		NativeMethodInfoPtr_AddListenerForPlayerDataChanged_Public_Static_Void_PlayerDataChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674457);
		NativeMethodInfoPtr_RemoveListenerFromPlayerDataChanged_Public_Static_Void_PlayerDataChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674458);
		NativeMethodInfoPtr_CallPlayerDataChanged_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674459);
		NativeMethodInfoPtr_ClearStaticPlayer_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674460);
		NativeMethodInfoPtr_OnTournamentTicketExpired_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674461);
		NativeMethodInfoPtr_GetCurrentBattleState_Public_Static_BattleState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticPlayer>.NativeClassPtr, 100674462);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 152759, RefRangeEnd = 152764, XrefRangeStart = 152747, XrefRangeEnd = 152759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsWotwNotificationRequired()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWotwNotificationRequired_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152776, RefRangeEnd = 152778, XrefRangeStart = 152764, XrefRangeEnd = 152776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsNewsNotificationRequired()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsNewsNotificationRequired_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 152789, RefRangeEnd = 152795, XrefRangeStart = 152778, XrefRangeEnd = 152789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsHelpNotificationRequired()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsHelpNotificationRequired_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 152803, RefRangeEnd = 152804, XrefRangeStart = 152795, XrefRangeEnd = 152803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsVerified()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsVerified_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152804, XrefRangeEnd = 152809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 152817, RefRangeEnd = 152822, XrefRangeStart = 152809, XrefRangeEnd = 152817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsModOrAdmin()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsModOrAdmin_Internal_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152822, XrefRangeEnd = 152826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetNetworkConnectionState(bool isOK)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isOK);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetNetworkConnectionState_Public_Static_Void_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152826, XrefRangeEnd = 152830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool NetworkIsOk()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_NetworkIsOk_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152847, RefRangeEnd = 152849, XrefRangeStart = 152830, XrefRangeEnd = 152847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void WorldJoinSuccess(string worldName)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(worldName);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WorldJoinSuccess_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152856, RefRangeEnd = 152858, XrefRangeStart = 152849, XrefRangeEnd = 152856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearLastWorlds()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearLastWorlds_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 152873, RefRangeEnd = 152877, XrefRangeStart = 152858, XrefRangeEnd = 152873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLastWorld()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastWorld_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 152884, RefRangeEnd = 152892, XrefRangeStart = 152877, XrefRangeEnd = 152884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void DisableWorldJoinRetryAttempts()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DisableWorldJoinRetryAttempts_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152892, XrefRangeEnd = 152900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLastWorldBeforeTeleportString()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastWorldBeforeTeleportString_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 152909, RefRangeEnd = 152918, XrefRangeStart = 152900, XrefRangeEnd = 152909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetAndResetLastWorldBeforeTeleport()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAndResetLastWorldBeforeTeleport_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152918, XrefRangeEnd = 152922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool GetServerChangedDuringTeleport()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetServerChangedDuringTeleport_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 152939, RefRangeEnd = 152948, XrefRangeStart = 152922, XrefRangeEnd = 152939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetLastWorldBeforeTeleport()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLastWorldBeforeTeleport_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 152965, RefRangeEnd = 152968, XrefRangeStart = 152948, XrefRangeEnd = 152965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Disconnected()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Disconnected_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152974, RefRangeEnd = 152976, XrefRangeStart = 152968, XrefRangeEnd = 152974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ServerChanged()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ServerChanged_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 152980, RefRangeEnd = 152985, XrefRangeStart = 152976, XrefRangeEnd = 152980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GoingFromPortalToAnotherWorld()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GoingFromPortalToAnotherWorld_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152985, XrefRangeEnd = 152989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DidServerChangeOnPortalFail()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DidServerChangeOnPortalFail_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152989, XrefRangeEnd = 152999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_dataChanged(PlayerDataChanged value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_dataChanged_Private_Static_add_Void_PlayerDataChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152999, XrefRangeEnd = 153009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_dataChanged(PlayerDataChanged value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_dataChanged_Private_Static_rem_Void_PlayerDataChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 153043, RefRangeEnd = 153045, XrefRangeStart = 153030, XrefRangeEnd = 153043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddListenerForPlayerDataChanged(PlayerDataChanged listenerToAdd)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)listenerToAdd);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddListenerForPlayerDataChanged_Public_Static_Void_PlayerDataChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153045, XrefRangeEnd = 153058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RemoveListenerFromPlayerDataChanged(PlayerDataChanged listenerToRemove)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)listenerToRemove);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveListenerFromPlayerDataChanged_Public_Static_Void_PlayerDataChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153058, XrefRangeEnd = 153064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CallPlayerDataChanged()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CallPlayerDataChanged_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 153096, RefRangeEnd = 153098, XrefRangeStart = 153064, XrefRangeEnd = 153096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearStaticPlayer()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearStaticPlayer_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 153221, RefRangeEnd = 153222, XrefRangeStart = 153098, XrefRangeEnd = 153221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void OnTournamentTicketExpired()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnTournamentTicketExpired_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 153244, RefRangeEnd = 153247, XrefRangeStart = 153222, XrefRangeEnd = 153244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BattleState GetCurrentBattleState()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentBattleState_Public_Static_BattleState_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BattleState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public StaticPlayer(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
