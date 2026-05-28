using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class PotionDatas : Il2CppSystem.Object
{
	public class PotionRequirementTuple : Il2CppSystem.Object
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

		static PotionRequirementTuple()
		{
			Il2CppClassPointerStore<PotionRequirementTuple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, "PotionRequirementTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PotionRequirementTuple>.NativeClassPtr);
			NativeFieldInfoPtr_itemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionRequirementTuple>.NativeClassPtr, "itemType");
			NativeFieldInfoPtr_requiredAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionRequirementTuple>.NativeClassPtr, "requiredAmount");
			NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionRequirementTuple>.NativeClassPtr, 100678271);
		}

		[CallerCount(0)]
		public unsafe PotionRequirementTuple(PlayerData.InventoryKey itemType, int amount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PotionRequirementTuple>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&itemType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public PotionRequirementTuple(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class PotionData : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemRequirements;

		private static readonly System.IntPtr NativeFieldInfoPtr_craftTimeInHours;

		private static readonly System.IntPtr NativeFieldInfoPtr_buffDurationInSeconds;

		private static readonly System.IntPtr NativeFieldInfoPtr_isCraftable;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_Int32_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredItem_Public_Void_InventoryKey_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPotionBlockType_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRequirements_Public_List_1_PotionRequirementTuple_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalTimeRequiredToCraftInHours_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBuffType_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBuffDurationInSeconds_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsCraftable_Public_Boolean_0;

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

		public unsafe List<PotionRequirementTuple> itemRequirements
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRequirements);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<PotionRequirementTuple>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemRequirements)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe short craftTimeInHours
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_craftTimeInHours);
				return *(short*)num;
			}
			set
			{
				*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_craftTimeInHours)) = num;
			}
		}

		public unsafe short buffDurationInSeconds
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffDurationInSeconds);
				return *(short*)num;
			}
			set
			{
				*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buffDurationInSeconds)) = num;
			}
		}

		public unsafe bool isCraftable
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCraftable);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCraftable)) = flag;
			}
		}

		static PotionData()
		{
			Il2CppClassPointerStore<PotionData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, "PotionData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PotionData>.NativeClassPtr);
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionData>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_itemRequirements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionData>.NativeClassPtr, "itemRequirements");
			NativeFieldInfoPtr_craftTimeInHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionData>.NativeClassPtr, "craftTimeInHours");
			NativeFieldInfoPtr_buffDurationInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionData>.NativeClassPtr, "buffDurationInSeconds");
			NativeFieldInfoPtr_isCraftable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionData>.NativeClassPtr, "isCraftable");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678272);
			NativeMethodInfoPtr_AddRequiredItem_Public_Void_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678273);
			NativeMethodInfoPtr_GetPotionBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678274);
			NativeMethodInfoPtr_GetItemRequirements_Public_List_1_PotionRequirementTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678275);
			NativeMethodInfoPtr_GetTotalTimeRequiredToCraftInHours_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678276);
			NativeMethodInfoPtr_GetBuffType_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678277);
			NativeMethodInfoPtr_GetBuffDurationInSeconds_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678278);
			NativeMethodInfoPtr_IsCraftable_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionData>.NativeClassPtr, 100678279);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 259266, RefRangeEnd = 259268, XrefRangeStart = 259260, XrefRangeEnd = 259266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PotionData(World.BlockType potionBlockType, int craftTimeInHours, int buffDurationInSeconds, bool isCraftable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PotionData>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = (nint)(&potionBlockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &craftTimeInHours;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &buffDurationInSeconds;
			*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isCraftable;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 259276, RefRangeEnd = 259278, XrefRangeStart = 259268, XrefRangeEnd = 259276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetPotionBlockType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPotionBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<PotionRequirementTuple> GetItemRequirements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRequirements_Public_List_1_PotionRequirementTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<PotionRequirementTuple>>(intPtr) : null;
		}

		[CallerCount(0)]
		public unsafe int GetTotalTimeRequiredToCraftInHours()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalTimeRequiredToCraftInHours_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetBuffType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBuffType_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetBuffDurationInSeconds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBuffDurationInSeconds_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe bool IsCraftable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCraftable_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public PotionData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_potions;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddPotionData_Public_Static_PotionData_BlockType_Int32_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPotionData_Public_Static_PotionData_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearPotionDatas_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAllPotionDatas_Public_Static_Dictionary_2_BlockType_PotionData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0;

	public unsafe static Dictionary<World.BlockType, PotionData> potions
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potions, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, PotionData>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potions, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static PotionDatas()
	{
		Il2CppClassPointerStore<PotionDatas>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PotionDatas");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr);
		NativeFieldInfoPtr_potions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, "potions");
		NativeMethodInfoPtr_AddPotionData_Public_Static_PotionData_BlockType_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, 100678265);
		NativeMethodInfoPtr_GetPotionData_Public_Static_PotionData_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, 100678266);
		NativeMethodInfoPtr_ClearPotionDatas_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, 100678267);
		NativeMethodInfoPtr_GetAllPotionDatas_Public_Static_Dictionary_2_BlockType_PotionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, 100678268);
		NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionDatas>.NativeClassPtr, 100678269);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 259294, RefRangeEnd = 259295, XrefRangeStart = 259278, XrefRangeEnd = 259294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PotionData AddPotionData(World.BlockType potionBlockType, int craftTimeInHours, int buffDurationInSeconds, bool isCraftable)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&potionBlockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &craftTimeInHours;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &buffDurationInSeconds;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isCraftable;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddPotionData_Public_Static_PotionData_BlockType_Int32_Int32_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PotionData>(intPtr) : null;
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 259303, RefRangeEnd = 259316, XrefRangeStart = 259295, XrefRangeEnd = 259303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PotionData GetPotionData(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPotionData_Public_Static_PotionData_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PotionData>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259316, XrefRangeEnd = 259327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearPotionDatas()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearPotionDatas_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259327, XrefRangeEnd = 259331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<World.BlockType, PotionData> GetAllPotionDatas()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllPotionDatas_Public_Static_Dictionary_2_BlockType_PotionData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, PotionData>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 259347, RefRangeEnd = 259348, XrefRangeStart = 259331, XrefRangeEnd = 259347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPriceForTimeReduction(long timeLeftInTicks)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&timeLeftInTicks);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PotionDatas(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
