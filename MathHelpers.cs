using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class MathHelpers : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_RoundUpToEven_Public_Static_Void_byref_Int32_0;

	static MathHelpers()
	{
		Il2CppClassPointerStore<MathHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MathHelpers");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MathHelpers>.NativeClassPtr);
		NativeMethodInfoPtr_RoundUpToEven_Public_Static_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathHelpers>.NativeClassPtr, 100675977);
	}

	[CallerCount(0)]
	public unsafe static void RoundUpToEven(ref int num)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)Unsafe.AsPointer(ref num);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RoundUpToEven_Public_Static_Void_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MathHelpers(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
