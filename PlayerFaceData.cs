using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public sealed class PlayerFaceData : Il2CppSystem.ValueType
{
	private static readonly System.IntPtr NativeFieldInfoPtr_gender;

	private static readonly System.IntPtr NativeFieldInfoPtr_skinColorIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultFaceAnimationIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_hotSpotsBlockTypes;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGender_Public_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSkinColorIndex_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultFaceAnimationIndex_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHotSpotsBlockTypes_Public_Il2CppStructArray_1_BlockType_0;

	public unsafe PlayerData.Gender gender
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender);
			return *(PlayerData.Gender*)num;
		}
		set
		{
			*(PlayerData.Gender*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender)) = gender;
		}
	}

	public unsafe int skinColorIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorIndex)) = num;
		}
	}

	public unsafe int defaultFaceAnimationIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFaceAnimationIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFaceAnimationIndex)) = num;
		}
	}

	public unsafe Il2CppStructArray<World.BlockType> hotSpotsBlockTypes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hotSpotsBlockTypes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hotSpotsBlockTypes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static PlayerFaceData()
	{
		Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerFaceData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr);
		NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, "gender");
		NativeFieldInfoPtr_skinColorIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, "skinColorIndex");
		NativeFieldInfoPtr_defaultFaceAnimationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, "defaultFaceAnimationIndex");
		NativeFieldInfoPtr_hotSpotsBlockTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, "hotSpotsBlockTypes");
		NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, 100678244);
		NativeMethodInfoPtr_GetGender_Public_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, 100678245);
		NativeMethodInfoPtr_GetSkinColorIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, 100678246);
		NativeMethodInfoPtr_GetDefaultFaceAnimationIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, 100678247);
		NativeMethodInfoPtr_GetHotSpotsBlockTypes_Public_Il2CppStructArray_1_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr, 100678248);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258792, RefRangeEnd = 258794, XrefRangeStart = 258791, XrefRangeEnd = 258792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PlayerFaceData(Il2CppStructArray<byte> packed)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)packed);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe PlayerData.Gender GetGender()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGender_Public_Gender_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.Gender*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetSkinColorIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSkinColorIndex_Public_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetDefaultFaceAnimationIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultFaceAnimationIndex_Public_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Il2CppStructArray<World.BlockType> GetHotSpotsBlockTypes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHotSpotsBlockTypes_Public_Il2CppStructArray_1_BlockType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
	}

	public PlayerFaceData(System.IntPtr pointer)
		: base(pointer)
	{
	}

	public PlayerFaceData()
		: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerFaceData>.NativeClassPtr))
	{
	}
}
