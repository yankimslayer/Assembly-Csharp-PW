using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGameOpenCardPackEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static CardGameOpenCardPackEvent()
	{
		Il2CppClassPointerStore<CardGameOpenCardPackEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameOpenCardPackEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameOpenCardPackEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameOpenCardPackEvent>.NativeClassPtr, 100664925);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17034, RefRangeEnd = 17035, XrefRangeStart = 17012, XrefRangeEnd = 17034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameOpenCardPackEvent(string cardPackType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameOpenCardPackEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(cardPackType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameOpenCardPackEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
