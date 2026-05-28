using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class WearableHotSpotsValidity : Il2CppSystem.Object
{
	public class WearableHotSpots : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_hotSpots;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0;

		public unsafe Il2CppStructArray<int> hotSpots
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hotSpots);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hotSpots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static WearableHotSpots()
		{
			Il2CppClassPointerStore<WearableHotSpots>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, "WearableHotSpots");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WearableHotSpots>.NativeClassPtr);
			NativeFieldInfoPtr_hotSpots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WearableHotSpots>.NativeClassPtr, "hotSpots");
			NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpots>.NativeClassPtr, 100674584);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155722, XrefRangeEnd = 155726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WearableHotSpots(Il2CppStructArray<int> newHotSpots)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WearableHotSpots>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newHotSpots);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public WearableHotSpots(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_wearableHotSpots;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWearableContainHotSpot_Public_Static_Boolean_BlockType_Int32_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWearableContainHotSpot_Public_Static_Boolean_Int32_Int32_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanBlockTypeBeNoneInHotSpot_Public_Static_Boolean_BlockType_AnimationHotSpots_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanBlockTypeBeNoneInHotSpot_Public_Static_Boolean_Int32_Int32_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWearableInAllWantedHotSpots_Public_Static_Boolean_BlockType_Il2CppStructArray_1_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWearableInAllWantedHotSpots_Public_Static_Boolean_Int32_Il2CppStructArray_1_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWearableHotSpots_Public_Static_Il2CppStructArray_1_Int32_BlockType_0;

	public unsafe static Il2CppReferenceArray<WearableHotSpots> wearableHotSpots
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_wearableHotSpots, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WearableHotSpots>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_wearableHotSpots, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static WearableHotSpotsValidity()
	{
		Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WearableHotSpotsValidity");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr);
		NativeFieldInfoPtr_wearableHotSpots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, "wearableHotSpots");
		NativeMethodInfoPtr_DoesWearableContainHotSpot_Public_Static_Boolean_BlockType_Int32_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674576);
		NativeMethodInfoPtr_DoesWearableContainHotSpot_Public_Static_Boolean_Int32_Int32_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674577);
		NativeMethodInfoPtr_CanBlockTypeBeNoneInHotSpot_Public_Static_Boolean_BlockType_AnimationHotSpots_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674578);
		NativeMethodInfoPtr_CanBlockTypeBeNoneInHotSpot_Public_Static_Boolean_Int32_Int32_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674579);
		NativeMethodInfoPtr_IsWearableInAllWantedHotSpots_Public_Static_Boolean_BlockType_Il2CppStructArray_1_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674580);
		NativeMethodInfoPtr_IsWearableInAllWantedHotSpots_Public_Static_Boolean_Int32_Il2CppStructArray_1_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674581);
		NativeMethodInfoPtr_GetWearableHotSpots_Public_Static_Il2CppStructArray_1_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WearableHotSpotsValidity>.NativeClassPtr, 100674582);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155726, XrefRangeEnd = 155730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesWearableContainHotSpot(World.BlockType wearableBlockType, int hotSpotIndex, PlayerData.Gender gender)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&wearableBlockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &hotSpotIndex;
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gender;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWearableContainHotSpot_Public_Static_Boolean_BlockType_Int32_Gender_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 155745, RefRangeEnd = 155747, XrefRangeStart = 155730, XrefRangeEnd = 155745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesWearableContainHotSpot(int wearableBlockTypeIndex, int hotSpotIndex, PlayerData.Gender gender)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&wearableBlockTypeIndex);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &hotSpotIndex;
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gender;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWearableContainHotSpot_Public_Static_Boolean_Int32_Int32_Gender_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool CanBlockTypeBeNoneInHotSpot(World.BlockType wearableBlockType, AnimationHotSpots animationHotSpot, PlayerData.Gender gender)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&wearableBlockType);
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationHotSpot;
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gender;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanBlockTypeBeNoneInHotSpot_Public_Static_Boolean_BlockType_AnimationHotSpots_Gender_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155747, XrefRangeEnd = 155750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanBlockTypeBeNoneInHotSpot(int wearableBlockTypeIndex, int hotSpotIndex, PlayerData.Gender gender)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&wearableBlockTypeIndex);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &hotSpotIndex;
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &gender;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanBlockTypeBeNoneInHotSpot_Public_Static_Boolean_Int32_Int32_Gender_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155754, RefRangeEnd = 155755, XrefRangeStart = 155750, XrefRangeEnd = 155754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsWearableInAllWantedHotSpots(World.BlockType wearableBlockType, Il2CppStructArray<World.BlockType> hotSpots)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&wearableBlockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hotSpots);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWearableInAllWantedHotSpots_Public_Static_Boolean_BlockType_Il2CppStructArray_1_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155773, RefRangeEnd = 155774, XrefRangeStart = 155755, XrefRangeEnd = 155773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsWearableInAllWantedHotSpots(int wearableBlockTypeIndex, Il2CppStructArray<World.BlockType> hotSpots)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&wearableBlockTypeIndex);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hotSpots);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWearableInAllWantedHotSpots_Public_Static_Boolean_Int32_Il2CppStructArray_1_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155774, XrefRangeEnd = 155783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<int> GetWearableHotSpots(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWearableHotSpots_Public_Static_Il2CppStructArray_1_Int32_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
	}

	public WearableHotSpotsValidity(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
