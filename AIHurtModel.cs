using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public class AIHurtModel : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_type;

	private static readonly System.IntPtr NativeFieldInfoPtr_parentObject;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_AIHurtModelType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHurtModelType_Public_AIHurtModelType_0;

	public unsafe AIHurtModelType type
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type);
			return *(AIHurtModelType*)num;
		}
		set
		{
			*(AIHurtModelType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type)) = aIHurtModelType;
		}
	}

	public unsafe AIBase parentObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIBase>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aIBase));
		}
	}

	static AIHurtModel()
	{
		Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIHurtModel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr);
		NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr, "type");
		NativeFieldInfoPtr_parentObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr, "parentObject");
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_AIHurtModelType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr, 100664536);
		NativeMethodInfoPtr_GetHurtModelType_Public_AIHurtModelType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr, 100664537);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 6062, RefRangeEnd = 6064, XrefRangeStart = 6062, XrefRangeEnd = 6064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIHurtModel(AIBase parentObject, AIHurtModelType type)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIHurtModel>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentObject);
		*(AIHurtModelType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &type;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_AIHurtModelType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIHurtModelType GetHurtModelType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHurtModelType_Public_AIHurtModelType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIHurtModelType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public AIHurtModel(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
