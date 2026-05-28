using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class MiningGears : Il2CppSystem.Object
{
	public class MiningIngredientTuple : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredAmount;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0;

		public unsafe World.BlockType blockType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType)) = blockType;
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

		static MiningIngredientTuple()
		{
			Il2CppClassPointerStore<MiningIngredientTuple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, "MiningIngredientTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningIngredientTuple>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningIngredientTuple>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_requiredAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningIngredientTuple>.NativeClassPtr, "requiredAmount");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningIngredientTuple>.NativeClassPtr, 100678140);
		}

		[CallerCount(0)]
		public unsafe MiningIngredientTuple(World.BlockType blockType, int amount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningIngredientTuple>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public MiningIngredientTuple(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class MiningGear : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_title;

		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredMiningIngredients;

		private static readonly System.IntPtr NativeFieldInfoPtr_gemsAmount;

		private static readonly System.IntPtr NativeFieldInfoPtr_ftueSoldItemID;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_BlockType_Int32_FTUESoldItemID_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_MiningIngredientTuple_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetResultItem_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetGemsAmount_Public_Int32_PlayerData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetTitle_Public_String_0;

		public unsafe string title
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_title);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_title)), IL2CPP.ManagedStringToIl2Cpp(text));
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

		public unsafe List<MiningIngredientTuple> requiredMiningIngredients
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredMiningIngredients);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<MiningIngredientTuple>>(intPtr) : null;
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

		static MiningGear()
		{
			Il2CppClassPointerStore<MiningGear>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, "MiningGear");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningGear>.NativeClassPtr);
			NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, "title");
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_requiredMiningIngredients = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, "requiredMiningIngredients");
			NativeFieldInfoPtr_gemsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, "gemsAmount");
			NativeFieldInfoPtr_ftueSoldItemID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, "ftueSoldItemID");
			NativeMethodInfoPtr__ctor_Public_Void_String_BlockType_Int32_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678141);
			NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678142);
			NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_MiningIngredientTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678143);
			NativeMethodInfoPtr_GetResultItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678144);
			NativeMethodInfoPtr_GetGemsAmount_Public_Int32_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678145);
			NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678146);
			NativeMethodInfoPtr_GetTitle_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGear>.NativeClassPtr, 100678147);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256664, XrefRangeEnd = 256672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MiningGear(string title, World.BlockType resultBlockType, int gemsAmount, FTUESoldItemID ftueSoldItemID)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningGear>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
			*(FTUESoldItemID**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_BlockType_Int32_FTUESoldItemID_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 256678, RefRangeEnd = 256679, XrefRangeStart = 256672, XrefRangeEnd = 256678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		[CallerCount(732)]
		[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MiningIngredientTuple> GetRequiredIngredients()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_MiningIngredientTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<MiningIngredientTuple>>(intPtr) : null;
		}

		[CallerCount(0)]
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
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256679, XrefRangeEnd = 256680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetGemsAmount(PlayerData playerData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGemsAmount_Public_Int32_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 12, RefRangeEnd = 13, XrefRangeStart = 12, XrefRangeEnd = 13, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		public unsafe string GetTitle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTitle_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		public MiningGear(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_miningGears;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddMiningGear_Public_Static_MiningGear_String_BlockType_Int32_FTUESoldItemID_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMiningGear_Public_Static_MiningGear_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearMiningGears_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAllMiningGears_Public_Static_Dictionary_2_BlockType_MiningGear_0;

	public unsafe static Dictionary<World.BlockType, MiningGear> miningGears
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningGears, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, MiningGear>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningGears, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static MiningGears()
	{
		Il2CppClassPointerStore<MiningGears>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningGears");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningGears>.NativeClassPtr);
		NativeFieldInfoPtr_miningGears = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, "miningGears");
		NativeMethodInfoPtr_AddMiningGear_Public_Static_MiningGear_String_BlockType_Int32_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, 100678135);
		NativeMethodInfoPtr_GetMiningGear_Public_Static_MiningGear_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, 100678136);
		NativeMethodInfoPtr_ClearMiningGears_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, 100678137);
		NativeMethodInfoPtr_GetAllMiningGears_Public_Static_Dictionary_2_BlockType_MiningGear_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGears>.NativeClassPtr, 100678138);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 256703, RefRangeEnd = 256704, XrefRangeStart = 256680, XrefRangeEnd = 256703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MiningGear AddMiningGear(string title, World.BlockType resultBlockType, int gemsAmount, FTUESoldItemID ftueSoldItemID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
		*(FTUESoldItemID**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddMiningGear_Public_Static_MiningGear_String_BlockType_Int32_FTUESoldItemID_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MiningGear>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256704, XrefRangeEnd = 256712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MiningGear GetMiningGear(World.BlockType resultBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&resultBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMiningGear_Public_Static_MiningGear_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MiningGear>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256712, XrefRangeEnd = 256723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearMiningGears()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearMiningGears_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256723, XrefRangeEnd = 256727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<World.BlockType, MiningGear> GetAllMiningGears()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllMiningGears_Public_Static_Dictionary_2_BlockType_MiningGear_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, MiningGear>>(intPtr) : null;
	}

	public MiningGears(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
