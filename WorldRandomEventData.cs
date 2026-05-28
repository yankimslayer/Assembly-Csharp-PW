using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public class WorldRandomEventData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_eventType;

	private static readonly System.IntPtr NativeFieldInfoPtr_nextStartTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentlyRunning;

	private static readonly System.IntPtr NativeFieldInfoPtr_anyEventRunning;

	private static readonly System.IntPtr NativeFieldInfoPtr_enumToSerialization;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventType_Public_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsRunning_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRunning_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAnyWorldRandomEventRunning_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceAnyEventsRunningStatus_Public_Static_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAnyEventsRunningStatus_Public_Static_Boolean_List_1_WorldRandomEventData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetKey_Private_Static_String_WorldRandomEventDataKeys_0;

	public unsafe WorldRandomEventType eventType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventType);
			return *(WorldRandomEventType*)num;
		}
		set
		{
			*(WorldRandomEventType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventType)) = worldRandomEventType;
		}
	}

	public unsafe Il2CppSystem.DateTime nextStartTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextStartTime);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextStartTime)) = dateTime;
		}
	}

	public unsafe bool currentlyRunning
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentlyRunning);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentlyRunning)) = flag;
		}
	}

	public unsafe static bool anyEventRunning
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_anyEventRunning, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_anyEventRunning, (void*)(&flag));
		}
	}

	public unsafe static Dictionary<byte, string> enumToSerialization
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_enumToSerialization, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<byte, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_enumToSerialization, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static WorldRandomEventData()
	{
		Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldRandomEventData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr);
		NativeFieldInfoPtr_eventType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, "eventType");
		NativeFieldInfoPtr_nextStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, "nextStartTime");
		NativeFieldInfoPtr_currentlyRunning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, "currentlyRunning");
		NativeFieldInfoPtr_anyEventRunning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, "anyEventRunning");
		NativeFieldInfoPtr_enumToSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, "enumToSerialization");
		NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671664);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671665);
		NativeMethodInfoPtr_GetEventType_Public_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671666);
		NativeMethodInfoPtr_IsRunning_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671667);
		NativeMethodInfoPtr_SetRunning_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671668);
		NativeMethodInfoPtr_IsAnyWorldRandomEventRunning_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671669);
		NativeMethodInfoPtr_ForceAnyEventsRunningStatus_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671670);
		NativeMethodInfoPtr_UpdateAnyEventsRunningStatus_Public_Static_Boolean_List_1_WorldRandomEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671671);
		NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671672);
		NativeMethodInfoPtr_GetKey_Private_Static_String_WorldRandomEventDataKeys_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr, 100671673);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 103844, RefRangeEnd = 103845, XrefRangeStart = 103818, XrefRangeEnd = 103844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldRandomEventData(BSONObject bson)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103845, XrefRangeEnd = 103849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldRandomEventData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldRandomEventData>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldRandomEventType GetEventType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventType_Public_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(WorldRandomEventType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 21175, RefRangeEnd = 21178, XrefRangeStart = 21175, XrefRangeEnd = 21178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsRunning()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsRunning_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetRunning(bool running)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&running);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRunning_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103849, XrefRangeEnd = 103853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsAnyWorldRandomEventRunning()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAnyWorldRandomEventRunning_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103853, XrefRangeEnd = 103857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ForceAnyEventsRunningStatus(bool newStatus)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newStatus);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceAnyEventsRunningStatus_Public_Static_Void_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 103869, RefRangeEnd = 103871, XrefRangeStart = 103857, XrefRangeEnd = 103869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool UpdateAnyEventsRunningStatus(List<WorldRandomEventData> eventData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)eventData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAnyEventsRunningStatus_Public_Static_Boolean_List_1_WorldRandomEventData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 103890, RefRangeEnd = 103891, XrefRangeStart = 103871, XrefRangeEnd = 103890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 103920, RefRangeEnd = 103929, XrefRangeStart = 103891, XrefRangeEnd = 103920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetKey(WorldRandomEventDataKeys key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&key);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKey_Private_Static_String_WorldRandomEventDataKeys_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public WorldRandomEventData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
