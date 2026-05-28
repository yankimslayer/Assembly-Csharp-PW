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

public class FishingRecordListData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_enumToSerialization;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_FishRecord_BSONObject_0;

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

	static FishingRecordListData()
	{
		Il2CppClassPointerStore<FishingRecordListData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingRecordListData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingRecordListData>.NativeClassPtr);
		NativeFieldInfoPtr_enumToSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingRecordListData>.NativeClassPtr, "enumToSerialization");
		NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_FishRecord_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRecordListData>.NativeClassPtr, 100668167);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 76163, RefRangeEnd = 76164, XrefRangeStart = 76062, XrefRangeEnd = 76163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<FishingTournamentUI.FishRecord> ParseRawValueArrayFromBSON(BSONObject message)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)message);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_FishRecord_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FishingTournamentUI.FishRecord>>(intPtr) : null;
	}

	public FishingRecordListData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
