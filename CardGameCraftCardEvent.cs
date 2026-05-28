using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameCraftCardEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

	static CardGameCraftCardEvent()
	{
		Il2CppClassPointerStore<CardGameCraftCardEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameCraftCardEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameCraftCardEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCraftCardEvent>.NativeClassPtr, 100664928);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17125, RefRangeEnd = 17126, XrefRangeStart = 17092, XrefRangeEnd = 17125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameCraftCardEvent(string card, string cardVariant, int dust)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameCraftCardEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(card);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cardVariant);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &dust;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameCraftCardEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
