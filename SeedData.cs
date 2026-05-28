using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

public class SeedData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

	private static readonly System.IntPtr NativeFieldInfoPtr_growthEndTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_growthDurationInSeconds;

	private static readonly System.IntPtr NativeFieldInfoPtr_isAlreadyCrossBred;

	private static readonly System.IntPtr NativeFieldInfoPtr_position;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestSeeds;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestBlocks;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestGems;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestExtraBlocks;

	private static readonly System.IntPtr NativeFieldInfoPtr_growthDurationKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_growthEndTimeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_crossBredKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestSeedsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestBlocksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestGemsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_harvestExtraBlocksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_growthTimeInSecondsForZeroOrLessComplexity;

	private static readonly System.IntPtr NativeFieldInfoPtr_minGrowthTimeInSeconds;

	private static readonly System.IntPtr NativeFieldInfoPtr_maxGrowthTimeInSeconds;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Vector2i_DateTime_Int32_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastPossibleCrossbreedTime_Public_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReduceGrowthTime_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CalculateGrowthTimeInSeconds_Public_Static_Int32_Int32_0;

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

	public unsafe Il2CppSystem.DateTime growthEndTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_growthEndTime);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_growthEndTime)) = dateTime;
		}
	}

	public unsafe int growthDurationInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_growthDurationInSeconds);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_growthDurationInSeconds)) = num;
		}
	}

	public unsafe bool isAlreadyCrossBred
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAlreadyCrossBred);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAlreadyCrossBred)) = flag;
		}
	}

	public unsafe Vector2i position
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_position);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_position)) = vector2i;
		}
	}

	public unsafe short harvestSeeds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestSeeds);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestSeeds)) = num;
		}
	}

	public unsafe short harvestBlocks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestBlocks);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestBlocks)) = num;
		}
	}

	public unsafe short harvestGems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestGems);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestGems)) = num;
		}
	}

	public unsafe short harvestExtraBlocks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestExtraBlocks);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_harvestExtraBlocks)) = num;
		}
	}

	public unsafe static string growthDurationKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_growthDurationKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_growthDurationKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string growthEndTimeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_growthEndTimeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_growthEndTimeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string crossBredKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_crossBredKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_crossBredKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string harvestSeedsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_harvestSeedsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_harvestSeedsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string harvestBlocksKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_harvestBlocksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_harvestBlocksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string harvestGemsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_harvestGemsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_harvestGemsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string harvestExtraBlocksKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_harvestExtraBlocksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_harvestExtraBlocksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static int growthTimeInSecondsForZeroOrLessComplexity
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_growthTimeInSecondsForZeroOrLessComplexity, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_growthTimeInSecondsForZeroOrLessComplexity, (void*)(&num));
		}
	}

	public unsafe static int minGrowthTimeInSeconds
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minGrowthTimeInSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minGrowthTimeInSeconds, (void*)(&num));
		}
	}

	public unsafe static int maxGrowthTimeInSeconds
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxGrowthTimeInSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxGrowthTimeInSeconds, (void*)(&num));
		}
	}

	static SeedData()
	{
		Il2CppClassPointerStore<SeedData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SeedData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SeedData>.NativeClassPtr);
		NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "blockType");
		NativeFieldInfoPtr_growthEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "growthEndTime");
		NativeFieldInfoPtr_growthDurationInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "growthDurationInSeconds");
		NativeFieldInfoPtr_isAlreadyCrossBred = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "isAlreadyCrossBred");
		NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "position");
		NativeFieldInfoPtr_harvestSeeds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestSeeds");
		NativeFieldInfoPtr_harvestBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestBlocks");
		NativeFieldInfoPtr_harvestGems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestGems");
		NativeFieldInfoPtr_harvestExtraBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestExtraBlocks");
		NativeFieldInfoPtr_growthDurationKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "growthDurationKey");
		NativeFieldInfoPtr_growthEndTimeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "growthEndTimeKey");
		NativeFieldInfoPtr_crossBredKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "crossBredKey");
		NativeFieldInfoPtr_harvestSeedsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestSeedsKey");
		NativeFieldInfoPtr_harvestBlocksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestBlocksKey");
		NativeFieldInfoPtr_harvestGemsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestGemsKey");
		NativeFieldInfoPtr_harvestExtraBlocksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "harvestExtraBlocksKey");
		NativeFieldInfoPtr_growthTimeInSecondsForZeroOrLessComplexity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "growthTimeInSecondsForZeroOrLessComplexity");
		NativeFieldInfoPtr_minGrowthTimeInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "minGrowthTimeInSeconds");
		NativeFieldInfoPtr_maxGrowthTimeInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeedData>.NativeClassPtr, "maxGrowthTimeInSeconds");
		NativeMethodInfoPtr__ctor_Public_Void_BlockType_Vector2i_DateTime_Int32_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670707);
		NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670708);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670709);
		NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670710);
		NativeMethodInfoPtr_GetLastPossibleCrossbreedTime_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670711);
		NativeMethodInfoPtr_ReduceGrowthTime_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670712);
		NativeMethodInfoPtr_CalculateGrowthTimeInSeconds_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeedData>.NativeClassPtr, 100670713);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 95082, RefRangeEnd = 95083, XrefRangeStart = 95044, XrefRangeEnd = 95082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData(World.BlockType bt, Vector2i pos, Il2CppSystem.DateTime currentTime, int growthDurationSeconds, float blockExtraDropMultiplier, bool isMixed = false)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SeedData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&bt);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &pos;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &currentTime;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &growthDurationSeconds;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockExtraDropMultiplier;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &isMixed;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Vector2i_DateTime_Int32_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 95115, RefRangeEnd = 95117, XrefRangeStart = 95083, XrefRangeEnd = 95115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData(BSONObject bson)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SeedData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SeedData>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 95166, RefRangeEnd = 95167, XrefRangeStart = 95117, XrefRangeEnd = 95166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 95172, RefRangeEnd = 95176, XrefRangeStart = 95167, XrefRangeEnd = 95172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppSystem.DateTime GetLastPossibleCrossbreedTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastPossibleCrossbreedTime_Public_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95176, XrefRangeEnd = 95195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReduceGrowthTime(int seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&seconds);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReduceGrowthTime_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 95210, RefRangeEnd = 95212, XrefRangeStart = 95195, XrefRangeEnd = 95210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int CalculateGrowthTimeInSeconds(int blockComplexity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockComplexity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CalculateGrowthTimeInSeconds_Public_Static_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public SeedData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
