using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class JetRaceStartEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_0;

	static JetRaceStartEvent()
	{
		Il2CppClassPointerStore<JetRaceStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "JetRaceStartEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JetRaceStartEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JetRaceStartEvent>.NativeClassPtr, 100664897);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16191, RefRangeEnd = 16192, XrefRangeStart = 16154, XrefRangeEnd = 16191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe JetRaceStartEvent(bool wasPractice, bool rental, int raceNumber)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JetRaceStartEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&wasPractice);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &rental;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &raceNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public JetRaceStartEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
