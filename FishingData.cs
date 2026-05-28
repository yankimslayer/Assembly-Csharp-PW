using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class FishingData : Il2CppSystem.Object
{
	public enum FishTypes
	{
		None,
		Herring,
		Kingfish,
		Butterflyfish,
		Goldfish,
		Carp,
		Halibut,
		SeaAngler,
		Tuna,
		Ingredient,
		Misc,
		DumbFish,
		AcidPuffer,
		Piranha,
		Crab
	}

	public enum FishSizes
	{
		None,
		Tiny,
		Small,
		Medium,
		Large,
		Huge
	}

	public enum FishingRodTypes
	{
		None,
		Bamboo,
		Fiberglass,
		CarbonFiber,
		Titanium
	}

	public enum FishingRodLevels
	{
		None,
		Basic,
		Fine,
		Flawless,
		Superior
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_fishTypesList;

	private static readonly System.IntPtr NativeFieldInfoPtr_ingredientTypesList;

	private static readonly System.IntPtr NativeFieldInfoPtr_miscItemsList;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFish_Public_Static_Boolean_FishTypes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishTypeByBlockType_Public_Static_FishTypes_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishSizeByBlockType_Public_Static_FishSizes_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingRodTypeByBlockType_Public_Static_FishingRodTypes_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingRodLevelByBlockType_Public_Static_FishingRodLevels_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishBlockTypeBySpeciesAndSize_Public_Static_BlockType_FishTypes_FishSizes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRodSliderMoveSpeedMultiplier_Public_Static_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRodSliderSizeMultiplier_Public_Static_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRodReelingSpeedMultiplier_Public_Static_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGearMinigameBonuses_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMinigameGearBonusForMoveSpeed_Public_Static_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMinigameGearBonusForPullStrength_Public_Static_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMinigameGearBonusForRunFrequency_Public_Static_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMinigameGearBonusForReelingSpeed_Public_Static_Single_BlockType_0;

	public unsafe static Il2CppStructArray<FishTypes> fishTypesList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishTypesList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<FishTypes>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishTypesList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> ingredientTypesList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ingredientTypesList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ingredientTypesList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> miscItemsList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miscItemsList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miscItemsList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static FishingData()
	{
		Il2CppClassPointerStore<FishingData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingData>.NativeClassPtr);
		NativeFieldInfoPtr_fishTypesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingData>.NativeClassPtr, "fishTypesList");
		NativeFieldInfoPtr_ingredientTypesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingData>.NativeClassPtr, "ingredientTypesList");
		NativeFieldInfoPtr_miscItemsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingData>.NativeClassPtr, "miscItemsList");
		NativeMethodInfoPtr_IsFish_Public_Static_Boolean_FishTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677962);
		NativeMethodInfoPtr_GetFishTypeByBlockType_Public_Static_FishTypes_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677963);
		NativeMethodInfoPtr_GetFishSizeByBlockType_Public_Static_FishSizes_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677964);
		NativeMethodInfoPtr_GetFishingRodTypeByBlockType_Public_Static_FishingRodTypes_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677965);
		NativeMethodInfoPtr_GetFishingRodLevelByBlockType_Public_Static_FishingRodLevels_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677966);
		NativeMethodInfoPtr_GetFishBlockTypeBySpeciesAndSize_Public_Static_BlockType_FishTypes_FishSizes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677967);
		NativeMethodInfoPtr_GetRodSliderMoveSpeedMultiplier_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677968);
		NativeMethodInfoPtr_GetRodSliderSizeMultiplier_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677969);
		NativeMethodInfoPtr_GetRodReelingSpeedMultiplier_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677970);
		NativeMethodInfoPtr_GetGearMinigameBonuses_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677971);
		NativeMethodInfoPtr_GetMinigameGearBonusForMoveSpeed_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677972);
		NativeMethodInfoPtr_GetMinigameGearBonusForPullStrength_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677973);
		NativeMethodInfoPtr_GetMinigameGearBonusForRunFrequency_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677974);
		NativeMethodInfoPtr_GetMinigameGearBonusForReelingSpeed_Public_Static_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingData>.NativeClassPtr, 100677975);
	}

	[CallerCount(0)]
	public unsafe static bool IsFish(FishTypes type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFish_Public_Static_Boolean_FishTypes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 253599, RefRangeEnd = 253615, XrefRangeStart = 253590, XrefRangeEnd = 253599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishTypes GetFishTypeByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishTypeByBlockType_Public_Static_FishTypes_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishTypes*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 253615, RefRangeEnd = 253620, XrefRangeStart = 253615, XrefRangeEnd = 253615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishSizes GetFishSizeByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishSizeByBlockType_Public_Static_FishSizes_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishSizes*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static FishingRodTypes GetFishingRodTypeByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingRodTypeByBlockType_Public_Static_FishingRodTypes_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingRodTypes*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 253620, RefRangeEnd = 253624, XrefRangeStart = 253620, XrefRangeEnd = 253620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingRodLevels GetFishingRodLevelByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingRodLevelByBlockType_Public_Static_FishingRodLevels_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingRodLevels*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 253624, RefRangeEnd = 253626, XrefRangeStart = 253624, XrefRangeEnd = 253624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetFishBlockTypeBySpeciesAndSize(FishTypes caughtFish, FishSizes size)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&caughtFish);
		*(FishSizes**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &size;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishBlockTypeBySpeciesAndSize_Public_Static_BlockType_FishTypes_FishSizes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 253626, RefRangeEnd = 253628, XrefRangeStart = 253626, XrefRangeEnd = 253626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetRodSliderMoveSpeedMultiplier(World.BlockType rod)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rod);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRodSliderMoveSpeedMultiplier_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 253632, RefRangeEnd = 253644, XrefRangeStart = 253628, XrefRangeEnd = 253632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetRodSliderSizeMultiplier(World.BlockType rod)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rod);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRodSliderSizeMultiplier_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetRodReelingSpeedMultiplier(World.BlockType rod)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rod);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRodReelingSpeedMultiplier_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253648, RefRangeEnd = 253649, XrefRangeStart = 253644, XrefRangeEnd = 253648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<float> GetGearMinigameBonuses(Il2CppStructArray<World.BlockType> gear)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gear);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGearMinigameBonuses_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe static float GetMinigameGearBonusForMoveSpeed(World.BlockType wearable)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wearable);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMinigameGearBonusForMoveSpeed_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetMinigameGearBonusForPullStrength(World.BlockType wearable)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wearable);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMinigameGearBonusForPullStrength_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetMinigameGearBonusForRunFrequency(World.BlockType wearable)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wearable);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMinigameGearBonusForRunFrequency_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetMinigameGearBonusForReelingSpeed(World.BlockType wearable)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wearable);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMinigameGearBonusForReelingSpeed_Public_Static_Single_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public FishingData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
