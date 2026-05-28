using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class Blueprints : Il2CppSystem.Object
{
	public class ShardTuple : Il2CppSystem.Object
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

		static ShardTuple()
		{
			Il2CppClassPointerStore<ShardTuple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, "ShardTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShardTuple>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShardTuple>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_requiredAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShardTuple>.NativeClassPtr, "requiredAmount");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShardTuple>.NativeClassPtr, 100677805);
		}

		[CallerCount(0)]
		public unsafe ShardTuple(World.BlockType blockType, int amount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShardTuple>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public ShardTuple(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class Blueprint : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_resultBlockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_requiredShards;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRequiredShard_Public_Void_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBlueprintItem_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRequiredShards_Public_List_1_ShardTuple_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetResultItem_Public_BlockType_0;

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

		public unsafe List<ShardTuple> requiredShards
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredShards);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ShardTuple>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requiredShards)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		static Blueprint()
		{
			Il2CppClassPointerStore<Blueprint>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, "Blueprint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Blueprint>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_resultBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, "resultBlockType");
			NativeFieldInfoPtr_requiredShards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, "requiredShards");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, 100677806);
			NativeMethodInfoPtr_AddRequiredShard_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, 100677807);
			NativeMethodInfoPtr_GetBlueprintItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, 100677808);
			NativeMethodInfoPtr_GetRequiredShards_Public_List_1_ShardTuple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, 100677809);
			NativeMethodInfoPtr_GetResultItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprint>.NativeClassPtr, 100677810);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251374, XrefRangeEnd = 251380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Blueprint(World.BlockType blockType, World.BlockType resultBlockType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Blueprint>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 251388, RefRangeEnd = 251389, XrefRangeStart = 251380, XrefRangeEnd = 251388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRequiredShard(World.BlockType blockType, int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRequiredShard_Public_Void_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetBlueprintItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlueprintItem_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ShardTuple> GetRequiredShards()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRequiredShards_Public_List_1_ShardTuple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ShardTuple>>(intPtr) : null;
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

		public Blueprint(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_blueprints;

	private static readonly System.IntPtr NativeFieldInfoPtr_shardRarityClasses;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddBlueprint_Public_Static_Blueprint_BlockType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlueprint_Public_Static_Blueprint_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlueprintsBlockTypesByShard_Public_Static_List_1_BlockType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearBlueprints_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAllBlueprints_Public_Static_Dictionary_2_BlockType_Blueprint_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearShardRarityClasses_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddShardToRarityClass_Public_Static_Void_ShardRarity_BlockType_0;

	public unsafe static Dictionary<World.BlockType, Blueprint> blueprints
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blueprints, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, Blueprint>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blueprints, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<ShardRarity, List<World.BlockType>> shardRarityClasses
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_shardRarityClasses, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<ShardRarity, List<World.BlockType>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_shardRarityClasses, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static Blueprints()
	{
		Il2CppClassPointerStore<Blueprints>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Blueprints");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Blueprints>.NativeClassPtr);
		NativeFieldInfoPtr_blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, "blueprints");
		NativeFieldInfoPtr_shardRarityClasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, "shardRarityClasses");
		NativeMethodInfoPtr_AddBlueprint_Public_Static_Blueprint_BlockType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677797);
		NativeMethodInfoPtr_GetBlueprint_Public_Static_Blueprint_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677798);
		NativeMethodInfoPtr_GetBlueprintsBlockTypesByShard_Public_Static_List_1_BlockType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677799);
		NativeMethodInfoPtr_ClearBlueprints_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677800);
		NativeMethodInfoPtr_GetAllBlueprints_Public_Static_Dictionary_2_BlockType_Blueprint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677801);
		NativeMethodInfoPtr_ClearShardRarityClasses_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677802);
		NativeMethodInfoPtr_AddShardToRarityClass_Public_Static_Void_ShardRarity_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blueprints>.NativeClassPtr, 100677803);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251410, RefRangeEnd = 251411, XrefRangeStart = 251389, XrefRangeEnd = 251410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Blueprint AddBlueprint(World.BlockType blockType, World.BlockType resultBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &resultBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddBlueprint_Public_Static_Blueprint_BlockType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Blueprint>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251419, RefRangeEnd = 251422, XrefRangeStart = 251411, XrefRangeEnd = 251419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Blueprint GetBlueprint(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlueprint_Public_Static_Blueprint_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Blueprint>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251448, RefRangeEnd = 251449, XrefRangeStart = 251422, XrefRangeEnd = 251448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<World.BlockType> GetBlueprintsBlockTypesByShard(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlueprintsBlockTypesByShard_Public_Static_List_1_BlockType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251449, XrefRangeEnd = 251460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearBlueprints()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearBlueprints_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251460, XrefRangeEnd = 251464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<World.BlockType, Blueprint> GetAllBlueprints()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllBlueprints_Public_Static_Dictionary_2_BlockType_Blueprint_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, Blueprint>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251464, XrefRangeEnd = 251475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearShardRarityClasses()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearShardRarityClasses_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251503, RefRangeEnd = 251504, XrefRangeStart = 251475, XrefRangeEnd = 251503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddShardToRarityClass(ShardRarity rarityClass, World.BlockType shardBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&rarityClass);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &shardBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddShardToRarityClass_Public_Static_Void_ShardRarity_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public Blueprints(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
