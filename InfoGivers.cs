using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class InfoGivers : Il2CppSystem.Object
{
	public class InfoGiver : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_versionNumber;

		private static readonly System.IntPtr NativeFieldInfoPtr_headerTextKey;

		private static readonly System.IntPtr NativeFieldInfoPtr_bodyTexts;

		private static readonly System.IntPtr NativeFieldInfoPtr_levelTooLowBodyTextKey;

		private static readonly System.IntPtr NativeFieldInfoPtr_startTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_endTime;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetVersionNumber_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_List_1_String_String_InfoType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ModifyBodyTextsByType_Private_Void_InfoType_0;

		public unsafe int versionNumber
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_versionNumber);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_versionNumber)) = num;
			}
		}

		public unsafe string headerTextKey
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerTextKey);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerTextKey)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe List<string> bodyTexts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTexts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTexts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe string levelTooLowBodyTextKey
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelTooLowBodyTextKey);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelTooLowBodyTextKey)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe Il2CppSystem.DateTime startTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTime)) = dateTime;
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

		static InfoGiver()
		{
			Il2CppClassPointerStore<InfoGiver>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, "InfoGiver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr);
			NativeFieldInfoPtr_versionNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, "versionNumber");
			NativeFieldInfoPtr_headerTextKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, "headerTextKey");
			NativeFieldInfoPtr_bodyTexts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, "bodyTexts");
			NativeFieldInfoPtr_levelTooLowBodyTextKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, "levelTooLowBodyTextKey");
			NativeFieldInfoPtr_startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, "startTime");
			NativeFieldInfoPtr_endTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, "endTime");
			NativeMethodInfoPtr_GetVersionNumber_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, 100678048);
			NativeMethodInfoPtr__ctor_Public_Void_Int32_String_List_1_String_String_InfoType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, 100678049);
			NativeMethodInfoPtr_ModifyBodyTextsByType_Private_Void_InfoType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr, 100678050);
		}

		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 254350, RefRangeEnd = 254358, XrefRangeStart = 254348, XrefRangeEnd = 254350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetVersionNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVersionNumber_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254376, RefRangeEnd = 254377, XrefRangeStart = 254358, XrefRangeEnd = 254376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InfoGiver(int version, string header, List<string> body, string levelTooLowBody, InfoType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InfoGiver>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[5];
			*ptr = (nint)(&version);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(header);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)body);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(levelTooLowBody);
			*(InfoType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &type;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_String_List_1_String_String_InfoType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254401, RefRangeEnd = 254402, XrefRangeStart = 254377, XrefRangeEnd = 254401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ModifyBodyTextsByType(InfoType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&type);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyBodyTextsByType_Private_Void_InfoType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public InfoGiver(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_infoGiverList;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearInfoGivers_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddInfoGiver_Public_Static_Void_InfoType_InfoGiver_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInfoGiver_Public_Static_InfoGiver_InfoType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInfoTypes_Public_Static_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInfoVisualTypes_Public_Static_List_1_String_0;

	public unsafe static Dictionary<InfoType, InfoGiver> infoGiverList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_infoGiverList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<InfoType, InfoGiver>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_infoGiverList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static InfoGivers()
	{
		Il2CppClassPointerStore<InfoGivers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InfoGivers");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr);
		NativeFieldInfoPtr_infoGiverList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, "infoGiverList");
		NativeMethodInfoPtr_ClearInfoGivers_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, 100678042);
		NativeMethodInfoPtr_AddInfoGiver_Public_Static_Void_InfoType_InfoGiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, 100678043);
		NativeMethodInfoPtr_GetInfoGiver_Public_Static_InfoGiver_InfoType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, 100678044);
		NativeMethodInfoPtr_GetInfoTypes_Public_Static_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, 100678045);
		NativeMethodInfoPtr_GetInfoVisualTypes_Public_Static_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoGivers>.NativeClassPtr, 100678046);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254402, XrefRangeEnd = 254410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearInfoGivers()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearInfoGivers_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254417, RefRangeEnd = 254418, XrefRangeStart = 254410, XrefRangeEnd = 254417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddInfoGiver(InfoType infoType, InfoGiver infoGiver)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&infoType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)infoGiver);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddInfoGiver_Public_Static_Void_InfoType_InfoGiver_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 254426, RefRangeEnd = 254441, XrefRangeStart = 254418, XrefRangeEnd = 254426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static InfoGiver GetInfoGiver(InfoType infoType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&infoType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInfoGiver_Public_Static_InfoGiver_InfoType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InfoGiver>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254441, XrefRangeEnd = 254455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<string> GetInfoTypes()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInfoTypes_Public_Static_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254455, XrefRangeEnd = 254469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<string> GetInfoVisualTypes()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInfoVisualTypes_Public_Static_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	public InfoGivers(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
