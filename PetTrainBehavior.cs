using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

public class PetTrainBehavior : AIPetBehavior
{
	private static readonly IntPtr NativeFieldInfoPtr_currentAIPetTrainingType;

	private static readonly IntPtr NativeFieldInfoPtr_oldAIPetTrainingType;

	private static readonly IntPtr NativeFieldInfoPtr_lastTrainingWasSuccess;

	private static readonly IntPtr NativeFieldInfoPtr_isAtEndPoint;

	private static readonly IntPtr NativeFieldInfoPtr_stopCurrentTrainingTime;

	private static readonly IntPtr NativeFieldInfoPtr_stopCurrentTrainingTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_potentialMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_potentialGroundMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_targetMapPointX;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIPetBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentAIPetTrainingType_Public_AIPetTrainingType_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsAtEndPoint_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_CanStartNextTraining_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTrainingSuccess_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_World_Double_0;

	public unsafe AIPetTrainingType currentAIPetTrainingType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAIPetTrainingType);
			return *(AIPetTrainingType*)num;
		}
		set
		{
			*(AIPetTrainingType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAIPetTrainingType)) = aIPetTrainingType;
		}
	}

	public unsafe AIPetTrainingType oldAIPetTrainingType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_oldAIPetTrainingType);
			return *(AIPetTrainingType*)num;
		}
		set
		{
			*(AIPetTrainingType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_oldAIPetTrainingType)) = aIPetTrainingType;
		}
	}

	public unsafe float lastTrainingWasSuccess
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTrainingWasSuccess);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTrainingWasSuccess)) = num;
		}
	}

	public unsafe bool isAtEndPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAtEndPoint);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAtEndPoint)) = flag;
		}
	}

	public unsafe double stopCurrentTrainingTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stopCurrentTrainingTime);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stopCurrentTrainingTime)) = num;
		}
	}

	public unsafe double stopCurrentTrainingTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stopCurrentTrainingTimeCounter);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stopCurrentTrainingTimeCounter)) = num;
		}
	}

	public unsafe Il2CppStructArray<Vector2i> potentialMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potentialMapPoints);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2i>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potentialMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2i> potentialGroundMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potentialGroundMapPoints);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2i>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potentialGroundMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float targetMapPointX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPointX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPointX)) = num;
		}
	}

	static PetTrainBehavior()
	{
		Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetTrainBehavior");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr);
		NativeFieldInfoPtr_currentAIPetTrainingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "currentAIPetTrainingType");
		NativeFieldInfoPtr_oldAIPetTrainingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "oldAIPetTrainingType");
		NativeFieldInfoPtr_lastTrainingWasSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "lastTrainingWasSuccess");
		NativeFieldInfoPtr_isAtEndPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "isAtEndPoint");
		NativeFieldInfoPtr_stopCurrentTrainingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "stopCurrentTrainingTime");
		NativeFieldInfoPtr_stopCurrentTrainingTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "stopCurrentTrainingTimeCounter");
		NativeFieldInfoPtr_potentialMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "potentialMapPoints");
		NativeFieldInfoPtr_potentialGroundMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "potentialGroundMapPoints");
		NativeFieldInfoPtr_targetMapPointX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, "targetMapPointX");
		NativeMethodInfoPtr__ctor_Public_Void_AIPetBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677728);
		NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677729);
		NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677730);
		NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677731);
		NativeMethodInfoPtr_GetCurrentAIPetTrainingType_Public_AIPetTrainingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677732);
		NativeMethodInfoPtr_IsAtEndPoint_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677733);
		NativeMethodInfoPtr_CanStartNextTraining_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677734);
		NativeMethodInfoPtr_GetTrainingSuccess_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677735);
		NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr, 100677736);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 250870, RefRangeEnd = 250873, XrefRangeStart = 250865, XrefRangeEnd = 250870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetTrainBehavior(AIPetBase parent)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetTrainBehavior>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIPetBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override void StartAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override void StopAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250873, XrefRangeEnd = 250882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool UpdateParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13, RefRangeEnd = 14, XrefRangeStart = 13, XrefRangeEnd = 14, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetTrainingType GetCurrentAIPetTrainingType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAIPetTrainingType_Public_AIPetTrainingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetTrainingType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsAtEndPoint()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAtEndPoint_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool CanStartNextTraining()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanStartNextTraining_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetTrainingSuccess()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrainingSuccess_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250882, XrefRangeEnd = 250920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Update(World world, double deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &deltaTime;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_World_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PetTrainBehavior(IntPtr pointer)
		: base(pointer)
	{
	}
}
