using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

public class SetBackgroundSortingOrder : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_sortingLayerType;

	private static readonly IntPtr NativeFieldInfoPtr_sortingOrderInLayer;

	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe BlockSortingLayerType sortingLayerType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sortingLayerType);
			return *(BlockSortingLayerType*)num;
		}
		set
		{
			*(BlockSortingLayerType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sortingLayerType)) = blockSortingLayerType;
		}
	}

	public unsafe int sortingOrderInLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sortingOrderInLayer);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sortingOrderInLayer)) = num;
		}
	}

	static SetBackgroundSortingOrder()
	{
		Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SetBackgroundSortingOrder");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr);
		NativeFieldInfoPtr_sortingLayerType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr, "sortingLayerType");
		NativeFieldInfoPtr_sortingOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr, "sortingOrderInLayer");
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr, 100676045);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr, 100676046);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193628, XrefRangeEnd = 193663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193663, XrefRangeEnd = 193666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SetBackgroundSortingOrder()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SetBackgroundSortingOrder>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SetBackgroundSortingOrder(IntPtr pointer)
		: base(pointer)
	{
	}
}
