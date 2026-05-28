using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AddGemsEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

	static AddGemsEvent()
	{
		Il2CppClassPointerStore<AddGemsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AddGemsEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddGemsEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddGemsEvent>.NativeClassPtr, 100664924);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17011, RefRangeEnd = 17012, XrefRangeStart = 16983, XrefRangeEnd = 17011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AddGemsEvent(string type, int gems)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddGemsEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gems;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AddGemsEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
