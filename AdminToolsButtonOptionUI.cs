using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class AdminToolsButtonOptionUI : AdminToolsButtonBaseUI
{
	private static readonly IntPtr NativeFieldInfoPtr_adminOptionMenuToOpen;

	private static readonly IntPtr NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject adminOptionMenuToOpen
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adminOptionMenuToOpen);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adminOptionMenuToOpen)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	static AdminToolsButtonOptionUI()
	{
		Il2CppClassPointerStore<AdminToolsButtonOptionUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AdminToolsButtonOptionUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdminToolsButtonOptionUI>.NativeClassPtr);
		NativeFieldInfoPtr_adminOptionMenuToOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdminToolsButtonOptionUI>.NativeClassPtr, "adminOptionMenuToOpen");
		NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdminToolsButtonOptionUI>.NativeClassPtr, 100679180);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdminToolsButtonOptionUI>.NativeClassPtr, 100679181);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 277911, RefRangeEnd = 277912, XrefRangeStart = 277889, XrefRangeEnd = 277911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AdminToolsButtonOptionUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AdminToolsButtonOptionUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AdminToolsButtonOptionUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
