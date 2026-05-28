using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class FishingGears : Il2CppSystem.Object
{
	public class FishingIngredientTuple : Il2CppSystem.Object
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

		static FishingIngredientTuple()
		{
			Il2CppClassPointerStore<FishingIngredientTuple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, "FishingIngredientTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingIngredientTuple>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingIngredientTuple>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_requiredAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingIngredientTuple>.NativeClassPtr, "requiredAmount");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingIngredientTuple>.NativeClassPtr, 100677982);
		}

		[CallerCount(0)]
		public unsafe FishingIngredientTuple(World.BlockType blockType, int amount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingIngredientTuple>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public FishingIngredientTuple(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class FishingGear : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_title;

		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredFishingIngredients;

		private static readonly System.IntPtr NativeFieldInfoPtr_gemsAmount;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_FishingIngredientTuple_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetResultItem_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0;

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

		public unsafe List<FishingIngredientTuple> requiredFishingIngredients
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredFishingIngredients);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FishingIngredientTuple>>(intPtr) : null;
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

		static FishingGear()
		{
			Il2CppClassPointerStore<FishingGear>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, "FishingGear");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingGear>.NativeClassPtr);
			NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, "title");
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_requiredFishingIngredients = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, "requiredFishingIngredients");
			NativeFieldInfoPtr_gemsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, "gemsAmount");
			NativeMethodInfoPtr__ctor_Public_Void_String_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, 100677983);
			NativeMethodInfoPtr_AddRequiredIngredient_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, 100677984);
			NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_FishingIngredientTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, 100677985);
			NativeMethodInfoPtr_GetResultItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, 100677986);
			NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, 100677987);
			NativeMethodInfoPtr_GetTitle_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGear>.NativeClassPtr, 100677988);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253649, XrefRangeEnd = 253657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FishingGear(string title, World.BlockType resultBlockType, int gemsAmount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingGear>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 253663, RefRangeEnd = 253664, XrefRangeStart = 253657, XrefRangeEnd = 253663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		public unsafe List<FishingIngredientTuple> GetRequiredIngredients()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRequiredIngredients_Public_List_1_FishingIngredientTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FishingIngredientTuple>>(intPtr) : null;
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

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 3, RefRangeEnd = 12, XrefRangeStart = 3, XrefRangeEnd = 12, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetGemsAmount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGemsAmount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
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

		public FishingGear(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingGears;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddFishingGear_Public_Static_FishingGear_String_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingGear_Public_Static_FishingGear_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearFishingGears_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAllFishingGears_Public_Static_Dictionary_2_BlockType_FishingGear_0;

	public unsafe static Dictionary<World.BlockType, FishingGear> fishingGears
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishingGears, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, FishingGear>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishingGears, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static FishingGears()
	{
		Il2CppClassPointerStore<FishingGears>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingGears");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingGears>.NativeClassPtr);
		NativeFieldInfoPtr_fishingGears = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, "fishingGears");
		NativeMethodInfoPtr_AddFishingGear_Public_Static_FishingGear_String_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, 100677977);
		NativeMethodInfoPtr_GetFishingGear_Public_Static_FishingGear_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, 100677978);
		NativeMethodInfoPtr_ClearFishingGears_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, 100677979);
		NativeMethodInfoPtr_GetAllFishingGears_Public_Static_Dictionary_2_BlockType_FishingGear_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGears>.NativeClassPtr, 100677980);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253687, RefRangeEnd = 253688, XrefRangeStart = 253664, XrefRangeEnd = 253687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingGear AddFishingGear(string title, World.BlockType resultBlockType, int gemsAmount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemsAmount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddFishingGear_Public_Static_FishingGear_String_BlockType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FishingGear>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253688, XrefRangeEnd = 253696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingGear GetFishingGear(World.BlockType resultBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&resultBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingGear_Public_Static_FishingGear_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FishingGear>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253696, XrefRangeEnd = 253707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearFishingGears()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearFishingGears_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253707, XrefRangeEnd = 253711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<World.BlockType, FishingGear> GetAllFishingGears()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllFishingGears_Public_Static_Dictionary_2_BlockType_FishingGear_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, FishingGear>>(intPtr) : null;
	}

	public FishingGears(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
