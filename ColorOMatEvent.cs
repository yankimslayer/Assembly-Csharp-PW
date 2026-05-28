using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ColorOMatEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

	static ColorOMatEvent()
	{
		Il2CppClassPointerStore<ColorOMatEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ColorOMatEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorOMatEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorOMatEvent>.NativeClassPtr, 100664886);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 15864, RefRangeEnd = 15866, XrefRangeStart = 15831, XrefRangeEnd = 15864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ColorOMatEvent(string actionType, string blockType, int gemsUsed)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorOMatEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(blockType);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &gemsUsed;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ColorOMatEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
