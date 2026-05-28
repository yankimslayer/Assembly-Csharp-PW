using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace CloudAssets;

public class CoroutineRunner : MonoBehaviour
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static CoroutineRunner()
	{
		Il2CppClassPointerStore<CoroutineRunner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "CloudAssets", "CoroutineRunner");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoroutineRunner>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoroutineRunner>.NativeClassPtr, 100693880);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CoroutineRunner()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoroutineRunner>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CoroutineRunner(IntPtr pointer)
		: base(pointer)
	{
	}
}
