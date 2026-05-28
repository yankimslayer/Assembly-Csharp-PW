using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public static class TradeUIUtility : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_otherPlayerID;

	private static readonly System.IntPtr NativeFieldInfoPtr_iAmStarter;

	private static readonly System.IntPtr NativeFieldInfoPtr_isWorldTrade;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalRequestIDs;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldRequestIDs;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearUITradeVariables_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RequestTrade_Public_Static_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerRequestedTrade_Public_Static_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TradeRequestWasValid_Internal_Static_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AcceptTrade_Public_Static_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartTrade_Public_Static_Void_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CancelTrade_Public_Static_Void_Boolean_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerCancelledTrade_Internal_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TradeItemsChanged_Internal_Static_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TradeItemsAccepted_Internal_Static_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConfirmTrade_Internal_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PartnerHasFinalizedItems_Internal_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TradeCompleted_Internal_Static_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TradeInventoriesWouldBeInvalid_Internal_Static_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TradeAccountIsTooNew_Internal_Static_Void_BSONObject_0;

	public unsafe static string otherPlayerID
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_otherPlayerID, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_otherPlayerID, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppSystem.Nullable<bool> iAmStarter
	{
		get
		{
			System.IntPtr intPtr = (nint)stackalloc byte[(int)(uint)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Nullable<bool>>.NativeClassPtr, ref *(uint*)null)];
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_iAmStarter, (void*)intPtr);
			return new Il2CppSystem.Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Nullable<bool>>.NativeClassPtr, intPtr));
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_iAmStarter, (void*)IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)nullable)));
		}
	}

	public unsafe static bool isWorldTrade
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isWorldTrade, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isWorldTrade, (void*)(&flag));
		}
	}

	public unsafe static List<string> normalRequestIDs
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_normalRequestIDs, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_normalRequestIDs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static List<string> worldRequestIDs
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldRequestIDs, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldRequestIDs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	static TradeUIUtility()
	{
		Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TradeUIUtility");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr);
		NativeFieldInfoPtr_otherPlayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, "otherPlayerID");
		NativeFieldInfoPtr_iAmStarter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, "iAmStarter");
		NativeFieldInfoPtr_isWorldTrade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, "isWorldTrade");
		NativeFieldInfoPtr_normalRequestIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, "normalRequestIDs");
		NativeFieldInfoPtr_worldRequestIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, "worldRequestIDs");
		NativeMethodInfoPtr_ClearUITradeVariables_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678382);
		NativeMethodInfoPtr_RequestTrade_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678383);
		NativeMethodInfoPtr_PlayerRequestedTrade_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678384);
		NativeMethodInfoPtr_TradeRequestWasValid_Internal_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678385);
		NativeMethodInfoPtr_AcceptTrade_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678386);
		NativeMethodInfoPtr_StartTrade_Public_Static_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678387);
		NativeMethodInfoPtr_CancelTrade_Public_Static_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678388);
		NativeMethodInfoPtr_PlayerCancelledTrade_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678389);
		NativeMethodInfoPtr_TradeItemsChanged_Internal_Static_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678390);
		NativeMethodInfoPtr_TradeItemsAccepted_Internal_Static_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678391);
		NativeMethodInfoPtr_ConfirmTrade_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678392);
		NativeMethodInfoPtr_PartnerHasFinalizedItems_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678393);
		NativeMethodInfoPtr_TradeCompleted_Internal_Static_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678394);
		NativeMethodInfoPtr_TradeInventoriesWouldBeInvalid_Internal_Static_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678395);
		NativeMethodInfoPtr_TradeAccountIsTooNew_Internal_Static_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeUIUtility>.NativeClassPtr, 100678396);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 261102, RefRangeEnd = 261106, XrefRangeStart = 261080, XrefRangeEnd = 261102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearUITradeVariables()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearUITradeVariables_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 261243, RefRangeEnd = 261255, XrefRangeStart = 261106, XrefRangeEnd = 261243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RequestTrade(string partnerID, bool isWorldTradeRequest = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(partnerID);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWorldTradeRequest;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RequestTrade_Public_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261324, RefRangeEnd = 261325, XrefRangeStart = 261255, XrefRangeEnd = 261324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerRequestedTrade(string starterID, bool isWorldTradeRequest = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(starterID);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWorldTradeRequest;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerRequestedTrade_Public_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261381, RefRangeEnd = 261382, XrefRangeStart = 261325, XrefRangeEnd = 261381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TradeRequestWasValid(string partnerID, bool valid)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(partnerID);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &valid;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TradeRequestWasValid_Internal_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 261451, RefRangeEnd = 261454, XrefRangeStart = 261382, XrefRangeEnd = 261451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AcceptTrade(string otherPlayerId, bool isWorldTrade = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(otherPlayerId);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWorldTrade;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AcceptTrade_Public_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261597, RefRangeEnd = 261598, XrefRangeStart = 261454, XrefRangeEnd = 261597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StartTrade(string player1id, string player2id, bool isWorldTrade)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(player1id);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(player2id);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWorldTrade;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartTrade_Public_Static_Void_String_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 261691, RefRangeEnd = 261702, XrefRangeStart = 261598, XrefRangeEnd = 261691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CancelTrade(bool calledByOnDestroy = false, bool itemMismatchOnConfirm = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&calledByOnDestroy);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemMismatchOnConfirm;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CancelTrade_Public_Static_Void_Boolean_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261815, RefRangeEnd = 261816, XrefRangeStart = 261702, XrefRangeEnd = 261815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerCancelledTrade(string otherID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(otherID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerCancelledTrade_Internal_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261816, XrefRangeEnd = 261824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TradeItemsChanged(BSONObject tradeStatusBSON)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tradeStatusBSON);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TradeItemsChanged_Internal_Static_Void_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261824, XrefRangeEnd = 261844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TradeItemsAccepted(BSONObject tradeStatusBSON)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tradeStatusBSON);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TradeItemsAccepted_Internal_Static_Void_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261844, XrefRangeEnd = 261866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ConfirmTrade()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConfirmTrade_Internal_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261866, XrefRangeEnd = 261870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PartnerHasFinalizedItems()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PartnerHasFinalizedItems_Internal_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261914, RefRangeEnd = 261915, XrefRangeStart = 261870, XrefRangeEnd = 261914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TradeCompleted(BSONObject tradeStatusBSON)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tradeStatusBSON);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TradeCompleted_Internal_Static_Void_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261928, RefRangeEnd = 261929, XrefRangeStart = 261915, XrefRangeEnd = 261928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TradeInventoriesWouldBeInvalid(BSONObject invalidIssuesBSON)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)invalidIssuesBSON);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TradeInventoriesWouldBeInvalid_Internal_Static_Void_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 261957, RefRangeEnd = 261958, XrefRangeStart = 261929, XrefRangeEnd = 261957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TradeAccountIsTooNew(BSONObject currentMessage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)currentMessage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TradeAccountIsTooNew_Internal_Static_Void_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TradeUIUtility(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
