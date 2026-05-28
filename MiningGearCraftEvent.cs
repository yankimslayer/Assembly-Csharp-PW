using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class MiningGearCraftEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static MiningGearCraftEvent()
	{
		Il2CppClassPointerStore<MiningGearCraftEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningGearCraftEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningGearCraftEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningGearCraftEvent>.NativeClassPtr, 100664951);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17817, RefRangeEnd = 17818, XrefRangeStart = 17795, XrefRangeEnd = 17817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MiningGearCraftEvent(string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningGearCraftEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningGearCraftEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
