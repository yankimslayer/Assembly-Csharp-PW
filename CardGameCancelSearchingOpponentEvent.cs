using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameCancelSearchingOpponentEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static CardGameCancelSearchingOpponentEvent()
	{
		Il2CppClassPointerStore<CardGameCancelSearchingOpponentEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameCancelSearchingOpponentEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameCancelSearchingOpponentEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCancelSearchingOpponentEvent>.NativeClassPtr, 100664936);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17382, RefRangeEnd = 17383, XrefRangeStart = 17360, XrefRangeEnd = 17382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameCancelSearchingOpponentEvent(string league)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameCancelSearchingOpponentEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(league);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameCancelSearchingOpponentEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
