using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGamePVPRematchEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

	static CardGamePVPRematchEvent()
	{
		Il2CppClassPointerStore<CardGamePVPRematchEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGamePVPRematchEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGamePVPRematchEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGamePVPRematchEvent>.NativeClassPtr, 100664931);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 17190, XrefRangeEnd = 17216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGamePVPRematchEvent(string gameType, string rematch)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGamePVPRematchEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(gameType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rematch);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGamePVPRematchEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
