using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGamePVPStartEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

	static CardGamePVPStartEvent()
	{
		Il2CppClassPointerStore<CardGamePVPStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGamePVPStartEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGamePVPStartEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGamePVPStartEvent>.NativeClassPtr, 100664929);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17154, RefRangeEnd = 17155, XrefRangeStart = 17126, XrefRangeEnd = 17154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGamePVPStartEvent(string gameType, bool playerStarts)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGamePVPStartEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(gameType);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &playerStarts;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGamePVPStartEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
