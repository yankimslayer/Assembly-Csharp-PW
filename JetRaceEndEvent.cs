using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class JetRaceEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Boolean_Int32_Int32_0;

	static JetRaceEndEvent()
	{
		Il2CppClassPointerStore<JetRaceEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "JetRaceEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JetRaceEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JetRaceEndEvent>.NativeClassPtr, 100664898);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 16192, XrefRangeEnd = 16247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe JetRaceEndEvent(bool wasPractice, bool rental, int raceNumber, bool survivedToEnd, int percentage, int crestCount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JetRaceEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[6];
		*ptr = (nint)(&wasPractice);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &rental;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &raceNumber;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &survivedToEnd;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &percentage;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &crestCount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public JetRaceEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
