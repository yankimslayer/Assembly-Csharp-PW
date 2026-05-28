using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class MiningPickaxeUpgrades : Il2CppSystem.Object
{
	public class MiningPickaxeUpgrade : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_upgradableBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredMiningIngredients;

		private static readonly System.IntPtr NativeFieldInfoPtr_gemsAmount;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_MiningIngredientTuple_0;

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

		public unsafe List<MiningGears.MiningIngredientTuple> requiredMiningIngredients
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredMiningIngredients);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<MiningGears.MiningIngredientTuple>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredMiningIngredients)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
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

		static MiningPickaxeUpgrade()
		{
			Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr, "MiningPickaxeUpgrade");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr);
			NativeFieldInfoPtr_upgradableBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, "upgradableBlockType");
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_requiredMiningIngredients = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, "requiredMiningIngredients");
			NativeFieldInfoPtr_gemsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, "gemsAmount");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, 100678152);
			NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, 100678153);
			NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_MiningIngredientTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, 100678154);
			NativeMethodInfoPtr_GetUpgradableItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, 100678155);
			NativeMethodInfoPtr_GetResultItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, 100678156);
			NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr, 100678157);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256727, XrefRangeEnd = 256733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MiningPickaxeUpgrade(World.BlockType upgradableBlockType, World.BlockType resultBlockType, int gemsAmount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningPickaxeUpgrade>.NativeClassPtr))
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
		[CachedScanResults(RefRangeStart = 256739, RefRangeEnd = 256740, XrefRangeStart = 256733, XrefRangeEnd = 256739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		public unsafe List<MiningGears.MiningIngredientTuple> GetRequiredIngredients()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_MiningIngredientTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<MiningGears.MiningIngredientTuple>>(intPtr) : null;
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

		public MiningPickaxeUpgrade(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_miningPickaxeUpgrades;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddMiningPickaxeUpgrade_Public_Static_MiningPickaxeUpgrade_BlockType_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMiningPickaxeUpgrade_Public_Static_MiningPickaxeUpgrade_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearMiningPickaxeUpgrades_Public_Static_Void_0;

	public unsafe static Dictionary<World.BlockType, MiningPickaxeUpgrade> miningPickaxeUpgrades
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningPickaxeUpgrades, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, MiningPickaxeUpgrade>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningPickaxeUpgrades, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static MiningPickaxeUpgrades()
	{
		Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningPickaxeUpgrades");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr);
		NativeFieldInfoPtr_miningPickaxeUpgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr, "miningPickaxeUpgrades");
		NativeMethodInfoPtr_AddMiningPickaxeUpgrade_Public_Static_MiningPickaxeUpgrade_BlockType_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr, 100678148);
		NativeMethodInfoPtr_GetMiningPickaxeUpgrade_Public_Static_MiningPickaxeUpgrade_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr, 100678149);
		NativeMethodInfoPtr_ClearMiningPickaxeUpgrades_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgrades>.NativeClassPtr, 100678150);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 256761, RefRangeEnd = 256762, XrefRangeStart = 256740, XrefRangeEnd = 256761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MiningPickaxeUpgrade AddMiningPickaxeUpgrade(World.BlockType upgradableBlockType, World.BlockType resultBlockType, int gemsAmount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&upgradableBlockType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddMiningPickaxeUpgrade_Public_Static_MiningPickaxeUpgrade_BlockType_BlockType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MiningPickaxeUpgrade>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 256770, RefRangeEnd = 256774, XrefRangeStart = 256762, XrefRangeEnd = 256770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MiningPickaxeUpgrade GetMiningPickaxeUpgrade(World.BlockType upgradableBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&upgradableBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMiningPickaxeUpgrade_Public_Static_MiningPickaxeUpgrade_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MiningPickaxeUpgrade>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256774, XrefRangeEnd = 256785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearMiningPickaxeUpgrades()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearMiningPickaxeUpgrades_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningPickaxeUpgrades(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
