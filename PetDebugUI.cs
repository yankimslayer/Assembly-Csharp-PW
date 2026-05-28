using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PetDebugUI : BaseMenuUI
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static PetDebugUI()
	{
		Il2CppClassPointerStore<PetDebugUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetDebugUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetDebugUI>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDebugUI>.NativeClassPtr, 100689890);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 488120, XrefRangeEnd = 488126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetDebugUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetDebugUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PetDebugUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
