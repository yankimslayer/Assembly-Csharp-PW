using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class Seeds : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_crossBreedings;

	private static readonly System.IntPtr NativeFieldInfoPtr_crossBreedResults;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempHolder;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetFirstCrossBreedingPart_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddCrossBreeding_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCrossBreedsInto_Public_Static_List_1_BlockType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCrossBreedingResult_Public_Static_BlockType_BlockTuple_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateSeedData_Public_Static_SeedData_BlockType_Vector2i_DateTime_Single_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTuple_Public_Static_BlockTuple_BlockType_0;

	public unsafe static Dictionary<BlockTuple, World.BlockType> crossBreedings
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_crossBreedings, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<BlockTuple, World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_crossBreedings, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<World.BlockType, List<World.BlockType>> crossBreedResults
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_crossBreedResults, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, List<World.BlockType>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_crossBreedResults, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static World.BlockType tempHolder
	{
		get
		{
			Unsafe.SkipInit(out World.BlockType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempHolder, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempHolder, (void*)(&blockType));
		}
	}

	static Seeds()
	{
		Il2CppClassPointerStore<Seeds>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Seeds");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Seeds>.NativeClassPtr);
		NativeFieldInfoPtr_crossBreedings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Seeds>.NativeClassPtr, "crossBreedings");
		NativeFieldInfoPtr_crossBreedResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Seeds>.NativeClassPtr, "crossBreedResults");
		NativeFieldInfoPtr_tempHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Seeds>.NativeClassPtr, "tempHolder");
		NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674375);
		NativeMethodInfoPtr_SetFirstCrossBreedingPart_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674376);
		NativeMethodInfoPtr_AddCrossBreeding_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674377);
		NativeMethodInfoPtr_GetCrossBreedsInto_Public_Static_List_1_BlockType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674378);
		NativeMethodInfoPtr_GetCrossBreedingResult_Public_Static_BlockType_BlockTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674379);
		NativeMethodInfoPtr_GenerateSeedData_Public_Static_SeedData_BlockType_Vector2i_DateTime_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674380);
		NativeMethodInfoPtr_GetBlockTuple_Public_Static_BlockTuple_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Seeds>.NativeClassPtr, 100674381);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151866, XrefRangeEnd = 151886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151886, XrefRangeEnd = 151891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetFirstCrossBreedingPart(string firstPart, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(firstPart);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetFirstCrossBreedingPart_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151891, XrefRangeEnd = 151963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddCrossBreeding(string secondPart, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(secondPart);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddCrossBreeding_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 151977, RefRangeEnd = 151979, XrefRangeStart = 151963, XrefRangeEnd = 151977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<World.BlockType> GetCrossBreedsInto(World.BlockType block)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&block);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCrossBreedsInto_Public_Static_List_1_BlockType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151994, RefRangeEnd = 151998, XrefRangeStart = 151979, XrefRangeEnd = 151994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetCrossBreedingResult(BlockTuple query)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)query);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCrossBreedingResult_Public_Static_BlockType_BlockTuple_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152014, RefRangeEnd = 152016, XrefRangeStart = 151998, XrefRangeEnd = 152014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SeedData GenerateSeedData(World.BlockType typeOfSeed, Vector2i pos, Il2CppSystem.DateTime currentTime, float blockExtraDropMultiplier, float treeGrowthTimeMultiplier, bool isMixed = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&typeOfSeed);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &pos;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &currentTime;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockExtraDropMultiplier;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeGrowthTimeMultiplier;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &isMixed;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateSeedData_Public_Static_SeedData_BlockType_Vector2i_DateTime_Single_Single_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeedData>(intPtr) : null;
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 152027, RefRangeEnd = 152036, XrefRangeStart = 152016, XrefRangeEnd = 152027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BlockTuple GetBlockTuple(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTuple_Public_Static_BlockTuple_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BlockTuple>(intPtr) : null;
	}

	public Seeds(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
