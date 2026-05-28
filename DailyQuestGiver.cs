using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class DailyQuestGiver : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_questList;

	private static readonly System.IntPtr NativeFieldInfoPtr_tutorialQuestList;

	private static readonly System.IntPtr NativeFieldInfoPtr_getQuestLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_getTutorialQuestListLock;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearDailyQuests_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddQuest_Public_Static_Void_DailyQuest_Int32_WorldRandomEventType_Int16_Int16_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGuest_Public_Static_DailyQuest_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTutorialQuest_Public_Static_DailyQuest_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTutorialQuests_Public_Static_List_1_DailyQuest_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FindQuest_Public_Static_DailyQuest_String_0;

	public unsafe static List<DailyQuest> questList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_questList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DailyQuest>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_questList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static List<DailyQuest> tutorialQuestList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tutorialQuestList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DailyQuest>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tutorialQuestList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static Il2CppSystem.Object getQuestLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_getQuestLock, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_getQuestLock, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe static Il2CppSystem.Object getTutorialQuestListLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_getTutorialQuestListLock, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_getTutorialQuestListLock, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	static DailyQuestGiver()
	{
		Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DailyQuestGiver");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr);
		NativeFieldInfoPtr_questList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, "questList");
		NativeFieldInfoPtr_tutorialQuestList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, "tutorialQuestList");
		NativeFieldInfoPtr_getQuestLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, "getQuestLock");
		NativeFieldInfoPtr_getTutorialQuestListLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, "getTutorialQuestListLock");
		NativeMethodInfoPtr_ClearDailyQuests_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, 100677892);
		NativeMethodInfoPtr_AddQuest_Public_Static_Void_DailyQuest_Int32_WorldRandomEventType_Int16_Int16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, 100677893);
		NativeMethodInfoPtr_GetGuest_Public_Static_DailyQuest_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, 100677894);
		NativeMethodInfoPtr_GetTutorialQuest_Public_Static_DailyQuest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, 100677895);
		NativeMethodInfoPtr_GetTutorialQuests_Public_Static_List_1_DailyQuest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, 100677896);
		NativeMethodInfoPtr_FindQuest_Public_Static_DailyQuest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestGiver>.NativeClassPtr, 100677897);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 252839, XrefRangeEnd = 252853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearDailyQuests()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearDailyQuests_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252889, RefRangeEnd = 252890, XrefRangeStart = 252853, XrefRangeEnd = 252889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddQuest(DailyQuest q, int weight, WorldRandomEventType requiredEvent, short minLevel, short maxLevel, bool vipOnly)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)q);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &weight;
		*(WorldRandomEventType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &requiredEvent;
		*(short**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &minLevel;
		*(short**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &maxLevel;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &vipOnly;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddQuest_Public_Static_Void_DailyQuest_Int32_WorldRandomEventType_Int16_Int16_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252909, RefRangeEnd = 252910, XrefRangeStart = 252890, XrefRangeEnd = 252909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static DailyQuest GetGuest(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGuest_Public_Static_DailyQuest_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<DailyQuest>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 252937, RefRangeEnd = 252939, XrefRangeStart = 252910, XrefRangeEnd = 252937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static DailyQuest GetTutorialQuest(string id)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTutorialQuest_Public_Static_DailyQuest_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<DailyQuest>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252969, RefRangeEnd = 252970, XrefRangeStart = 252939, XrefRangeEnd = 252969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<DailyQuest> GetTutorialQuests()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTutorialQuests_Public_Static_List_1_DailyQuest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<DailyQuest>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252997, RefRangeEnd = 252998, XrefRangeStart = 252970, XrefRangeEnd = 252997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static DailyQuest FindQuest(string ID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(ID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindQuest_Public_Static_DailyQuest_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<DailyQuest>(intPtr) : null;
	}

	public DailyQuestGiver(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
