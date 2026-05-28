using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AdminToolsButtonOptionBanWorldOwnersUI : AdminToolsButtonOptionUI
{
	private static readonly IntPtr NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static AdminToolsButtonOptionBanWorldOwnersUI()
	{
		Il2CppClassPointerStore<AdminToolsButtonOptionBanWorldOwnersUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AdminToolsButtonOptionBanWorldOwnersUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdminToolsButtonOptionBanWorldOwnersUI>.NativeClassPtr);
		NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdminToolsButtonOptionBanWorldOwnersUI>.NativeClassPtr, 100679176);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdminToolsButtonOptionBanWorldOwnersUI>.NativeClassPtr, 100679177);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277854, XrefRangeEnd = 277881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	public unsafe AdminToolsButtonOptionBanWorldOwnersUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AdminToolsButtonOptionBanWorldOwnersUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AdminToolsButtonOptionBanWorldOwnersUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
