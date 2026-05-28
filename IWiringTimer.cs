using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class IWiringTimer : Il2CppObjectBase
{
	private static readonly IntPtr NativeMethodInfoPtr_GetDefaultDurationInSeconds_Public_Abstract_Virtual_New_Int32_0;

	static IWiringTimer()
	{
		Il2CppClassPointerStore<IWiringTimer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IWiringTimer");
		NativeMethodInfoPtr_GetDefaultDurationInSeconds_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWiringTimer>.NativeClassPtr, 100674585);
	}

	[CallerCount(0)]
	public unsafe virtual int GetDefaultDurationInSeconds()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetDefaultDurationInSeconds_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public IWiringTimer(IntPtr pointer)
		: base(pointer)
	{
	}
}
