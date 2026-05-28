using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class MiningPickaxeRepairingEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static MiningPickaxeRepairingEvent()
	{
		Il2CppClassPointerStore<MiningPickaxeRepairingEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningPickaxeRepairingEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningPickaxeRepairingEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPickaxeRepairingEvent>.NativeClassPtr, 100664950);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17794, RefRangeEnd = 17795, XrefRangeStart = 17772, XrefRangeEnd = 17794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MiningPickaxeRepairingEvent(string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningPickaxeRepairingEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningPickaxeRepairingEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
