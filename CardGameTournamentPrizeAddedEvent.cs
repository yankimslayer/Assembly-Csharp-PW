using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameTournamentPrizeAddedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

	static CardGameTournamentPrizeAddedEvent()
	{
		Il2CppClassPointerStore<CardGameTournamentPrizeAddedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameTournamentPrizeAddedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameTournamentPrizeAddedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTournamentPrizeAddedEvent>.NativeClassPtr, 100664938);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17436, RefRangeEnd = 17437, XrefRangeStart = 17408, XrefRangeEnd = 17436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameTournamentPrizeAddedEvent(string blockType, int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameTournamentPrizeAddedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameTournamentPrizeAddedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
