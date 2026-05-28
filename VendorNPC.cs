using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class VendorNPC : MonoBehaviour
{
	public enum VendorNPCBodyAnimationType
	{
		Idle,
		Talk,
		Expression,
		END_OF_ENUM
	}

	[System.Serializable]
	public class VendorNPCPartsArray : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_helper;

		private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCVisualLookType;

		private static readonly System.IntPtr NativeFieldInfoPtr_cardSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_frontPropsSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_frontPropsOffset;

		private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCBodyAnimations;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string helper
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe VendorNPCVisualLookType vendorNPCVisualLookType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookType);
				return *(VendorNPCVisualLookType*)num;
			}
			set
			{
				*(VendorNPCVisualLookType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookType)) = vendorNPCVisualLookType;
			}
		}

		public unsafe Sprite cardSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite eyeLidsSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite frontPropsSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Vector2 frontPropsOffset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsOffset);
				return *(Vector2*)num;
			}
			set
			{
				*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsOffset)) = vector;
			}
		}

		public unsafe Il2CppReferenceArray<VendorNPCBodyAnimationsArray> vendorNPCBodyAnimations
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCBodyAnimations);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VendorNPCBodyAnimationsArray>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCBodyAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static VendorNPCPartsArray()
		{
			Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "VendorNPCPartsArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr);
			NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "helper");
			NativeFieldInfoPtr_vendorNPCVisualLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "vendorNPCVisualLookType");
			NativeFieldInfoPtr_cardSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "cardSprite");
			NativeFieldInfoPtr_eyeLidsSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "eyeLidsSprite");
			NativeFieldInfoPtr_frontPropsSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "frontPropsSprite");
			NativeFieldInfoPtr_frontPropsOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "frontPropsOffset");
			NativeFieldInfoPtr_vendorNPCBodyAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, "vendorNPCBodyAnimations");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr, 100674574);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155450, XrefRangeEnd = 155452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorNPCPartsArray()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorNPCPartsArray>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public VendorNPCPartsArray(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[System.Serializable]
	public class VendorNPCBodyAnimationsArray : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_helper;

		private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCBodyAnimation;

		private static readonly System.IntPtr NativeFieldInfoPtr_sprites;

		private static readonly System.IntPtr NativeFieldInfoPtr_offsets;

		private static readonly System.IntPtr NativeFieldInfoPtr_loop;

		private static readonly System.IntPtr NativeFieldInfoPtr_maxLoopCount;

		private static readonly System.IntPtr NativeFieldInfoPtr_frameRate;

		private static readonly System.IntPtr NativeFieldInfoPtr_shouldLookAtPlayer;

		private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsOffset;

		private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsOffsets;

		private static readonly System.IntPtr NativeFieldInfoPtr_useEyeLidsBlink;

		private static readonly System.IntPtr NativeFieldInfoPtr_nextVendorNPCBodyAnimation;

		private static readonly System.IntPtr NativeFieldInfoPtr_shouldGoNextVendorNPCBodyAnimation;

		private static readonly System.IntPtr NativeFieldInfoPtr_stayInAnimationMinTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_stayInAnimationMaxTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_changeAnimationAfterStayInTime;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string helper
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe VendorNPCBodyAnimationType vendorNPCBodyAnimation
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCBodyAnimation);
				return *(VendorNPCBodyAnimationType*)num;
			}
			set
			{
				*(VendorNPCBodyAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCBodyAnimation)) = vendorNPCBodyAnimationType;
			}
		}

		public unsafe Il2CppReferenceArray<Sprite> sprites
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprites);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<Vector2> offsets
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_offsets);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_offsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe bool loop
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loop);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loop)) = flag;
			}
		}

		public unsafe int maxLoopCount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxLoopCount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxLoopCount)) = num;
			}
		}

		public unsafe int frameRate
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameRate);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameRate)) = num;
			}
		}

		public unsafe bool shouldLookAtPlayer
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldLookAtPlayer);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldLookAtPlayer)) = flag;
			}
		}

		public unsafe Vector2 eyeLidsOffset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsOffset);
				return *(Vector2*)num;
			}
			set
			{
				*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsOffset)) = vector;
			}
		}

		public unsafe Il2CppStructArray<Vector2> eyeLidsOffsets
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsOffsets);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe bool useEyeLidsBlink
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useEyeLidsBlink);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useEyeLidsBlink)) = flag;
			}
		}

		public unsafe VendorNPCBodyAnimationType nextVendorNPCBodyAnimation
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextVendorNPCBodyAnimation);
				return *(VendorNPCBodyAnimationType*)num;
			}
			set
			{
				*(VendorNPCBodyAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextVendorNPCBodyAnimation)) = vendorNPCBodyAnimationType;
			}
		}

		public unsafe bool shouldGoNextVendorNPCBodyAnimation
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldGoNextVendorNPCBodyAnimation);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldGoNextVendorNPCBodyAnimation)) = flag;
			}
		}

		public unsafe float stayInAnimationMinTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stayInAnimationMinTime);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stayInAnimationMinTime)) = num;
			}
		}

		public unsafe float stayInAnimationMaxTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stayInAnimationMaxTime);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stayInAnimationMaxTime)) = num;
			}
		}

		public unsafe bool changeAnimationAfterStayInTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeAnimationAfterStayInTime);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeAnimationAfterStayInTime)) = flag;
			}
		}

		static VendorNPCBodyAnimationsArray()
		{
			Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "VendorNPCBodyAnimationsArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr);
			NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "helper");
			NativeFieldInfoPtr_vendorNPCBodyAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "vendorNPCBodyAnimation");
			NativeFieldInfoPtr_sprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "sprites");
			NativeFieldInfoPtr_offsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "offsets");
			NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "loop");
			NativeFieldInfoPtr_maxLoopCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "maxLoopCount");
			NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "frameRate");
			NativeFieldInfoPtr_shouldLookAtPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "shouldLookAtPlayer");
			NativeFieldInfoPtr_eyeLidsOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "eyeLidsOffset");
			NativeFieldInfoPtr_eyeLidsOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "eyeLidsOffsets");
			NativeFieldInfoPtr_useEyeLidsBlink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "useEyeLidsBlink");
			NativeFieldInfoPtr_nextVendorNPCBodyAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "nextVendorNPCBodyAnimation");
			NativeFieldInfoPtr_shouldGoNextVendorNPCBodyAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "shouldGoNextVendorNPCBodyAnimation");
			NativeFieldInfoPtr_stayInAnimationMinTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "stayInAnimationMinTime");
			NativeFieldInfoPtr_stayInAnimationMaxTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "stayInAnimationMaxTime");
			NativeFieldInfoPtr_changeAnimationAfterStayInTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, "changeAnimationAfterStayInTime");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr, 100674575);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155452, XrefRangeEnd = 155454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VendorNPCBodyAnimationsArray()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorNPCBodyAnimationsArray>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public VendorNPCBodyAnimationsArray(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCVisualLookType;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCVisualLookTypeIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCParts;

	private static readonly System.IntPtr NativeFieldInfoPtr_directionTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_rightDirection;

	private static readonly System.IntPtr NativeFieldInfoPtr_leftDirection;

	private static readonly System.IntPtr NativeFieldInfoPtr_wrapperTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyTransformOriginalLocalPosition;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodySpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLids;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_frontPropsTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_frontPropsSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_isBodyPlaying;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyAnimationIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyAnimationTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyTimeToStayInOneFrame;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyCurrentFrameNumber;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyLoopCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsCurrentFrameNumber;

	private static readonly System.IntPtr NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_isBlinking;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainAnimationChangeAnimationTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainAnimationChangeAnimationTimeCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldChangeMainAnimationAfterTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCNextBodyAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentDirection;

	private static readonly System.IntPtr NativeFieldInfoPtr_wantedMessage;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldDoMessage;

	private static readonly System.IntPtr NativeFieldInfoPtr_doMessageDistanceHorizontal;

	private static readonly System.IntPtr NativeFieldInfoPtr_doMessageDistanceVertical;

	private static readonly System.IntPtr NativeFieldInfoPtr_shoulShowInfoNPCNewIcon;

	private static readonly System.IntPtr NativeFieldInfoPtr_infoNPCNewIcon;

	private static readonly System.IntPtr NativeFieldInfoPtr_mapPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_isMessageActive;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMyTransform_Public_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Public_Void_VendorNPCVisualLookType_Vector2i_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateShowNewIconFlag_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyBodyUpdate_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BodyUpdateHelper_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldBodyLookAtPlayer_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayBodyAnimation_Public_Void_VendorNPCBodyAnimationType_Single_VendorNPCBodyAnimationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChangeAnimationAfterTimeHelper_Private_Void_Single_VendorNPCBodyAnimationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LookAtDirection_Public_Void_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceUpdateEyeLids_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMessageActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MessageHidden_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsNewIconActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HideNewIcon_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckIfNewIconShouldBeShownAgain_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowNewIcon_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform myTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe VendorNPCVisualLookType vendorNPCVisualLookType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookType);
			return *(VendorNPCVisualLookType*)num;
		}
		set
		{
			*(VendorNPCVisualLookType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookType)) = vendorNPCVisualLookType;
		}
	}

	public unsafe int vendorNPCVisualLookTypeIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookTypeIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookTypeIndex)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<VendorNPCPartsArray> vendorNPCParts
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCParts);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VendorNPCPartsArray>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCParts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Transform directionTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector3 rightDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightDirection);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightDirection)) = vector;
		}
	}

	public unsafe Vector3 leftDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_leftDirection);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_leftDirection)) = vector;
		}
	}

	public unsafe Transform wrapperTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Transform bodyTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector2 bodyTransformOriginalLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransformOriginalLocalPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransformOriginalLocalPosition)) = vector;
		}
	}

	public unsafe SpriteRenderer bodySpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodySpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodySpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe GameObject eyeLids
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLids);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLids)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe SpriteRenderer eyeLidsSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe Transform frontPropsTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe SpriteRenderer frontPropsSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frontPropsSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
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

	public unsafe bool isBodyPlaying
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBodyPlaying);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBodyPlaying)) = flag;
		}
	}

	public unsafe int bodyAnimationIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyAnimationIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyAnimationIndex)) = num;
		}
	}

	public unsafe float bodyAnimationTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyAnimationTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyAnimationTime)) = num;
		}
	}

	public unsafe float bodyTimeToStayInOneFrame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTimeToStayInOneFrame);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTimeToStayInOneFrame)) = num;
		}
	}

	public unsafe int bodyCurrentFrameNumber
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyCurrentFrameNumber);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyCurrentFrameNumber)) = num;
		}
	}

	public unsafe int bodyLoopCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyLoopCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyLoopCounter)) = num;
		}
	}

	public unsafe int eyeLidsCurrentFrameNumber
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsCurrentFrameNumber);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsCurrentFrameNumber)) = num;
		}
	}

	public unsafe float doEyeLidsBlinkCooldownCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter)) = num;
		}
	}

	public unsafe bool isBlinking
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlinking);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlinking)) = flag;
		}
	}

	public unsafe float mainAnimationChangeAnimationTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainAnimationChangeAnimationTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainAnimationChangeAnimationTime)) = num;
		}
	}

	public unsafe float mainAnimationChangeAnimationTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainAnimationChangeAnimationTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainAnimationChangeAnimationTimeCounter)) = num;
		}
	}

	public unsafe bool shouldChangeMainAnimationAfterTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldChangeMainAnimationAfterTime);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldChangeMainAnimationAfterTime)) = flag;
		}
	}

	public unsafe VendorNPCBodyAnimationType vendorNPCNextBodyAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCNextBodyAnimation);
			return *(VendorNPCBodyAnimationType*)num;
		}
		set
		{
			*(VendorNPCBodyAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCNextBodyAnimation)) = vendorNPCBodyAnimationType;
		}
	}

	public unsafe BlockDirection currentDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentDirection);
			return *(BlockDirection*)num;
		}
		set
		{
			*(BlockDirection*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentDirection)) = blockDirection;
		}
	}

	public unsafe string wantedMessage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedMessage);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedMessage)), IL2CPP.ManagedStringToIl2Cpp(text));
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

	public unsafe bool shoulShowInfoNPCNewIcon
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shoulShowInfoNPCNewIcon);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shoulShowInfoNPCNewIcon)) = flag;
		}
	}

	public unsafe InfoNPCNewIcon infoNPCNewIcon
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPCNewIcon);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InfoNPCNewIcon>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPCNewIcon)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)infoNPCNewIcon));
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

	static VendorNPC()
	{
		Il2CppClassPointerStore<VendorNPC>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "VendorNPC");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_vendorNPCVisualLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "vendorNPCVisualLookType");
		NativeFieldInfoPtr_vendorNPCVisualLookTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "vendorNPCVisualLookTypeIndex");
		NativeFieldInfoPtr_vendorNPCParts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "vendorNPCParts");
		NativeFieldInfoPtr_directionTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "directionTransform");
		NativeFieldInfoPtr_rightDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "rightDirection");
		NativeFieldInfoPtr_leftDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "leftDirection");
		NativeFieldInfoPtr_wrapperTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "wrapperTransform");
		NativeFieldInfoPtr_bodyTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyTransform");
		NativeFieldInfoPtr_bodyTransformOriginalLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyTransformOriginalLocalPosition");
		NativeFieldInfoPtr_bodySpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodySpriteRenderer");
		NativeFieldInfoPtr_eyeLids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "eyeLids");
		NativeFieldInfoPtr_eyeLidsSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "eyeLidsSpriteRenderer");
		NativeFieldInfoPtr_frontPropsTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "frontPropsTransform");
		NativeFieldInfoPtr_frontPropsSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "frontPropsSpriteRenderer");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_isBodyPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "isBodyPlaying");
		NativeFieldInfoPtr_bodyAnimationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyAnimationIndex");
		NativeFieldInfoPtr_bodyAnimationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyAnimationTime");
		NativeFieldInfoPtr_bodyTimeToStayInOneFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyTimeToStayInOneFrame");
		NativeFieldInfoPtr_bodyCurrentFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyCurrentFrameNumber");
		NativeFieldInfoPtr_bodyLoopCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "bodyLoopCounter");
		NativeFieldInfoPtr_eyeLidsCurrentFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "eyeLidsCurrentFrameNumber");
		NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "doEyeLidsBlinkCooldownCounter");
		NativeFieldInfoPtr_isBlinking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "isBlinking");
		NativeFieldInfoPtr_mainAnimationChangeAnimationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "mainAnimationChangeAnimationTime");
		NativeFieldInfoPtr_mainAnimationChangeAnimationTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "mainAnimationChangeAnimationTimeCounter");
		NativeFieldInfoPtr_shouldChangeMainAnimationAfterTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "shouldChangeMainAnimationAfterTime");
		NativeFieldInfoPtr_vendorNPCNextBodyAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "vendorNPCNextBodyAnimation");
		NativeFieldInfoPtr_currentDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "currentDirection");
		NativeFieldInfoPtr_wantedMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "wantedMessage");
		NativeFieldInfoPtr_shouldDoMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "shouldDoMessage");
		NativeFieldInfoPtr_doMessageDistanceHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "doMessageDistanceHorizontal");
		NativeFieldInfoPtr_doMessageDistanceVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "doMessageDistanceVertical");
		NativeFieldInfoPtr_shoulShowInfoNPCNewIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "shoulShowInfoNPCNewIcon");
		NativeFieldInfoPtr_infoNPCNewIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "infoNPCNewIcon");
		NativeFieldInfoPtr_mapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "mapPoint");
		NativeFieldInfoPtr_isMessageActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, "isMessageActive");
		NativeMethodInfoPtr_GetMyTransform_Public_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674553);
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674554);
		NativeMethodInfoPtr_Init_Public_Void_VendorNPCVisualLookType_Vector2i_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674555);
		NativeMethodInfoPtr_UpdateShowNewIconFlag_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674556);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674557);
		NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674558);
		NativeMethodInfoPtr_MyBodyUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674559);
		NativeMethodInfoPtr_BodyUpdateHelper_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674560);
		NativeMethodInfoPtr_ShouldBodyLookAtPlayer_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674561);
		NativeMethodInfoPtr_PlayBodyAnimation_Public_Void_VendorNPCBodyAnimationType_Single_VendorNPCBodyAnimationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674562);
		NativeMethodInfoPtr_ChangeAnimationAfterTimeHelper_Private_Void_Single_VendorNPCBodyAnimationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674563);
		NativeMethodInfoPtr_LookAtDirection_Public_Void_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674564);
		NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674565);
		NativeMethodInfoPtr_ForceUpdateEyeLids_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674566);
		NativeMethodInfoPtr_IsMessageActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674567);
		NativeMethodInfoPtr_MessageHidden_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674568);
		NativeMethodInfoPtr_IsNewIconActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674569);
		NativeMethodInfoPtr_HideNewIcon_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674570);
		NativeMethodInfoPtr_CheckIfNewIconShouldBeShownAgain_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674571);
		NativeMethodInfoPtr_ShowNewIcon_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674572);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr, 100674573);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Transform GetMyTransform()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMyTransform_Public_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155484, RefRangeEnd = 155485, XrefRangeStart = 155454, XrefRangeEnd = 155484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(VendorNPCVisualLookType vendorNPCVisualLookType, Vector2i mapPoint, bool showNewIconInWorld)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&vendorNPCVisualLookType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &showNewIconInWorld;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_VendorNPCVisualLookType_Vector2i_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155485, XrefRangeEnd = 155487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateShowNewIconFlag(bool showNewIconInWorld)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&showNewIconInWorld);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateShowNewIconFlag_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155487, XrefRangeEnd = 155549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155549, XrefRangeEnd = 155556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FixedUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 155557, RefRangeEnd = 155559, XrefRangeStart = 155556, XrefRangeEnd = 155557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyBodyUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyBodyUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155567, RefRangeEnd = 155568, XrefRangeStart = 155559, XrefRangeEnd = 155567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BodyUpdateHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BodyUpdateHelper_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool ShouldBodyLookAtPlayer()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldBodyLookAtPlayer_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 155587, RefRangeEnd = 155590, XrefRangeStart = 155568, XrefRangeEnd = 155587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayBodyAnimation(VendorNPCBodyAnimationType vendorNPCBodyAnimation, float changeAnimationAfterTime = 0f, VendorNPCBodyAnimationType questNPCNextBodyAnimation = VendorNPCBodyAnimationType.Idle)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&vendorNPCBodyAnimation);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &changeAnimationAfterTime;
		*(VendorNPCBodyAnimationType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &questNPCNextBodyAnimation;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayBodyAnimation_Public_Void_VendorNPCBodyAnimationType_Single_VendorNPCBodyAnimationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 155591, RefRangeEnd = 155593, XrefRangeStart = 155590, XrefRangeEnd = 155591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeAnimationAfterTimeHelper(float changeAnimationAfterTime, VendorNPCBodyAnimationType vendorNPCBodyAnimation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&changeAnimationAfterTime);
		*(VendorNPCBodyAnimationType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &vendorNPCBodyAnimation;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeAnimationAfterTimeHelper_Private_Void_Single_VendorNPCBodyAnimationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 155605, RefRangeEnd = 155607, XrefRangeStart = 155593, XrefRangeEnd = 155605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LookAtDirection(BlockDirection direction)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&direction);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LookAtDirection_Public_Void_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155645, RefRangeEnd = 155646, XrefRangeStart = 155607, XrefRangeEnd = 155645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateEyeLids()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155646, XrefRangeEnd = 155660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForceUpdateEyeLids(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceUpdateEyeLids_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool IsMessageActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMessageActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155660, XrefRangeEnd = 155664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MessageHidden()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MessageHidden_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 155674, RefRangeEnd = 155680, XrefRangeStart = 155664, XrefRangeEnd = 155674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsNewIconActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsNewIconActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 155692, RefRangeEnd = 155697, XrefRangeStart = 155680, XrefRangeEnd = 155692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideNewIcon()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideNewIcon_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155697, XrefRangeEnd = 155704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckIfNewIconShouldBeShownAgain()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckIfNewIconShouldBeShownAgain_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 155714, RefRangeEnd = 155717, XrefRangeStart = 155704, XrefRangeEnd = 155714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowNewIcon()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowNewIcon_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155717, XrefRangeEnd = 155722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VendorNPC()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorNPC>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public VendorNPC(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
