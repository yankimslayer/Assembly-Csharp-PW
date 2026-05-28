using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class BlockExtraBehaviors : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly IntPtr NativeFieldInfoPtr_mapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_blockType;

	private static readonly IntPtr NativeFieldInfoPtr_worldItemBase;

	private static readonly IntPtr NativeFieldInfoPtr_isMessageActive;

	private static readonly IntPtr NativeFieldInfoPtr_shouldDoMessage;

	private static readonly IntPtr NativeFieldInfoPtr_doMessageDistanceHorizontal;

	private static readonly IntPtr NativeFieldInfoPtr_doMessageDistanceVertical;

	private static readonly IntPtr NativeFieldInfoPtr_audioSource;

	private static readonly IntPtr NativeFieldInfoPtr_audioVolume;

	private static readonly IntPtr NativeFieldInfoPtr_fake3DAudioDistance;

	private static readonly IntPtr NativeFieldInfoPtr_audioDistanceHorizontal;

	private static readonly IntPtr NativeFieldInfoPtr_audioDistanceVertical;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Public_Void_Vector2i_BlockType_WorldItemBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateWorldItemBase_Public_Void_Vector2i_WorldItemBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_CheckShowMessage_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowRandomSignMessage_Private_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_MessageHidden_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAudioVolume_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform myTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector2i mapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint)) = vector2i;
		}
	}

	public unsafe World.BlockType blockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType)) = blockType;
		}
	}

	public unsafe WorldItemBase worldItemBase
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldItemBase);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldItemBase)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldItemBase));
		}
	}

	public unsafe bool isMessageActive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isMessageActive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isMessageActive)) = flag;
		}
	}

	public unsafe bool shouldDoMessage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldDoMessage);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldDoMessage)) = flag;
		}
	}

	public unsafe int doMessageDistanceHorizontal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doMessageDistanceHorizontal);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doMessageDistanceHorizontal)) = num;
		}
	}

	public unsafe int doMessageDistanceVertical
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doMessageDistanceVertical);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doMessageDistanceVertical)) = num;
		}
	}

	public unsafe AudioSource audioSource
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioSource);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AudioSource>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioSource)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioSource));
		}
	}

	public unsafe float audioVolume
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioVolume);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioVolume)) = num;
		}
	}

	public unsafe Fake3DAudioDistance fake3DAudioDistance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance);
			return *(Fake3DAudioDistance*)num;
		}
		set
		{
			*(Fake3DAudioDistance*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fake3DAudioDistance)) = fake3DAudioDistance;
		}
	}

	public unsafe int audioDistanceHorizontal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioDistanceHorizontal);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioDistanceHorizontal)) = num;
		}
	}

	public unsafe int audioDistanceVertical
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioDistanceVertical);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_audioDistanceVertical)) = num;
		}
	}

	public unsafe bool isStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted)) = flag;
		}
	}

	static BlockExtraBehaviors()
	{
		Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BlockExtraBehaviors");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_mapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "mapPoint");
		NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "blockType");
		NativeFieldInfoPtr_worldItemBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "worldItemBase");
		NativeFieldInfoPtr_isMessageActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "isMessageActive");
		NativeFieldInfoPtr_shouldDoMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "shouldDoMessage");
		NativeFieldInfoPtr_doMessageDistanceHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "doMessageDistanceHorizontal");
		NativeFieldInfoPtr_doMessageDistanceVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "doMessageDistanceVertical");
		NativeFieldInfoPtr_audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "audioSource");
		NativeFieldInfoPtr_audioVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "audioVolume");
		NativeFieldInfoPtr_fake3DAudioDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "fake3DAudioDistance");
		NativeFieldInfoPtr_audioDistanceHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "audioDistanceHorizontal");
		NativeFieldInfoPtr_audioDistanceVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "audioDistanceVertical");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, "isStarted");
		NativeMethodInfoPtr_MyStart_Public_Void_Vector2i_BlockType_WorldItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675871);
		NativeMethodInfoPtr_UpdateWorldItemBase_Public_Void_Vector2i_WorldItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675872);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675873);
		NativeMethodInfoPtr_CheckShowMessage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675874);
		NativeMethodInfoPtr_ShowRandomSignMessage_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675875);
		NativeMethodInfoPtr_MessageHidden_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675876);
		NativeMethodInfoPtr_UpdateAudioVolume_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675877);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr, 100675878);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 188723, RefRangeEnd = 188724, XrefRangeStart = 188705, XrefRangeEnd = 188723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart(Vector2i mapPoint, World.BlockType blockType, WorldItemBase worldItemBase)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldItemBase);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Public_Void_Vector2i_BlockType_WorldItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188724, XrefRangeEnd = 188738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateWorldItemBase(Vector2i mapPoint, WorldItemBase wibUpdate)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wibUpdate);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateWorldItemBase_Public_Void_Vector2i_WorldItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188738, XrefRangeEnd = 188758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckShowMessage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShowMessage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 188784, RefRangeEnd = 188785, XrefRangeStart = 188758, XrefRangeEnd = 188784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShowRandomSignMessage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowRandomSignMessage_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void MessageHidden()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MessageHidden_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 188814, RefRangeEnd = 188815, XrefRangeStart = 188785, XrefRangeEnd = 188814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateAudioVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAudioVolume_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188815, XrefRangeEnd = 188818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockExtraBehaviors()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BlockExtraBehaviors>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BlockExtraBehaviors(IntPtr pointer)
		: base(pointer)
	{
	}
}
