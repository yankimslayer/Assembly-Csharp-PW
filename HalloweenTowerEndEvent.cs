using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class HalloweenTowerEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_Int32_0;

	static HalloweenTowerEndEvent()
	{
		Il2CppClassPointerStore<HalloweenTowerEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HalloweenTowerEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HalloweenTowerEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerEndEvent>.NativeClassPtr, 100664894);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16105, RefRangeEnd = 16106, XrefRangeStart = 16068, XrefRangeEnd = 16105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HalloweenTowerEndEvent(bool survivedToEnd, int percentage, int giftBoxes)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HalloweenTowerEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&survivedToEnd);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &percentage;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &giftBoxes;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public HalloweenTowerEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
