using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameDustCardEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

	static CardGameDustCardEvent()
	{
		Il2CppClassPointerStore<CardGameDustCardEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameDustCardEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameDustCardEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDustCardEvent>.NativeClassPtr, 100664927);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17091, RefRangeEnd = 17092, XrefRangeStart = 17058, XrefRangeEnd = 17091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameDustCardEvent(string card, string cardVariant, int dust)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameDustCardEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(card);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cardVariant);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &dust;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameDustCardEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
