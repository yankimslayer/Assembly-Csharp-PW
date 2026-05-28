using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ItemsCombinedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

	static ItemsCombinedEvent()
	{
		Il2CppClassPointerStore<ItemsCombinedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ItemsCombinedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ItemsCombinedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemsCombinedEvent>.NativeClassPtr, 100664900);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16311, RefRangeEnd = 16312, XrefRangeStart = 16285, XrefRangeEnd = 16311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ItemsCombinedEvent(string combinedBlockType, string resultBlockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ItemsCombinedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(combinedBlockType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(resultBlockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ItemsCombinedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
