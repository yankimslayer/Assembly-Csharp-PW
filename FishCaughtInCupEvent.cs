using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FishCaughtInCupEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_String_0;

	static FishCaughtInCupEvent()
	{
		Il2CppClassPointerStore<FishCaughtInCupEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishCaughtInCupEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishCaughtInCupEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishCaughtInCupEvent>.NativeClassPtr, 100664907);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16519, RefRangeEnd = 16520, XrefRangeStart = 16486, XrefRangeEnd = 16519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishCaughtInCupEvent(string cup, bool validForTournament, string rodBlockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishCaughtInCupEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(cup);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &validForTournament;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rodBlockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishCaughtInCupEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
