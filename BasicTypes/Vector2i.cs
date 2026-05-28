using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

namespace BasicTypes;

[System.Serializable]
[StructLayout(LayoutKind.Explicit)]
public struct Vector2i
{
	private static readonly System.IntPtr NativeFieldInfoPtr_x;

	private static readonly System.IntPtr NativeFieldInfoPtr_y;

	private static readonly System.IntPtr NativeFieldInfoPtr_xKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_yKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_sizeInBytes;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempAddition;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReadArrayFromBSON_Public_Static_Il2CppStructArray_1_Vector2i_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreToBSON_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreArrayToBSON_Public_Static_Void_Il2CppStructArray_1_Vector2i_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBinaryArray_Public_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesValidate_Public_Static_Boolean_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_Vector2i_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetZero_Public_Static_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

	[FieldOffset(0)]
	public int x;

	[FieldOffset(4)]
	public int y;

	public unsafe static string xKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_xKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_xKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string yKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_yKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_yKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static int sizeInBytes
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sizeInBytes, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sizeInBytes, (void*)(&num));
		}
	}

	public unsafe static Vector2i tempAddition
	{
		get
		{
			Unsafe.SkipInit(out Vector2i result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempAddition, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempAddition, (void*)(&vector2i));
		}
	}

	static Vector2i()
	{
		Il2CppClassPointerStore<Vector2i>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "BasicTypes", "Vector2i");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vector2i>.NativeClassPtr);
		NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, "x");
		NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, "y");
		NativeFieldInfoPtr_xKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, "xKey");
		NativeFieldInfoPtr_yKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, "yKey");
		NativeFieldInfoPtr_sizeInBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, "sizeInBytes");
		NativeFieldInfoPtr_tempAddition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, "tempAddition");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693669);
		NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693670);
		NativeMethodInfoPtr_ReadArrayFromBSON_Public_Static_Il2CppStructArray_1_Vector2i_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693671);
		NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693672);
		NativeMethodInfoPtr_StoreToBSON_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693673);
		NativeMethodInfoPtr_StoreArrayToBSON_Public_Static_Void_Il2CppStructArray_1_Vector2i_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693674);
		NativeMethodInfoPtr_GetAsBinaryArray_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693675);
		NativeMethodInfoPtr_DoesValidate_Public_Static_Boolean_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693676);
		NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693677);
		NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693678);
		NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693679);
		NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693680);
		NativeMethodInfoPtr_op_Addition_Public_Static_Vector2i_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693681);
		NativeMethodInfoPtr_GetZero_Public_Static_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693682);
		NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, 100693683);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 251514, RefRangeEnd = 251528, XrefRangeStart = 251514, XrefRangeEnd = 251528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i(int xx, int yy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&xx);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &yy;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(44)]
	[CachedScanResults(RefRangeStart = 551334, RefRangeEnd = 551378, XrefRangeStart = 551327, XrefRangeEnd = 551334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 551422, RefRangeEnd = 551423, XrefRangeStart = 551378, XrefRangeEnd = 551422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<Vector2i> ReadArrayFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReadArrayFromBSON_Public_Static_Il2CppStructArray_1_Vector2i_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Vector2i(Il2CppStructArray<byte> byteArray)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)byteArray);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(156)]
	[CachedScanResults(RefRangeStart = 551435, RefRangeEnd = 551591, XrefRangeStart = 551423, XrefRangeEnd = 551435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StoreToBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreToBSON_Public_Void_BSONObject_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 551619, RefRangeEnd = 551624, XrefRangeStart = 551591, XrefRangeEnd = 551619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreArrayToBSON(Il2CppStructArray<Vector2i> arr, BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)arr);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreArrayToBSON_Public_Static_Void_Il2CppStructArray_1_Vector2i_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 551640, RefRangeEnd = 551641, XrefRangeStart = 551624, XrefRangeEnd = 551640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> GetAsBinaryArray()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAsBinaryArray_Public_Il2CppStructArray_1_Byte_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
	}

	[CallerCount(34)]
	[CachedScanResults(RefRangeStart = 551645, RefRangeEnd = 551679, XrefRangeStart = 551641, XrefRangeEnd = 551645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesValidate(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesValidate_Public_Static_Boolean_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 551679, XrefRangeEnd = 551683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Equals(Il2CppSystem.Object obj)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool operator ==(Vector2i v1, Vector2i v2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&v1);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector2i_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(50)]
	[CachedScanResults(RefRangeStart = 551686, RefRangeEnd = 551736, XrefRangeStart = 551683, XrefRangeEnd = 551686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool operator !=(Vector2i v1, Vector2i v2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&v1);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector2i_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 551744, RefRangeEnd = 551748, XrefRangeStart = 551736, XrefRangeEnd = 551744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i operator +(Vector2i v1, Vector2i v2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&v1);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Addition_Public_Static_Vector2i_Vector2i_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 551748, RefRangeEnd = 551750, XrefRangeStart = 551748, XrefRangeEnd = 551748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i GetZero()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetZero_Public_Static_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(51)]
	[CachedScanResults(RefRangeStart = 551783, RefRangeEnd = 551834, XrefRangeStart = 551750, XrefRangeEnd = 551783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ToString_Public_Virtual_String_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public unsafe Il2CppSystem.Object BoxIl2CppObject()
	{
		return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vector2i>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
	}
}
