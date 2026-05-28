using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class FishingRodUpgrades : Il2CppSystem.Object
{
	public class FishingRodUpgrade : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_upgradableBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredFishingIngredients;

		private static readonly System.IntPtr NativeFieldInfoPtr_gemsAmount;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_FishingIngredientTuple_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetUpgradableItem_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetResultItem_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0;

		public unsafe World.BlockType upgradableBlockType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_upgradableBlockType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_upgradableBlockType)) = blockType;
			}
		}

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

		public unsafe List<FishingGears.FishingIngredientTuple> requiredFishingIngredients
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredFishingIngredients);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FishingGears.FishingIngredientTuple>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredFishingIngredients)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe int gemsAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemsAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemsAmount)) = num;
			}
		}

		static FishingRodUpgrade()
		{
			Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr, "FishingRodUpgrade");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr);
			NativeFieldInfoPtr_upgradableBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, "upgradableBlockType");
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_requiredFishingIngredients = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, "requiredFishingIngredients");
			NativeFieldInfoPtr_gemsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, "gemsAmount");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, 100677993);
			NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, 100677994);
			NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_FishingIngredientTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, 100677995);
			NativeMethodInfoPtr_GetUpgradableItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, 100677996);
			NativeMethodInfoPtr_GetResultItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, 100677997);
			NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr, 100677998);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253711, XrefRangeEnd = 253717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FishingRodUpgrade(World.BlockType upgradableBlockType, World.BlockType resultBlockType, int gemsAmount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingRodUpgrade>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&upgradableBlockType);
			*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 253723, RefRangeEnd = 253724, XrefRangeStart = 253717, XrefRangeEnd = 253723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRequiredIngredient(World.BlockType blockType, int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<FishingGears.FishingIngredientTuple> GetRequiredIngredients()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_FishingIngredientTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FishingGears.FishingIngredientTuple>>(intPtr) : null;
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetUpgradableItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetUpgradableItem_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 2, RefRangeEnd = 3, XrefRangeStart = 2, XrefRangeEnd = 3, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetResultItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetResultItem_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetGemsAmount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public FishingRodUpgrade(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingRodUpgrades;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddFishingRodUpgrade_Public_Static_FishingRodUpgrade_BlockType_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingRodUpgrade_Public_Static_FishingRodUpgrade_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearFishingRodUpgrades_Public_Static_Void_0;

	public unsafe static Dictionary<World.BlockType, FishingRodUpgrade> fishingRodUpgrades
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishingRodUpgrades, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, FishingRodUpgrade>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishingRodUpgrades, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static FishingRodUpgrades()
	{
		Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingRodUpgrades");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr);
		NativeFieldInfoPtr_fishingRodUpgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr, "fishingRodUpgrades");
		NativeMethodInfoPtr_AddFishingRodUpgrade_Public_Static_FishingRodUpgrade_BlockType_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr, 100677989);
		NativeMethodInfoPtr_GetFishingRodUpgrade_Public_Static_FishingRodUpgrade_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr, 100677990);
		NativeMethodInfoPtr_ClearFishingRodUpgrades_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgrades>.NativeClassPtr, 100677991);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253745, RefRangeEnd = 253746, XrefRangeStart = 253724, XrefRangeEnd = 253745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingRodUpgrade AddFishingRodUpgrade(World.BlockType upgradableBlockType, World.BlockType resultBlockType, int gemsAmount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&upgradableBlockType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddFishingRodUpgrade_Public_Static_FishingRodUpgrade_BlockType_BlockType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FishingRodUpgrade>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 253754, RefRangeEnd = 253758, XrefRangeStart = 253746, XrefRangeEnd = 253754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingRodUpgrade GetFishingRodUpgrade(World.BlockType upgradableBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&upgradableBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingRodUpgrade_Public_Static_FishingRodUpgrade_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FishingRodUpgrade>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253758, XrefRangeEnd = 253769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearFishingRodUpgrades()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearFishingRodUpgrades_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingRodUpgrades(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
