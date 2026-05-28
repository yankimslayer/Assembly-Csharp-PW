using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlockViewerShadow : MonoBehaviour
{
	[ObfuscatedName("BlockViewerShadow+<WaitForStartsToFinish>d__111")]
	public sealed class _WaitForStartsToFinish_d__111 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe BlockViewerShadow __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BlockViewerShadow>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)blockViewerShadow));
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _WaitForStartsToFinish_d__111()
		{
			Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "<WaitForStartsToFinish>d__111");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, "<>4__this");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, 100665971);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, 100665972);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, 100665973);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, 100665974);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, 100665975);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr, 100665976);
		}

		[CallerCount(0)]
		public unsafe _WaitForStartsToFinish_d__111(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_WaitForStartsToFinish_d__111>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31406, XrefRangeEnd = 31408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31408, XrefRangeEnd = 31413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _WaitForStartsToFinish_d__111(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_frameIndexInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_useAnotherStateToggle;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTypeDropDownList;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTypeInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockDirectionTypeDropDownList;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeIndexDropDownList;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeStepDropDownList;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteTopOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteTopOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteTopOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteTopOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteTopOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteTopOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteBottomOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteBottomOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteBottomOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteBottomOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteBottomOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeSpriteBottomOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerOffsetXSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerOffsetYSlider;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerOffsetXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerOffsetYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerOffsetResultXInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerOffsetResultYInputField;

	private static readonly System.IntPtr NativeFieldInfoPtr_block;

	private static readonly System.IntPtr NativeFieldInfoPtr_tree;

	private static readonly System.IntPtr NativeFieldInfoPtr_lightPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_shadowPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeTopSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeBottomSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCenterSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowRightSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowBottomSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadowCornerSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTypes;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentBlockTypesIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentBlockType;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockDirectionTypes;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentBlockDirectionType;

	private static readonly System.IntPtr NativeFieldInfoPtr_pixelSize;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteCorrection;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockSpriteOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockSpriteOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockEffectOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockEffectOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockLightOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockLightOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowBottomOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowBottomOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowCenterOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowCenterOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowCornerOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowCornerOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowRightOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastBlockShadowRightOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeSpriteTopOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeSpriteTopOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeSpriteBottomOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeSpriteBottomOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowBottomOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowBottomOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowCenterOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowCenterOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowCornerOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowCornerOffsetYSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowRightOffsetXSliderValue;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTreeShadowRightOffsetYSliderValue;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WaitForStartsToFinish_Private_IEnumerator_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitDropDownLists_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockDropDownSelected_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockTypeByInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockDirectionDropDownSelected_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockUseAnotherStateToggleChanged_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TreeIndexDropDownSelected_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TreeStepDropDownSelected_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockPreviousClicked_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockNextClicked_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateFrameIndex_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlock_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockAnimalAnimation_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPixelString_Private_String_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPixelInt_Private_Int32_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelper_Private_Void_Vector2_InputField_InputField_InputField_Slider_Slider_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelper_Private_Void_Vector2_InputField_InputField_InputField_InputField_Slider_Slider_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelperWithInputField_Private_Void_SpriteRenderer_InputField_InputField_InputField_Slider_Slider_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelperWithInputField_Private_Void_SpriteRenderer_InputField_InputField_InputField_InputField_Slider_Slider_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelperWithSlider_Private_Void_SpriteRenderer_InputField_InputField_InputField_Slider_Slider_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelperWithSlider_Private_Void_SpriteRenderer_InputField_InputField_InputField_InputField_Slider_Slider_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockShadowWithInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockShadowWithSlider_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockSpriteWithInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockSpriteWithSlider_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockEffectWithInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockEffectWithSlider_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockLightWithInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBlockLightWithSlider_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateTree_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateTreeShadowsWithInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateTreeShadowsWithSlider_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateTreeSpritesWithInputField_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateTreeSpritesWithSlider_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe InputField frameIndexInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameIndexInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameIndexInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Toggle useAnotherStateToggle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useAnotherStateToggle);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Toggle>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useAnotherStateToggle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)toggle));
		}
	}

	public unsafe Dropdown blockTypeDropDownList
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypeDropDownList);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dropdown>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypeDropDownList)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dropdown));
		}
	}

	public unsafe InputField blockTypeInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypeInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypeInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Dropdown blockDirectionTypeDropDownList
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirectionTypeDropDownList);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dropdown>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirectionTypeDropDownList)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dropdown));
		}
	}

	public unsafe Dropdown treeIndexDropDownList
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeIndexDropDownList);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dropdown>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeIndexDropDownList)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dropdown));
		}
	}

	public unsafe Dropdown treeStepDropDownList
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeStepDropDownList);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dropdown>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeStepDropDownList)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dropdown));
		}
	}

	public unsafe Slider blockSpriteOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockSpriteOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockSpriteOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockSpriteOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockSpriteOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockSpriteOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider blockEffectOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockEffectOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockEffectOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockEffectOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockEffectOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockEffectOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider blockLightOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockLightOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockLightOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockLightOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockLightOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockLightOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider blockShadowCenterOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockShadowCenterOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockShadowCenterOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowCenterOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowCenterOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowCenterOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider blockShadowRightOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockShadowRightOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockShadowRightOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowRightOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowRightOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowRightOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider blockShadowBottomOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockShadowBottomOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockShadowBottomOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowBottomOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowBottomOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowBottomOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider blockShadowCornerOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider blockShadowCornerOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField blockShadowCornerOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowCornerOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowCornerOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField blockShadowCornerOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider treeSpriteTopOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider treeSpriteTopOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField treeSpriteTopOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeSpriteTopOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeSpriteTopOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeSpriteTopOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteTopOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider treeSpriteBottomOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider treeSpriteBottomOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField treeSpriteBottomOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeSpriteBottomOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeSpriteBottomOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeSpriteBottomOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeSpriteBottomOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider treeShadowCenterOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider treeShadowCenterOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField treeShadowCenterOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowCenterOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowCenterOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowCenterOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider treeShadowRightOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider treeShadowRightOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField treeShadowRightOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowRightOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowRightOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowRightOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider treeShadowBottomOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider treeShadowBottomOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField treeShadowBottomOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowBottomOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowBottomOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowBottomOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Slider treeShadowCornerOffsetXSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetXSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetXSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe Slider treeShadowCornerOffsetYSlider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetYSlider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Slider>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetYSlider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)slider));
		}
	}

	public unsafe InputField treeShadowCornerOffsetXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowCornerOffsetYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowCornerOffsetResultXInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetResultXInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetResultXInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe InputField treeShadowCornerOffsetResultYInputField
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetResultYInputField);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InputField>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerOffsetResultYInputField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputField));
		}
	}

	public unsafe Transform block
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_block);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_block)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Transform tree
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tree);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tree)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe GameObject lightPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject effectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject shadowPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe SpriteRenderer blockSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer blockEffectSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer blockLightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer blockShadowCenterSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer blockShadowRightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer blockShadowBottomSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer blockShadowCornerSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer treeTopSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeTopSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeTopSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer treeBottomSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBottomSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBottomSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer treeShadowCenterSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCenterSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer treeShadowRightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowRightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer treeShadowBottomSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowBottomSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer treeShadowCornerSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadowCornerSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe List<World.BlockType> blockTypes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<World.BlockType>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe int currentBlockTypesIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBlockTypesIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBlockTypesIndex)) = num;
		}
	}

	public unsafe World.BlockType currentBlockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBlockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBlockType)) = blockType;
		}
	}

	public unsafe List<BlockDirection> blockDirectionTypes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirectionTypes);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<BlockDirection>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirectionTypes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe BlockDirection currentBlockDirectionType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBlockDirectionType);
			return *(BlockDirection*)num;
		}
		set
		{
			*(BlockDirection*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBlockDirectionType)) = blockDirection;
		}
	}

	public unsafe int pixelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelSize);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelSize)) = num;
		}
	}

	public unsafe Vector2 blockSpriteCorrection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteCorrection);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteCorrection)) = vector;
		}
	}

	public unsafe int lastBlockSpriteOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockSpriteOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockSpriteOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockSpriteOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockSpriteOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockSpriteOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastBlockEffectOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockEffectOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockEffectOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockEffectOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockEffectOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockEffectOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastBlockLightOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockLightOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockLightOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockLightOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockLightOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockLightOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowBottomOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowBottomOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowBottomOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowBottomOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowBottomOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowBottomOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowCenterOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCenterOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCenterOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowCenterOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCenterOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCenterOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowCornerOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCornerOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCornerOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowCornerOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCornerOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowCornerOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowRightOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowRightOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowRightOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastBlockShadowRightOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowRightOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBlockShadowRightOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastTreeSpriteTopOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteTopOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteTopOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastTreeSpriteTopOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteTopOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteTopOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastTreeSpriteBottomOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteBottomOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteBottomOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastTreeSpriteBottomOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteBottomOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeSpriteBottomOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowBottomOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowBottomOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowBottomOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowBottomOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowBottomOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowBottomOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowCenterOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCenterOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCenterOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowCenterOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCenterOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCenterOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowCornerOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCornerOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCornerOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowCornerOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCornerOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowCornerOffsetYSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowRightOffsetXSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowRightOffsetXSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowRightOffsetXSliderValue)) = num;
		}
	}

	public unsafe int lastTreeShadowRightOffsetYSliderValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowRightOffsetYSliderValue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTreeShadowRightOffsetYSliderValue)) = num;
		}
	}

	static BlockViewerShadow()
	{
		Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BlockViewerShadow");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr);
		NativeFieldInfoPtr_frameIndexInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "frameIndexInputField");
		NativeFieldInfoPtr_useAnotherStateToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "useAnotherStateToggle");
		NativeFieldInfoPtr_blockTypeDropDownList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockTypeDropDownList");
		NativeFieldInfoPtr_blockTypeInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockTypeInputField");
		NativeFieldInfoPtr_blockDirectionTypeDropDownList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockDirectionTypeDropDownList");
		NativeFieldInfoPtr_treeIndexDropDownList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeIndexDropDownList");
		NativeFieldInfoPtr_treeStepDropDownList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeStepDropDownList");
		NativeFieldInfoPtr_blockSpriteOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteOffsetXSlider");
		NativeFieldInfoPtr_blockSpriteOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteOffsetYSlider");
		NativeFieldInfoPtr_blockSpriteOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteOffsetXInputField");
		NativeFieldInfoPtr_blockSpriteOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteOffsetYInputField");
		NativeFieldInfoPtr_blockSpriteOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteOffsetResultXInputField");
		NativeFieldInfoPtr_blockSpriteOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteOffsetResultYInputField");
		NativeFieldInfoPtr_blockEffectOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectOffsetXSlider");
		NativeFieldInfoPtr_blockEffectOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectOffsetYSlider");
		NativeFieldInfoPtr_blockEffectOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectOffsetXInputField");
		NativeFieldInfoPtr_blockEffectOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectOffsetYInputField");
		NativeFieldInfoPtr_blockEffectOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectOffsetResultXInputField");
		NativeFieldInfoPtr_blockEffectOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectOffsetResultYInputField");
		NativeFieldInfoPtr_blockLightOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightOffsetXSlider");
		NativeFieldInfoPtr_blockLightOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightOffsetYSlider");
		NativeFieldInfoPtr_blockLightOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightOffsetXInputField");
		NativeFieldInfoPtr_blockLightOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightOffsetYInputField");
		NativeFieldInfoPtr_blockLightOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightOffsetResultXInputField");
		NativeFieldInfoPtr_blockLightOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightOffsetResultYInputField");
		NativeFieldInfoPtr_blockShadowCenterOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterOffsetXSlider");
		NativeFieldInfoPtr_blockShadowCenterOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterOffsetYSlider");
		NativeFieldInfoPtr_blockShadowCenterOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterOffsetXInputField");
		NativeFieldInfoPtr_blockShadowCenterOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterOffsetYInputField");
		NativeFieldInfoPtr_blockShadowCenterOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterOffsetResultXInputField");
		NativeFieldInfoPtr_blockShadowCenterOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterOffsetResultYInputField");
		NativeFieldInfoPtr_blockShadowRightOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightOffsetXSlider");
		NativeFieldInfoPtr_blockShadowRightOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightOffsetYSlider");
		NativeFieldInfoPtr_blockShadowRightOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightOffsetXInputField");
		NativeFieldInfoPtr_blockShadowRightOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightOffsetYInputField");
		NativeFieldInfoPtr_blockShadowRightOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightOffsetResultXInputField");
		NativeFieldInfoPtr_blockShadowRightOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightOffsetResultYInputField");
		NativeFieldInfoPtr_blockShadowBottomOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomOffsetXSlider");
		NativeFieldInfoPtr_blockShadowBottomOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomOffsetYSlider");
		NativeFieldInfoPtr_blockShadowBottomOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomOffsetXInputField");
		NativeFieldInfoPtr_blockShadowBottomOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomOffsetYInputField");
		NativeFieldInfoPtr_blockShadowBottomOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomOffsetResultXInputField");
		NativeFieldInfoPtr_blockShadowBottomOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomOffsetResultYInputField");
		NativeFieldInfoPtr_blockShadowCornerOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerOffsetXSlider");
		NativeFieldInfoPtr_blockShadowCornerOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerOffsetYSlider");
		NativeFieldInfoPtr_blockShadowCornerOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerOffsetXInputField");
		NativeFieldInfoPtr_blockShadowCornerOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerOffsetYInputField");
		NativeFieldInfoPtr_blockShadowCornerOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerOffsetResultXInputField");
		NativeFieldInfoPtr_blockShadowCornerOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerOffsetResultYInputField");
		NativeFieldInfoPtr_treeSpriteTopOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteTopOffsetXSlider");
		NativeFieldInfoPtr_treeSpriteTopOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteTopOffsetYSlider");
		NativeFieldInfoPtr_treeSpriteTopOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteTopOffsetXInputField");
		NativeFieldInfoPtr_treeSpriteTopOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteTopOffsetYInputField");
		NativeFieldInfoPtr_treeSpriteTopOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteTopOffsetResultXInputField");
		NativeFieldInfoPtr_treeSpriteTopOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteTopOffsetResultYInputField");
		NativeFieldInfoPtr_treeSpriteBottomOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteBottomOffsetXSlider");
		NativeFieldInfoPtr_treeSpriteBottomOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteBottomOffsetYSlider");
		NativeFieldInfoPtr_treeSpriteBottomOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteBottomOffsetXInputField");
		NativeFieldInfoPtr_treeSpriteBottomOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteBottomOffsetYInputField");
		NativeFieldInfoPtr_treeSpriteBottomOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteBottomOffsetResultXInputField");
		NativeFieldInfoPtr_treeSpriteBottomOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeSpriteBottomOffsetResultYInputField");
		NativeFieldInfoPtr_treeShadowCenterOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterOffsetXSlider");
		NativeFieldInfoPtr_treeShadowCenterOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterOffsetYSlider");
		NativeFieldInfoPtr_treeShadowCenterOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterOffsetXInputField");
		NativeFieldInfoPtr_treeShadowCenterOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterOffsetYInputField");
		NativeFieldInfoPtr_treeShadowCenterOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterOffsetResultXInputField");
		NativeFieldInfoPtr_treeShadowCenterOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterOffsetResultYInputField");
		NativeFieldInfoPtr_treeShadowRightOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightOffsetXSlider");
		NativeFieldInfoPtr_treeShadowRightOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightOffsetYSlider");
		NativeFieldInfoPtr_treeShadowRightOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightOffsetXInputField");
		NativeFieldInfoPtr_treeShadowRightOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightOffsetYInputField");
		NativeFieldInfoPtr_treeShadowRightOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightOffsetResultXInputField");
		NativeFieldInfoPtr_treeShadowRightOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightOffsetResultYInputField");
		NativeFieldInfoPtr_treeShadowBottomOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomOffsetXSlider");
		NativeFieldInfoPtr_treeShadowBottomOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomOffsetYSlider");
		NativeFieldInfoPtr_treeShadowBottomOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomOffsetXInputField");
		NativeFieldInfoPtr_treeShadowBottomOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomOffsetYInputField");
		NativeFieldInfoPtr_treeShadowBottomOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomOffsetResultXInputField");
		NativeFieldInfoPtr_treeShadowBottomOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomOffsetResultYInputField");
		NativeFieldInfoPtr_treeShadowCornerOffsetXSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerOffsetXSlider");
		NativeFieldInfoPtr_treeShadowCornerOffsetYSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerOffsetYSlider");
		NativeFieldInfoPtr_treeShadowCornerOffsetXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerOffsetXInputField");
		NativeFieldInfoPtr_treeShadowCornerOffsetYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerOffsetYInputField");
		NativeFieldInfoPtr_treeShadowCornerOffsetResultXInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerOffsetResultXInputField");
		NativeFieldInfoPtr_treeShadowCornerOffsetResultYInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerOffsetResultYInputField");
		NativeFieldInfoPtr_block = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "block");
		NativeFieldInfoPtr_tree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "tree");
		NativeFieldInfoPtr_lightPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lightPrefab");
		NativeFieldInfoPtr_effectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "effectPrefab");
		NativeFieldInfoPtr_shadowPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "shadowPrefab");
		NativeFieldInfoPtr_blockSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteRenderer");
		NativeFieldInfoPtr_blockEffectSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockEffectSpriteRenderer");
		NativeFieldInfoPtr_blockLightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockLightSpriteRenderer");
		NativeFieldInfoPtr_blockShadowCenterSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCenterSpriteRenderer");
		NativeFieldInfoPtr_blockShadowRightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowRightSpriteRenderer");
		NativeFieldInfoPtr_blockShadowBottomSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowBottomSpriteRenderer");
		NativeFieldInfoPtr_blockShadowCornerSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockShadowCornerSpriteRenderer");
		NativeFieldInfoPtr_treeTopSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeTopSpriteRenderer");
		NativeFieldInfoPtr_treeBottomSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeBottomSpriteRenderer");
		NativeFieldInfoPtr_treeShadowCenterSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCenterSpriteRenderer");
		NativeFieldInfoPtr_treeShadowRightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowRightSpriteRenderer");
		NativeFieldInfoPtr_treeShadowBottomSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowBottomSpriteRenderer");
		NativeFieldInfoPtr_treeShadowCornerSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "treeShadowCornerSpriteRenderer");
		NativeFieldInfoPtr_blockTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockTypes");
		NativeFieldInfoPtr_currentBlockTypesIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "currentBlockTypesIndex");
		NativeFieldInfoPtr_currentBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "currentBlockType");
		NativeFieldInfoPtr_blockDirectionTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockDirectionTypes");
		NativeFieldInfoPtr_currentBlockDirectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "currentBlockDirectionType");
		NativeFieldInfoPtr_pixelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "pixelSize");
		NativeFieldInfoPtr_blockSpriteCorrection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "blockSpriteCorrection");
		NativeFieldInfoPtr_lastBlockSpriteOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockSpriteOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockSpriteOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockSpriteOffsetYSliderValue");
		NativeFieldInfoPtr_lastBlockEffectOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockEffectOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockEffectOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockEffectOffsetYSliderValue");
		NativeFieldInfoPtr_lastBlockLightOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockLightOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockLightOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockLightOffsetYSliderValue");
		NativeFieldInfoPtr_lastBlockShadowBottomOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowBottomOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockShadowBottomOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowBottomOffsetYSliderValue");
		NativeFieldInfoPtr_lastBlockShadowCenterOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowCenterOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockShadowCenterOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowCenterOffsetYSliderValue");
		NativeFieldInfoPtr_lastBlockShadowCornerOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowCornerOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockShadowCornerOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowCornerOffsetYSliderValue");
		NativeFieldInfoPtr_lastBlockShadowRightOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowRightOffsetXSliderValue");
		NativeFieldInfoPtr_lastBlockShadowRightOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastBlockShadowRightOffsetYSliderValue");
		NativeFieldInfoPtr_lastTreeSpriteTopOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeSpriteTopOffsetXSliderValue");
		NativeFieldInfoPtr_lastTreeSpriteTopOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeSpriteTopOffsetYSliderValue");
		NativeFieldInfoPtr_lastTreeSpriteBottomOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeSpriteBottomOffsetXSliderValue");
		NativeFieldInfoPtr_lastTreeSpriteBottomOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeSpriteBottomOffsetYSliderValue");
		NativeFieldInfoPtr_lastTreeShadowBottomOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowBottomOffsetXSliderValue");
		NativeFieldInfoPtr_lastTreeShadowBottomOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowBottomOffsetYSliderValue");
		NativeFieldInfoPtr_lastTreeShadowCenterOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowCenterOffsetXSliderValue");
		NativeFieldInfoPtr_lastTreeShadowCenterOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowCenterOffsetYSliderValue");
		NativeFieldInfoPtr_lastTreeShadowCornerOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowCornerOffsetXSliderValue");
		NativeFieldInfoPtr_lastTreeShadowCornerOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowCornerOffsetYSliderValue");
		NativeFieldInfoPtr_lastTreeShadowRightOffsetXSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowRightOffsetXSliderValue");
		NativeFieldInfoPtr_lastTreeShadowRightOffsetYSliderValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, "lastTreeShadowRightOffsetYSliderValue");
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665934);
		NativeMethodInfoPtr_WaitForStartsToFinish_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665935);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665936);
		NativeMethodInfoPtr_InitDropDownLists_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665937);
		NativeMethodInfoPtr_BlockDropDownSelected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665938);
		NativeMethodInfoPtr_UpdateBlockTypeByInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665939);
		NativeMethodInfoPtr_BlockDirectionDropDownSelected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665940);
		NativeMethodInfoPtr_BlockUseAnotherStateToggleChanged_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665941);
		NativeMethodInfoPtr_TreeIndexDropDownSelected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665942);
		NativeMethodInfoPtr_TreeStepDropDownSelected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665943);
		NativeMethodInfoPtr_BlockPreviousClicked_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665944);
		NativeMethodInfoPtr_BlockNextClicked_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665945);
		NativeMethodInfoPtr_UpdateFrameIndex_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665946);
		NativeMethodInfoPtr_UpdateBlock_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665947);
		NativeMethodInfoPtr_UpdateBlockAnimalAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665948);
		NativeMethodInfoPtr_GetPixelString_Private_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665949);
		NativeMethodInfoPtr_GetPixelInt_Private_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665950);
		NativeMethodInfoPtr_UpdateHelper_Private_Void_Vector2_InputField_InputField_InputField_Slider_Slider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665951);
		NativeMethodInfoPtr_UpdateHelper_Private_Void_Vector2_InputField_InputField_InputField_InputField_Slider_Slider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665952);
		NativeMethodInfoPtr_UpdateHelperWithInputField_Private_Void_SpriteRenderer_InputField_InputField_InputField_Slider_Slider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665953);
		NativeMethodInfoPtr_UpdateHelperWithInputField_Private_Void_SpriteRenderer_InputField_InputField_InputField_InputField_Slider_Slider_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665954);
		NativeMethodInfoPtr_UpdateHelperWithSlider_Private_Void_SpriteRenderer_InputField_InputField_InputField_Slider_Slider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665955);
		NativeMethodInfoPtr_UpdateHelperWithSlider_Private_Void_SpriteRenderer_InputField_InputField_InputField_InputField_Slider_Slider_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665956);
		NativeMethodInfoPtr_UpdateBlockShadowWithInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665957);
		NativeMethodInfoPtr_UpdateBlockShadowWithSlider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665958);
		NativeMethodInfoPtr_UpdateBlockSpriteWithInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665959);
		NativeMethodInfoPtr_UpdateBlockSpriteWithSlider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665960);
		NativeMethodInfoPtr_UpdateBlockEffectWithInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665961);
		NativeMethodInfoPtr_UpdateBlockEffectWithSlider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665962);
		NativeMethodInfoPtr_UpdateBlockLightWithInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665963);
		NativeMethodInfoPtr_UpdateBlockLightWithSlider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665964);
		NativeMethodInfoPtr_UpdateTree_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665965);
		NativeMethodInfoPtr_UpdateTreeShadowsWithInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665966);
		NativeMethodInfoPtr_UpdateTreeShadowsWithSlider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665967);
		NativeMethodInfoPtr_UpdateTreeSpritesWithInputField_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665968);
		NativeMethodInfoPtr_UpdateTreeSpritesWithSlider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665969);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr, 100665970);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31413, XrefRangeEnd = 31603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31603, XrefRangeEnd = 31606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator WaitForStartsToFinish()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WaitForStartsToFinish_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31606, XrefRangeEnd = 31684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 31792, RefRangeEnd = 31793, XrefRangeStart = 31684, XrefRangeEnd = 31792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitDropDownLists()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitDropDownLists_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31793, XrefRangeEnd = 31811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BlockDropDownSelected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockDropDownSelected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31811, XrefRangeEnd = 31827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockTypeByInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockTypeByInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31827, XrefRangeEnd = 31829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BlockDirectionDropDownSelected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockDirectionDropDownSelected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31829, XrefRangeEnd = 31830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BlockUseAnotherStateToggleChanged()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockUseAnotherStateToggleChanged_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31830, XrefRangeEnd = 31831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void TreeIndexDropDownSelected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TreeIndexDropDownSelected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void TreeStepDropDownSelected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TreeStepDropDownSelected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31831, XrefRangeEnd = 31851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BlockPreviousClicked()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockPreviousClicked_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 31851, XrefRangeEnd = 31871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BlockNextClicked()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockNextClicked_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateFrameIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateFrameIndex_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 32026, RefRangeEnd = 32034, XrefRangeStart = 31871, XrefRangeEnd = 32026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlock()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlock_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32034, XrefRangeEnd = 32078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockAnimalAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockAnimalAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 32086, RefRangeEnd = 32090, XrefRangeStart = 32078, XrefRangeEnd = 32086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetPixelString(float value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelString_Private_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32090, XrefRangeEnd = 32091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetPixelInt(float value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelInt_Private_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32091, XrefRangeEnd = 32103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelper(Vector2 offset, InputField inputFieldX, InputField inputFieldY, InputField inputFieldResult, Slider sliderX, Slider sliderY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&offset);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResult);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderY);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelper_Private_Void_Vector2_InputField_InputField_InputField_Slider_Slider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(20)]
	[CachedScanResults(RefRangeStart = 32113, RefRangeEnd = 32133, XrefRangeStart = 32103, XrefRangeEnd = 32113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelper(Vector2 offset, InputField inputFieldX, InputField inputFieldY, InputField inputFieldResultX, InputField inputFieldResultY, Slider sliderX, Slider sliderY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = (nint)(&offset);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResultX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResultY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderY);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelper_Private_Void_Vector2_InputField_InputField_InputField_InputField_Slider_Slider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32133, XrefRangeEnd = 32163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelperWithInputField(SpriteRenderer spriteRenderer, InputField inputFieldX, InputField inputFieldY, InputField inputFieldResult, Slider sliderX, Slider sliderY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResult);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderY);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelperWithInputField_Private_Void_SpriteRenderer_InputField_InputField_InputField_Slider_Slider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 32194, RefRangeEnd = 32207, XrefRangeStart = 32163, XrefRangeEnd = 32194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelperWithInputField(SpriteRenderer spriteRenderer, InputField inputFieldX, InputField inputFieldY, InputField inputFieldResultX, InputField inputFieldResultY, Slider sliderX, Slider sliderY, bool isBlockSprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResultX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResultY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderY);
		*(bool**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &isBlockSprite;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelperWithInputField_Private_Void_SpriteRenderer_InputField_InputField_InputField_InputField_Slider_Slider_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32207, XrefRangeEnd = 32241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelperWithSlider(SpriteRenderer spriteRenderer, InputField inputFieldX, InputField inputFieldY, InputField inputFieldResult, Slider sliderX, Slider sliderY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResult);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderY);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelperWithSlider_Private_Void_SpriteRenderer_InputField_InputField_InputField_Slider_Slider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 32276, RefRangeEnd = 32291, XrefRangeStart = 32241, XrefRangeEnd = 32276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelperWithSlider(SpriteRenderer spriteRenderer, InputField inputFieldX, InputField inputFieldY, InputField inputFieldResultX, InputField inputFieldResultY, Slider sliderX, Slider sliderY, bool isBlockSprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResultX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inputFieldResultY);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderX);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sliderY);
		*(bool**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &isBlockSprite;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelperWithSlider_Private_Void_SpriteRenderer_InputField_InputField_InputField_InputField_Slider_Slider_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32291, XrefRangeEnd = 32295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockShadowWithInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockShadowWithInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 32299, RefRangeEnd = 32307, XrefRangeStart = 32295, XrefRangeEnd = 32299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockShadowWithSlider()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockShadowWithSlider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32307, XrefRangeEnd = 32308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockSpriteWithInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockSpriteWithInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32308, XrefRangeEnd = 32309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockSpriteWithSlider()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockSpriteWithSlider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32309, XrefRangeEnd = 32310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockEffectWithInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockEffectWithInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 32311, RefRangeEnd = 32313, XrefRangeStart = 32310, XrefRangeEnd = 32311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockEffectWithSlider()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockEffectWithSlider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32313, XrefRangeEnd = 32314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockLightWithInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockLightWithInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 32315, RefRangeEnd = 32317, XrefRangeStart = 32314, XrefRangeEnd = 32315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBlockLightWithSlider()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBlockLightWithSlider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 32450, RefRangeEnd = 32453, XrefRangeStart = 32317, XrefRangeEnd = 32450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTree()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateTree_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32453, XrefRangeEnd = 32457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTreeShadowsWithInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateTreeShadowsWithInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 32461, RefRangeEnd = 32469, XrefRangeStart = 32457, XrefRangeEnd = 32461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTreeShadowsWithSlider()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateTreeShadowsWithSlider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32469, XrefRangeEnd = 32471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTreeSpritesWithInputField()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateTreeSpritesWithInputField_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 32473, RefRangeEnd = 32477, XrefRangeStart = 32471, XrefRangeEnd = 32473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTreeSpritesWithSlider()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateTreeSpritesWithSlider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 32477, XrefRangeEnd = 32480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockViewerShadow()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BlockViewerShadow>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BlockViewerShadow(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
