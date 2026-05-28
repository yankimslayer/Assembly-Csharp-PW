using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class FamiliarFoodDatas : Il2CppSystem.Object
{
	public class FoodRequirementTuple : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_itemType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredAmount;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0;

		public unsafe PlayerData.InventoryKey itemType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemType);
				return *(PlayerData.InventoryKey*)num;
			}
			set
			{
				*(PlayerData.InventoryKey*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemType)) = inventoryKey;
			}
		}

		public unsafe int requiredAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredAmount)) = num;
			}
		}

		static FoodRequirementTuple()
		{
			Il2CppClassPointerStore<FoodRequirementTuple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, "FoodRequirementTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FoodRequirementTuple>.NativeClassPtr);
			NativeFieldInfoPtr_itemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FoodRequirementTuple>.NativeClassPtr, "itemType");
			NativeFieldInfoPtr_requiredAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FoodRequirementTuple>.NativeClassPtr, "requiredAmount");
			NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FoodRequirementTuple>.NativeClassPtr, 100677941);
		}

		[CallerCount(0)]
		public unsafe FoodRequirementTuple(PlayerData.InventoryKey itemType, int amount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FoodRequirementTuple>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&itemType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public FoodRequirementTuple(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class FamiliarFoodData : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_craftTimeInHours;

		private static readonly System.IntPtr NativeFieldInfoPtr_instantBuyPrice;

		private static readonly System.IntPtr NativeFieldInfoPtr_usesStock;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemRequirements;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_Int32_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredItem_Public_Void_InventoryKey_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UsesStockPrice_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFoodBlockType_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRequirements_Public_List_1_FoodRequirementTuple_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetInstantBuyPriceWithTimeAdded_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalTimeRequiredToCraftInHours_Public_Int32_0;

		public unsafe World.BlockType resultBlockType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_resultBlockType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_resultBlockType)) = blockType;
			}
		}

		public unsafe int craftTimeInHours
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_craftTimeInHours);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_craftTimeInHours)) = num;
			}
		}

		public unsafe int instantBuyPrice
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_instantBuyPrice);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_instantBuyPrice)) = num;
			}
		}

		public unsafe bool usesStock
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usesStock);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usesStock)) = flag;
			}
		}

		public unsafe List<FoodRequirementTuple> itemRequirements
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRequirements);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FoodRequirementTuple>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRequirements)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		static FamiliarFoodData()
		{
			Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, "FamiliarFoodData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr);
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_craftTimeInHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, "craftTimeInHours");
			NativeFieldInfoPtr_instantBuyPrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, "instantBuyPrice");
			NativeFieldInfoPtr_usesStock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, "usesStock");
			NativeFieldInfoPtr_itemRequirements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, "itemRequirements");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677942);
			NativeMethodInfoPtr_AddRequiredItem_Public_Void_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677943);
			NativeMethodInfoPtr_UsesStockPrice_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677944);
			NativeMethodInfoPtr_GetFoodBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677945);
			NativeMethodInfoPtr_GetItemRequirements_Public_List_1_FoodRequirementTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677946);
			NativeMethodInfoPtr_GetInstantBuyPriceWithTimeAdded_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677947);
			NativeMethodInfoPtr_GetTotalTimeRequiredToCraftInHours_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr, 100677948);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 253410, RefRangeEnd = 253412, XrefRangeStart = 253404, XrefRangeEnd = 253410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FamiliarFoodData(World.BlockType foodBlockType, int craftTimeInHours, int instantBuyPrice, bool usesStock)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FamiliarFoodData>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = (nint)(&foodBlockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &craftTimeInHours;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &instantBuyPrice;
			*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &usesStock;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 253420, RefRangeEnd = 253422, XrefRangeStart = 253412, XrefRangeEnd = 253420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRequiredItem(PlayerData.InventoryKey itemType, int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&itemType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRequiredItem_Public_Void_InventoryKey_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe bool UsesStockPrice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UsesStockPrice_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetFoodBlockType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFoodBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(732)]
		[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<FoodRequirementTuple> GetItemRequirements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRequirements_Public_List_1_FoodRequirementTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FoodRequirementTuple>>(intPtr) : null;
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 253433, RefRangeEnd = 253434, XrefRangeStart = 253422, XrefRangeEnd = 253433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInstantBuyPriceWithTimeAdded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInstantBuyPriceWithTimeAdded_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 2, RefRangeEnd = 3, XrefRangeStart = 2, XrefRangeEnd = 3, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTotalTimeRequiredToCraftInHours()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalTimeRequiredToCraftInHours_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public FamiliarFoodData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarFoods;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddFamiliarFoodData_Public_Static_FamiliarFoodData_BlockType_Int32_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarFoodData_Public_Static_FamiliarFoodData_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearFamiliarFoodDatas_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAllFamiliarFoodDatas_Public_Static_Dictionary_2_BlockType_FamiliarFoodData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0;

	public unsafe static Dictionary<World.BlockType, FamiliarFoodData> familiarFoods
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiarFoods, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, FamiliarFoodData>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiarFoods, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static FamiliarFoodDatas()
	{
		Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FamiliarFoodDatas");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr);
		NativeFieldInfoPtr_familiarFoods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, "familiarFoods");
		NativeMethodInfoPtr_AddFamiliarFoodData_Public_Static_FamiliarFoodData_BlockType_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, 100677935);
		NativeMethodInfoPtr_GetFamiliarFoodData_Public_Static_FamiliarFoodData_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, 100677936);
		NativeMethodInfoPtr_ClearFamiliarFoodDatas_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, 100677937);
		NativeMethodInfoPtr_GetAllFamiliarFoodDatas_Public_Static_Dictionary_2_BlockType_FamiliarFoodData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, 100677938);
		NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarFoodDatas>.NativeClassPtr, 100677939);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253450, RefRangeEnd = 253451, XrefRangeStart = 253434, XrefRangeEnd = 253450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FamiliarFoodData AddFamiliarFoodData(World.BlockType foodBlockType, int craftTimeInHours, int instantBuyPrice, bool usesStock = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&foodBlockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &craftTimeInHours;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &instantBuyPrice;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &usesStock;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddFamiliarFoodData_Public_Static_FamiliarFoodData_BlockType_Int32_Int32_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FamiliarFoodData>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 253459, RefRangeEnd = 253463, XrefRangeStart = 253451, XrefRangeEnd = 253459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FamiliarFoodData GetFamiliarFoodData(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarFoodData_Public_Static_FamiliarFoodData_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FamiliarFoodData>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253463, XrefRangeEnd = 253474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearFamiliarFoodDatas()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearFamiliarFoodDatas_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253474, XrefRangeEnd = 253478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<World.BlockType, FamiliarFoodData> GetAllFamiliarFoodDatas()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllFamiliarFoodDatas_Public_Static_Dictionary_2_BlockType_FamiliarFoodData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, FamiliarFoodData>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 253494, RefRangeEnd = 253498, XrefRangeStart = 253478, XrefRangeEnd = 253494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPriceForTimeReduction(long timeLeftInTicks)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&timeLeftInTicks);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public FamiliarFoodDatas(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
