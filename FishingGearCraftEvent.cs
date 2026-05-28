using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FishingGearCraftEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static FishingGearCraftEvent()
	{
		Il2CppClassPointerStore<FishingGearCraftEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingGearCraftEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingGearCraftEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingGearCraftEvent>.NativeClassPtr, 100664948);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17748, RefRangeEnd = 17749, XrefRangeStart = 17726, XrefRangeEnd = 17748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishingGearCraftEvent(string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingGearCraftEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingGearCraftEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
