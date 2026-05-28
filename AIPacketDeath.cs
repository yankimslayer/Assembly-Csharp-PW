using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AIPacketDeath : AIPacketBase
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static AIPacketDeath()
	{
		Il2CppClassPointerStore<AIPacketDeath>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPacketDeath");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPacketDeath>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketDeath>.NativeClassPtr, 100664573);
	}

	[CallerCount(0)]
	public unsafe AIPacketDeath(int id)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPacketDeath>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&id);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIPacketDeath(IntPtr pointer)
		: base(pointer)
	{
	}
}
