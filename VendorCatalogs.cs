using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class VendorCatalogs : Il2CppSystem.Object
{
	public class VendorCatalogItem : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_catalogType;

		private static readonly System.IntPtr NativeFieldInfoPtr_indexInCatalog;

		private static readonly System.IntPtr NativeFieldInfoPtr_soldItemCurrencyType;

		private static readonly System.IntPtr NativeFieldInfoPtr_soldItem;

		private static readonly System.IntPtr NativeFieldInfoPtr_soldItemAmount;

		private static readonly System.IntPtr NativeFieldInfoPtr_priceCurrencyType;

		private static readonly System.IntPtr NativeFieldInfoPtr_priceItem;

		private static readonly System.IntPtr NativeFieldInfoPtr_price;

		private static readonly System.IntPtr NativeFieldInfoPtr_extraGemPrice;

		private static readonly System.IntPtr NativeFieldInfoPtr_description;

		private static readonly System.IntPtr NativeFieldInfoPtr_ftueSoldItemID;

		private static readonly System.IntPtr NativeFieldInfoPtr_extraInfo;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_InventoryItemType_Int32_Currency_Int32_Int32_FTUESoldItemID_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_InventoryItemType_Int32_BlockType_Boolean_Int32_Int32_FTUESoldItemID_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Currency_Int32_Currency_Int32_Int32_FTUESoldItemID_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Currency_Int32_BlockType_Boolean_Int32_Int32_FTUESoldItemID_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetCatalogAndIndex_Public_Void_VendorNPCCatalog_Int16_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsBCBought_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsGemBought_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPrice_Public_Int32_PlayerData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetExtraGemPrice_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetCatalogType_Public_VendorNPCCatalog_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemIndex_Public_Int16_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetSoldAmount_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetSoldItemCurrencyType_Public_Currency_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetSoldItem_Public_InventoryKey_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPriceItem_Public_InventoryKey_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetShopDescription_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetExtraInfo_Public_String_0;

		public unsafe VendorNPCCatalog catalogType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_catalogType);
				return *(VendorNPCCatalog*)num;
			}
			set
			{
				*(VendorNPCCatalog*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_catalogType)) = vendorNPCCatalog;
			}
		}

		public unsafe short indexInCatalog
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_indexInCatalog);
				return *(short*)num;
			}
			set
			{
				*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_indexInCatalog)) = num;
			}
		}

		public unsafe PlayerData.Currency soldItemCurrencyType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soldItemCurrencyType);
				return *(PlayerData.Currency*)num;
			}
			set
			{
				*(PlayerData.Currency*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soldItemCurrencyType)) = currency;
			}
		}

		public unsafe PlayerData.InventoryKey soldItem
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soldItem);
				return *(PlayerData.InventoryKey*)num;
			}
			set
			{
				*(PlayerData.InventoryKey*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soldItem)) = inventoryKey;
			}
		}

		public unsafe int soldItemAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soldItemAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soldItemAmount)) = num;
			}
		}

		public unsafe PlayerData.Currency priceCurrencyType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_priceCurrencyType);
				return *(PlayerData.Currency*)num;
			}
			set
			{
				*(PlayerData.Currency*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_priceCurrencyType)) = currency;
			}
		}

		public unsafe PlayerData.InventoryKey priceItem
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_priceItem);
				return *(PlayerData.InventoryKey*)num;
			}
			set
			{
				*(PlayerData.InventoryKey*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_priceItem)) = inventoryKey;
			}
		}

		public unsafe int price
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_price);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_price)) = num;
			}
		}

		public unsafe int extraGemPrice
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraGemPrice);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraGemPrice)) = num;
			}
		}

		public unsafe string description
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_description)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe FTUESoldItemID ftueSoldItemID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ftueSoldItemID);
				return *(FTUESoldItemID*)num;
			}
			set
			{
				*(FTUESoldItemID*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ftueSoldItemID)) = fTUESoldItemID;
			}
		}

		public unsafe string extraInfo
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraInfo);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraInfo)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		static VendorCatalogItem()
		{
			Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr, "VendorCatalogItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr);
			NativeFieldInfoPtr_catalogType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "catalogType");
			NativeFieldInfoPtr_indexInCatalog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "indexInCatalog");
			NativeFieldInfoPtr_soldItemCurrencyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "soldItemCurrencyType");
			NativeFieldInfoPtr_soldItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "soldItem");
			NativeFieldInfoPtr_soldItemAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "soldItemAmount");
			NativeFieldInfoPtr_priceCurrencyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "priceCurrencyType");
			NativeFieldInfoPtr_priceItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "priceItem");
			NativeFieldInfoPtr_price = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "price");
			NativeFieldInfoPtr_extraGemPrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "extraGemPrice");
			NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "description");
			NativeFieldInfoPtr_ftueSoldItemID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "ftueSoldItemID");
			NativeFieldInfoPtr_extraInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, "extraInfo");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_InventoryItemType_Int32_Currency_Int32_Int32_FTUESoldItemID_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678402);
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_InventoryItemType_Int32_BlockType_Boolean_Int32_Int32_FTUESoldItemID_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678403);
			NativeMethodInfoPtr__ctor_Public_Void_Currency_Int32_Currency_Int32_Int32_FTUESoldItemID_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678404);
			NativeMethodInfoPtr__ctor_Public_Void_Currency_Int32_BlockType_Boolean_Int32_Int32_FTUESoldItemID_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678405);
			NativeMethodInfoPtr_SetCatalogAndIndex_Public_Void_VendorNPCCatalog_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678406);
			NativeMethodInfoPtr_IsBCBought_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678407);
			NativeMethodInfoPtr_IsGemBought_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678408);
			NativeMethodInfoPtr_GetPrice_Public_Int32_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678409);
			NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678410);
			NativeMethodInfoPtr_GetExtraGemPrice_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678411);
			NativeMethodInfoPtr_GetCatalogType_Public_VendorNPCCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678412);
			NativeMethodInfoPtr_GetItemIndex_Public_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678413);
			NativeMethodInfoPtr_GetSoldAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678414);
			NativeMethodInfoPtr_GetSoldItemCurrencyType_Public_Currency_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678415);
			NativeMethodInfoPtr_GetSoldItem_Public_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678416);
			NativeMethodInfoPtr_GetPriceItem_Public_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678417);
			NativeMethodInfoPtr_GetShopDescription_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678418);
			NativeMethodInfoPtr_GetExtraInfo_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr, 100678419);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 261958, RefRangeEnd = 261960, XrefRangeStart = 261958, XrefRangeEnd = 261958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorCatalogItem(World.BlockType soldItemBlockType, PlayerData.InventoryItemType soldItemInventoryItemType, int amount, PlayerData.Currency priceCurrency, int priceInCurrency, int extraGemPrice, FTUESoldItemID ftueSoldItemID, string description = "", string extraInfo = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[9];
			*ptr = (nint)(&soldItemBlockType);
			*(PlayerData.InventoryItemType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soldItemInventoryItemType;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			*(PlayerData.Currency**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceCurrency;
			*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceInCurrency;
			*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &extraGemPrice;
			*(FTUESoldItemID**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(description);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(extraInfo);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_InventoryItemType_Int32_Currency_Int32_Int32_FTUESoldItemID_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 261965, RefRangeEnd = 261967, XrefRangeStart = 261960, XrefRangeEnd = 261965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorCatalogItem(World.BlockType soldItemBlockType, PlayerData.InventoryItemType soldItemInventoryItemType, int amount, World.BlockType priceItemBlockType, bool priceItemIsSeed, int priceItemsRequired, int extraGemPrice, FTUESoldItemID ftueSoldItemID, string description = "", string extraInfo = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[10];
			*ptr = (nint)(&soldItemBlockType);
			*(PlayerData.InventoryItemType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &soldItemInventoryItemType;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			*(World.BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceItemBlockType;
			*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceItemIsSeed;
			*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceItemsRequired;
			*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &extraGemPrice;
			*(FTUESoldItemID**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(description);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(extraInfo);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_InventoryItemType_Int32_BlockType_Boolean_Int32_Int32_FTUESoldItemID_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 261967, RefRangeEnd = 261969, XrefRangeStart = 261967, XrefRangeEnd = 261967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorCatalogItem(PlayerData.Currency soldCurrencyType, int amount, PlayerData.Currency priceCurrency, int priceInCurrency, int extraGemPrice, FTUESoldItemID ftueSoldItemID, string description = "", string extraInfo = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[8];
			*ptr = (nint)(&soldCurrencyType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			*(PlayerData.Currency**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceCurrency;
			*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceInCurrency;
			*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &extraGemPrice;
			*(FTUESoldItemID**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(description);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(extraInfo);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Currency_Int32_Currency_Int32_Int32_FTUESoldItemID_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 261974, RefRangeEnd = 261976, XrefRangeStart = 261969, XrefRangeEnd = 261974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorCatalogItem(PlayerData.Currency soldCurrencyType, int amount, World.BlockType priceItemBlockType, bool priceItemIsSeed, int priceItemsRequired, int extraGemPrice, FTUESoldItemID ftueSoldItemID, string description = "", string extraInfo = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorCatalogItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[9];
			*ptr = (nint)(&soldCurrencyType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			*(World.BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceItemBlockType;
			*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceItemIsSeed;
			*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceItemsRequired;
			*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &extraGemPrice;
			*(FTUESoldItemID**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(description);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(extraInfo);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Currency_Int32_BlockType_Boolean_Int32_Int32_FTUESoldItemID_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe void SetCatalogAndIndex(VendorNPCCatalog type, short index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&type);
			*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCatalogAndIndex_Public_Void_VendorNPCCatalog_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe bool IsBCBought()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBCBought_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe bool IsGemBought()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsGemBought_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261976, XrefRangeEnd = 261977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPrice(PlayerData playerData = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPrice_Public_Int32_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe FTUESoldItemID GetFTUESoldItemID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(FTUESoldItemID*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetExtraGemPrice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExtraGemPrice_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorNPCCatalog GetCatalogType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCatalogType_Public_VendorNPCCatalog_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(VendorNPCCatalog*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe short GetItemIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemIndex_Public_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetSoldAmount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSoldAmount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe PlayerData.Currency GetSoldItemCurrencyType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSoldItemCurrencyType_Public_Currency_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(PlayerData.Currency*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe PlayerData.InventoryKey GetSoldItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSoldItem_Public_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe PlayerData.InventoryKey GetPriceItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPriceItem_Public_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261977, XrefRangeEnd = 261983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetShopDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShopDescription_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		public unsafe string GetExtraInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExtraInfo_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		public VendorCatalogItem(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class VendorCatalogData : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_catalogType;

		private static readonly System.IntPtr NativeFieldInfoPtr_availableItems;

		private static readonly System.IntPtr NativeFieldInfoPtr_version;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_VendorNPCCatalog_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddCatalogItem_Public_Void_VendorCatalogItem_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentVersion_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorCatalogType_Public_VendorNPCCatalog_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemsInCatalog_Public_Il2CppReferenceArray_1_VendorCatalogItem_0;

		public unsafe VendorNPCCatalog catalogType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_catalogType);
				return *(VendorNPCCatalog*)num;
			}
			set
			{
				*(VendorNPCCatalog*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_catalogType)) = vendorNPCCatalog;
			}
		}

		public unsafe Il2CppReferenceArray<VendorCatalogItem> availableItems
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_availableItems);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VendorCatalogItem>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_availableItems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe int version
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_version);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_version)) = num;
			}
		}

		static VendorCatalogData()
		{
			Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr, "VendorCatalogData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr);
			NativeFieldInfoPtr_catalogType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, "catalogType");
			NativeFieldInfoPtr_availableItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, "availableItems");
			NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, "version");
			NativeMethodInfoPtr__ctor_Public_Void_VendorNPCCatalog_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, 100678420);
			NativeMethodInfoPtr_AddCatalogItem_Public_Void_VendorCatalogItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, 100678421);
			NativeMethodInfoPtr_GetCurrentVersion_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, 100678422);
			NativeMethodInfoPtr_GetVendorCatalogType_Public_VendorNPCCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, 100678423);
			NativeMethodInfoPtr_GetItemsInCatalog_Public_Il2CppReferenceArray_1_VendorCatalogItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr, 100678424);
		}

		[CallerCount(0)]
		public unsafe VendorCatalogData(VendorNPCCatalog catalogType, int version = -1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorCatalogData>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&catalogType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &version;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_VendorNPCCatalog_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262001, RefRangeEnd = 262002, XrefRangeStart = 261983, XrefRangeEnd = 262001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCatalogItem(VendorCatalogItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddCatalogItem_Public_Void_VendorCatalogItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe int GetCurrentVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentVersion_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorNPCCatalog GetVendorCatalogType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorCatalogType_Public_VendorNPCCatalog_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(VendorNPCCatalog*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<VendorCatalogItem> GetItemsInCatalog()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemsInCatalog_Public_Il2CppReferenceArray_1_VendorCatalogItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VendorCatalogItem>>(intPtr) : null;
		}

		public VendorCatalogData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_catalogs;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddVendorNPCCatalogData_Public_Static_VendorCatalogData_VendorNPCCatalog_VendorCatalogData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorCatalogData_Public_Static_VendorCatalogData_VendorNPCCatalog_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAllCatalogData_Public_Static_Void_0;

	public unsafe static Dictionary<VendorNPCCatalog, VendorCatalogData> catalogs
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catalogs, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<VendorNPCCatalog, VendorCatalogData>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catalogs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static VendorCatalogs()
	{
		Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "VendorCatalogs");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr);
		NativeFieldInfoPtr_catalogs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr, "catalogs");
		NativeMethodInfoPtr_AddVendorNPCCatalogData_Public_Static_VendorCatalogData_VendorNPCCatalog_VendorCatalogData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr, 100678398);
		NativeMethodInfoPtr_GetVendorCatalogData_Public_Static_VendorCatalogData_VendorNPCCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr, 100678399);
		NativeMethodInfoPtr_ClearAllCatalogData_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorCatalogs>.NativeClassPtr, 100678400);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 262014, RefRangeEnd = 262015, XrefRangeStart = 262002, XrefRangeEnd = 262014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static VendorCatalogData AddVendorNPCCatalogData(VendorNPCCatalog catalogType, VendorCatalogData catalog)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&catalogType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)catalog);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddVendorNPCCatalogData_Public_Static_VendorCatalogData_VendorNPCCatalog_VendorCatalogData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<VendorCatalogData>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 262023, RefRangeEnd = 262027, XrefRangeStart = 262015, XrefRangeEnd = 262023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static VendorCatalogData GetVendorCatalogData(VendorNPCCatalog catalogType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&catalogType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorCatalogData_Public_Static_VendorCatalogData_VendorNPCCatalog_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<VendorCatalogData>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262027, XrefRangeEnd = 262038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearAllCatalogData()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAllCatalogData_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public VendorCatalogs(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
