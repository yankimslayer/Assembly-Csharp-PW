using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameTournamentClaimPrizesEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static CardGameTournamentClaimPrizesEvent()
	{
		Il2CppClassPointerStore<CardGameTournamentClaimPrizesEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameTournamentClaimPrizesEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameTournamentClaimPrizesEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameTournamentClaimPrizesEvent>.NativeClassPtr, 100664937);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17407, RefRangeEnd = 17408, XrefRangeStart = 17383, XrefRangeEnd = 17407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameTournamentClaimPrizesEvent(int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameTournamentClaimPrizesEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&amount);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameTournamentClaimPrizesEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
