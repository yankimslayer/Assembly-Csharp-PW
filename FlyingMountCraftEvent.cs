using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FlyingMountCraftEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static FlyingMountCraftEvent()
	{
		Il2CppClassPointerStore<FlyingMountCraftEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FlyingMountCraftEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlyingMountCraftEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlyingMountCraftEvent>.NativeClassPtr, 100664952);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17840, RefRangeEnd = 17841, XrefRangeStart = 17818, XrefRangeEnd = 17840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FlyingMountCraftEvent(string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlyingMountCraftEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FlyingMountCraftEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
