using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AIPetPacketDeath : AIPetPacketBase
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static AIPetPacketDeath()
	{
		Il2CppClassPointerStore<AIPetPacketDeath>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetPacketDeath");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetPacketDeath>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketDeath>.NativeClassPtr, 100677648);
	}

	[CallerCount(0)]
	public unsafe AIPetPacketDeath(int id)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPetPacketDeath>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&id);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIPetPacketDeath(IntPtr pointer)
		: base(pointer)
	{
	}
}
