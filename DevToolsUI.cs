using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class DevToolsUI : BaseMenuUI
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static DevToolsUI()
	{
		Il2CppClassPointerStore<DevToolsUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DevToolsUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DevToolsUI>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DevToolsUI>.NativeClassPtr, 100682277);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343303, XrefRangeEnd = 343309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DevToolsUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DevToolsUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public DevToolsUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
