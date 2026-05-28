using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

public class TradeStatus : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_tradeStarterId;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradePartnerId;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterStatus;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerStatus;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterBC;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerBC;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterItems;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterInventoryDatas;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerItems;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerInventoryDatas;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterAmounts;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerAmounts;

	private static readonly System.IntPtr NativeFieldInfoPtr_isLockTrade;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeStarterIdKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradePartnerIdKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterStatusKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerStatusKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterBCKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerBCKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterItemsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterInventoryDatasKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerItemsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerInventoryDatasKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterAmountsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_partnerAmountsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_isLockTradeKey;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

	public unsafe string tradeStarterId
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeStarterId);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeStarterId)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string tradePartnerId
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradePartnerId);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradePartnerId)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe TraderState starterStatus
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterStatus);
			return *(TraderState*)num;
		}
		set
		{
			*(TraderState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterStatus)) = traderState;
		}
	}

	public unsafe TraderState partnerStatus
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerStatus);
			return *(TraderState*)num;
		}
		set
		{
			*(TraderState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerStatus)) = traderState;
		}
	}

	public unsafe int starterBC
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterBC);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterBC)) = num;
		}
	}

	public unsafe int partnerBC
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerBC);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerBC)) = num;
		}
	}

	public unsafe Il2CppStructArray<PlayerData.InventoryKey> starterItems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterItems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterItems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<InventoryItemBase> starterInventoryDatas
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterInventoryDatas);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InventoryItemBase>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterInventoryDatas)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<PlayerData.InventoryKey> partnerItems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerItems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerItems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<InventoryItemBase> partnerInventoryDatas
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerInventoryDatas);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InventoryItemBase>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerInventoryDatas)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> starterAmounts
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterAmounts);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterAmounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> partnerAmounts
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerAmounts);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerAmounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe bool isLockTrade
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLockTrade);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLockTrade)) = flag;
		}
	}

	public unsafe static string tradeStarterIdKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tradeStarterIdKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tradeStarterIdKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string tradePartnerIdKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tradePartnerIdKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tradePartnerIdKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string starterStatusKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterStatusKey);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterStatusKey)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string partnerStatusKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerStatusKey);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerStatusKey)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string starterBCKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_starterBCKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_starterBCKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string partnerBCKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_partnerBCKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_partnerBCKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string starterItemsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_starterItemsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_starterItemsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string starterInventoryDatasKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_starterInventoryDatasKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_starterInventoryDatasKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string partnerItemsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_partnerItemsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_partnerItemsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string partnerInventoryDatasKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_partnerInventoryDatasKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_partnerInventoryDatasKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string starterAmountsKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterAmountsKey);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterAmountsKey)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string partnerAmountsKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerAmountsKey);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_partnerAmountsKey)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string isLockTradeKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLockTradeKey);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLockTradeKey)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static TradeStatus()
	{
		Il2CppClassPointerStore<TradeStatus>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TradeStatus");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr);
		NativeFieldInfoPtr_tradeStarterId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "tradeStarterId");
		NativeFieldInfoPtr_tradePartnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "tradePartnerId");
		NativeFieldInfoPtr_starterStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterStatus");
		NativeFieldInfoPtr_partnerStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerStatus");
		NativeFieldInfoPtr_starterBC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterBC");
		NativeFieldInfoPtr_partnerBC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerBC");
		NativeFieldInfoPtr_starterItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterItems");
		NativeFieldInfoPtr_starterInventoryDatas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterInventoryDatas");
		NativeFieldInfoPtr_partnerItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerItems");
		NativeFieldInfoPtr_partnerInventoryDatas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerInventoryDatas");
		NativeFieldInfoPtr_starterAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterAmounts");
		NativeFieldInfoPtr_partnerAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerAmounts");
		NativeFieldInfoPtr_isLockTrade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "isLockTrade");
		NativeFieldInfoPtr_tradeStarterIdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "tradeStarterIdKey");
		NativeFieldInfoPtr_tradePartnerIdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "tradePartnerIdKey");
		NativeFieldInfoPtr_starterStatusKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterStatusKey");
		NativeFieldInfoPtr_partnerStatusKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerStatusKey");
		NativeFieldInfoPtr_starterBCKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterBCKey");
		NativeFieldInfoPtr_partnerBCKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerBCKey");
		NativeFieldInfoPtr_starterItemsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterItemsKey");
		NativeFieldInfoPtr_starterInventoryDatasKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterInventoryDatasKey");
		NativeFieldInfoPtr_partnerItemsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerItemsKey");
		NativeFieldInfoPtr_partnerInventoryDatasKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerInventoryDatasKey");
		NativeFieldInfoPtr_starterAmountsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "starterAmountsKey");
		NativeFieldInfoPtr_partnerAmountsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "partnerAmountsKey");
		NativeFieldInfoPtr_isLockTradeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, "isLockTradeKey");
		NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr, 100678380);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 261075, RefRangeEnd = 261080, XrefRangeStart = 260984, XrefRangeEnd = 261075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TradeStatus(BSONObject bson)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TradeStatus>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TradeStatus(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
