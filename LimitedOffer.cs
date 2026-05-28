using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public class LimitedOffer : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_type;

	private static readonly System.IntPtr NativeFieldInfoPtr_status;

	private static readonly System.IntPtr NativeFieldInfoPtr_reminderTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_endTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_enumToSerialization;

	private static readonly System.IntPtr NativeFieldInfoPtr_rotationIntervalHours;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterOfferHours;

	private static readonly System.IntPtr NativeFieldInfoPtr_rotatingOfferHours;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultOfferHours;

	private static readonly System.IntPtr NativeFieldInfoPtr_reminderTimesCategory1;

	private static readonly System.IntPtr NativeFieldInfoPtr_reminderTimesCategory2;

	private static readonly System.IntPtr NativeFieldInfoPtr_reminderTimesCategory3;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetKey_Private_Static_String_LimitedOfferDataKeys_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_LimitedOfferType_LimitedOfferStatus_DateTime_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetReminderTimes_Public_Static_Il2CppStructArray_1_Int32_LimitedOfferType_0;

	public unsafe LimitedOfferType type
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type);
			return *(LimitedOfferType*)num;
		}
		set
		{
			*(LimitedOfferType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type)) = limitedOfferType;
		}
	}

	public unsafe LimitedOfferStatus status
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_status);
			return *(LimitedOfferStatus*)num;
		}
		set
		{
			*(LimitedOfferStatus*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_status)) = limitedOfferStatus;
		}
	}

	public unsafe Il2CppSystem.DateTime reminderTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reminderTime);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reminderTime)) = dateTime;
		}
	}

	public unsafe Il2CppSystem.DateTime endTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTime);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTime)) = dateTime;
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

	public unsafe static int rotationIntervalHours
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_rotationIntervalHours, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_rotationIntervalHours, (void*)(&num));
		}
	}

	public unsafe static int starterOfferHours
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_starterOfferHours, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_starterOfferHours, (void*)(&num));
		}
	}

	public unsafe static int rotatingOfferHours
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_rotatingOfferHours, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_rotatingOfferHours, (void*)(&num));
		}
	}

	public unsafe static int defaultOfferHours
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultOfferHours, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultOfferHours, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> reminderTimesCategory1
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_reminderTimesCategory1, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_reminderTimesCategory1, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> reminderTimesCategory2
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_reminderTimesCategory2, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_reminderTimesCategory2, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> reminderTimesCategory3
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_reminderTimesCategory3, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_reminderTimesCategory3, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static LimitedOffer()
	{
		Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LimitedOffer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr);
		NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "type");
		NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "status");
		NativeFieldInfoPtr_reminderTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "reminderTime");
		NativeFieldInfoPtr_endTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "endTime");
		NativeFieldInfoPtr_enumToSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "enumToSerialization");
		NativeFieldInfoPtr_rotationIntervalHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "rotationIntervalHours");
		NativeFieldInfoPtr_starterOfferHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "starterOfferHours");
		NativeFieldInfoPtr_rotatingOfferHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "rotatingOfferHours");
		NativeFieldInfoPtr_defaultOfferHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "defaultOfferHours");
		NativeFieldInfoPtr_reminderTimesCategory1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "reminderTimesCategory1");
		NativeFieldInfoPtr_reminderTimesCategory2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "reminderTimesCategory2");
		NativeFieldInfoPtr_reminderTimesCategory3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, "reminderTimesCategory3");
		NativeMethodInfoPtr_GetKey_Private_Static_String_LimitedOfferDataKeys_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, 100669038);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, 100669039);
		NativeMethodInfoPtr__ctor_Public_Void_LimitedOfferType_LimitedOfferStatus_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, 100669040);
		NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, 100669041);
		NativeMethodInfoPtr_GetReminderTimes_Public_Static_Il2CppStructArray_1_Int32_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr, 100669042);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 79191, RefRangeEnd = 79199, XrefRangeStart = 79184, XrefRangeEnd = 79191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetKey(LimitedOfferDataKeys key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&key);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKey_Private_Static_String_LimitedOfferDataKeys_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 79204, RefRangeEnd = 79207, XrefRangeStart = 79199, XrefRangeEnd = 79204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LimitedOffer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 79207, XrefRangeEnd = 79208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LimitedOffer(LimitedOfferType t, LimitedOfferStatus s, Il2CppSystem.DateTime reminderTime, Il2CppSystem.DateTime endTime)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&t);
		*(LimitedOfferStatus**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &s;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &reminderTime;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &endTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_LimitedOfferType_LimitedOfferStatus_DateTime_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 79238, RefRangeEnd = 79240, XrefRangeStart = 79208, XrefRangeEnd = 79238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LimitedOffer(BSONObject bson)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LimitedOffer>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 79244, RefRangeEnd = 79245, XrefRangeStart = 79240, XrefRangeEnd = 79244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<int> GetReminderTimes(LimitedOfferType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetReminderTimes_Public_Static_Il2CppStructArray_1_Int32_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
	}

	public LimitedOffer(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
