using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class HalloweenTowerClientSpecialData : WorldClientSpecialData
{
	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeathCoordinate;

	private static readonly System.IntPtr NativeFieldInfoPtr_towerMaxY;

	private static readonly System.IntPtr NativeFieldInfoPtr_exitXPBonus;

	private static readonly System.IntPtr NativeFieldInfoPtr_giftBoxModuleData;

	private static readonly System.IntPtr NativeFieldInfoPtr_accessedBoxes;

	private static readonly System.IntPtr NativeFieldInfoPtr_finalBoxesAccessed;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitializeEventData_Public_Virtual_Void_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EventGiftBoxAccessed_Public_Virtual_Final_Void_Vector2i_CollectableData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EventPlayerDied_Public_Virtual_Final_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerCompletionPercentage_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCollectedGiftBoxes_Public_Il2CppReferenceArray_1_CollectableData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetExitXPBonus_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppSystem.Nullable<Vector2i> playerDeathCoordinate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeathCoordinate);
			return new Il2CppSystem.Nullable<Vector2i>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Nullable<Vector2i>>.NativeClassPtr, (System.IntPtr)num));
		}
		set
		{
			// IL cpblk instruction
			Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeathCoordinate), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)nullable)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Nullable<Vector2i>>.NativeClassPtr, ref *(uint*)null));
		}
	}

	public unsafe int towerMaxY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_towerMaxY);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_towerMaxY)) = num;
		}
	}

	public unsafe int exitXPBonus
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitXPBonus);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitXPBonus)) = num;
		}
	}

	public unsafe List<Vector2i> giftBoxModuleData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_giftBoxModuleData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_giftBoxModuleData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<CollectableData> accessedBoxes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_accessedBoxes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<CollectableData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_accessedBoxes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe int finalBoxesAccessed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_finalBoxesAccessed);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_finalBoxesAccessed)) = num;
		}
	}

	static HalloweenTowerClientSpecialData()
	{
		Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HalloweenTowerClientSpecialData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr);
		NativeFieldInfoPtr_playerDeathCoordinate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, "playerDeathCoordinate");
		NativeFieldInfoPtr_towerMaxY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, "towerMaxY");
		NativeFieldInfoPtr_exitXPBonus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, "exitXPBonus");
		NativeFieldInfoPtr_giftBoxModuleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, "giftBoxModuleData");
		NativeFieldInfoPtr_accessedBoxes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, "accessedBoxes");
		NativeFieldInfoPtr_finalBoxesAccessed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, "finalBoxesAccessed");
		NativeMethodInfoPtr_InitializeEventData_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675713);
		NativeMethodInfoPtr_EventGiftBoxAccessed_Public_Virtual_Final_Void_Vector2i_CollectableData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675714);
		NativeMethodInfoPtr_EventPlayerDied_Public_Virtual_Final_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675715);
		NativeMethodInfoPtr_GetPlayerCompletionPercentage_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675716);
		NativeMethodInfoPtr_GetCollectedGiftBoxes_Public_Il2CppReferenceArray_1_CollectableData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675717);
		NativeMethodInfoPtr_GetExitXPBonus_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675718);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr, 100675719);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186997, XrefRangeEnd = 187032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void InitializeEventData(Il2CppSystem.Object rawData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_InitializeEventData_Public_Virtual_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187032, XrefRangeEnd = 187057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void EventGiftBoxAccessed(Vector2i mapPoint, CollectableData items)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)items);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EventGiftBoxAccessed_Public_Virtual_Final_Void_Vector2i_CollectableData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187057, XrefRangeEnd = 187058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void EventPlayerDied(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EventPlayerDied_Public_Virtual_Final_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 187060, RefRangeEnd = 187063, XrefRangeStart = 187058, XrefRangeEnd = 187060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetPlayerCompletionPercentage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerCompletionPercentage_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187063, XrefRangeEnd = 187064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<CollectableData> GetCollectedGiftBoxes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCollectedGiftBoxes_Public_Il2CppReferenceArray_1_CollectableData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CollectableData>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe int GetExitXPBonus()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExitXPBonus_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HalloweenTowerClientSpecialData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HalloweenTowerClientSpecialData>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public HalloweenTowerClientSpecialData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
