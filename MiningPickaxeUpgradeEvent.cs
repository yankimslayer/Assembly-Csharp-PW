using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class MiningPickaxeUpgradeEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static MiningPickaxeUpgradeEvent()
	{
		Il2CppClassPointerStore<MiningPickaxeUpgradeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningPickaxeUpgradeEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningPickaxeUpgradeEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeUpgradeEvent>.NativeClassPtr, 100664949);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17771, RefRangeEnd = 17772, XrefRangeStart = 17749, XrefRangeEnd = 17771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MiningPickaxeUpgradeEvent(string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningPickaxeUpgradeEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningPickaxeUpgradeEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
