using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class DefaultHurtModel : AIHurtModel
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	static DefaultHurtModel()
	{
		Il2CppClassPointerStore<DefaultHurtModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DefaultHurtModel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultHurtModel>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultHurtModel>.NativeClassPtr, 100664792);
	}

	[CallerCount(51)]
	[CachedScanResults(RefRangeStart = 13050, RefRangeEnd = 13101, XrefRangeStart = 13050, XrefRangeEnd = 13050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DefaultHurtModel(AIBase parentObject)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultHurtModel>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public DefaultHurtModel(IntPtr pointer)
		: base(pointer)
	{
	}
}
