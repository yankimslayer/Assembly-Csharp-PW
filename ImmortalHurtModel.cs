using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ImmortalHurtModel : AIHurtModel
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	static ImmortalHurtModel()
	{
		Il2CppClassPointerStore<ImmortalHurtModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ImmortalHurtModel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmortalHurtModel>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmortalHurtModel>.NativeClassPtr, 100664793);
	}

	[CallerCount(36)]
	[CachedScanResults(RefRangeStart = 13101, RefRangeEnd = 13137, XrefRangeStart = 13101, XrefRangeEnd = 13101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ImmortalHurtModel(AIBase parentObject)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImmortalHurtModel>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ImmortalHurtModel(IntPtr pointer)
		: base(pointer)
	{
	}
}
