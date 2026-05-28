using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class Familiars : Il2CppSystem.Object
{
	public class FamiliarData : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_familiarBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_evolvesInto;

		private static readonly System.IntPtr NativeFieldInfoPtr_evolveTimeInHours;

		private static readonly System.IntPtr NativeFieldInfoPtr_evolvePrice;

		private static readonly System.IntPtr NativeFieldInfoPtr_eatsType;

		private static readonly System.IntPtr NativeFieldInfoPtr_eatsPerLevel;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Il2CppStructArray_1_BlockType_Int32_Int32_BlockType_Il2CppStructArray_1_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarBlockType_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEatsType_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEatsAmountAtLevel_Public_Int32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEvolvePrice_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalEvolveTimeInHours_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CanBeEvolved_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEvolvesIntoAsInventoryKeys_Public_Il2CppStructArray_1_InventoryKey_0;

		public unsafe World.BlockType familiarBlockType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarBlockType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarBlockType)) = blockType;
			}
		}

		public unsafe Il2CppStructArray<World.BlockType> evolvesInto
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_evolvesInto);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_evolvesInto)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe int evolveTimeInHours
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_evolveTimeInHours);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_evolveTimeInHours)) = num;
			}
		}

		public unsafe int evolvePrice
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_evolvePrice);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_evolvePrice)) = num;
			}
		}

		public unsafe World.BlockType eatsType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eatsType);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eatsType)) = blockType;
			}
		}

		public unsafe Il2CppStructArray<int> eatsPerLevel
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eatsPerLevel);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eatsPerLevel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static FamiliarData()
		{
			Il2CppClassPointerStore<FamiliarData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Familiars>.NativeClassPtr, "FamiliarData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr);
			NativeFieldInfoPtr_familiarBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, "familiarBlockType");
			NativeFieldInfoPtr_evolvesInto = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, "evolvesInto");
			NativeFieldInfoPtr_evolveTimeInHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, "evolveTimeInHours");
			NativeFieldInfoPtr_evolvePrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, "evolvePrice");
			NativeFieldInfoPtr_eatsType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, "eatsType");
			NativeFieldInfoPtr_eatsPerLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, "eatsPerLevel");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Il2CppStructArray_1_BlockType_Int32_Int32_BlockType_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677954);
			NativeMethodInfoPtr_GetFamiliarBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677955);
			NativeMethodInfoPtr_GetEatsType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677956);
			NativeMethodInfoPtr_GetEatsAmountAtLevel_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677957);
			NativeMethodInfoPtr_GetEvolvePrice_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677958);
			NativeMethodInfoPtr_GetTotalEvolveTimeInHours_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677959);
			NativeMethodInfoPtr_CanBeEvolved_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677960);
			NativeMethodInfoPtr_GetEvolvesIntoAsInventoryKeys_Public_Il2CppStructArray_1_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr, 100677961);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 253506, RefRangeEnd = 253507, XrefRangeStart = 253498, XrefRangeEnd = 253506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FamiliarData(World.BlockType familiarBlockType, Il2CppStructArray<World.BlockType> evolvesInto, int evolveTimeInHours, int evolvePrice, World.BlockType eatsType, Il2CppStructArray<int> eatsPerLevel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FamiliarData>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[6];
			*ptr = (nint)(&familiarBlockType);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evolvesInto);
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &evolveTimeInHours;
			*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &evolvePrice;
			*(World.BlockType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &eatsType;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)eatsPerLevel);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Il2CppStructArray_1_BlockType_Int32_Int32_BlockType_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetFamiliarBlockType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 3, RefRangeEnd = 12, XrefRangeStart = 3, XrefRangeEnd = 12, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetEatsType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEatsType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetEatsAmountAtLevel(int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&level);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEatsAmountAtLevel_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetEvolvePrice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEvolvePrice_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetTotalEvolveTimeInHours()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalEvolveTimeInHours_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253507, XrefRangeEnd = 253508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanBeEvolved()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanBeEvolved_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 253524, RefRangeEnd = 253525, XrefRangeStart = 253508, XrefRangeEnd = 253524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<PlayerData.InventoryKey> GetEvolvesIntoAsInventoryKeys()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEvolvesIntoAsInventoryKeys_Public_Il2CppStructArray_1_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
		}

		public FamiliarData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_familiars;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddFamiliarData_Public_Static_FamiliarData_BlockType_Il2CppStructArray_1_BlockType_Int32_Int32_BlockType_Il2CppStructArray_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarData_Public_Static_FamiliarData_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAllFamiliarData_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0;

	public unsafe static Dictionary<World.BlockType, FamiliarData> familiars
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiars, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, FamiliarData>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiars, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static Familiars()
	{
		Il2CppClassPointerStore<Familiars>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Familiars");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Familiars>.NativeClassPtr);
		NativeFieldInfoPtr_familiars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Familiars>.NativeClassPtr, "familiars");
		NativeMethodInfoPtr_AddFamiliarData_Public_Static_FamiliarData_BlockType_Il2CppStructArray_1_BlockType_Int32_Int32_BlockType_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Familiars>.NativeClassPtr, 100677949);
		NativeMethodInfoPtr_GetFamiliarData_Public_Static_FamiliarData_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Familiars>.NativeClassPtr, 100677950);
		NativeMethodInfoPtr_ClearAllFamiliarData_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Familiars>.NativeClassPtr, 100677951);
		NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Familiars>.NativeClassPtr, 100677952);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253541, RefRangeEnd = 253542, XrefRangeStart = 253525, XrefRangeEnd = 253541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FamiliarData AddFamiliarData(World.BlockType familiarBlockType, Il2CppStructArray<World.BlockType> evolvesInto, int evolveTimeInHours, int evolvePrice, World.BlockType eatsType, Il2CppStructArray<int> eatsPerLevel)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&familiarBlockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evolvesInto);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &evolveTimeInHours;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &evolvePrice;
		*(World.BlockType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &eatsType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)eatsPerLevel);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddFamiliarData_Public_Static_FamiliarData_BlockType_Il2CppStructArray_1_BlockType_Int32_Int32_BlockType_Il2CppStructArray_1_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FamiliarData>(intPtr) : null;
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 253550, RefRangeEnd = 253562, XrefRangeStart = 253542, XrefRangeEnd = 253550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FamiliarData GetFamiliarData(World.BlockType familiarBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarData_Public_Static_FamiliarData_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<FamiliarData>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253562, XrefRangeEnd = 253573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearAllFamiliarData()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAllFamiliarData_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253589, RefRangeEnd = 253590, XrefRangeStart = 253573, XrefRangeEnd = 253589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPriceForTimeReduction(long timeLeftInTicks)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&timeLeftInTicks);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPriceForTimeReduction_Public_Static_Int32_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public Familiars(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
