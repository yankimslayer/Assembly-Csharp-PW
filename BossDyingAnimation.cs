using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class BossDyingAnimation : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly IntPtr NativeFieldInfoPtr_directionWrapperTransform;

	private static readonly IntPtr NativeFieldInfoPtr_directionWrapperOriginalLocalPosition;

	private static readonly IntPtr NativeFieldInfoPtr_spriteGameObjects;

	private static readonly IntPtr NativeFieldInfoPtr_spriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_bodyTopDyingSprite;

	private static readonly IntPtr NativeFieldInfoPtr_particlesCenterPoint;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeFieldInfoPtr_smallParticlesSpawnDistanceMax;

	private static readonly IntPtr NativeFieldInfoPtr_waitTimeForLargeParticle;

	private static readonly IntPtr NativeFieldInfoPtr_waitTimeForSmallParticle;

	private static readonly IntPtr NativeFieldInfoPtr_smallParticlesMinWaitTime;

	private static readonly IntPtr NativeFieldInfoPtr_smallParticlesMaxWaitTime;

	private static readonly IntPtr NativeFieldInfoPtr_largeParticleWaitTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_smallParticleWaitTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_destroyDelay;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemyType;

	private static readonly IntPtr NativeFieldInfoPtr_shakeAmplitude;

	private static readonly IntPtr NativeFieldInfoPtr_shakeFrequency;

	private static readonly IntPtr NativeFieldInfoPtr_shakeOctaves;

	private static readonly IntPtr NativeFieldInfoPtr_shakePersistance;

	private static readonly IntPtr NativeFieldInfoPtr_shakeLacunarity;

	private static readonly IntPtr NativeFieldInfoPtr_shakeBurstFrequency;

	private static readonly IntPtr NativeFieldInfoPtr_shakeBurstContrast;

	private static readonly IntPtr NativeFieldInfoPtr_isShakeActive;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_AIEnemyType_Transform_Il2CppReferenceArray_1_GameObject_Il2CppReferenceArray_1_SpriteRenderer_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShakeUpdate_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateShake_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Shake2D_Private_Vector3_Single_Single_Int32_Single_Single_Single_Int32_Single_0;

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

	public unsafe Transform directionWrapperTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionWrapperTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionWrapperTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector3 directionWrapperOriginalLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionWrapperOriginalLocalPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionWrapperOriginalLocalPosition)) = vector;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> spriteGameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteGameObjects);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteGameObjects)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<SpriteRenderer> spriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteRenderer>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Sprite bodyTopDyingSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTopDyingSprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTopDyingSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Transform particlesCenterPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_particlesCenterPoint);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_particlesCenterPoint)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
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

	public unsafe float smallParticlesSpawnDistanceMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticlesSpawnDistanceMax);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticlesSpawnDistanceMax)) = num;
		}
	}

	public unsafe float waitTimeForLargeParticle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitTimeForLargeParticle);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitTimeForLargeParticle)) = num;
		}
	}

	public unsafe float waitTimeForSmallParticle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitTimeForSmallParticle);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitTimeForSmallParticle)) = num;
		}
	}

	public unsafe float smallParticlesMinWaitTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticlesMinWaitTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticlesMinWaitTime)) = num;
		}
	}

	public unsafe float smallParticlesMaxWaitTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticlesMaxWaitTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticlesMaxWaitTime)) = num;
		}
	}

	public unsafe float largeParticleWaitTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeParticleWaitTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_largeParticleWaitTimeCounter)) = num;
		}
	}

	public unsafe float smallParticleWaitTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticleWaitTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_smallParticleWaitTimeCounter)) = num;
		}
	}

	public unsafe float destroyDelay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyDelay);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyDelay)) = num;
		}
	}

	public unsafe AIEnemyType aiEnemyType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType);
			return *(AIEnemyType*)num;
		}
		set
		{
			*(AIEnemyType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType)) = aIEnemyType;
		}
	}

	public unsafe float shakeAmplitude
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeAmplitude);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeAmplitude)) = num;
		}
	}

	public unsafe float shakeFrequency
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeFrequency);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeFrequency)) = num;
		}
	}

	public unsafe int shakeOctaves
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeOctaves);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeOctaves)) = num;
		}
	}

	public unsafe float shakePersistance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakePersistance);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakePersistance)) = num;
		}
	}

	public unsafe float shakeLacunarity
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeLacunarity);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeLacunarity)) = num;
		}
	}

	public unsafe float shakeBurstFrequency
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeBurstFrequency);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeBurstFrequency)) = num;
		}
	}

	public unsafe int shakeBurstContrast
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeBurstContrast);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shakeBurstContrast)) = num;
		}
	}

	public unsafe bool isShakeActive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShakeActive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShakeActive)) = flag;
		}
	}

	static BossDyingAnimation()
	{
		Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BossDyingAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_directionWrapperTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "directionWrapperTransform");
		NativeFieldInfoPtr_directionWrapperOriginalLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "directionWrapperOriginalLocalPosition");
		NativeFieldInfoPtr_spriteGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "spriteGameObjects");
		NativeFieldInfoPtr_spriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "spriteRenderers");
		NativeFieldInfoPtr_bodyTopDyingSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "bodyTopDyingSprite");
		NativeFieldInfoPtr_particlesCenterPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "particlesCenterPoint");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_smallParticlesSpawnDistanceMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "smallParticlesSpawnDistanceMax");
		NativeFieldInfoPtr_waitTimeForLargeParticle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "waitTimeForLargeParticle");
		NativeFieldInfoPtr_waitTimeForSmallParticle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "waitTimeForSmallParticle");
		NativeFieldInfoPtr_smallParticlesMinWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "smallParticlesMinWaitTime");
		NativeFieldInfoPtr_smallParticlesMaxWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "smallParticlesMaxWaitTime");
		NativeFieldInfoPtr_largeParticleWaitTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "largeParticleWaitTimeCounter");
		NativeFieldInfoPtr_smallParticleWaitTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "smallParticleWaitTimeCounter");
		NativeFieldInfoPtr_destroyDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "destroyDelay");
		NativeFieldInfoPtr_aiEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "aiEnemyType");
		NativeFieldInfoPtr_shakeAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakeAmplitude");
		NativeFieldInfoPtr_shakeFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakeFrequency");
		NativeFieldInfoPtr_shakeOctaves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakeOctaves");
		NativeFieldInfoPtr_shakePersistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakePersistance");
		NativeFieldInfoPtr_shakeLacunarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakeLacunarity");
		NativeFieldInfoPtr_shakeBurstFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakeBurstFrequency");
		NativeFieldInfoPtr_shakeBurstContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "shakeBurstContrast");
		NativeFieldInfoPtr_isShakeActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, "isShakeActive");
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, 100664065);
		NativeMethodInfoPtr_Init_Public_Void_AIEnemyType_Transform_Il2CppReferenceArray_1_GameObject_Il2CppReferenceArray_1_SpriteRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, 100664066);
		NativeMethodInfoPtr_ShakeUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, 100664067);
		NativeMethodInfoPtr_ActivateShake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, 100664068);
		NativeMethodInfoPtr_Shake2D_Private_Vector3_Single_Single_Int32_Single_Single_Single_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, 100664069);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr, 100664070);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5749, XrefRangeEnd = 5812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 5861, RefRangeEnd = 5862, XrefRangeStart = 5812, XrefRangeEnd = 5861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(AIEnemyType aiEnemyType, Transform directionWrapper, Il2CppReferenceArray<GameObject> originalSpriteGameObjects, Il2CppReferenceArray<SpriteRenderer> originalSpriteRenderers)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&aiEnemyType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)directionWrapper);
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)originalSpriteGameObjects);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)originalSpriteRenderers);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_AIEnemyType_Transform_Il2CppReferenceArray_1_GameObject_Il2CppReferenceArray_1_SpriteRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5862, XrefRangeEnd = 5868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShakeUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShakeUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ActivateShake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateShake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 5875, RefRangeEnd = 5877, XrefRangeStart = 5868, XrefRangeEnd = 5875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 Shake2D(float amplitude, float frequency, int octaves, float persistance, float lacunarity, float burstFrequency, int burstContrast, float time)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[8];
		*ptr = (nint)(&amplitude);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frequency;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &octaves;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &persistance;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &lacunarity;
		*(float**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &burstFrequency;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &burstContrast;
		*(float**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = &time;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Shake2D_Private_Vector3_Single_Single_Int32_Single_Single_Single_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5877, XrefRangeEnd = 5880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BossDyingAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossDyingAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BossDyingAnimation(IntPtr pointer)
		: base(pointer)
	{
	}
}
