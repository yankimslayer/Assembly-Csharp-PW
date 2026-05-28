using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Kernys.Bson;

public class SimpleBSON : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_mMemoryStream;

	private static readonly System.IntPtr NativeFieldInfoPtr_mBinaryReader;

	private static readonly System.IntPtr NativeMethodInfoPtr_Load_Public_Static_BSONObject_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Dump_Public_Static_Il2CppStructArray_1_Byte_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_decodeElement_Private_BSONValue_byref_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_decodeDocument_Private_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_decodeArray_Private_BSONArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_decodeString_Private_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_decodeCString_Private_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeElement_Private_Void_MemoryStream_String_BSONValue_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeDocument_Private_Void_MemoryStream_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeArray_Private_Void_MemoryStream_BSONArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeBinary_Private_Void_MemoryStream_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeCString_Private_Void_MemoryStream_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeString_Private_Void_MemoryStream_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeDouble_Private_Void_MemoryStream_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeBool_Private_Void_MemoryStream_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeInt32_Private_Void_MemoryStream_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeInt64_Private_Void_MemoryStream_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_encodeUTCDateTime_Private_Void_MemoryStream_DateTime_0;

	public unsafe MemoryStream mMemoryStream
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mMemoryStream);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mMemoryStream)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)memoryStream));
		}
	}

	public unsafe BinaryReader mBinaryReader
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mBinaryReader);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mBinaryReader)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)binaryReader));
		}
	}

	static SimpleBSON()
	{
		Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "Kernys.Bson", "SimpleBSON");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr);
		NativeFieldInfoPtr_mMemoryStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, "mMemoryStream");
		NativeFieldInfoPtr_mBinaryReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, "mBinaryReader");
		NativeMethodInfoPtr_Load_Public_Static_BSONObject_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693749);
		NativeMethodInfoPtr_Dump_Public_Static_Il2CppStructArray_1_Byte_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693750);
		NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693751);
		NativeMethodInfoPtr_decodeElement_Private_BSONValue_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693752);
		NativeMethodInfoPtr_decodeDocument_Private_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693753);
		NativeMethodInfoPtr_decodeArray_Private_BSONArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693754);
		NativeMethodInfoPtr_decodeString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693755);
		NativeMethodInfoPtr_decodeCString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693756);
		NativeMethodInfoPtr_encodeElement_Private_Void_MemoryStream_String_BSONValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693757);
		NativeMethodInfoPtr_encodeDocument_Private_Void_MemoryStream_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693758);
		NativeMethodInfoPtr_encodeArray_Private_Void_MemoryStream_BSONArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693759);
		NativeMethodInfoPtr_encodeBinary_Private_Void_MemoryStream_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693760);
		NativeMethodInfoPtr_encodeCString_Private_Void_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693761);
		NativeMethodInfoPtr_encodeString_Private_Void_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693762);
		NativeMethodInfoPtr_encodeDouble_Private_Void_MemoryStream_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693763);
		NativeMethodInfoPtr_encodeBool_Private_Void_MemoryStream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693764);
		NativeMethodInfoPtr_encodeInt32_Private_Void_MemoryStream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693765);
		NativeMethodInfoPtr_encodeInt64_Private_Void_MemoryStream_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693766);
		NativeMethodInfoPtr_encodeUTCDateTime_Private_Void_MemoryStream_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr, 100693767);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 558463, RefRangeEnd = 558475, XrefRangeStart = 558457, XrefRangeEnd = 558463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BSONObject Load(Il2CppStructArray<byte> buf)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buf);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Load_Public_Static_BSONObject_Il2CppStructArray_1_Byte_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 558488, RefRangeEnd = 558491, XrefRangeStart = 558475, XrefRangeEnd = 558488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<byte> Dump(BSONObject obj)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Dump_Public_Static_Il2CppStructArray_1_Byte_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 558501, RefRangeEnd = 558503, XrefRangeStart = 558491, XrefRangeEnd = 558501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SimpleBSON(Il2CppStructArray<byte> buf = null)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SimpleBSON>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buf);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 558510, RefRangeEnd = 558511, XrefRangeStart = 558503, XrefRangeEnd = 558510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONValue decodeElement(out string name)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		nint num = 0;
		*ptr = (nint)(&num);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_decodeElement_Private_BSONValue_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		name = IL2CPP.Il2CppStringToManaged((System.IntPtr)num);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONValue>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 558517, RefRangeEnd = 558519, XrefRangeStart = 558511, XrefRangeEnd = 558517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject decodeDocument()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_decodeDocument_Private_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558519, XrefRangeEnd = 558532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONArray decodeArray()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_decodeArray_Private_BSONArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONArray>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558532, XrefRangeEnd = 558534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string decodeString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_decodeString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 558540, RefRangeEnd = 558541, XrefRangeStart = 558534, XrefRangeEnd = 558540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string decodeCString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_decodeCString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 558548, RefRangeEnd = 558549, XrefRangeStart = 558541, XrefRangeEnd = 558548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeElement(MemoryStream ms, string name, BSONValue v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)v);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeElement_Private_Void_MemoryStream_String_BSONValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 558578, RefRangeEnd = 558580, XrefRangeStart = 558549, XrefRangeEnd = 558578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeDocument(MemoryStream ms, BSONObject obj)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeDocument_Private_Void_MemoryStream_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558580, XrefRangeEnd = 558592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeArray(MemoryStream ms, BSONArray lst)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lst);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeArray_Private_Void_MemoryStream_BSONArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558592, XrefRangeEnd = 558595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeBinary(MemoryStream ms, Il2CppStructArray<byte> buf)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buf);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeBinary_Private_Void_MemoryStream_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 558599, RefRangeEnd = 558600, XrefRangeStart = 558595, XrefRangeEnd = 558599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeCString(MemoryStream ms, string v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(v);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeCString_Private_Void_MemoryStream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558600, XrefRangeEnd = 558608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeString(MemoryStream ms, string v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(v);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeString_Private_Void_MemoryStream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558608, XrefRangeEnd = 558611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeDouble(MemoryStream ms, double v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeDouble_Private_Void_MemoryStream_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558611, XrefRangeEnd = 558614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeBool(MemoryStream ms, bool v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeBool_Private_Void_MemoryStream_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558614, XrefRangeEnd = 558617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeInt32(MemoryStream ms, int v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeInt32_Private_Void_MemoryStream_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558617, XrefRangeEnd = 558620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeInt64(MemoryStream ms, long v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &v;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeInt64_Private_Void_MemoryStream_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558620, XrefRangeEnd = 558644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void encodeUTCDateTime(MemoryStream ms, Il2CppSystem.DateTime dt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ms);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &dt;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_encodeUTCDateTime_Private_Void_MemoryStream_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SimpleBSON(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
