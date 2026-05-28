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

public class CardSeasonDataListData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_enumToSerialization;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_LeaderboardEntry_BSONObject_byref_Nullable_1_LeaderboardEntry_0;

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

	static CardSeasonDataListData()
	{
		Il2CppClassPointerStore<CardSeasonDataListData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardSeasonDataListData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardSeasonDataListData>.NativeClassPtr);
		NativeFieldInfoPtr_enumToSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonDataListData>.NativeClassPtr, "enumToSerialization");
		NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_LeaderboardEntry_BSONObject_byref_Nullable_1_LeaderboardEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonDataListData>.NativeClassPtr, 100677836);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251980, RefRangeEnd = 251981, XrefRangeStart = 251902, XrefRangeEnd = 251980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<CardCollectionUI.LeaderboardEntry> ParseRawValueArrayFromBSON(BSONObject message, out Il2CppSystem.Nullable<CardCollectionUI.LeaderboardEntry> ownEntry)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)message);
		byte* num = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		nint num2 = 0;
		*(nint**)num = &num2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_LeaderboardEntry_BSONObject_byref_Nullable_1_LeaderboardEntry_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		nint num3 = num2;
		ownEntry = ((num3 == 0) ? null : new Il2CppSystem.Nullable<CardCollectionUI.LeaderboardEntry>(num3));
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CardCollectionUI.LeaderboardEntry>>(intPtr) : null;
	}

	public CardSeasonDataListData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
