using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FishingRodUpgradeEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static FishingRodUpgradeEvent()
	{
		Il2CppClassPointerStore<FishingRodUpgradeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingRodUpgradeEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingRodUpgradeEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingRodUpgradeEvent>.NativeClassPtr, 100664947);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17725, RefRangeEnd = 17726, XrefRangeStart = 17703, XrefRangeEnd = 17725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishingRodUpgradeEvent(string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingRodUpgradeEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingRodUpgradeEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
