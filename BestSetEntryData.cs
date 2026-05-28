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

public class BestSetEntryData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_gender;

	private static readonly System.IntPtr NativeFieldInfoPtr_skinTone;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyExpression;

	private static readonly System.IntPtr NativeFieldInfoPtr_faceExpression;

	private static readonly System.IntPtr NativeFieldInfoPtr_wornItems;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemData;

	private static readonly System.IntPtr NativeFieldInfoPtr_name;

	private static readonly System.IntPtr NativeFieldInfoPtr_id;

	private static readonly System.IntPtr NativeFieldInfoPtr_entryTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_entryTheme;

	private static readonly System.IntPtr NativeFieldInfoPtr_faction;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTag;

	private static readonly System.IntPtr NativeFieldInfoPtr_enumToSerialization;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Gender_Int32_AnimationNames_AnimationNames_Il2CppStructArray_1_BlockType_Il2CppReferenceArray_1_InventoryItemBase_Int64_ClanFaction_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEntryArray_Public_Static_List_1_BestSetEntryData_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetKey_Private_Static_String_BestSetEntryKeys_0;

	public unsafe PlayerData.Gender gender
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender);
			return *(PlayerData.Gender*)num;
		}
		set
		{
			*(PlayerData.Gender*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender)) = gender;
		}
	}

	public unsafe int skinTone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinTone);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinTone)) = num;
		}
	}

	public unsafe AnimationNames bodyExpression
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpression);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpression)) = animationNames;
		}
	}

	public unsafe AnimationNames faceExpression
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faceExpression);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faceExpression)) = animationNames;
		}
	}

	public unsafe Il2CppStructArray<World.BlockType> wornItems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wornItems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wornItems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<InventoryItemBase> itemData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InventoryItemBase>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe string name
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string id
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe long entryTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entryTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entryTicks)) = num;
		}
	}

	public unsafe string entryTheme
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entryTheme);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entryTheme)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe ClanFaction faction
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faction);
			return *(ClanFaction*)num;
		}
		set
		{
			*(ClanFaction*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faction)) = clanFaction;
		}
	}

	public unsafe string clanTag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTag);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTag)), IL2CPP.ManagedStringToIl2Cpp(text));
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

	static BestSetEntryData()
	{
		Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BestSetEntryData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr);
		NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "gender");
		NativeFieldInfoPtr_skinTone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "skinTone");
		NativeFieldInfoPtr_bodyExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "bodyExpression");
		NativeFieldInfoPtr_faceExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "faceExpression");
		NativeFieldInfoPtr_wornItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "wornItems");
		NativeFieldInfoPtr_itemData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "itemData");
		NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "name");
		NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "id");
		NativeFieldInfoPtr_entryTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "entryTicks");
		NativeFieldInfoPtr_entryTheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "entryTheme");
		NativeFieldInfoPtr_faction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "faction");
		NativeFieldInfoPtr_clanTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "clanTag");
		NativeFieldInfoPtr_enumToSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, "enumToSerialization");
		NativeMethodInfoPtr__ctor_Public_Void_Gender_Int32_AnimationNames_AnimationNames_Il2CppStructArray_1_BlockType_Il2CppReferenceArray_1_InventoryItemBase_Int64_ClanFaction_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, 100667522);
		NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, 100667523);
		NativeMethodInfoPtr_GetEntryArray_Public_Static_List_1_BestSetEntryData_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, 100667524);
		NativeMethodInfoPtr_GetKey_Private_Static_String_BestSetEntryKeys_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr, 100667525);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 70169, RefRangeEnd = 70172, XrefRangeStart = 70163, XrefRangeEnd = 70169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BestSetEntryData(PlayerData.Gender gender, int skin, AnimationNames bodyExpression, AnimationNames faceExpression, Il2CppStructArray<World.BlockType> wornItems, Il2CppReferenceArray<InventoryItemBase> dataClasses, long entryTicks, ClanFaction clanFaction, string clanTag)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = (nint)(&gender);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &skin;
		*(AnimationNames**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &bodyExpression;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &faceExpression;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wornItems);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dataClasses);
		*(long**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &entryTicks;
		*(ClanFaction**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &clanFaction;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(clanTag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Gender_Int32_AnimationNames_AnimationNames_Il2CppStructArray_1_BlockType_Il2CppReferenceArray_1_InventoryItemBase_Int64_ClanFaction_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 70338, RefRangeEnd = 70341, XrefRangeStart = 70172, XrefRangeEnd = 70338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BestSetEntryData(BSONObject bson)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestSetEntryData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 70347, RefRangeEnd = 70348, XrefRangeStart = 70341, XrefRangeEnd = 70347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<BestSetEntryData> GetEntryArray(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEntryArray_Public_Static_List_1_BestSetEntryData_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<BestSetEntryData>>(intPtr) : null;
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 70400, RefRangeEnd = 70408, XrefRangeStart = 70348, XrefRangeEnd = 70400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetKey(BestSetEntryKeys keys)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&keys);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKey_Private_Static_String_BestSetEntryKeys_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public BestSetEntryData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
