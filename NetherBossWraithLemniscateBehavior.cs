using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public class NetherBossWraithLemniscateBehavior : AIBehavior
{
	private static readonly System.IntPtr NativeFieldInfoPtr_velocity;

	private static readonly System.IntPtr NativeFieldInfoPtr_patternType;

	private static readonly System.IntPtr NativeFieldInfoPtr_patternCustomParameters;

	private static readonly System.IntPtr NativeFieldInfoPtr_homePointX;

	private static readonly System.IntPtr NativeFieldInfoPtr_homePointY;

	private static readonly System.IntPtr NativeFieldInfoPtr_guardedMapPoints;

	private static readonly System.IntPtr NativeFieldInfoPtr_fleeTimeInSeconds;

	private static readonly System.IntPtr NativeFieldInfoPtr_hasGuardedMapPoints;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileAngleType;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTimeSeenPlayers;

	private static readonly System.IntPtr NativeFieldInfoPtr_timeSinceLastMapAggroCheckUpdateInSeconds;

	private static readonly System.IntPtr NativeFieldInfoPtr_stopTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_initialWaitTimeInTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_accelerationTimeInTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileType;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireInterval;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireIntervalTimer;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileAngle;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileVelocity;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileLifetime;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileXOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_projectileYOffset;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartAction_Protected_Virtual_Final_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopAction_Protected_Virtual_Final_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearParameters_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopWhenReady_Public_Virtual_Final_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateMovement_Private_Void_World_Double_0;

	public unsafe double velocity
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocity);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocity)) = num;
		}
	}

	public unsafe PatternType patternType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_patternType);
			return *(PatternType*)num;
		}
		set
		{
			*(PatternType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_patternType)) = patternType;
		}
	}

	public unsafe Il2CppStructArray<float> patternCustomParameters
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_patternCustomParameters);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_patternCustomParameters)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float homePointX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_homePointX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_homePointX)) = num;
		}
	}

	public unsafe float homePointY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_homePointY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_homePointY)) = num;
		}
	}

	public unsafe Il2CppStructArray<Vector2i> guardedMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_guardedMapPoints);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2i>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_guardedMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float fleeTimeInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fleeTimeInSeconds);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fleeTimeInSeconds)) = num;
		}
	}

	public unsafe bool hasGuardedMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hasGuardedMapPoints);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hasGuardedMapPoints)) = flag;
		}
	}

	public unsafe int projectileAngleType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAngleType);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAngleType)) = num;
		}
	}

	public unsafe Il2CppSystem.DateTime lastTimeSeenPlayers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTimeSeenPlayers);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTimeSeenPlayers)) = dateTime;
		}
	}

	public unsafe double timeSinceLastMapAggroCheckUpdateInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timeSinceLastMapAggroCheckUpdateInSeconds);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timeSinceLastMapAggroCheckUpdateInSeconds)) = num;
		}
	}

	public unsafe long stopTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stopTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stopTicks)) = num;
		}
	}

	public unsafe long initialWaitTimeInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTimeInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTimeInTicks)) = num;
		}
	}

	public unsafe long accelerationTimeInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_accelerationTimeInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_accelerationTimeInTicks)) = num;
		}
	}

	public unsafe AIEnemyType projectileType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileType);
			return *(AIEnemyType*)num;
		}
		set
		{
			*(AIEnemyType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileType)) = aIEnemyType;
		}
	}

	public unsafe int projectileCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileCount)) = num;
		}
	}

	public unsafe float fireInterval
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireInterval);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireInterval)) = num;
		}
	}

	public unsafe float fireIntervalTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireIntervalTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireIntervalTimer)) = num;
		}
	}

	public unsafe float projectileAngle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAngle);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAngle)) = num;
		}
	}

	public unsafe float projectileVelocity
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileVelocity);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileVelocity)) = num;
		}
	}

	public unsafe float projectileLifetime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileLifetime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileLifetime)) = num;
		}
	}

	public unsafe float projectileXOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileXOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileXOffset)) = num;
		}
	}

	public unsafe float projectileYOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileYOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileYOffset)) = num;
		}
	}

	static NetherBossWraithLemniscateBehavior()
	{
		Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NetherBossWraithLemniscateBehavior");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr);
		NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "velocity");
		NativeFieldInfoPtr_patternType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "patternType");
		NativeFieldInfoPtr_patternCustomParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "patternCustomParameters");
		NativeFieldInfoPtr_homePointX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "homePointX");
		NativeFieldInfoPtr_homePointY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "homePointY");
		NativeFieldInfoPtr_guardedMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "guardedMapPoints");
		NativeFieldInfoPtr_fleeTimeInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "fleeTimeInSeconds");
		NativeFieldInfoPtr_hasGuardedMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "hasGuardedMapPoints");
		NativeFieldInfoPtr_projectileAngleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileAngleType");
		NativeFieldInfoPtr_lastTimeSeenPlayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "lastTimeSeenPlayers");
		NativeFieldInfoPtr_timeSinceLastMapAggroCheckUpdateInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "timeSinceLastMapAggroCheckUpdateInSeconds");
		NativeFieldInfoPtr_stopTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "stopTicks");
		NativeFieldInfoPtr_initialWaitTimeInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "initialWaitTimeInTicks");
		NativeFieldInfoPtr_accelerationTimeInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "accelerationTimeInTicks");
		NativeFieldInfoPtr_projectileType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileType");
		NativeFieldInfoPtr_projectileCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileCount");
		NativeFieldInfoPtr_fireInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "fireInterval");
		NativeFieldInfoPtr_fireIntervalTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "fireIntervalTimer");
		NativeFieldInfoPtr_projectileAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileAngle");
		NativeFieldInfoPtr_projectileVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileVelocity");
		NativeFieldInfoPtr_projectileLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileLifetime");
		NativeFieldInfoPtr_projectileXOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileXOffset");
		NativeFieldInfoPtr_projectileYOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, "projectileYOffset");
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664613);
		NativeMethodInfoPtr_StartAction_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664614);
		NativeMethodInfoPtr_StopAction_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664615);
		NativeMethodInfoPtr_ClearParameters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664616);
		NativeMethodInfoPtr_StopWhenReady_Public_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664617);
		NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664618);
		NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664619);
		NativeMethodInfoPtr_UpdateMovement_Private_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr, 100664620);
	}

	[CallerCount(0)]
	public unsafe NetherBossWraithLemniscateBehavior(AIBase parent)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NetherBossWraithLemniscateBehavior>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11674, XrefRangeEnd = 11679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void StartAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartAction_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11679, XrefRangeEnd = 11680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void StopAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopAction_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 11680, RefRangeEnd = 11682, XrefRangeStart = 11680, XrefRangeEnd = 11680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearParameters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11682, XrefRangeEnd = 11692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void StopWhenReady()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopWhenReady_Public_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11692, XrefRangeEnd = 11700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool UpdateParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11700, XrefRangeEnd = 11701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Update(World world, double deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &deltaTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 11712, RefRangeEnd = 11713, XrefRangeStart = 11701, XrefRangeEnd = 11712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateMovement(World world, double deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &deltaTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateMovement_Private_Void_World_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public NetherBossWraithLemniscateBehavior(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
