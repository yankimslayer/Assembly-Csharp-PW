using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

public static class EnumTools : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_cachedBlockNames;

	private static readonly System.IntPtr NativeFieldInfoPtr_cachedCardNames;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOcsvResourceFolderPath_Public_Static_String_CSVType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidInfoNPCVisualTypeEnum_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidQuestNPCVisualTypeEnum_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidBlockTypeEnum_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidAIEnemyTypeEnum_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidVendorNPCVisualLookTypeEnum_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TurnBlockTypeStringToInt_Public_Static_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TurnAIEnemyTypeStringToInt_Public_Static_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeFromBSON_Public_Static_BlockType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreBlockTypeToBSON_Public_Static_Void_BlockType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreTutorialStateToBSON_Public_Static_Void_TutorialState_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreCameraZoomLevelToBSON_Public_Static_Void_CameraZoomLevel_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationNamesFromBSON_Public_Static_AnimationNames_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreAnimationNamesToBSON_Public_Static_Void_AnimationNames_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BSONContainsValidAnimationNames_Public_Static_Boolean_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationNamesFromBSON_Public_Static_FamiliarAnimationNames_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreFamiliarAnimationNamesToBSON_Public_Static_Void_FamiliarAnimationNames_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BSONContainsValidFamiliarAnimationNames_Public_Static_Boolean_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBackgroundTypeFromBSON_Public_Static_LayerBackgroundType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWeatherTypeFromBSON_Public_Static_WeatherType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLightingTypeFromBSON_Public_Static_LightingType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreBackgroundTypeToBSON_Public_Static_Void_LayerBackgroundType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreWeatherTypeToBSON_Public_Static_Void_WeatherType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreLightingTypeToBSON_Public_Static_Void_LightingType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGenderFromBSON_Public_Static_Gender_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreGenderToBSON_Public_Static_Void_Gender_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTopArmBlockTypeFromBSON_Public_Static_BlockType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StorePlayerToolTypeToBSON_Public_Static_Void_PlayerTool_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreInstructionEventToBSON_Public_Static_Void_InstructionEventsCompleted_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardNameEnumName_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockTypeNameEnumName_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_CollectableData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCollectionCardDataString_Public_Static_String_CollectionCardData_0;

	public unsafe static Il2CppStringArray cachedBlockNames
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cachedBlockNames, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cachedBlockNames, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray cachedCardNames
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cachedCardNames, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cachedCardNames, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static EnumTools()
	{
		Il2CppClassPointerStore<EnumTools>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "EnumTools");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumTools>.NativeClassPtr);
		NativeFieldInfoPtr_cachedBlockNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, "cachedBlockNames");
		NativeFieldInfoPtr_cachedCardNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, "cachedCardNames");
		NativeMethodInfoPtr_GetOcsvResourceFolderPath_Public_Static_String_CSVType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677899);
		NativeMethodInfoPtr_IsValidInfoNPCVisualTypeEnum_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677900);
		NativeMethodInfoPtr_IsValidQuestNPCVisualTypeEnum_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677901);
		NativeMethodInfoPtr_IsValidBlockTypeEnum_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677902);
		NativeMethodInfoPtr_IsValidAIEnemyTypeEnum_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677903);
		NativeMethodInfoPtr_IsValidVendorNPCVisualLookTypeEnum_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677904);
		NativeMethodInfoPtr_TurnBlockTypeStringToInt_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677905);
		NativeMethodInfoPtr_TurnAIEnemyTypeStringToInt_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677906);
		NativeMethodInfoPtr_GetBlockTypeFromBSON_Public_Static_BlockType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677907);
		NativeMethodInfoPtr_StoreBlockTypeToBSON_Public_Static_Void_BlockType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677908);
		NativeMethodInfoPtr_StoreTutorialStateToBSON_Public_Static_Void_TutorialState_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677909);
		NativeMethodInfoPtr_StoreCameraZoomLevelToBSON_Public_Static_Void_CameraZoomLevel_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677910);
		NativeMethodInfoPtr_GetAnimationNamesFromBSON_Public_Static_AnimationNames_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677911);
		NativeMethodInfoPtr_StoreAnimationNamesToBSON_Public_Static_Void_AnimationNames_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677912);
		NativeMethodInfoPtr_BSONContainsValidAnimationNames_Public_Static_Boolean_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677913);
		NativeMethodInfoPtr_GetFamiliarAnimationNamesFromBSON_Public_Static_FamiliarAnimationNames_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677914);
		NativeMethodInfoPtr_StoreFamiliarAnimationNamesToBSON_Public_Static_Void_FamiliarAnimationNames_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677915);
		NativeMethodInfoPtr_BSONContainsValidFamiliarAnimationNames_Public_Static_Boolean_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677916);
		NativeMethodInfoPtr_GetBackgroundTypeFromBSON_Public_Static_LayerBackgroundType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677917);
		NativeMethodInfoPtr_GetWeatherTypeFromBSON_Public_Static_WeatherType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677918);
		NativeMethodInfoPtr_GetLightingTypeFromBSON_Public_Static_LightingType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677919);
		NativeMethodInfoPtr_StoreBackgroundTypeToBSON_Public_Static_Void_LayerBackgroundType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677920);
		NativeMethodInfoPtr_StoreWeatherTypeToBSON_Public_Static_Void_WeatherType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677921);
		NativeMethodInfoPtr_StoreLightingTypeToBSON_Public_Static_Void_LightingType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677922);
		NativeMethodInfoPtr_GetGenderFromBSON_Public_Static_Gender_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677923);
		NativeMethodInfoPtr_StoreGenderToBSON_Public_Static_Void_Gender_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677924);
		NativeMethodInfoPtr_GetTopArmBlockTypeFromBSON_Public_Static_BlockType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677925);
		NativeMethodInfoPtr_StorePlayerToolTypeToBSON_Public_Static_Void_PlayerTool_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677926);
		NativeMethodInfoPtr_StoreInstructionEventToBSON_Public_Static_Void_InstructionEventsCompleted_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677927);
		NativeMethodInfoPtr_SetCardNameEnumName_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677928);
		NativeMethodInfoPtr_SetBlockTypeNameEnumName_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677929);
		NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677930);
		NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677931);
		NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_CollectableData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677932);
		NativeMethodInfoPtr_GetCollectionCardDataString_Public_Static_String_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumTools>.NativeClassPtr, 100677933);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 252998, XrefRangeEnd = 253006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetOcsvResourceFolderPath(CSVType csvType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&csvType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOcsvResourceFolderPath_Public_Static_String_CSVType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253014, RefRangeEnd = 253015, XrefRangeStart = 253006, XrefRangeEnd = 253014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsValidInfoNPCVisualTypeEnum(string infoNPCVisualTypeString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(infoNPCVisualTypeString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidInfoNPCVisualTypeEnum_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253023, RefRangeEnd = 253024, XrefRangeStart = 253015, XrefRangeEnd = 253023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsValidQuestNPCVisualTypeEnum(string questNPCVisualTypeString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(questNPCVisualTypeString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidQuestNPCVisualTypeEnum_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 253032, RefRangeEnd = 253037, XrefRangeStart = 253024, XrefRangeEnd = 253032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsValidBlockTypeEnum(string blockTypeString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockTypeString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidBlockTypeEnum_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253045, RefRangeEnd = 253046, XrefRangeStart = 253037, XrefRangeEnd = 253045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsValidAIEnemyTypeEnum(string aiTypeEnumString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(aiTypeEnumString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidAIEnemyTypeEnum_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253069, RefRangeEnd = 253070, XrefRangeStart = 253046, XrefRangeEnd = 253069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsValidVendorNPCVisualLookTypeEnum(string enumString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(enumString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidVendorNPCVisualLookTypeEnum_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 253083, RefRangeEnd = 253093, XrefRangeStart = 253070, XrefRangeEnd = 253083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int TurnBlockTypeStringToInt(string blockTypeString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockTypeString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TurnBlockTypeStringToInt_Public_Static_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253093, XrefRangeEnd = 253106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int TurnAIEnemyTypeStringToInt(string aiTypeString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(aiTypeString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TurnAIEnemyTypeStringToInt_Public_Static_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 253112, RefRangeEnd = 253118, XrefRangeStart = 253106, XrefRangeEnd = 253112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetBlockTypeFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeFromBSON_Public_Static_BlockType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 253126, RefRangeEnd = 253148, XrefRangeStart = 253118, XrefRangeEnd = 253126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreBlockTypeToBSON(World.BlockType bt, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&bt);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreBlockTypeToBSON_Public_Static_Void_BlockType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253148, XrefRangeEnd = 253156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreTutorialStateToBSON(PlayerData.TutorialState tutorialState, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&tutorialState);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreTutorialStateToBSON_Public_Static_Void_TutorialState_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253156, XrefRangeEnd = 253164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreCameraZoomLevelToBSON(CameraZoomLevel cameraZoomLevel, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cameraZoomLevel);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreCameraZoomLevelToBSON_Public_Static_Void_CameraZoomLevel_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 253170, RefRangeEnd = 253173, XrefRangeStart = 253164, XrefRangeEnd = 253170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AnimationNames GetAnimationNamesFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationNamesFromBSON_Public_Static_AnimationNames_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 253181, RefRangeEnd = 253187, XrefRangeStart = 253173, XrefRangeEnd = 253181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreAnimationNamesToBSON(AnimationNames animationNames, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&animationNames);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreAnimationNamesToBSON_Public_Static_Void_AnimationNames_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 253195, RefRangeEnd = 253198, XrefRangeStart = 253187, XrefRangeEnd = 253195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool BSONContainsValidAnimationNames(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BSONContainsValidAnimationNames_Public_Static_Boolean_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253198, XrefRangeEnd = 253204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FamiliarAnimationNames GetFamiliarAnimationNamesFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationNamesFromBSON_Public_Static_FamiliarAnimationNames_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FamiliarAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253204, XrefRangeEnd = 253212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreFamiliarAnimationNamesToBSON(FamiliarAnimationNames familiarAnimationNames, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarAnimationNames);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreFamiliarAnimationNamesToBSON_Public_Static_Void_FamiliarAnimationNames_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253212, XrefRangeEnd = 253220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool BSONContainsValidFamiliarAnimationNames(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BSONContainsValidFamiliarAnimationNames_Public_Static_Boolean_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253220, XrefRangeEnd = 253226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.LayerBackgroundType GetBackgroundTypeFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBackgroundTypeFromBSON_Public_Static_LayerBackgroundType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.LayerBackgroundType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253226, XrefRangeEnd = 253232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.WeatherType GetWeatherTypeFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWeatherTypeFromBSON_Public_Static_WeatherType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.WeatherType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253232, XrefRangeEnd = 253238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.LightingType GetLightingTypeFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLightingTypeFromBSON_Public_Static_LightingType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.LightingType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253238, XrefRangeEnd = 253246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreBackgroundTypeToBSON(World.LayerBackgroundType backgroundType, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&backgroundType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreBackgroundTypeToBSON_Public_Static_Void_LayerBackgroundType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253246, XrefRangeEnd = 253254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreWeatherTypeToBSON(World.WeatherType weatherType, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&weatherType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreWeatherTypeToBSON_Public_Static_Void_WeatherType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253254, XrefRangeEnd = 253262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreLightingTypeToBSON(World.LightingType lightingType, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&lightingType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreLightingTypeToBSON_Public_Static_Void_LightingType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253262, XrefRangeEnd = 253268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerData.Gender GetGenderFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGenderFromBSON_Public_Static_Gender_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.Gender*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 253276, RefRangeEnd = 253278, XrefRangeStart = 253268, XrefRangeEnd = 253276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreGenderToBSON(PlayerData.Gender gender, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&gender);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreGenderToBSON_Public_Static_Void_Gender_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 253284, RefRangeEnd = 253293, XrefRangeStart = 253278, XrefRangeEnd = 253284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetTopArmBlockTypeFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTopArmBlockTypeFromBSON_Public_Static_BlockType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 253301, RefRangeEnd = 253309, XrefRangeStart = 253293, XrefRangeEnd = 253301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StorePlayerToolTypeToBSON(PlayerTool pt, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&pt);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StorePlayerToolTypeToBSON_Public_Static_Void_PlayerTool_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253309, XrefRangeEnd = 253317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreInstructionEventToBSON(PlayerData.InstructionEventsCompleted instructionEvent, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&instructionEvent);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreInstructionEventToBSON_Public_Static_Void_InstructionEventsCompleted_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253317, XrefRangeEnd = 253326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardNameEnumName(int card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardNameEnumName_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253326, XrefRangeEnd = 253335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetBlockTypeNameEnumName(int blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockTypeNameEnumName_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253335, XrefRangeEnd = 253342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBlockTypeNameFromEnum(int blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253342, XrefRangeEnd = 253353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBlockTypeNameFromEnum(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 253357, RefRangeEnd = 253358, XrefRangeStart = 253353, XrefRangeEnd = 253357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBlockTypeNameFromEnum(CollectableData cd)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cd);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeNameFromEnum_Public_Static_String_CollectableData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 253385, RefRangeEnd = 253404, XrefRangeStart = 253358, XrefRangeEnd = 253385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCollectionCardDataString(CardConfigData.CollectionCardData cardData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCollectionCardDataString_Public_Static_String_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public EnumTools(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
