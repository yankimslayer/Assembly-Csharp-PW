using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class ClanQuestPersonalGiver : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_questList;

	private static readonly System.IntPtr NativeFieldInfoPtr_getClanQuestLock;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearClanQuests_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddQuest_Public_Static_Void_DailyQuest_Int32_WorldRandomEventType_Int16_Int16_Int16_Int16_Boolean_ClanFaction_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetQuest_Public_Static_DailyQuest_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FindQuest_Public_Static_DailyQuest_Int32_0;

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

	public unsafe static Il2CppSystem.Object getClanQuestLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_getClanQuestLock, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_getClanQuestLock, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	static ClanQuestPersonalGiver()
	{
		Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ClanQuestPersonalGiver");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr);
		NativeFieldInfoPtr_questList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr, "questList");
		NativeFieldInfoPtr_getClanQuestLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr, "getClanQuestLock");
		NativeMethodInfoPtr_ClearClanQuests_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr, 100677838);
		NativeMethodInfoPtr_AddQuest_Public_Static_Void_DailyQuest_Int32_WorldRandomEventType_Int16_Int16_Int16_Int16_Boolean_ClanFaction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr, 100677839);
		NativeMethodInfoPtr_GetQuest_Public_Static_DailyQuest_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr, 100677840);
		NativeMethodInfoPtr_FindQuest_Public_Static_DailyQuest_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanQuestPersonalGiver>.NativeClassPtr, 100677841);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251981, XrefRangeEnd = 251989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearClanQuests()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearClanQuests_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252011, RefRangeEnd = 252012, XrefRangeStart = 251989, XrefRangeEnd = 252011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddQuest(DailyQuest q, int weight, WorldRandomEventType requiredEvent, short minLevel, short maxLevel, short minClanMemberLevel, short maxClanMemberLevel, bool vipOnly, ClanFaction requiredFaction)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)q);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &weight;
		*(WorldRandomEventType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &requiredEvent;
		*(short**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &minLevel;
		*(short**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &maxLevel;
		*(short**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &minClanMemberLevel;
		*(short**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &maxClanMemberLevel;
		*(bool**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &vipOnly;
		*(ClanFaction**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &requiredFaction;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddQuest_Public_Static_Void_DailyQuest_Int32_WorldRandomEventType_Int16_Int16_Int16_Int16_Boolean_ClanFaction_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252031, RefRangeEnd = 252032, XrefRangeStart = 252012, XrefRangeEnd = 252031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static DailyQuest GetQuest(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetQuest_Public_Static_DailyQuest_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<DailyQuest>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 252062, RefRangeEnd = 252063, XrefRangeStart = 252032, XrefRangeEnd = 252062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static DailyQuest FindQuest(int ID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindQuest_Public_Static_DailyQuest_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<DailyQuest>(intPtr) : null;
	}

	public ClanQuestPersonalGiver(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
