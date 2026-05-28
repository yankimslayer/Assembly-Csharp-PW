using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class WorldCreatedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static WorldCreatedEvent()
	{
		Il2CppClassPointerStore<WorldCreatedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldCreatedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldCreatedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldCreatedEvent>.NativeClassPtr, 100664890);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 15984, RefRangeEnd = 15985, XrefRangeStart = 15962, XrefRangeEnd = 15984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldCreatedEvent(string biome)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldCreatedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(biome);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WorldCreatedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
