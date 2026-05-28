using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameTournamentStartEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_String_String_Int32_0;

	static CardGameTournamentStartEvent()
	{
		Il2CppClassPointerStore<CardGameTournamentStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameTournamentStartEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameTournamentStartEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTournamentStartEvent>.NativeClassPtr, 100664933);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17282, RefRangeEnd = 17283, XrefRangeStart = 17239, XrefRangeEnd = 17282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameTournamentStartEvent(string gameType, bool playerStarts, string league, string rank, int streak)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameTournamentStartEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(gameType);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &playerStarts;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(league);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rank);
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &streak;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameTournamentStartEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
