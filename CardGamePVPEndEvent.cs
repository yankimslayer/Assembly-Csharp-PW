using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CardGamePVPEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0;

	static CardGamePVPEndEvent()
	{
		Il2CppClassPointerStore<CardGamePVPEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGamePVPEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGamePVPEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGamePVPEndEvent>.NativeClassPtr, 100664930);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 17188, RefRangeEnd = 17190, XrefRangeStart = 17155, XrefRangeEnd = 17188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGamePVPEndEvent(string gameType, string exitReason, bool playerWon)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGamePVPEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(gameType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(exitReason);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &playerWon;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGamePVPEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
