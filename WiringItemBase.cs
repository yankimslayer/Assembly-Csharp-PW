using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;
using UnityEngine;

public class WiringItemBase : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_blockTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_inputsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_outputsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_stateKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_activationTimeStampKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

	private static readonly System.IntPtr NativeFieldInfoPtr_wireLineRenderers;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockType_Public_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInputCount_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOutputCount_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasFreeInputs_Public_Abstract_Virtual_New_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasFreeOutputs_Public_Abstract_Virtual_New_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasConnections_Public_Abstract_Virtual_New_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsOutputConnectedTo_Public_Abstract_Virtual_New_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsInputConnectedFrom_Public_Abstract_Virtual_New_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAllConnections_Public_Abstract_Virtual_New_List_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInputs_Public_Abstract_Virtual_New_List_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOutputs_Public_Abstract_Virtual_New_List_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConnectTo_Public_Abstract_Virtual_New_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConnectFrom_Public_Abstract_Virtual_New_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Disconnect_Public_Abstract_Virtual_New_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsOutputAvailable_Public_Virtual_New_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsOutputAvailable_Public_Virtual_New_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanExistWithoutConnections_Public_Virtual_New_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Connect_Public_Static_Boolean_Vector2i_Vector2i_byref_WiringItemBase_byref_WiringItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AreItemsConnected_Public_Static_WiringItemBase_Vector2i_Vector2i_WiringItemBase_WiringItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WriteBaseDataToBSON_Protected_Boolean_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReadBaseDataFromBSON_Protected_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeViaBSON_Public_Static_BlockType_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Abstract_Virtual_New_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Abstract_Virtual_New_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWireLineRenderers_Public_List_1_LineRenderer_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesHaveWireLineRenderers_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWireLineRenderers_Public_Void_List_1_LineRenderer_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitLineRenderers_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddLineRenderer_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyLineRenderer_Public_Void_byref_LineRenderer_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveLineRenderer_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveLineRenderers_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLineRendererState_Public_Void_SignalState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HideLineRenderers_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HideLineRenderer_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowLineRenderers_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowLineRenderer_Public_Void_Vector2i_0;

	public unsafe static string blockTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blockTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blockTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inputsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inputsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inputsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string outputsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_outputsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_outputsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string stateKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stateKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stateKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string activationTimeStampKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_activationTimeStampKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_activationTimeStampKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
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

	public unsafe List<LineRenderer> wireLineRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wireLineRenderers);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<LineRenderer>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wireLineRenderers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	static WiringItemBase()
	{
		Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WiringItemBase");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr);
		NativeFieldInfoPtr_blockTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "blockTypeKey");
		NativeFieldInfoPtr_inputsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "inputsKey");
		NativeFieldInfoPtr_outputsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "outputsKey");
		NativeFieldInfoPtr_stateKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "stateKey");
		NativeFieldInfoPtr_activationTimeStampKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "activationTimeStampKey");
		NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "blockType");
		NativeFieldInfoPtr_wireLineRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, "wireLineRenderers");
		NativeMethodInfoPtr__ctor_Public_Void_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674611);
		NativeMethodInfoPtr_GetBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674612);
		NativeMethodInfoPtr_GetInputCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674613);
		NativeMethodInfoPtr_GetOutputCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674614);
		NativeMethodInfoPtr_HasFreeInputs_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674615);
		NativeMethodInfoPtr_HasFreeOutputs_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674616);
		NativeMethodInfoPtr_HasConnections_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674617);
		NativeMethodInfoPtr_IsOutputConnectedTo_Public_Abstract_Virtual_New_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674618);
		NativeMethodInfoPtr_IsInputConnectedFrom_Public_Abstract_Virtual_New_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674619);
		NativeMethodInfoPtr_GetAllConnections_Public_Abstract_Virtual_New_List_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674620);
		NativeMethodInfoPtr_GetInputs_Public_Abstract_Virtual_New_List_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674621);
		NativeMethodInfoPtr_GetOutputs_Public_Abstract_Virtual_New_List_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674622);
		NativeMethodInfoPtr_ConnectTo_Public_Abstract_Virtual_New_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674623);
		NativeMethodInfoPtr_ConnectFrom_Public_Abstract_Virtual_New_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674624);
		NativeMethodInfoPtr_Disconnect_Public_Abstract_Virtual_New_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674625);
		NativeMethodInfoPtr_IsOutputAvailable_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674626);
		NativeMethodInfoPtr_IsOutputAvailable_Public_Virtual_New_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674627);
		NativeMethodInfoPtr_CanExistWithoutConnections_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674628);
		NativeMethodInfoPtr_Connect_Public_Static_Boolean_Vector2i_Vector2i_byref_WiringItemBase_byref_WiringItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674629);
		NativeMethodInfoPtr_AreItemsConnected_Public_Static_WiringItemBase_Vector2i_Vector2i_WiringItemBase_WiringItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674630);
		NativeMethodInfoPtr_WriteBaseDataToBSON_Protected_Boolean_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674631);
		NativeMethodInfoPtr_ReadBaseDataFromBSON_Protected_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674632);
		NativeMethodInfoPtr_GetBlockTypeViaBSON_Public_Static_BlockType_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674633);
		NativeMethodInfoPtr_GetAsBSON_Public_Abstract_Virtual_New_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674634);
		NativeMethodInfoPtr_SetViaBSON_Public_Abstract_Virtual_New_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674635);
		NativeMethodInfoPtr_GetWireLineRenderers_Public_List_1_LineRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674636);
		NativeMethodInfoPtr_DoesHaveWireLineRenderers_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674637);
		NativeMethodInfoPtr_SetWireLineRenderers_Public_Void_List_1_LineRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674638);
		NativeMethodInfoPtr_InitLineRenderers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674639);
		NativeMethodInfoPtr_AddLineRenderer_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674640);
		NativeMethodInfoPtr_ModifyLineRenderer_Public_Void_byref_LineRenderer_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674641);
		NativeMethodInfoPtr_RemoveLineRenderer_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674642);
		NativeMethodInfoPtr_RemoveLineRenderers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674643);
		NativeMethodInfoPtr_SetLineRendererState_Public_Void_SignalState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674644);
		NativeMethodInfoPtr_HideLineRenderers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674645);
		NativeMethodInfoPtr_HideLineRenderer_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674646);
		NativeMethodInfoPtr_ShowLineRenderers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674647);
		NativeMethodInfoPtr_ShowLineRenderer_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr, 100674648);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 156009, RefRangeEnd = 156012, XrefRangeStart = 155995, XrefRangeEnd = 156009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WiringItemBase(World.BlockType blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WiringItemBase>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe World.BlockType GetBlockType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 156026, RefRangeEnd = 156028, XrefRangeStart = 156012, XrefRangeEnd = 156026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetInputCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInputCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 156042, RefRangeEnd = 156051, XrefRangeStart = 156028, XrefRangeEnd = 156042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetOutputCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOutputCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool HasFreeInputs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_HasFreeInputs_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool HasFreeOutputs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_HasFreeOutputs_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool HasConnections()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_HasConnections_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool IsOutputConnectedTo(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_IsOutputConnectedTo_Public_Abstract_Virtual_New_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool IsInputConnectedFrom(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_IsInputConnectedFrom_Public_Abstract_Virtual_New_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual List<Vector2i> GetAllConnections()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAllConnections_Public_Abstract_Virtual_New_List_1_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe virtual List<Vector2i> GetInputs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetInputs_Public_Abstract_Virtual_New_List_1_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe virtual List<Vector2i> GetOutputs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetOutputs_Public_Abstract_Virtual_New_List_1_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe virtual bool ConnectTo(Vector2i outputMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&outputMapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ConnectTo_Public_Abstract_Virtual_New_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool ConnectFrom(Vector2i inputMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&inputMapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ConnectFrom_Public_Abstract_Virtual_New_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool Disconnect(Vector2i other)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&other);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Disconnect_Public_Abstract_Virtual_New_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool IsOutputAvailable(int outputIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&outputIndex);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_IsOutputAvailable_Public_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool IsOutputAvailable(Vector2i outputTarget)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&outputTarget);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_IsOutputAvailable_Public_Virtual_New_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool CanExistWithoutConnections()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_CanExistWithoutConnections_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 156089, RefRangeEnd = 156090, XrefRangeStart = 156051, XrefRangeEnd = 156089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Connect(Vector2i fromMapPoint, Vector2i toMapPoint, ref WiringItemBase fromItem, ref WiringItemBase toItem)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&fromMapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &toMapPoint;
		byte* num = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fromItem);
		*(System.IntPtr**)num = &intPtr;
		byte* num2 = (byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)toItem);
		*(System.IntPtr**)num2 = &intPtr2;
		Unsafe.SkipInit(out System.IntPtr intPtr4);
		System.IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Connect_Public_Static_Boolean_Vector2i_Vector2i_byref_WiringItemBase_byref_WiringItemBase_0, (System.IntPtr)0, (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		System.IntPtr intPtr5 = intPtr;
		fromItem = ((intPtr5 == (System.IntPtr)0) ? null : new WiringItemBase(intPtr5));
		System.IntPtr intPtr6 = intPtr2;
		toItem = ((intPtr6 == (System.IntPtr)0) ? null : new WiringItemBase(intPtr6));
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr3);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156090, XrefRangeEnd = 156092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static WiringItemBase AreItemsConnected(Vector2i mapPoint1, Vector2i mapPoint2, WiringItemBase item1, WiringItemBase item2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&mapPoint1);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint2;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item1);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item2);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AreItemsConnected_Public_Static_WiringItemBase_Vector2i_Vector2i_WiringItemBase_WiringItemBase_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WiringItemBase>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 156097, RefRangeEnd = 156100, XrefRangeStart = 156092, XrefRangeEnd = 156097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool WriteBaseDataToBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WriteBaseDataToBSON_Protected_Boolean_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156100, XrefRangeEnd = 156103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReadBaseDataFromBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReadBaseDataFromBSON_Protected_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 156105, RefRangeEnd = 156106, XrefRangeStart = 156103, XrefRangeEnd = 156105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetBlockTypeViaBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeViaBSON_Public_Static_BlockType_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Abstract_Virtual_New_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe virtual void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Abstract_Virtual_New_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<LineRenderer> GetWireLineRenderers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWireLineRenderers_Public_List_1_LineRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<LineRenderer>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156106, XrefRangeEnd = 156107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesHaveWireLineRenderers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesHaveWireLineRenderers_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156107, XrefRangeEnd = 156121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWireLineRenderers(List<LineRenderer> newWireLineRenderers)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newWireLineRenderers);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWireLineRenderers_Public_Void_List_1_LineRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 156145, RefRangeEnd = 156146, XrefRangeStart = 156121, XrefRangeEnd = 156145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitLineRenderers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitLineRenderers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 156184, RefRangeEnd = 156186, XrefRangeStart = 156146, XrefRangeEnd = 156184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddLineRenderer(Vector2i outputMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&outputMapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddLineRenderer_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 156208, RefRangeEnd = 156209, XrefRangeStart = 156186, XrefRangeEnd = 156208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyLineRenderer(ref LineRenderer wireLineRenderer, Vector2i outputMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wireLineRenderer);
		*ptr = (nint)(&intPtr);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &outputMapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyLineRenderer_Public_Void_byref_LineRenderer_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		wireLineRenderer = ((intPtr4 == (System.IntPtr)0) ? null : new LineRenderer(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 156227, RefRangeEnd = 156229, XrefRangeStart = 156209, XrefRangeEnd = 156227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveLineRenderer(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveLineRenderer_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 156247, RefRangeEnd = 156250, XrefRangeStart = 156229, XrefRangeEnd = 156247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveLineRenderers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveLineRenderers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156250, XrefRangeEnd = 156264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetLineRendererState(WiringConfigData.SignalState state)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&state);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLineRendererState_Public_Void_SignalState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156264, XrefRangeEnd = 156270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideLineRenderers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideLineRenderers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 156282, RefRangeEnd = 156284, XrefRangeStart = 156270, XrefRangeEnd = 156282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideLineRenderer(Vector2i outputMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&outputMapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideLineRenderer_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156284, XrefRangeEnd = 156302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowLineRenderers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowLineRenderers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 156323, RefRangeEnd = 156325, XrefRangeStart = 156302, XrefRangeEnd = 156323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowLineRenderer(Vector2i outputMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&outputMapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowLineRenderer_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WiringItemBase(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
