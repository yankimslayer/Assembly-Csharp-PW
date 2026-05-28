using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Kernys.Bson;

public class PortalCrypticData : WorldItemBase
{
	private static readonly IntPtr NativeFieldInfoPtr_targetWorldIDKey;

	private static readonly IntPtr NativeFieldInfoPtr_targetEntryPointIDKey;

	private static readonly IntPtr NativeFieldInfoPtr_nameKey;

	private static readonly IntPtr NativeFieldInfoPtr_entryPointIDKey;

	private static readonly IntPtr NativeFieldInfoPtr_isLockedKey;

	private static readonly IntPtr NativeFieldInfoPtr_isActivatedKey;

	private static readonly IntPtr NativeFieldInfoPtr_startTimeInTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_useCountKey;

	private static readonly IntPtr NativeFieldInfoPtr_timesActivatedKey;

	private static readonly IntPtr NativeFieldInfoPtr_targetWorldID;

	private static readonly IntPtr NativeFieldInfoPtr_targetEntryPointID;

	private static readonly IntPtr NativeFieldInfoPtr_name;

	private static readonly IntPtr NativeFieldInfoPtr_entryPointID;

	private static readonly IntPtr NativeFieldInfoPtr_isLocked;

	private static readonly IntPtr NativeFieldInfoPtr_isActivated;

	private static readonly IntPtr NativeFieldInfoPtr_startTimeInTicks;

	private static readonly IntPtr NativeFieldInfoPtr_useCount;

	private static readonly IntPtr NativeFieldInfoPtr_timesActivated;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetTargetWorldID_Public_Virtual_Final_New_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTargetWorldID_Public_Virtual_Final_New_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetTargetEntryPointID_Public_Virtual_Final_New_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTargetEntryPointID_Public_Virtual_Final_New_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetName_Public_Virtual_Final_New_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetEntryPointID_Public_Virtual_Final_New_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetEntryPointID_Public_Virtual_Final_New_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetIsLocked_Public_Virtual_Final_New_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetIsLocked_Public_Virtual_Final_New_Boolean_0;

	public unsafe static string targetWorldIDKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_targetWorldIDKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_targetWorldIDKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string targetEntryPointIDKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_targetEntryPointIDKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_targetEntryPointIDKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string nameKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nameKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nameKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string entryPointIDKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_entryPointIDKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_entryPointIDKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string isLockedKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isLockedKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isLockedKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string isActivatedKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isActivatedKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isActivatedKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string startTimeInTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_startTimeInTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_startTimeInTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string useCountKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_useCountKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_useCountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string timesActivatedKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_timesActivatedKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_timesActivatedKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string targetWorldID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetWorldID);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetWorldID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string targetEntryPointID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetEntryPointID);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetEntryPointID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string name
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string entryPointID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entryPointID);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entryPointID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe bool isLocked
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLocked);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLocked)) = flag;
		}
	}

	public unsafe bool isActivated
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isActivated);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isActivated)) = flag;
		}
	}

	public unsafe long startTimeInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTimeInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTimeInTicks)) = num;
		}
	}

	public unsafe int useCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useCount)) = num;
		}
	}

	public unsafe int timesActivated
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timesActivated);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timesActivated)) = num;
		}
	}

	static PortalCrypticData()
	{
		Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PortalCrypticData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr);
		NativeFieldInfoPtr_targetWorldIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "targetWorldIDKey");
		NativeFieldInfoPtr_targetEntryPointIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "targetEntryPointIDKey");
		NativeFieldInfoPtr_nameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "nameKey");
		NativeFieldInfoPtr_entryPointIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "entryPointIDKey");
		NativeFieldInfoPtr_isLockedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "isLockedKey");
		NativeFieldInfoPtr_isActivatedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "isActivatedKey");
		NativeFieldInfoPtr_startTimeInTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "startTimeInTicksKey");
		NativeFieldInfoPtr_useCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "useCountKey");
		NativeFieldInfoPtr_timesActivatedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "timesActivatedKey");
		NativeFieldInfoPtr_targetWorldID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "targetWorldID");
		NativeFieldInfoPtr_targetEntryPointID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "targetEntryPointID");
		NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "name");
		NativeFieldInfoPtr_entryPointID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "entryPointID");
		NativeFieldInfoPtr_isLocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "isLocked");
		NativeFieldInfoPtr_isActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "isActivated");
		NativeFieldInfoPtr_startTimeInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "startTimeInTicks");
		NativeFieldInfoPtr_useCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "useCount");
		NativeFieldInfoPtr_timesActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, "timesActivated");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670410);
		NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670411);
		NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670412);
		NativeMethodInfoPtr_SetTargetWorldID_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670413);
		NativeMethodInfoPtr_GetTargetWorldID_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670414);
		NativeMethodInfoPtr_SetTargetEntryPointID_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670415);
		NativeMethodInfoPtr_GetTargetEntryPointID_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670416);
		NativeMethodInfoPtr_SetName_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670417);
		NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670418);
		NativeMethodInfoPtr_SetEntryPointID_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670419);
		NativeMethodInfoPtr_GetEntryPointID_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670420);
		NativeMethodInfoPtr_SetIsLocked_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670421);
		NativeMethodInfoPtr_GetIsLocked_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr, 100670422);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 93415, XrefRangeEnd = 93424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PortalCrypticData(int itemId)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PortalCrypticData>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&itemId);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 93424, XrefRangeEnd = 93461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 93461, XrefRangeEnd = 93526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(127)]
	[CachedScanResults(RefRangeStart = 6228, RefRangeEnd = 6355, XrefRangeStart = 6228, XrefRangeEnd = 6355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetTargetWorldID(string newValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTargetWorldID_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual string GetTargetWorldID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTargetWorldID_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 68256, RefRangeEnd = 68278, XrefRangeStart = 68256, XrefRangeEnd = 68278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetTargetEntryPointID(string newValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTargetEntryPointID_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual string GetTargetEntryPointID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTargetEntryPointID_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 69136, RefRangeEnd = 69158, XrefRangeStart = 69136, XrefRangeEnd = 69158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetName(string newValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetName_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual string GetName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(42)]
	[CachedScanResults(RefRangeStart = 68278, RefRangeEnd = 68320, XrefRangeStart = 68278, XrefRangeEnd = 68320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetEntryPointID(string newValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEntryPointID_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual string GetEntryPointID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEntryPointID_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual void SetIsLocked(bool newValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&newValue);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsLocked_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 12485, RefRangeEnd = 12486, XrefRangeStart = 12485, XrefRangeEnd = 12486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool GetIsLocked()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsLocked_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PortalCrypticData(IntPtr pointer)
		: base(pointer)
	{
	}
}
