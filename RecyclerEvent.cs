using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class RecyclerEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

	static RecyclerEvent()
	{
		Il2CppClassPointerStore<RecyclerEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RecyclerEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecyclerEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecyclerEvent>.NativeClassPtr, 100664909);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 16594, RefRangeEnd = 16596, XrefRangeStart = 16561, XrefRangeEnd = 16594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RecyclerEvent(string method, string blockType, int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecyclerEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(blockType);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public RecyclerEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
