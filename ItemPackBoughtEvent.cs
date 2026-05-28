using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ItemPackBoughtEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static ItemPackBoughtEvent()
	{
		Il2CppClassPointerStore<ItemPackBoughtEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ItemPackBoughtEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ItemPackBoughtEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPackBoughtEvent>.NativeClassPtr, 100664955);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 17913, RefRangeEnd = 17916, XrefRangeStart = 17891, XrefRangeEnd = 17913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ItemPackBoughtEvent(string identifier)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ItemPackBoughtEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ItemPackBoughtEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
