using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AIPacketSpawn : AIPacketBase
{
	private static readonly IntPtr NativeFieldInfoPtr_behaviorTimestampInTicks;

	private static readonly IntPtr NativeFieldInfoPtr_enemyType;

	private static readonly IntPtr NativeFieldInfoPtr_direction;

	private static readonly IntPtr NativeFieldInfoPtr_spawnX;

	private static readonly IntPtr NativeFieldInfoPtr_spawnY;

	private static readonly IntPtr NativeFieldInfoPtr_velocityX;

	private static readonly IntPtr NativeFieldInfoPtr_velocityY;

	private static readonly IntPtr NativeFieldInfoPtr_totalMoveDistance;

	private static readonly IntPtr NativeFieldInfoPtr_parentID;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_AIEnemyType_AIEnemyDirection_Single_Single_Single_Single_Single_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetEnemyType_Public_AIEnemyType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetDirection_Public_AIEnemyDirection_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSpawnX_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSpawnY_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetVelocityX_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetVelocityY_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTotalMoveDistance_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetParentID_Public_Int32_0;

	public unsafe long behaviorTimestampInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorTimestampInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorTimestampInTicks)) = num;
		}
	}

	public unsafe short enemyType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enemyType);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enemyType)) = num;
		}
	}

	public unsafe byte direction
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_direction);
			return *(byte*)num;
		}
		set
		{
			*(byte*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_direction)) = b;
		}
	}

	public unsafe float spawnX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnX)) = num;
		}
	}

	public unsafe float spawnY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnY)) = num;
		}
	}

	public unsafe float velocityX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocityX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocityX)) = num;
		}
	}

	public unsafe float velocityY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocityY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocityY)) = num;
		}
	}

	public unsafe float totalMoveDistance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalMoveDistance);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalMoveDistance)) = num;
		}
	}

	public unsafe int parentID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentID);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentID)) = num;
		}
	}

	static AIPacketSpawn()
	{
		Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPacketSpawn");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr);
		NativeFieldInfoPtr_behaviorTimestampInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "behaviorTimestampInTicks");
		NativeFieldInfoPtr_enemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "enemyType");
		NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "direction");
		NativeFieldInfoPtr_spawnX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "spawnX");
		NativeFieldInfoPtr_spawnY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "spawnY");
		NativeFieldInfoPtr_velocityX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "velocityX");
		NativeFieldInfoPtr_velocityY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "velocityY");
		NativeFieldInfoPtr_totalMoveDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "totalMoveDistance");
		NativeFieldInfoPtr_parentID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, "parentID");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_AIEnemyType_AIEnemyDirection_Single_Single_Single_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664547);
		NativeMethodInfoPtr_GetEnemyType_Public_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664548);
		NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664549);
		NativeMethodInfoPtr_GetDirection_Public_AIEnemyDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664550);
		NativeMethodInfoPtr_GetSpawnX_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664551);
		NativeMethodInfoPtr_GetSpawnY_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664552);
		NativeMethodInfoPtr_GetVelocityX_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664553);
		NativeMethodInfoPtr_GetVelocityY_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664554);
		NativeMethodInfoPtr_GetTotalMoveDistance_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664555);
		NativeMethodInfoPtr_GetParentID_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr, 100664556);
	}

	[CallerCount(0)]
	public unsafe AIPacketSpawn(int id, long behaviorTimestampInTicks, AIEnemyType type, AIEnemyDirection direction, float spawnX, float spawnY, float velocityX, float velocityY, float totalMoveDistance, int parentID)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPacketSpawn>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[10];
		*ptr = (nint)(&id);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &behaviorTimestampInTicks;
		*(AIEnemyType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &type;
		*(AIEnemyDirection**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &direction;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &spawnX;
		*(float**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &spawnY;
		*(float**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &velocityX;
		*(float**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = &velocityY;
		*(float**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(IntPtr)))) = &totalMoveDistance;
		*(int**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(IntPtr)))) = &parentID;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_AIEnemyType_AIEnemyDirection_Single_Single_Single_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe AIEnemyType GetEnemyType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEnemyType_Public_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe long GetBehaviorStartTimestampInTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe AIEnemyDirection GetDirection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDirection_Public_AIEnemyDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyDirection*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetSpawnX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpawnX_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetSpawnY()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpawnY_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetVelocityX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVelocityX_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetVelocityY()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVelocityY_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetTotalMoveDistance()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalMoveDistance_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetParentID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetParentID_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public AIPacketSpawn(IntPtr pointer)
		: base(pointer)
	{
	}
}
