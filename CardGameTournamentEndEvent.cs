using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameTournamentEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_String_String_Int32_Int32_0;

	static CardGameTournamentEndEvent()
	{
		Il2CppClassPointerStore<CardGameTournamentEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameTournamentEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameTournamentEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTournamentEndEvent>.NativeClassPtr, 100664934);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 17336, RefRangeEnd = 17338, XrefRangeStart = 17283, XrefRangeEnd = 17336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameTournamentEndEvent(string gameType, string exitReason, bool playerWon, string league, string rank, int gamePoints, int streak)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameTournamentEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[7];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(gameType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(exitReason);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &playerWon;
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(league);
		*(IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rank);
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &gamePoints;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &streak;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameTournamentEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
