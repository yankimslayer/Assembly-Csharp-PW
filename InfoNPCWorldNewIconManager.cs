using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public static class InfoNPCWorldNewIconManager : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_newIcons;

	private static readonly System.IntPtr NativeFieldInfoPtr_newIconParent;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentInfoNPCNewIcon;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNewIconParent_Public_Static_GameObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Populate_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAvailableInfoNPCNewIcon_Public_Static_InfoNPCNewIcon_0;

	public unsafe static Il2CppReferenceArray<InfoNPCNewIcon> newIcons
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_newIcons, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InfoNPCNewIcon>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_newIcons, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static GameObject newIconParent
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_newIconParent, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_newIconParent, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static int currentInfoNPCNewIcon
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentInfoNPCNewIcon, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentInfoNPCNewIcon, (void*)(&num));
		}
	}

	static InfoNPCWorldNewIconManager()
	{
		Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InfoNPCWorldNewIconManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr);
		NativeFieldInfoPtr_newIcons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr, "newIcons");
		NativeFieldInfoPtr_newIconParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr, "newIconParent");
		NativeFieldInfoPtr_currentInfoNPCNewIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr, "currentInfoNPCNewIcon");
		NativeMethodInfoPtr_GetNewIconParent_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr, 100683827);
		NativeMethodInfoPtr_Populate_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr, 100683828);
		NativeMethodInfoPtr_GetAvailableInfoNPCNewIcon_Public_Static_InfoNPCNewIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfoNPCWorldNewIconManager>.NativeClassPtr, 100683829);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 377306, RefRangeEnd = 377309, XrefRangeStart = 377226, XrefRangeEnd = 377306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetNewIconParent()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNewIconParent_Public_Static_GameObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 377338, RefRangeEnd = 377339, XrefRangeStart = 377309, XrefRangeEnd = 377338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Populate()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Populate_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 377371, RefRangeEnd = 377375, XrefRangeStart = 377339, XrefRangeEnd = 377371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static InfoNPCNewIcon GetAvailableInfoNPCNewIcon()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAvailableInfoNPCNewIcon_Public_Static_InfoNPCNewIcon_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InfoNPCNewIcon>(intPtr) : null;
	}

	public InfoNPCWorldNewIconManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
