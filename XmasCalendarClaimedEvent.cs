using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class XmasCalendarClaimedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0;

	static XmasCalendarClaimedEvent()
	{
		Il2CppClassPointerStore<XmasCalendarClaimedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "XmasCalendarClaimedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmasCalendarClaimedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmasCalendarClaimedEvent>.NativeClassPtr, 100664901);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16347, RefRangeEnd = 16348, XrefRangeStart = 16312, XrefRangeEnd = 16347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe XmasCalendarClaimedEvent(string itemGained, int gemsGained, int byteCoinsGained)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmasCalendarClaimedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemGained);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gemsGained;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinsGained;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public XmasCalendarClaimedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
