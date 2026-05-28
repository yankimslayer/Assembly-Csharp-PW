using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AdminToolsButtonToggleUI : AdminToolsButtonBaseUI
{
	private static readonly IntPtr NativeFieldInfoPtr_functionality;

	private static readonly IntPtr NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe AdminToolsUI.ToolType functionality
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_functionality);
			return *(AdminToolsUI.ToolType*)num;
		}
		set
		{
			*(AdminToolsUI.ToolType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_functionality)) = toolType;
		}
	}

	static AdminToolsButtonToggleUI()
	{
		Il2CppClassPointerStore<AdminToolsButtonToggleUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AdminToolsButtonToggleUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdminToolsButtonToggleUI>.NativeClassPtr);
		NativeFieldInfoPtr_functionality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdminToolsButtonToggleUI>.NativeClassPtr, "functionality");
		NativeMethodInfoPtr_ButtonAction_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdminToolsButtonToggleUI>.NativeClassPtr, 100679182);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdminToolsButtonToggleUI>.NativeClassPtr, 100679183);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277912, XrefRangeEnd = 277926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	public unsafe AdminToolsButtonToggleUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AdminToolsButtonToggleUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AdminToolsButtonToggleUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
