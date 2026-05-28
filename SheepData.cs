using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Kernys.Bson;

public class SheepData : WorldItemBase
{
	private static readonly IntPtr NativeFieldInfoPtr_isCollectableStateOnKey;

	private static readonly IntPtr NativeFieldInfoPtr_isCollectableStateOn;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0;

	public unsafe static string isCollectableStateOnKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isCollectableStateOnKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isCollectableStateOnKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe bool isCollectableStateOn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCollectableStateOn);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCollectableStateOn)) = flag;
		}
	}

	static SheepData()
	{
		Il2CppClassPointerStore<SheepData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SheepData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SheepData>.NativeClassPtr);
		NativeFieldInfoPtr_isCollectableStateOnKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SheepData>.NativeClassPtr, "isCollectableStateOnKey");
		NativeFieldInfoPtr_isCollectableStateOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SheepData>.NativeClassPtr, "isCollectableStateOn");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SheepData>.NativeClassPtr, 100670728);
		NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SheepData>.NativeClassPtr, 100670729);
		NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SheepData>.NativeClassPtr, 100670730);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95268, XrefRangeEnd = 95272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SheepData(int itemId)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SheepData>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&itemId);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95272, XrefRangeEnd = 95285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95285, XrefRangeEnd = 95294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SheepData(IntPtr pointer)
		: base(pointer)
	{
	}
}
