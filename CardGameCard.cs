using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardGameCard : MonoBehaviour
{
	public enum ShowDeckLimitType
	{
		None,
		AlreadyInDeck,
		MaxCopies
	}

	private static readonly IntPtr NativeFieldInfoPtr_myGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_myRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameUI;

	private static readonly IntPtr NativeFieldInfoPtr_cardDefaultSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotWrapperGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_cardWrapperGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_scaleWrapperGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_backWrapperGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_effectElementsWrapperGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement1GameObject;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement2GameObject;

	private static readonly IntPtr NativeFieldInfoPtr_goldFlareMaskGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_goldFlareMaskRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_baseRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_rotateRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundImagePivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_borderImagePivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_goldFlareImagePivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_characterSideBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_characterSideImagePivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_rarityBadgeImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_rarityBadgeImagePivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_rulesTextAreaImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_rulesTextAreaImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_editionBadgeImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_editionBadgeImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonLeftImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset_OpponentBoardCardZoom;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonMiddleImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset_OpponentBoardCardZoom;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonRightImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonRightImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonRightImagePivotOffset_OpponentBoardCardZoom;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBarBackgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBarBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBarFillImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBarFillImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_newLeftImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_newLeftImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_newBackgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_newBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_newRightImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_newRightImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitBackgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLockLeftImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLockRightImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_overlayImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_overlayImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_amountImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement0ImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement1ImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement2ImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_bottomBarImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_bottomBarImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotNameRibbonImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotNameRibbonImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotDecoImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotDecoImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotLockImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotLockLeftImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotLockRightImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotHighlightImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotHighlightImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_headerFrameLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_headerLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_headerFrameRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_headerRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_headerFrameSize;

	private static readonly IntPtr NativeFieldInfoPtr_headerFramePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementFrameLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementFrameRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementFramePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_airElementFrameLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_airElementLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_airElementFrameRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_airElementRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_airElementFramePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementFrameLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementFrameRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementFramePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementFrameLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementLeftPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementFrameRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementRightPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementFramePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_backImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_edgeHighlightImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_edgeHighlightImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_shadowImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_shadowImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightEdgeImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightEdgeImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightBackgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightIconImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightIconImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightEdgeImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightEdgeImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightBackgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightIconImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightIconImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageCharacterRenderSizeMagicNumber;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSpecialCharacterSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSizeAdditional;

	private static readonly IntPtr NativeFieldInfoPtr_cardImagePivotOffsetAdditional;

	private static readonly IntPtr NativeFieldInfoPtr_headerLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_headerLabelPivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_rulesLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_rulesLabelPivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabelPivotOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabelPivotOffsets_OpponentBoardCardZoom;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardNumberLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardNumberLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_fireLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_fireLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_earthLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_earthLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_airLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_airLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_waterLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_waterLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement0LabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement1LabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement1LabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement2LabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement2LabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_newLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_newLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_blackVeilImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotNameRibbonImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotTopRightDecoImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotBottomRightDecoImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotBottomLeftDecoImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotTopLeftDecoImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotLockLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotLockRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_emptySlotHighlightImage;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_borderImage;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonMiddleImage;

	private static readonly IntPtr NativeFieldInfoPtr_nameRibbonRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_cardImage;

	private static readonly IntPtr NativeFieldInfoPtr_goldFlareImage;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement1Image;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement2Image;

	private static readonly IntPtr NativeFieldInfoPtr_characterSideBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_characterSideImage;

	private static readonly IntPtr NativeFieldInfoPtr_headerFrameLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_headerLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_headerFrameRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_headerRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_headerFrameImage;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementFrameLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementFrameRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_fireElementFrameImage;

	private static readonly IntPtr NativeFieldInfoPtr_airElementFrameLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_airElementLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_airElementFrameRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_airElementRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_airElementFrameImage;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementFrameLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementFrameRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_waterElementFrameImage;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementFrameLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementFrameRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_earthElementFrameImage;

	private static readonly IntPtr NativeFieldInfoPtr_rulesTextAreaImage;

	private static readonly IntPtr NativeFieldInfoPtr_bottomBarImage;

	private static readonly IntPtr NativeFieldInfoPtr_rarityBadgeImage;

	private static readonly IntPtr NativeFieldInfoPtr_editionBadgeImage;

	private static readonly IntPtr NativeFieldInfoPtr_amountImage;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBarBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBarFillImages;

	private static readonly IntPtr NativeFieldInfoPtr_newLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_newBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_newRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLockLeftImage;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLockRightImage;

	private static readonly IntPtr NativeFieldInfoPtr_backImage;

	private static readonly IntPtr NativeFieldInfoPtr_overlayImage;

	private static readonly IntPtr NativeFieldInfoPtr_edgeHighlightImage;

	private static readonly IntPtr NativeFieldInfoPtr_shadowImage;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightEdgeImage;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_effectHighlightIconImage;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightEdgeImage;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_actionHighlightIconImage;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabel;

	private static readonly IntPtr NativeFieldInfoPtr_headerLabel;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabel;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement1Label;

	private static readonly IntPtr NativeFieldInfoPtr_effectElement2Label;

	private static readonly IntPtr NativeFieldInfoPtr_fireLabel;

	private static readonly IntPtr NativeFieldInfoPtr_earthLabel;

	private static readonly IntPtr NativeFieldInfoPtr_airLabel;

	private static readonly IntPtr NativeFieldInfoPtr_waterLabel;

	private static readonly IntPtr NativeFieldInfoPtr_rulesLabel;

	private static readonly IntPtr NativeFieldInfoPtr_cardNumberLabel;

	private static readonly IntPtr NativeFieldInfoPtr_deckLimitLabel;

	private static readonly IntPtr NativeFieldInfoPtr_newLabel;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabelVertexColors;

	private static readonly IntPtr NativeFieldInfoPtr_normalTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_grayTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_grayColoredTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_grayOverlayImageColor;

	private static readonly IntPtr NativeFieldInfoPtr_buttonPressedColorForNotAtGame;

	private static readonly IntPtr NativeFieldInfoPtr_cardMultiImageButton;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEdgeHighlightMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_playerEdgeHighlightMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_inactiveEdgeHighlightMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_rarityEdgeHighlightCommonMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_rarityEdgeHighlightUncommonMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_rarityEdgeHighlightRareMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_rarityEdgeHighlightUltraRareMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_rarityEdgeHighlightLegendaryMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_opponentBackgroundMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_playerBackgroundMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_characterBorderMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_characterFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_characterBorderGoldMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_characterFrameGoldMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_actionFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_effectFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_actionAndEffectFrameGoldMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_actionBorderMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_effectBorderMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_actionAndEffectBorderGoldMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_grayMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_grayColoredMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_normalLabelMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_fireFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_airFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_waterFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_earthFrameMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_fireLabelMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_airLabelMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_waterLabelMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_earthLabelMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_fireUpDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_fireUpParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_fireUpUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_fireDownDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_fireDownParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_fireDownUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_airUpDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_airUpParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_airUpUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_airDownDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_airDownParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_airDownUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_waterUpDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_waterUpParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_waterUpUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_waterDownDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_waterDownParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_waterDownUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_earthUpDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_earthUpParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_earthUpUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_earthDownDeactivateParticleAfterPlay;

	private static readonly IntPtr NativeFieldInfoPtr_earthDownParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_earthDownUIParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_tempSizeMultiplier;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnchorMin;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnchorMax;

	private static readonly IntPtr NativeFieldInfoPtr_tempSizeDelta;

	private static readonly IntPtr NativeFieldInfoPtr_tempOffsetMin;

	private static readonly IntPtr NativeFieldInfoPtr_tempOffsetMax;

	private static readonly IntPtr NativeFieldInfoPtr_tempLocalScale;

	private static readonly IntPtr NativeFieldInfoPtr_tempIndex;

	private static readonly IntPtr NativeFieldInfoPtr_rotateGoldFlare;

	private static readonly IntPtr NativeFieldInfoPtr_goldFlareRotationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_goldFlareEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_normalEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEulerAngles;

	private static readonly IntPtr NativeFieldInfoPtr_normalFireEarthAirWaterLabelScale;

	private static readonly IntPtr NativeFieldInfoPtr_opponentFireEarthAirWaterLabelScale;

	private static readonly IntPtr NativeFieldInfoPtr_lastBaseSizeDelta;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameHandCardIndex;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameBoardCardIndex;

	private static readonly IntPtr NativeFieldInfoPtr_currentFire;

	private static readonly IntPtr NativeFieldInfoPtr_currentEarth;

	private static readonly IntPtr NativeFieldInfoPtr_currentAir;

	private static readonly IntPtr NativeFieldInfoPtr_currentWater;

	private static readonly IntPtr NativeFieldInfoPtr_isSpecialCharacterCardImage;

	private static readonly IntPtr NativeFieldInfoPtr_isGrayscale;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponent;

	private static readonly IntPtr NativeFieldInfoPtr_card;

	private static readonly IntPtr NativeFieldInfoPtr_isGold;

	private static readonly IntPtr NativeFieldInfoPtr_slotPressedCardType;

	private static readonly IntPtr NativeFieldInfoPtr_pointerDownStartTime;

	private static readonly IntPtr NativeFieldInfoPtr_pointerDownTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_shouldHandlePointerUpAndDown;

	private static readonly IntPtr NativeFieldInfoPtr_shouldAnimateHiddenHandCardPosition;

	private static readonly IntPtr NativeFieldInfoPtr_isHiddenBetweenZoom;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeFieldInfoPtr_valueUpdateDelayTime;

	private static readonly IntPtr NativeFieldInfoPtr_cardAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_cardAnimationFreeEmptySlot;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationEffectSlotHighlight;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationDiscardSlotHighlight;

	private static readonly IntPtr NativeFieldInfoPtr_cardAnimationCardSelected;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationAppearBoard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationRotate180;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationCardZoom;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationDrawFromPlayerDeck;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationDrawFromOpponentDeck;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationPlayerHandToBoard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationOpponentHandToBoard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationCollectionToDeck;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationPlayerEffectToDiscard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationOpponentEffectToDiscard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationPlayerDeckToDiscard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameCardAnimationOpponentDeckToDiscard;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameValueChangedAnimationFire;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameValueChangedAnimationAir;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameValueChangedAnimationWater;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameValueChangedAnimationEarth;

	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_PointerDown_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_PointerUp_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetShouldHandlePointerUpAndDown_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMyRectTransform_Public_RectTransform_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_CardBacks_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_Card_Boolean_CardBacks_Boolean_Boolean_Boolean_ShowDeckLimitType_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetEffectElement_Private_Void_Sprite_Int32_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetColored_Public_Void_Boolean_CardType_Boolean_CardCharacterSide_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ChangePlayerCardColorInGame_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetImageColor_Private_Void_Image_Material_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetTextColor_Private_Void_TextMeshProUGUI_Color_Material_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAmountLabel_Public_Void_Int32_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardImage_Public_Void_Card_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCardForOpenCardPackUI_Public_Void_Card_Boolean_CardBacks_Int32_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCardForHighlightUI_Public_Void_Card_Boolean_CardBacks_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCardBackForHighlightUI_Public_Void_CardBacks_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCard_Public_Void_Card_Boolean_CardBacks_Boolean_Boolean_Boolean_ShowDeckLimitType_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCard_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateCardValues_Public_Void_Int32_Int32_Int32_Int32_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateFireLabelText_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateAirLabelText_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateWaterLabelText_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateEarthLabelText_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCurrentFireValue_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoFireUpParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoFireDownParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCurrentAirValue_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoAirUpParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoAirDownParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCurrentWaterValue_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoWaterUpParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoWaterDownParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCurrentEarthValue_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoEarthUpParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoEarthDownParticle_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetSelected_Public_Void_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCardBack_Public_Void_CardBacks_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowCardBackWithName_Public_Void_CardBacks_Boolean_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowEmptySlot_Public_Void_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateEmptySlotLockIcons_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateEmptySlotLockIcons_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsEmptySlot_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_HideCardBetweenZoom_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateValueChangedAnimations_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_HideCard_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsHidden_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_DisableCard_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsDisabled_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetIsOpponent_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetEdgeHighlightMaterials_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_BoardCardsZoomHelper_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardRotationAtBoard_Public_Void_Boolean_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardBackgroundImageColor_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardValueLabelsRotation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_RotateCard_Public_Void_Single_Vector3_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsOpponent_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardGameHandCardIndex_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCardGameHandCardIndex_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardGameBoardCardIndex_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCardGameBoardCardIndex_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCard_Public_Card_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetIsGold_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCardScale_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetBaseSize_Public_Void_Single_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnchoredPosition_Public_Void_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAsLastSibling_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetShouldAnimateHiddenHandCardPosition_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetShouldAnimateHiddenHandCardPosition_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetDefaultCardSize_Public_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetDefaultTotalCardSize_Public_Vector2_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetSlotPressedCardType_Public_Void_CardType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentCardAnimation_Public_CardAnimation_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateCardAnimation_Public_Void_CardAnimation_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateCardAnimation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetNormalEulerAngles_Public_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetOpponentEulerAngles_Public_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject myGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform myRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe CardGameUI cardGameUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameUI);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameUI));
		}
	}

	public unsafe Vector2 cardDefaultSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardDefaultSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardDefaultSize)) = vector;
		}
	}

	public unsafe PlayerRenderingForUI cardImageRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<PlayerRenderingForUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerRenderingForUI));
		}
	}

	public unsafe GameObject emptySlotWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotWrapperGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardWrapperGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject scaleWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleWrapperGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject backWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backWrapperGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject effectElementsWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElementsWrapperGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElementsWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject effectElement1GameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1GameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1GameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject effectElement2GameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2GameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2GameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject goldFlareMaskGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareMaskGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareMaskGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform goldFlareMaskRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareMaskRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareMaskRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform baseRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baseRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baseRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform rotateRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppStructArray<Vector2> backgroundImagePivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImagePivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImagePivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> borderImagePivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImagePivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImagePivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> goldFlareImagePivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareImagePivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareImagePivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 characterSideBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> characterSideImagePivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideImagePivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideImagePivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rarityBadgeImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rarityBadgeImagePivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeImagePivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeImagePivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rulesTextAreaImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesTextAreaImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesTextAreaImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rulesTextAreaImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesTextAreaImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesTextAreaImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 editionBadgeImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_editionBadgeImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_editionBadgeImageSize)) = vector;
		}
	}

	public unsafe Vector2 editionBadgeImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_editionBadgeImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_editionBadgeImagePivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameRibbonLeftImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameRibbonLeftImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 nameRibbonLeftImagePivotOffset_OpponentBoardCardZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset_OpponentBoardCardZoom);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset_OpponentBoardCardZoom)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameRibbonMiddleImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameRibbonMiddleImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 nameRibbonMiddleImagePivotOffset_OpponentBoardCardZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset_OpponentBoardCardZoom);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset_OpponentBoardCardZoom)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameRibbonRightImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameRibbonRightImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 nameRibbonRightImagePivotOffset_OpponentBoardCardZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImagePivotOffset_OpponentBoardCardZoom);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImagePivotOffset_OpponentBoardCardZoom)) = vector;
		}
	}

	public unsafe Vector2 costValueBarBackgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarBackgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarBackgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 costValueBarBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> costValueBarFillImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarFillImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarFillImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> costValueBarFillImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarFillImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarFillImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 newLeftImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLeftImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLeftImageSize)) = vector;
		}
	}

	public unsafe Vector2 newLeftImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLeftImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLeftImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 newBackgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBackgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBackgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 newBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 newRightImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newRightImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newRightImageSize)) = vector;
		}
	}

	public unsafe Vector2 newRightImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newRightImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newRightImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 deckLimitBackgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitBackgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitBackgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 deckLimitBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 deckLimitLockLeftImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockLeftImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockLeftImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 deckLimitLockRightImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockRightImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockRightImagePivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> overlayImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> overlayImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 amountImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectElement0ImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement0ImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement0ImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectElement1ImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1ImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1ImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectElement2ImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2ImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2ImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 bottomBarImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomBarImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomBarImageSize)) = vector;
		}
	}

	public unsafe Vector2 bottomBarImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomBarImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomBarImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 emptySlotNameRibbonImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotNameRibbonImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotNameRibbonImageSize)) = vector;
		}
	}

	public unsafe Vector2 emptySlotNameRibbonImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotNameRibbonImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotNameRibbonImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 emptySlotImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotImageSize)) = vector;
		}
	}

	public unsafe Vector2 emptySlotImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 emptySlotDecoImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotDecoImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotDecoImageSize)) = vector;
		}
	}

	public unsafe Vector2 emptySlotDecoImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotDecoImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotDecoImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 emptySlotLockImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockImageSize)) = vector;
		}
	}

	public unsafe Vector2 emptySlotLockLeftImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockLeftImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockLeftImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 emptySlotLockRightImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockRightImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockRightImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 emptySlotHighlightImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotHighlightImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotHighlightImageSize)) = vector;
		}
	}

	public unsafe Vector2 emptySlotHighlightImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotHighlightImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotHighlightImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 headerFrameLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 headerLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 headerFrameRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 headerRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 headerFrameSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameSize)) = vector;
		}
	}

	public unsafe Vector2 headerFramePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFramePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFramePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 fireElementFrameLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 fireElementLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 fireElementFrameRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 fireElementRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 fireElementFramePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFramePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFramePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 airElementFrameLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 airElementLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 airElementFrameRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 airElementRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 airElementFramePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFramePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFramePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 waterElementFrameLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 waterElementLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 waterElementFrameRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 waterElementRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 waterElementFramePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFramePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFramePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 earthElementFrameLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 earthElementLeftPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementLeftPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementLeftPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 earthElementFrameRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 earthElementRightPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementRightPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementRightPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 earthElementFramePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFramePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFramePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 backImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 edgeHighlightImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_edgeHighlightImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_edgeHighlightImageSize)) = vector;
		}
	}

	public unsafe Vector2 edgeHighlightImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_edgeHighlightImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_edgeHighlightImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 shadowImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowImageSize)) = vector;
		}
	}

	public unsafe Vector2 shadowImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectHighlightEdgeImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightEdgeImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightEdgeImageSize)) = vector;
		}
	}

	public unsafe Vector2 effectHighlightEdgeImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightEdgeImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightEdgeImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectHighlightBackgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightBackgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightBackgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 effectHighlightBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectHighlightIconImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightIconImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightIconImageSize)) = vector;
		}
	}

	public unsafe Vector2 effectHighlightIconImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightIconImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightIconImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 actionHighlightEdgeImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightEdgeImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightEdgeImageSize)) = vector;
		}
	}

	public unsafe Vector2 actionHighlightEdgeImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightEdgeImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightEdgeImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 actionHighlightBackgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightBackgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightBackgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 actionHighlightBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 actionHighlightIconImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightIconImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightIconImageSize)) = vector;
		}
	}

	public unsafe Vector2 actionHighlightIconImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightIconImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightIconImagePivotOffset)) = vector;
		}
	}

	public unsafe float cardImageCharacterRenderSizeMagicNumber
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageCharacterRenderSizeMagicNumber);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageCharacterRenderSizeMagicNumber)) = num;
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 cardImageSpecialCharacterSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterSize)) = vector;
		}
	}

	public unsafe Vector2 cardImageSpecialCharacterPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImageSizeAdditional
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSizeAdditional);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSizeAdditional)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImagePivotOffsetAdditional
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffsetAdditional);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffsetAdditional)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> headerLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLabelSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLabelSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> headerLabelPivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLabelPivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLabelPivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rulesLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesLabelSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesLabelSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rulesLabelPivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesLabelPivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesLabelPivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> nameLabelPivotOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelPivotOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelPivotOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 nameLabelPivotOffsets_OpponentBoardCardZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelPivotOffsets_OpponentBoardCardZoom);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelPivotOffsets_OpponentBoardCardZoom)) = vector;
		}
	}

	public unsafe Vector2 amountLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelSize)) = vector;
		}
	}

	public unsafe Vector2 amountLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 cardNumberLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNumberLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNumberLabelSize)) = vector;
		}
	}

	public unsafe Vector2 cardNumberLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNumberLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNumberLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 deckLimitLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLabelSize)) = vector;
		}
	}

	public unsafe Vector2 deckLimitLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 fireLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabelSize)) = vector;
		}
	}

	public unsafe Vector2 fireLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 earthLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabelSize)) = vector;
		}
	}

	public unsafe Vector2 earthLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 airLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabelSize)) = vector;
		}
	}

	public unsafe Vector2 airLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 waterLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabelSize)) = vector;
		}
	}

	public unsafe Vector2 waterLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectElement0LabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement0LabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement0LabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectElement1LabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1LabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1LabelSize)) = vector;
		}
	}

	public unsafe Vector2 effectElement1LabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1LabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1LabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 effectElement2LabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2LabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2LabelSize)) = vector;
		}
	}

	public unsafe Vector2 effectElement2LabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2LabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2LabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 newLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLabelSize)) = vector;
		}
	}

	public unsafe Vector2 newLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLabelPivotOffset)) = vector;
		}
	}

	public unsafe Image blackVeilImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotNameRibbonImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotNameRibbonImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotNameRibbonImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotTopRightDecoImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotTopRightDecoImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotTopRightDecoImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotBottomRightDecoImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotBottomRightDecoImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotBottomRightDecoImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotBottomLeftDecoImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotBottomLeftDecoImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotBottomLeftDecoImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotTopLeftDecoImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotTopLeftDecoImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotTopLeftDecoImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotLockLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotLockRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotLockRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image emptySlotHighlightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotHighlightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_emptySlotHighlightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image backgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image borderImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image nameRibbonLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image nameRibbonMiddleImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonMiddleImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image nameRibbonRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameRibbonRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image cardImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image goldFlareImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image effectElement1Image
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1Image);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1Image)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image effectElement2Image
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2Image);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2Image)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image characterSideBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image characterSideImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterSideImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image headerFrameLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image headerLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image headerFrameRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image headerRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image headerFrameImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerFrameImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image fireElementFrameLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image fireElementLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image fireElementFrameRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image fireElementRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image fireElementFrameImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireElementFrameImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image airElementFrameLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image airElementLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image airElementFrameRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image airElementRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image airElementFrameImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airElementFrameImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image waterElementFrameLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image waterElementLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image waterElementFrameRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image waterElementRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image waterElementFrameImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterElementFrameImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image earthElementFrameLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image earthElementLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image earthElementFrameRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image earthElementRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image earthElementFrameImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthElementFrameImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image rulesTextAreaImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesTextAreaImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesTextAreaImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image bottomBarImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomBarImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomBarImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image rarityBadgeImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityBadgeImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image editionBadgeImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_editionBadgeImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_editionBadgeImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image amountImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image costValueBarBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Il2CppReferenceArray<Image> costValueBarFillImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarFillImages);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBarFillImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Image newLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image newBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image newRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image deckLimitBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image deckLimitLockLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockLeftImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image deckLimitLockRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockRightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLockRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image backImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image overlayImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image edgeHighlightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_edgeHighlightImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_edgeHighlightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image shadowImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shadowImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image effectHighlightEdgeImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightEdgeImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightEdgeImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image effectHighlightBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image effectHighlightIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightIconImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectHighlightIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image actionHighlightEdgeImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightEdgeImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightEdgeImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image actionHighlightBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image actionHighlightIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightIconImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionHighlightIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI amountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI headerLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headerLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI nameLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI effectElement1Label
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1Label);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement1Label)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI effectElement2Label
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2Label);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectElement2Label)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI fireLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI earthLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI airLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI waterLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI rulesLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulesLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI cardNumberLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNumberLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardNumberLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI deckLimitLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckLimitLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI newLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Il2CppStructArray<Color> amountLabelVertexColors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelVertexColors);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelVertexColors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Color normalTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalTextColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalTextColor)) = color;
		}
	}

	public unsafe Color grayTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayTextColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayTextColor)) = color;
		}
	}

	public unsafe Color grayColoredTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayColoredTextColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayColoredTextColor)) = color;
		}
	}

	public unsafe Color grayOverlayImageColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayOverlayImageColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayOverlayImageColor)) = color;
		}
	}

	public unsafe Color buttonPressedColorForNotAtGame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonPressedColorForNotAtGame);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonPressedColorForNotAtGame)) = color;
		}
	}

	public unsafe MultiImageButton cardMultiImageButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardMultiImageButton);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<MultiImageButton>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardMultiImageButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)multiImageButton));
		}
	}

	public unsafe Material opponentEdgeHighlightMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEdgeHighlightMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEdgeHighlightMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material playerEdgeHighlightMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEdgeHighlightMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEdgeHighlightMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material inactiveEdgeHighlightMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inactiveEdgeHighlightMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inactiveEdgeHighlightMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material rarityEdgeHighlightCommonMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightCommonMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightCommonMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material rarityEdgeHighlightUncommonMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightUncommonMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightUncommonMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material rarityEdgeHighlightRareMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightRareMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightRareMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material rarityEdgeHighlightUltraRareMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightUltraRareMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightUltraRareMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material rarityEdgeHighlightLegendaryMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightLegendaryMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rarityEdgeHighlightLegendaryMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material opponentBackgroundMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentBackgroundMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentBackgroundMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material playerBackgroundMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBackgroundMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBackgroundMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material characterBorderMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterBorderMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterBorderMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material characterFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material characterBorderGoldMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterBorderGoldMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterBorderGoldMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material characterFrameGoldMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterFrameGoldMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_characterFrameGoldMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material actionFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material effectFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material actionAndEffectFrameGoldMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionAndEffectFrameGoldMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionAndEffectFrameGoldMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material actionBorderMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionBorderMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionBorderMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material effectBorderMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectBorderMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectBorderMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material actionAndEffectBorderGoldMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionAndEffectBorderGoldMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_actionAndEffectBorderGoldMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material grayMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material grayColoredMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayColoredMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayColoredMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material normalLabelMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalLabelMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalLabelMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material fireFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material airFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material waterFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material earthFrameMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthFrameMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthFrameMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material fireLabelMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabelMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireLabelMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material airLabelMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabelMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airLabelMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material waterLabelMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabelMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterLabelMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material earthLabelMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabelMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthLabelMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> fireUpDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireUpDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireUpDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> fireUpParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireUpParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireUpParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> fireUpUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireUpUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireUpUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> fireDownDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireDownDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireDownDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> fireDownParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireDownParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireDownParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> fireDownUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireDownUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireDownUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> airUpDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airUpDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airUpDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> airUpParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airUpParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airUpParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> airUpUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airUpUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airUpUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> airDownDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airDownDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airDownDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> airDownParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airDownParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airDownParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> airDownUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airDownUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_airDownUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> waterUpDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterUpDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterUpDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> waterUpParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterUpParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterUpParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> waterUpUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterUpUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterUpUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> waterDownDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterDownDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterDownDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> waterDownParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterDownParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterDownParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> waterDownUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterDownUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterDownUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> earthUpDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthUpDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthUpDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> earthUpParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthUpParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthUpParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> earthUpUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthUpUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthUpUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<DeactivateParticleAfterPlay> earthDownDeactivateParticleAfterPlay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthDownDeactivateParticleAfterPlay);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeactivateParticleAfterPlay>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthDownDeactivateParticleAfterPlay)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> earthDownParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthDownParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthDownParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> earthDownUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthDownUIParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_earthDownUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 tempSizeMultiplier
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeMultiplier);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeMultiplier)) = vector;
		}
	}

	public unsafe Vector2 tempAnchorMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnchorMin);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnchorMin)) = vector;
		}
	}

	public unsafe Vector2 tempAnchorMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnchorMax);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnchorMax)) = vector;
		}
	}

	public unsafe Vector2 tempSizeDelta
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeDelta);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeDelta)) = vector;
		}
	}

	public unsafe Vector2 tempOffsetMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempOffsetMin);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempOffsetMin)) = vector;
		}
	}

	public unsafe Vector2 tempOffsetMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempOffsetMax);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempOffsetMax)) = vector;
		}
	}

	public unsafe Vector3 tempLocalScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempLocalScale);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempLocalScale)) = vector;
		}
	}

	public unsafe int tempIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIndex)) = num;
		}
	}

	public unsafe bool rotateGoldFlare
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateGoldFlare);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotateGoldFlare)) = flag;
		}
	}

	public unsafe float goldFlareRotationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareRotationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareRotationSpeed)) = num;
		}
	}

	public unsafe Vector3 goldFlareEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_goldFlareEulerAngles)) = vector;
		}
	}

	public unsafe Vector3 normalEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalEulerAngles)) = vector;
		}
	}

	public unsafe Vector3 opponentEulerAngles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEulerAngles);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEulerAngles)) = vector;
		}
	}

	public unsafe Vector3 normalFireEarthAirWaterLabelScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalFireEarthAirWaterLabelScale);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalFireEarthAirWaterLabelScale)) = vector;
		}
	}

	public unsafe Vector3 opponentFireEarthAirWaterLabelScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentFireEarthAirWaterLabelScale);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentFireEarthAirWaterLabelScale)) = vector;
		}
	}

	public unsafe Vector2 lastBaseSizeDelta
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBaseSizeDelta);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastBaseSizeDelta)) = vector;
		}
	}

	public unsafe int cardGameHandCardIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameHandCardIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameHandCardIndex)) = num;
		}
	}

	public unsafe int cardGameBoardCardIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameBoardCardIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameBoardCardIndex)) = num;
		}
	}

	public unsafe int currentFire
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFire);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFire)) = num;
		}
	}

	public unsafe int currentEarth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEarth);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEarth)) = num;
		}
	}

	public unsafe int currentAir
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAir);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAir)) = num;
		}
	}

	public unsafe int currentWater
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWater);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWater)) = num;
		}
	}

	public unsafe bool isSpecialCharacterCardImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSpecialCharacterCardImage);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSpecialCharacterCardImage)) = flag;
		}
	}

	public unsafe bool isGrayscale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isGrayscale);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isGrayscale)) = flag;
		}
	}

	public unsafe bool isOpponent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOpponent);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOpponent)) = flag;
		}
	}

	public unsafe Card card
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_card);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_card)) = card;
		}
	}

	public unsafe bool isGold
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isGold);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isGold)) = flag;
		}
	}

	public unsafe CardType slotPressedCardType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slotPressedCardType);
			return *(CardType*)num;
		}
		set
		{
			*(CardType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slotPressedCardType)) = cardType;
		}
	}

	public unsafe double pointerDownStartTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pointerDownStartTime);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pointerDownStartTime)) = num;
		}
	}

	public unsafe float pointerDownTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pointerDownTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pointerDownTimeCounter)) = num;
		}
	}

	public unsafe bool shouldHandlePointerUpAndDown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldHandlePointerUpAndDown);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldHandlePointerUpAndDown)) = flag;
		}
	}

	public unsafe bool shouldAnimateHiddenHandCardPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldAnimateHiddenHandCardPosition);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldAnimateHiddenHandCardPosition)) = flag;
		}
	}

	public unsafe bool isHiddenBetweenZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isHiddenBetweenZoom);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isHiddenBetweenZoom)) = flag;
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

	public unsafe float valueUpdateDelayTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_valueUpdateDelayTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_valueUpdateDelayTime)) = num;
		}
	}

	public unsafe CardAnimation cardAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardAnimation);
			return *(CardAnimation*)num;
		}
		set
		{
			*(CardAnimation*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardAnimation)) = cardAnimation;
		}
	}

	public unsafe CardGameCardAnimationFreeEmptySlot cardAnimationFreeEmptySlot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardAnimationFreeEmptySlot);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationFreeEmptySlot>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardAnimationFreeEmptySlot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationFreeEmptySlot));
		}
	}

	public unsafe CardGameCardAnimationEffectOrDiscardSlotHighlight cardGameCardAnimationEffectSlotHighlight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationEffectSlotHighlight);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationEffectOrDiscardSlotHighlight>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationEffectSlotHighlight)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationEffectOrDiscardSlotHighlight));
		}
	}

	public unsafe CardGameCardAnimationEffectOrDiscardSlotHighlight cardGameCardAnimationDiscardSlotHighlight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationDiscardSlotHighlight);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationEffectOrDiscardSlotHighlight>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationDiscardSlotHighlight)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationEffectOrDiscardSlotHighlight));
		}
	}

	public unsafe CardGameCardAnimationCardSelected cardAnimationCardSelected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardAnimationCardSelected);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationCardSelected>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardAnimationCardSelected)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationCardSelected));
		}
	}

	public unsafe CardGameCardAnimationAppearBoard cardGameCardAnimationAppearBoard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationAppearBoard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationAppearBoard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationAppearBoard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationAppearBoard));
		}
	}

	public unsafe CardGameCardAnimationRotate180 cardGameCardAnimationRotate180
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationRotate180);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationRotate180>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationRotate180)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationRotate));
		}
	}

	public unsafe CardGameCardAnimationCardZoom cardGameCardAnimationCardZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationCardZoom);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationCardZoom>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationCardZoom)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationCardZoom));
		}
	}

	public unsafe CardGameCardAnimationDrawFromOwnDeck cardGameCardAnimationDrawFromPlayerDeck
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationDrawFromPlayerDeck);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationDrawFromOwnDeck>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationDrawFromPlayerDeck)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationDrawFromOwnDeck));
		}
	}

	public unsafe CardGameCardAnimationDrawFromOwnDeck cardGameCardAnimationDrawFromOpponentDeck
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationDrawFromOpponentDeck);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationDrawFromOwnDeck>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationDrawFromOpponentDeck)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationDrawFromOwnDeck));
		}
	}

	public unsafe CardGameCardAnimationHandToBoard cardGameCardAnimationPlayerHandToBoard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationPlayerHandToBoard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationHandToBoard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationPlayerHandToBoard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationHandToBoard));
		}
	}

	public unsafe CardGameCardAnimationHandToBoard cardGameCardAnimationOpponentHandToBoard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationOpponentHandToBoard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationHandToBoard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationOpponentHandToBoard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationHandToBoard));
		}
	}

	public unsafe CardGameCardAnimationCollectionToDeck cardGameCardAnimationCollectionToDeck
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationCollectionToDeck);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationCollectionToDeck>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationCollectionToDeck)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationCollectionToDeck));
		}
	}

	public unsafe CardGameCardAnimationEffectToDiscard cardGameCardAnimationPlayerEffectToDiscard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationPlayerEffectToDiscard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationEffectToDiscard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationPlayerEffectToDiscard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationEffectToDiscard));
		}
	}

	public unsafe CardGameCardAnimationEffectToDiscard cardGameCardAnimationOpponentEffectToDiscard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationOpponentEffectToDiscard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationEffectToDiscard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationOpponentEffectToDiscard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationEffectToDiscard));
		}
	}

	public unsafe CardGameCardAnimationDeckToDiscard cardGameCardAnimationPlayerDeckToDiscard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationPlayerDeckToDiscard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationDeckToDiscard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationPlayerDeckToDiscard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationDeckToDiscard));
		}
	}

	public unsafe CardGameCardAnimationDeckToDiscard cardGameCardAnimationOpponentDeckToDiscard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationOpponentDeckToDiscard);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameCardAnimationDeckToDiscard>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardAnimationOpponentDeckToDiscard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCardAnimationDeckToDiscard));
		}
	}

	public unsafe CardGameValueChangedAnimation cardGameValueChangedAnimationFire
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationFire);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameValueChangedAnimation>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationFire)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameValueChangedAnimation));
		}
	}

	public unsafe CardGameValueChangedAnimation cardGameValueChangedAnimationAir
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationAir);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameValueChangedAnimation>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationAir)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameValueChangedAnimation));
		}
	}

	public unsafe CardGameValueChangedAnimation cardGameValueChangedAnimationWater
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationWater);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameValueChangedAnimation>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationWater)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameValueChangedAnimation));
		}
	}

	public unsafe CardGameValueChangedAnimation cardGameValueChangedAnimationEarth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationEarth);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameValueChangedAnimation>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameValueChangedAnimationEarth)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameValueChangedAnimation));
		}
	}

	static CardGameCard()
	{
		Il2CppClassPointerStore<CardGameCard>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameCard");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr);
		NativeFieldInfoPtr_myGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "myGameObject");
		NativeFieldInfoPtr_myRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "myRectTransform");
		NativeFieldInfoPtr_cardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameUI");
		NativeFieldInfoPtr_cardDefaultSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardDefaultSize");
		NativeFieldInfoPtr_cardImageRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImageRenderer");
		NativeFieldInfoPtr_emptySlotWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotWrapperGameObject");
		NativeFieldInfoPtr_cardWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardWrapperGameObject");
		NativeFieldInfoPtr_scaleWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "scaleWrapperGameObject");
		NativeFieldInfoPtr_backWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "backWrapperGameObject");
		NativeFieldInfoPtr_effectElementsWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElementsWrapperGameObject");
		NativeFieldInfoPtr_effectElement1GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement1GameObject");
		NativeFieldInfoPtr_effectElement2GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement2GameObject");
		NativeFieldInfoPtr_goldFlareMaskGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "goldFlareMaskGameObject");
		NativeFieldInfoPtr_goldFlareMaskRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "goldFlareMaskRectTransform");
		NativeFieldInfoPtr_baseRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "baseRectTransform");
		NativeFieldInfoPtr_rotateRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rotateRectTransform");
		NativeFieldInfoPtr_backgroundImagePivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "backgroundImagePivotOffsets");
		NativeFieldInfoPtr_borderImagePivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "borderImagePivotOffsets");
		NativeFieldInfoPtr_goldFlareImagePivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "goldFlareImagePivotOffsets");
		NativeFieldInfoPtr_characterSideBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterSideBackgroundImagePivotOffset");
		NativeFieldInfoPtr_characterSideImagePivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterSideImagePivotOffsets");
		NativeFieldInfoPtr_rarityBadgeImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityBadgeImageSize");
		NativeFieldInfoPtr_rarityBadgeImagePivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityBadgeImagePivotOffsets");
		NativeFieldInfoPtr_rulesTextAreaImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rulesTextAreaImageSize");
		NativeFieldInfoPtr_rulesTextAreaImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rulesTextAreaImagePivotOffset");
		NativeFieldInfoPtr_editionBadgeImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "editionBadgeImageSize");
		NativeFieldInfoPtr_editionBadgeImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "editionBadgeImagePivotOffset");
		NativeFieldInfoPtr_nameRibbonLeftImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonLeftImageSize");
		NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonLeftImagePivotOffset");
		NativeFieldInfoPtr_nameRibbonLeftImagePivotOffset_OpponentBoardCardZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonLeftImagePivotOffset_OpponentBoardCardZoom");
		NativeFieldInfoPtr_nameRibbonMiddleImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonMiddleImageSize");
		NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonMiddleImagePivotOffset");
		NativeFieldInfoPtr_nameRibbonMiddleImagePivotOffset_OpponentBoardCardZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonMiddleImagePivotOffset_OpponentBoardCardZoom");
		NativeFieldInfoPtr_nameRibbonRightImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonRightImageSize");
		NativeFieldInfoPtr_nameRibbonRightImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonRightImagePivotOffset");
		NativeFieldInfoPtr_nameRibbonRightImagePivotOffset_OpponentBoardCardZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonRightImagePivotOffset_OpponentBoardCardZoom");
		NativeFieldInfoPtr_costValueBarBackgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "costValueBarBackgroundImageSize");
		NativeFieldInfoPtr_costValueBarBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "costValueBarBackgroundImagePivotOffset");
		NativeFieldInfoPtr_costValueBarFillImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "costValueBarFillImageSize");
		NativeFieldInfoPtr_costValueBarFillImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "costValueBarFillImagePivotOffset");
		NativeFieldInfoPtr_newLeftImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newLeftImageSize");
		NativeFieldInfoPtr_newLeftImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newLeftImagePivotOffset");
		NativeFieldInfoPtr_newBackgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newBackgroundImageSize");
		NativeFieldInfoPtr_newBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newBackgroundImagePivotOffset");
		NativeFieldInfoPtr_newRightImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newRightImageSize");
		NativeFieldInfoPtr_newRightImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newRightImagePivotOffset");
		NativeFieldInfoPtr_deckLimitBackgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitBackgroundImageSize");
		NativeFieldInfoPtr_deckLimitBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitBackgroundImagePivotOffset");
		NativeFieldInfoPtr_deckLimitLockLeftImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLockLeftImagePivotOffset");
		NativeFieldInfoPtr_deckLimitLockRightImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLockRightImagePivotOffset");
		NativeFieldInfoPtr_overlayImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "overlayImageSize");
		NativeFieldInfoPtr_overlayImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "overlayImagePivotOffset");
		NativeFieldInfoPtr_amountImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "amountImagePivotOffset");
		NativeFieldInfoPtr_effectElement0ImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement0ImagePivotOffset");
		NativeFieldInfoPtr_effectElement1ImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement1ImagePivotOffset");
		NativeFieldInfoPtr_effectElement2ImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement2ImagePivotOffset");
		NativeFieldInfoPtr_bottomBarImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "bottomBarImageSize");
		NativeFieldInfoPtr_bottomBarImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "bottomBarImagePivotOffset");
		NativeFieldInfoPtr_emptySlotNameRibbonImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotNameRibbonImageSize");
		NativeFieldInfoPtr_emptySlotNameRibbonImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotNameRibbonImagePivotOffset");
		NativeFieldInfoPtr_emptySlotImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotImageSize");
		NativeFieldInfoPtr_emptySlotImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotImagePivotOffset");
		NativeFieldInfoPtr_emptySlotDecoImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotDecoImageSize");
		NativeFieldInfoPtr_emptySlotDecoImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotDecoImagePivotOffset");
		NativeFieldInfoPtr_emptySlotLockImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotLockImageSize");
		NativeFieldInfoPtr_emptySlotLockLeftImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotLockLeftImagePivotOffset");
		NativeFieldInfoPtr_emptySlotLockRightImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotLockRightImagePivotOffset");
		NativeFieldInfoPtr_emptySlotHighlightImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotHighlightImageSize");
		NativeFieldInfoPtr_emptySlotHighlightImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotHighlightImagePivotOffset");
		NativeFieldInfoPtr_headerFrameLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFrameLeftPivotOffset");
		NativeFieldInfoPtr_headerLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerLeftPivotOffset");
		NativeFieldInfoPtr_headerFrameRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFrameRightPivotOffset");
		NativeFieldInfoPtr_headerRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerRightPivotOffset");
		NativeFieldInfoPtr_headerFrameSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFrameSize");
		NativeFieldInfoPtr_headerFramePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFramePivotOffset");
		NativeFieldInfoPtr_fireElementFrameLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementFrameLeftPivotOffset");
		NativeFieldInfoPtr_fireElementLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementLeftPivotOffset");
		NativeFieldInfoPtr_fireElementFrameRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementFrameRightPivotOffset");
		NativeFieldInfoPtr_fireElementRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementRightPivotOffset");
		NativeFieldInfoPtr_fireElementFramePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementFramePivotOffset");
		NativeFieldInfoPtr_airElementFrameLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementFrameLeftPivotOffset");
		NativeFieldInfoPtr_airElementLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementLeftPivotOffset");
		NativeFieldInfoPtr_airElementFrameRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementFrameRightPivotOffset");
		NativeFieldInfoPtr_airElementRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementRightPivotOffset");
		NativeFieldInfoPtr_airElementFramePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementFramePivotOffset");
		NativeFieldInfoPtr_waterElementFrameLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementFrameLeftPivotOffset");
		NativeFieldInfoPtr_waterElementLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementLeftPivotOffset");
		NativeFieldInfoPtr_waterElementFrameRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementFrameRightPivotOffset");
		NativeFieldInfoPtr_waterElementRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementRightPivotOffset");
		NativeFieldInfoPtr_waterElementFramePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementFramePivotOffset");
		NativeFieldInfoPtr_earthElementFrameLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementFrameLeftPivotOffset");
		NativeFieldInfoPtr_earthElementLeftPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementLeftPivotOffset");
		NativeFieldInfoPtr_earthElementFrameRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementFrameRightPivotOffset");
		NativeFieldInfoPtr_earthElementRightPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementRightPivotOffset");
		NativeFieldInfoPtr_earthElementFramePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementFramePivotOffset");
		NativeFieldInfoPtr_backImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "backImagePivotOffset");
		NativeFieldInfoPtr_edgeHighlightImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "edgeHighlightImageSize");
		NativeFieldInfoPtr_edgeHighlightImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "edgeHighlightImagePivotOffset");
		NativeFieldInfoPtr_shadowImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "shadowImageSize");
		NativeFieldInfoPtr_shadowImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "shadowImagePivotOffset");
		NativeFieldInfoPtr_effectHighlightEdgeImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightEdgeImageSize");
		NativeFieldInfoPtr_effectHighlightEdgeImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightEdgeImagePivotOffset");
		NativeFieldInfoPtr_effectHighlightBackgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightBackgroundImageSize");
		NativeFieldInfoPtr_effectHighlightBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightBackgroundImagePivotOffset");
		NativeFieldInfoPtr_effectHighlightIconImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightIconImageSize");
		NativeFieldInfoPtr_effectHighlightIconImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightIconImagePivotOffset");
		NativeFieldInfoPtr_actionHighlightEdgeImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightEdgeImageSize");
		NativeFieldInfoPtr_actionHighlightEdgeImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightEdgeImagePivotOffset");
		NativeFieldInfoPtr_actionHighlightBackgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightBackgroundImageSize");
		NativeFieldInfoPtr_actionHighlightBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightBackgroundImagePivotOffset");
		NativeFieldInfoPtr_actionHighlightIconImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightIconImageSize");
		NativeFieldInfoPtr_actionHighlightIconImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightIconImagePivotOffset");
		NativeFieldInfoPtr_cardImageCharacterRenderSizeMagicNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImageCharacterRenderSizeMagicNumber");
		NativeFieldInfoPtr_cardImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImageSize");
		NativeFieldInfoPtr_cardImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImagePivotOffset");
		NativeFieldInfoPtr_cardImageSpecialCharacterSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImageSpecialCharacterSize");
		NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImageSpecialCharacterPivotOffset");
		NativeFieldInfoPtr_cardImageSizeAdditional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImageSizeAdditional");
		NativeFieldInfoPtr_cardImagePivotOffsetAdditional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImagePivotOffsetAdditional");
		NativeFieldInfoPtr_headerLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerLabelSize");
		NativeFieldInfoPtr_headerLabelPivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerLabelPivotOffsets");
		NativeFieldInfoPtr_rulesLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rulesLabelSize");
		NativeFieldInfoPtr_rulesLabelPivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rulesLabelPivotOffsets");
		NativeFieldInfoPtr_nameLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameLabelSize");
		NativeFieldInfoPtr_nameLabelPivotOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameLabelPivotOffsets");
		NativeFieldInfoPtr_nameLabelPivotOffsets_OpponentBoardCardZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameLabelPivotOffsets_OpponentBoardCardZoom");
		NativeFieldInfoPtr_amountLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "amountLabelSize");
		NativeFieldInfoPtr_amountLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "amountLabelPivotOffset");
		NativeFieldInfoPtr_cardNumberLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardNumberLabelSize");
		NativeFieldInfoPtr_cardNumberLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardNumberLabelPivotOffset");
		NativeFieldInfoPtr_deckLimitLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLabelSize");
		NativeFieldInfoPtr_deckLimitLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLabelPivotOffset");
		NativeFieldInfoPtr_fireLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireLabelSize");
		NativeFieldInfoPtr_fireLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireLabelPivotOffset");
		NativeFieldInfoPtr_earthLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthLabelSize");
		NativeFieldInfoPtr_earthLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthLabelPivotOffset");
		NativeFieldInfoPtr_airLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airLabelSize");
		NativeFieldInfoPtr_airLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airLabelPivotOffset");
		NativeFieldInfoPtr_waterLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterLabelSize");
		NativeFieldInfoPtr_waterLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterLabelPivotOffset");
		NativeFieldInfoPtr_effectElement0LabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement0LabelPivotOffset");
		NativeFieldInfoPtr_effectElement1LabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement1LabelSize");
		NativeFieldInfoPtr_effectElement1LabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement1LabelPivotOffset");
		NativeFieldInfoPtr_effectElement2LabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement2LabelSize");
		NativeFieldInfoPtr_effectElement2LabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement2LabelPivotOffset");
		NativeFieldInfoPtr_newLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newLabelSize");
		NativeFieldInfoPtr_newLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newLabelPivotOffset");
		NativeFieldInfoPtr_blackVeilImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "blackVeilImage");
		NativeFieldInfoPtr_emptySlotNameRibbonImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotNameRibbonImage");
		NativeFieldInfoPtr_emptySlotImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotImage");
		NativeFieldInfoPtr_emptySlotTopRightDecoImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotTopRightDecoImage");
		NativeFieldInfoPtr_emptySlotBottomRightDecoImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotBottomRightDecoImage");
		NativeFieldInfoPtr_emptySlotBottomLeftDecoImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotBottomLeftDecoImage");
		NativeFieldInfoPtr_emptySlotTopLeftDecoImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotTopLeftDecoImage");
		NativeFieldInfoPtr_emptySlotLockLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotLockLeftImage");
		NativeFieldInfoPtr_emptySlotLockRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotLockRightImage");
		NativeFieldInfoPtr_emptySlotHighlightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "emptySlotHighlightImage");
		NativeFieldInfoPtr_backgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "backgroundImage");
		NativeFieldInfoPtr_borderImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "borderImage");
		NativeFieldInfoPtr_nameRibbonLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonLeftImage");
		NativeFieldInfoPtr_nameRibbonMiddleImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonMiddleImage");
		NativeFieldInfoPtr_nameRibbonRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameRibbonRightImage");
		NativeFieldInfoPtr_cardImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardImage");
		NativeFieldInfoPtr_goldFlareImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "goldFlareImage");
		NativeFieldInfoPtr_effectElement1Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement1Image");
		NativeFieldInfoPtr_effectElement2Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement2Image");
		NativeFieldInfoPtr_characterSideBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterSideBackgroundImage");
		NativeFieldInfoPtr_characterSideImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterSideImage");
		NativeFieldInfoPtr_headerFrameLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFrameLeftImage");
		NativeFieldInfoPtr_headerLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerLeftImage");
		NativeFieldInfoPtr_headerFrameRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFrameRightImage");
		NativeFieldInfoPtr_headerRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerRightImage");
		NativeFieldInfoPtr_headerFrameImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerFrameImage");
		NativeFieldInfoPtr_fireElementFrameLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementFrameLeftImage");
		NativeFieldInfoPtr_fireElementLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementLeftImage");
		NativeFieldInfoPtr_fireElementFrameRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementFrameRightImage");
		NativeFieldInfoPtr_fireElementRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementRightImage");
		NativeFieldInfoPtr_fireElementFrameImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireElementFrameImage");
		NativeFieldInfoPtr_airElementFrameLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementFrameLeftImage");
		NativeFieldInfoPtr_airElementLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementLeftImage");
		NativeFieldInfoPtr_airElementFrameRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementFrameRightImage");
		NativeFieldInfoPtr_airElementRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementRightImage");
		NativeFieldInfoPtr_airElementFrameImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airElementFrameImage");
		NativeFieldInfoPtr_waterElementFrameLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementFrameLeftImage");
		NativeFieldInfoPtr_waterElementLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementLeftImage");
		NativeFieldInfoPtr_waterElementFrameRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementFrameRightImage");
		NativeFieldInfoPtr_waterElementRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementRightImage");
		NativeFieldInfoPtr_waterElementFrameImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterElementFrameImage");
		NativeFieldInfoPtr_earthElementFrameLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementFrameLeftImage");
		NativeFieldInfoPtr_earthElementLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementLeftImage");
		NativeFieldInfoPtr_earthElementFrameRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementFrameRightImage");
		NativeFieldInfoPtr_earthElementRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementRightImage");
		NativeFieldInfoPtr_earthElementFrameImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthElementFrameImage");
		NativeFieldInfoPtr_rulesTextAreaImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rulesTextAreaImage");
		NativeFieldInfoPtr_bottomBarImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "bottomBarImage");
		NativeFieldInfoPtr_rarityBadgeImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityBadgeImage");
		NativeFieldInfoPtr_editionBadgeImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "editionBadgeImage");
		NativeFieldInfoPtr_amountImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "amountImage");
		NativeFieldInfoPtr_costValueBarBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "costValueBarBackgroundImage");
		NativeFieldInfoPtr_costValueBarFillImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "costValueBarFillImages");
		NativeFieldInfoPtr_newLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newLeftImage");
		NativeFieldInfoPtr_newBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newBackgroundImage");
		NativeFieldInfoPtr_newRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newRightImage");
		NativeFieldInfoPtr_deckLimitBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitBackgroundImage");
		NativeFieldInfoPtr_deckLimitLockLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLockLeftImage");
		NativeFieldInfoPtr_deckLimitLockRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLockRightImage");
		NativeFieldInfoPtr_backImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "backImage");
		NativeFieldInfoPtr_overlayImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "overlayImage");
		NativeFieldInfoPtr_edgeHighlightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "edgeHighlightImage");
		NativeFieldInfoPtr_shadowImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "shadowImage");
		NativeFieldInfoPtr_effectHighlightEdgeImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightEdgeImage");
		NativeFieldInfoPtr_effectHighlightBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightBackgroundImage");
		NativeFieldInfoPtr_effectHighlightIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectHighlightIconImage");
		NativeFieldInfoPtr_actionHighlightEdgeImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightEdgeImage");
		NativeFieldInfoPtr_actionHighlightBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightBackgroundImage");
		NativeFieldInfoPtr_actionHighlightIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionHighlightIconImage");
		NativeFieldInfoPtr_amountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "amountLabel");
		NativeFieldInfoPtr_headerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "headerLabel");
		NativeFieldInfoPtr_nameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "nameLabel");
		NativeFieldInfoPtr_effectElement1Label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement1Label");
		NativeFieldInfoPtr_effectElement2Label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectElement2Label");
		NativeFieldInfoPtr_fireLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireLabel");
		NativeFieldInfoPtr_earthLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthLabel");
		NativeFieldInfoPtr_airLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airLabel");
		NativeFieldInfoPtr_waterLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterLabel");
		NativeFieldInfoPtr_rulesLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rulesLabel");
		NativeFieldInfoPtr_cardNumberLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardNumberLabel");
		NativeFieldInfoPtr_deckLimitLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "deckLimitLabel");
		NativeFieldInfoPtr_newLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "newLabel");
		NativeFieldInfoPtr_amountLabelVertexColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "amountLabelVertexColors");
		NativeFieldInfoPtr_normalTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "normalTextColor");
		NativeFieldInfoPtr_grayTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "grayTextColor");
		NativeFieldInfoPtr_grayColoredTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "grayColoredTextColor");
		NativeFieldInfoPtr_grayOverlayImageColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "grayOverlayImageColor");
		NativeFieldInfoPtr_buttonPressedColorForNotAtGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "buttonPressedColorForNotAtGame");
		NativeFieldInfoPtr_cardMultiImageButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardMultiImageButton");
		NativeFieldInfoPtr_opponentEdgeHighlightMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "opponentEdgeHighlightMaterial");
		NativeFieldInfoPtr_playerEdgeHighlightMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "playerEdgeHighlightMaterial");
		NativeFieldInfoPtr_inactiveEdgeHighlightMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "inactiveEdgeHighlightMaterial");
		NativeFieldInfoPtr_rarityEdgeHighlightCommonMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityEdgeHighlightCommonMaterial");
		NativeFieldInfoPtr_rarityEdgeHighlightUncommonMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityEdgeHighlightUncommonMaterial");
		NativeFieldInfoPtr_rarityEdgeHighlightRareMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityEdgeHighlightRareMaterial");
		NativeFieldInfoPtr_rarityEdgeHighlightUltraRareMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityEdgeHighlightUltraRareMaterial");
		NativeFieldInfoPtr_rarityEdgeHighlightLegendaryMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rarityEdgeHighlightLegendaryMaterial");
		NativeFieldInfoPtr_opponentBackgroundMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "opponentBackgroundMaterial");
		NativeFieldInfoPtr_playerBackgroundMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "playerBackgroundMaterial");
		NativeFieldInfoPtr_characterBorderMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterBorderMaterial");
		NativeFieldInfoPtr_characterFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterFrameMaterial");
		NativeFieldInfoPtr_characterBorderGoldMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterBorderGoldMaterial");
		NativeFieldInfoPtr_characterFrameGoldMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "characterFrameGoldMaterial");
		NativeFieldInfoPtr_actionFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionFrameMaterial");
		NativeFieldInfoPtr_effectFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectFrameMaterial");
		NativeFieldInfoPtr_actionAndEffectFrameGoldMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionAndEffectFrameGoldMaterial");
		NativeFieldInfoPtr_actionBorderMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionBorderMaterial");
		NativeFieldInfoPtr_effectBorderMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "effectBorderMaterial");
		NativeFieldInfoPtr_actionAndEffectBorderGoldMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "actionAndEffectBorderGoldMaterial");
		NativeFieldInfoPtr_grayMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "grayMaterial");
		NativeFieldInfoPtr_grayColoredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "grayColoredMaterial");
		NativeFieldInfoPtr_normalLabelMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "normalLabelMaterial");
		NativeFieldInfoPtr_fireFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireFrameMaterial");
		NativeFieldInfoPtr_airFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airFrameMaterial");
		NativeFieldInfoPtr_waterFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterFrameMaterial");
		NativeFieldInfoPtr_earthFrameMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthFrameMaterial");
		NativeFieldInfoPtr_fireLabelMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireLabelMaterial");
		NativeFieldInfoPtr_airLabelMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airLabelMaterial");
		NativeFieldInfoPtr_waterLabelMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterLabelMaterial");
		NativeFieldInfoPtr_earthLabelMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthLabelMaterial");
		NativeFieldInfoPtr_fireUpDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireUpDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_fireUpParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireUpParticleSystems");
		NativeFieldInfoPtr_fireUpUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireUpUIParticleSystems");
		NativeFieldInfoPtr_fireDownDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireDownDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_fireDownParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireDownParticleSystems");
		NativeFieldInfoPtr_fireDownUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "fireDownUIParticleSystems");
		NativeFieldInfoPtr_airUpDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airUpDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_airUpParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airUpParticleSystems");
		NativeFieldInfoPtr_airUpUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airUpUIParticleSystems");
		NativeFieldInfoPtr_airDownDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airDownDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_airDownParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airDownParticleSystems");
		NativeFieldInfoPtr_airDownUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "airDownUIParticleSystems");
		NativeFieldInfoPtr_waterUpDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterUpDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_waterUpParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterUpParticleSystems");
		NativeFieldInfoPtr_waterUpUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterUpUIParticleSystems");
		NativeFieldInfoPtr_waterDownDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterDownDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_waterDownParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterDownParticleSystems");
		NativeFieldInfoPtr_waterDownUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "waterDownUIParticleSystems");
		NativeFieldInfoPtr_earthUpDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthUpDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_earthUpParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthUpParticleSystems");
		NativeFieldInfoPtr_earthUpUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthUpUIParticleSystems");
		NativeFieldInfoPtr_earthDownDeactivateParticleAfterPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthDownDeactivateParticleAfterPlay");
		NativeFieldInfoPtr_earthDownParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthDownParticleSystems");
		NativeFieldInfoPtr_earthDownUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "earthDownUIParticleSystems");
		NativeFieldInfoPtr_tempSizeMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempSizeMultiplier");
		NativeFieldInfoPtr_tempAnchorMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempAnchorMin");
		NativeFieldInfoPtr_tempAnchorMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempAnchorMax");
		NativeFieldInfoPtr_tempSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempSizeDelta");
		NativeFieldInfoPtr_tempOffsetMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempOffsetMin");
		NativeFieldInfoPtr_tempOffsetMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempOffsetMax");
		NativeFieldInfoPtr_tempLocalScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempLocalScale");
		NativeFieldInfoPtr_tempIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "tempIndex");
		NativeFieldInfoPtr_rotateGoldFlare = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "rotateGoldFlare");
		NativeFieldInfoPtr_goldFlareRotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "goldFlareRotationSpeed");
		NativeFieldInfoPtr_goldFlareEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "goldFlareEulerAngles");
		NativeFieldInfoPtr_normalEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "normalEulerAngles");
		NativeFieldInfoPtr_opponentEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "opponentEulerAngles");
		NativeFieldInfoPtr_normalFireEarthAirWaterLabelScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "normalFireEarthAirWaterLabelScale");
		NativeFieldInfoPtr_opponentFireEarthAirWaterLabelScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "opponentFireEarthAirWaterLabelScale");
		NativeFieldInfoPtr_lastBaseSizeDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "lastBaseSizeDelta");
		NativeFieldInfoPtr_cardGameHandCardIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameHandCardIndex");
		NativeFieldInfoPtr_cardGameBoardCardIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameBoardCardIndex");
		NativeFieldInfoPtr_currentFire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "currentFire");
		NativeFieldInfoPtr_currentEarth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "currentEarth");
		NativeFieldInfoPtr_currentAir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "currentAir");
		NativeFieldInfoPtr_currentWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "currentWater");
		NativeFieldInfoPtr_isSpecialCharacterCardImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "isSpecialCharacterCardImage");
		NativeFieldInfoPtr_isGrayscale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "isGrayscale");
		NativeFieldInfoPtr_isOpponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "isOpponent");
		NativeFieldInfoPtr_card = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "card");
		NativeFieldInfoPtr_isGold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "isGold");
		NativeFieldInfoPtr_slotPressedCardType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "slotPressedCardType");
		NativeFieldInfoPtr_pointerDownStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "pointerDownStartTime");
		NativeFieldInfoPtr_pointerDownTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "pointerDownTimeCounter");
		NativeFieldInfoPtr_shouldHandlePointerUpAndDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "shouldHandlePointerUpAndDown");
		NativeFieldInfoPtr_shouldAnimateHiddenHandCardPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "shouldAnimateHiddenHandCardPosition");
		NativeFieldInfoPtr_isHiddenBetweenZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "isHiddenBetweenZoom");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_valueUpdateDelayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "valueUpdateDelayTime");
		NativeFieldInfoPtr_cardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardAnimation");
		NativeFieldInfoPtr_cardAnimationFreeEmptySlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardAnimationFreeEmptySlot");
		NativeFieldInfoPtr_cardGameCardAnimationEffectSlotHighlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationEffectSlotHighlight");
		NativeFieldInfoPtr_cardGameCardAnimationDiscardSlotHighlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationDiscardSlotHighlight");
		NativeFieldInfoPtr_cardAnimationCardSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardAnimationCardSelected");
		NativeFieldInfoPtr_cardGameCardAnimationAppearBoard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationAppearBoard");
		NativeFieldInfoPtr_cardGameCardAnimationRotate180 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationRotate180");
		NativeFieldInfoPtr_cardGameCardAnimationCardZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationCardZoom");
		NativeFieldInfoPtr_cardGameCardAnimationDrawFromPlayerDeck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationDrawFromPlayerDeck");
		NativeFieldInfoPtr_cardGameCardAnimationDrawFromOpponentDeck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationDrawFromOpponentDeck");
		NativeFieldInfoPtr_cardGameCardAnimationPlayerHandToBoard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationPlayerHandToBoard");
		NativeFieldInfoPtr_cardGameCardAnimationOpponentHandToBoard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationOpponentHandToBoard");
		NativeFieldInfoPtr_cardGameCardAnimationCollectionToDeck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationCollectionToDeck");
		NativeFieldInfoPtr_cardGameCardAnimationPlayerEffectToDiscard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationPlayerEffectToDiscard");
		NativeFieldInfoPtr_cardGameCardAnimationOpponentEffectToDiscard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationOpponentEffectToDiscard");
		NativeFieldInfoPtr_cardGameCardAnimationPlayerDeckToDiscard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationPlayerDeckToDiscard");
		NativeFieldInfoPtr_cardGameCardAnimationOpponentDeckToDiscard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameCardAnimationOpponentDeckToDiscard");
		NativeFieldInfoPtr_cardGameValueChangedAnimationFire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameValueChangedAnimationFire");
		NativeFieldInfoPtr_cardGameValueChangedAnimationAir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameValueChangedAnimationAir");
		NativeFieldInfoPtr_cardGameValueChangedAnimationWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameValueChangedAnimationWater");
		NativeFieldInfoPtr_cardGameValueChangedAnimationEarth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, "cardGameValueChangedAnimationEarth");
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680763);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680764);
		NativeMethodInfoPtr_PointerDown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680765);
		NativeMethodInfoPtr_PointerUp_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680766);
		NativeMethodInfoPtr_SetShouldHandlePointerUpAndDown_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680767);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680768);
		NativeMethodInfoPtr_GetMyRectTransform_Public_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680769);
		NativeMethodInfoPtr_Init_Private_Void_CardBacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680770);
		NativeMethodInfoPtr_Init_Public_Void_Card_Boolean_CardBacks_Boolean_Boolean_Boolean_ShowDeckLimitType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680771);
		NativeMethodInfoPtr_SetEffectElement_Private_Void_Sprite_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680772);
		NativeMethodInfoPtr_SetColored_Public_Void_Boolean_CardType_Boolean_CardCharacterSide_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680773);
		NativeMethodInfoPtr_ChangePlayerCardColorInGame_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680774);
		NativeMethodInfoPtr_SetImageColor_Private_Void_Image_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680775);
		NativeMethodInfoPtr_SetTextColor_Private_Void_TextMeshProUGUI_Color_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680776);
		NativeMethodInfoPtr_UpdateAmountLabel_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680777);
		NativeMethodInfoPtr_SetCardImage_Public_Void_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680778);
		NativeMethodInfoPtr_ShowCardForOpenCardPackUI_Public_Void_Card_Boolean_CardBacks_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680779);
		NativeMethodInfoPtr_ShowCardForHighlightUI_Public_Void_Card_Boolean_CardBacks_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680780);
		NativeMethodInfoPtr_ShowCardBackForHighlightUI_Public_Void_CardBacks_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680781);
		NativeMethodInfoPtr_ShowCard_Public_Void_Card_Boolean_CardBacks_Boolean_Boolean_Boolean_ShowDeckLimitType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680782);
		NativeMethodInfoPtr_ShowCard_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680783);
		NativeMethodInfoPtr_UpdateCardValues_Public_Void_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680784);
		NativeMethodInfoPtr_UpdateFireLabelText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680785);
		NativeMethodInfoPtr_UpdateAirLabelText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680786);
		NativeMethodInfoPtr_UpdateWaterLabelText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680787);
		NativeMethodInfoPtr_UpdateEarthLabelText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680788);
		NativeMethodInfoPtr_SetCurrentFireValue_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680789);
		NativeMethodInfoPtr_DoFireUpParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680790);
		NativeMethodInfoPtr_DoFireDownParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680791);
		NativeMethodInfoPtr_SetCurrentAirValue_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680792);
		NativeMethodInfoPtr_DoAirUpParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680793);
		NativeMethodInfoPtr_DoAirDownParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680794);
		NativeMethodInfoPtr_SetCurrentWaterValue_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680795);
		NativeMethodInfoPtr_DoWaterUpParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680796);
		NativeMethodInfoPtr_DoWaterDownParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680797);
		NativeMethodInfoPtr_SetCurrentEarthValue_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680798);
		NativeMethodInfoPtr_DoEarthUpParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680799);
		NativeMethodInfoPtr_DoEarthDownParticle_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680800);
		NativeMethodInfoPtr_SetSelected_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680801);
		NativeMethodInfoPtr_ShowCardBack_Public_Void_CardBacks_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680802);
		NativeMethodInfoPtr_ShowCardBackWithName_Public_Void_CardBacks_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680803);
		NativeMethodInfoPtr_ShowEmptySlot_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680804);
		NativeMethodInfoPtr_ActivateEmptySlotLockIcons_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680805);
		NativeMethodInfoPtr_DeactivateEmptySlotLockIcons_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680806);
		NativeMethodInfoPtr_IsEmptySlot_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680807);
		NativeMethodInfoPtr_HideCardBetweenZoom_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680808);
		NativeMethodInfoPtr_DeactivateValueChangedAnimations_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680809);
		NativeMethodInfoPtr_HideCard_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680810);
		NativeMethodInfoPtr_IsHidden_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680811);
		NativeMethodInfoPtr_DisableCard_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680812);
		NativeMethodInfoPtr_IsDisabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680813);
		NativeMethodInfoPtr_SetIsOpponent_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680814);
		NativeMethodInfoPtr_SetEdgeHighlightMaterials_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680815);
		NativeMethodInfoPtr_BoardCardsZoomHelper_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680816);
		NativeMethodInfoPtr_SetCardRotationAtBoard_Public_Void_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680817);
		NativeMethodInfoPtr_SetCardBackgroundImageColor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680818);
		NativeMethodInfoPtr_SetCardValueLabelsRotation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680819);
		NativeMethodInfoPtr_RotateCard_Public_Void_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680820);
		NativeMethodInfoPtr_IsOpponent_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680821);
		NativeMethodInfoPtr_SetCardGameHandCardIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680822);
		NativeMethodInfoPtr_GetCardGameHandCardIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680823);
		NativeMethodInfoPtr_SetCardGameBoardCardIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680824);
		NativeMethodInfoPtr_GetCardGameBoardCardIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680825);
		NativeMethodInfoPtr_GetCard_Public_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680826);
		NativeMethodInfoPtr_GetIsGold_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680827);
		NativeMethodInfoPtr_GetCardScale_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680828);
		NativeMethodInfoPtr_SetBaseSize_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680829);
		NativeMethodInfoPtr_SetAnchoredPosition_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680830);
		NativeMethodInfoPtr_SetAsLastSibling_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680831);
		NativeMethodInfoPtr_SetShouldAnimateHiddenHandCardPosition_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680832);
		NativeMethodInfoPtr_GetShouldAnimateHiddenHandCardPosition_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680833);
		NativeMethodInfoPtr_GetDefaultCardSize_Public_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680834);
		NativeMethodInfoPtr_GetDefaultTotalCardSize_Public_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680835);
		NativeMethodInfoPtr_SetSlotPressedCardType_Public_Void_CardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680836);
		NativeMethodInfoPtr_GetCurrentCardAnimation_Public_CardAnimation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680837);
		NativeMethodInfoPtr_ActivateCardAnimation_Public_Void_CardAnimation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680838);
		NativeMethodInfoPtr_DeactivateCardAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680839);
		NativeMethodInfoPtr_GetNormalEulerAngles_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680840);
		NativeMethodInfoPtr_GetOpponentEulerAngles_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680841);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr, 100680842);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 313698, XrefRangeEnd = 313819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 313819, XrefRangeEnd = 313853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 313853, XrefRangeEnd = 313874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PointerDown()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PointerDown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 313874, XrefRangeEnd = 313876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PointerUp()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PointerUp_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetShouldHandlePointerUpAndDown(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetShouldHandlePointerUpAndDown_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(23)]
	[CachedScanResults(RefRangeStart = 313904, RefRangeEnd = 313927, XrefRangeStart = 313876, XrefRangeEnd = 313904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RectTransform GetMyRectTransform()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMyRectTransform_Public_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 313927, XrefRangeEnd = 313928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(CardBacks cardBack)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&cardBack);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Void_CardBacks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(49)]
	[CachedScanResults(RefRangeStart = 315179, RefRangeEnd = 315228, XrefRangeStart = 313928, XrefRangeEnd = 315179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(Card card, bool isGold, CardBacks cardBack, bool isGrayscale = false, bool isAtGame = false, bool showCostValueBar = false, ShowDeckLimitType showDeckLimit = ShowDeckLimitType.None, bool hideNameRibbon = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[8];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGold;
		*(CardBacks**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &cardBack;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayscale;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &isAtGame;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &showCostValueBar;
		*(ShowDeckLimitType**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &showDeckLimit;
		*(bool**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = &hideNameRibbon;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_Card_Boolean_CardBacks_Boolean_Boolean_Boolean_ShowDeckLimitType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 315252, RefRangeEnd = 315260, XrefRangeStart = 315228, XrefRangeEnd = 315252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEffectElement(Sprite sprite, int elementValue, bool isGrayscale = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &elementValue;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayscale;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEffectElement_Private_Void_Sprite_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 315327, RefRangeEnd = 315332, XrefRangeStart = 315260, XrefRangeEnd = 315327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetColored(bool colored, CardType cardType, bool isGold, CardCharacterSide cardCharacterSide, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = (nint)(&colored);
		*(CardType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &cardType;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &isGold;
		*(CardCharacterSide**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &cardCharacterSide;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetColored_Public_Void_Boolean_CardType_Boolean_CardCharacterSide_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 315402, RefRangeEnd = 315405, XrefRangeStart = 315332, XrefRangeEnd = 315402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangePlayerCardColorInGame(bool isGrayscale)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&isGrayscale);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangePlayerCardColorInGame_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315405, XrefRangeEnd = 315406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetImageColor(Image image, Material material)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetImageColor_Private_Void_Image_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 315416, RefRangeEnd = 315419, XrefRangeStart = 315406, XrefRangeEnd = 315416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetTextColor(TextMeshProUGUI textMeshProUGUI, Color color, Material material = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI);
		*(Color**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &color;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTextColor_Private_Void_TextMeshProUGUI_Color_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 315448, RefRangeEnd = 315451, XrefRangeStart = 315419, XrefRangeEnd = 315448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateAmountLabel(int amount, bool isAtCollection = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&amount);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isAtCollection;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAmountLabel_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 315476, RefRangeEnd = 315477, XrefRangeStart = 315451, XrefRangeEnd = 315476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCardImage(Card card)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImage_Public_Void_Card_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315477, XrefRangeEnd = 315600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardForOpenCardPackUI(Card card, bool isGold, CardBacks cardBack, int amount, bool isNew, bool showRarityEdges = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[6];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGold;
		*(CardBacks**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &cardBack;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &isNew;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &showRarityEdges;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardForOpenCardPackUI_Public_Void_Card_Boolean_CardBacks_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315600, XrefRangeEnd = 315645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardForHighlightUI(Card card, bool isGold, CardBacks cardBack, int amount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGold;
		*(CardBacks**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &cardBack;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardForHighlightUI_Public_Void_Card_Boolean_CardBacks_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315645, XrefRangeEnd = 315752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardBackForHighlightUI(CardBacks cardBack, bool isGrayScale)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&cardBack);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayScale;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardBackForHighlightUI_Public_Void_CardBacks_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315752, XrefRangeEnd = 315757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCard(Card card, bool isGold, CardBacks cardBack, bool isGrayscale = false, bool isAtGame = false, bool showCostValueBar = false, ShowDeckLimitType showDeckLimit = ShowDeckLimitType.None, int amount = 1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[8];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGold;
		*(CardBacks**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &cardBack;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayscale;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &isAtGame;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &showCostValueBar;
		*(ShowDeckLimitType**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &showDeckLimit;
		*(int**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCard_Public_Void_Card_Boolean_CardBacks_Boolean_Boolean_Boolean_ShowDeckLimitType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 315762, RefRangeEnd = 315769, XrefRangeStart = 315757, XrefRangeEnd = 315762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCard()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCard_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 315783, RefRangeEnd = 315795, XrefRangeStart = 315769, XrefRangeEnd = 315783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateCardValues(int fire, int air, int water, int earth, bool showParticles = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = (nint)(&fire);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &air;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &water;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &earth;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &showParticles;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateCardValues_Public_Void_Int32_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 315815, RefRangeEnd = 315817, XrefRangeStart = 315795, XrefRangeEnd = 315815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateFireLabelText()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateFireLabelText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 315837, RefRangeEnd = 315839, XrefRangeStart = 315817, XrefRangeEnd = 315837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateAirLabelText()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAirLabelText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 315859, RefRangeEnd = 315861, XrefRangeStart = 315839, XrefRangeEnd = 315859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateWaterLabelText()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateWaterLabelText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 315881, RefRangeEnd = 315884, XrefRangeStart = 315861, XrefRangeEnd = 315881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateEarthLabelText()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateEarthLabelText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetCurrentFireValue(int value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCurrentFireValue_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315884, XrefRangeEnd = 315899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoFireUpParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoFireUpParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315899, XrefRangeEnd = 315914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoFireDownParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoFireDownParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetCurrentAirValue(int value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCurrentAirValue_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315914, XrefRangeEnd = 315929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoAirUpParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoAirUpParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315929, XrefRangeEnd = 315944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoAirDownParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoAirDownParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetCurrentWaterValue(int value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCurrentWaterValue_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315944, XrefRangeEnd = 315959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoWaterUpParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoWaterUpParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315959, XrefRangeEnd = 315974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoWaterDownParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoWaterDownParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetCurrentEarthValue(int value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCurrentEarthValue_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315974, XrefRangeEnd = 315989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoEarthUpParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoEarthUpParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316004, RefRangeEnd = 316005, XrefRangeStart = 315989, XrefRangeEnd = 316004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoEarthDownParticle(float delay)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delay);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoEarthDownParticle_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316005, XrefRangeEnd = 316011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSelected(bool flag, bool isGrayScale = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&flag);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayScale;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSelected_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 316042, RefRangeEnd = 316047, XrefRangeStart = 316011, XrefRangeEnd = 316042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardBack(CardBacks cardBack, bool isGrayScale = false, bool showEdgeHighlight = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&cardBack);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayScale;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &showEdgeHighlight;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardBack_Public_Void_CardBacks_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316163, RefRangeEnd = 316164, XrefRangeStart = 316047, XrefRangeEnd = 316163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardBackWithName(CardBacks cardBack, bool isGrayScale = false, bool showEdgeHighlight = false, bool isAtGame = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&cardBack);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &isGrayScale;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &showEdgeHighlight;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &isAtGame;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardBackWithName_Public_Void_CardBacks_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 316178, RefRangeEnd = 316185, XrefRangeStart = 316164, XrefRangeEnd = 316178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowEmptySlot(bool shouldReset = true, bool showNameRibbon = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&shouldReset);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &showNameRibbon;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowEmptySlot_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316190, RefRangeEnd = 316191, XrefRangeStart = 316185, XrefRangeEnd = 316190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateEmptySlotLockIcons()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateEmptySlotLockIcons_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316196, RefRangeEnd = 316197, XrefRangeStart = 316191, XrefRangeEnd = 316196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateEmptySlotLockIcons()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateEmptySlotLockIcons_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 316202, RefRangeEnd = 316206, XrefRangeStart = 316197, XrefRangeEnd = 316202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsEmptySlot()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsEmptySlot_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316206, XrefRangeEnd = 316211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideCardBetweenZoom()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideCardBetweenZoom_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 316219, RefRangeEnd = 316227, XrefRangeStart = 316211, XrefRangeEnd = 316219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateValueChangedAnimations()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateValueChangedAnimations_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(35)]
	[CachedScanResults(RefRangeStart = 316234, RefRangeEnd = 316269, XrefRangeStart = 316227, XrefRangeEnd = 316234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideCard()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideCard_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 316274, RefRangeEnd = 316280, XrefRangeStart = 316269, XrefRangeEnd = 316274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsHidden()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsHidden_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 316284, RefRangeEnd = 316289, XrefRangeStart = 316280, XrefRangeEnd = 316284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DisableCard()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DisableCard_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 316292, RefRangeEnd = 316299, XrefRangeStart = 316289, XrefRangeEnd = 316292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsDisabled()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsDisabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetIsOpponent(bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&isOpponent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsOpponent_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316300, RefRangeEnd = 316301, XrefRangeStart = 316299, XrefRangeEnd = 316300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEdgeHighlightMaterials(bool isGrayScale)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&isGrayScale);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEdgeHighlightMaterials_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 316336, RefRangeEnd = 316338, XrefRangeStart = 316301, XrefRangeEnd = 316336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void BoardCardsZoomHelper(bool isOpponentCard)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&isOpponentCard);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BoardCardsZoomHelper_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 316349, RefRangeEnd = 316351, XrefRangeStart = 316338, XrefRangeEnd = 316349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCardRotationAtBoard(bool isOpponentCard, bool forceRotate, bool activateEmptySlotWrapper = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isOpponentCard);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &forceRotate;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &activateEmptySlotWrapper;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardRotationAtBoard_Public_Void_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 316359, RefRangeEnd = 316365, XrefRangeStart = 316351, XrefRangeEnd = 316359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCardBackgroundImageColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardBackgroundImageColor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 316381, RefRangeEnd = 316387, XrefRangeStart = 316365, XrefRangeEnd = 316381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCardValueLabelsRotation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardValueLabelsRotation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316387, XrefRangeEnd = 316390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RotateCard(float lerpValue, Vector3 startEulerAngles, Vector3 endEulerAngles)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&lerpValue);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &startEulerAngles;
		*(Vector3**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &endEulerAngles;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RotateCard_Public_Void_Single_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool IsOpponent()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsOpponent_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetCardGameHandCardIndex(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardGameHandCardIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetCardGameHandCardIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameHandCardIndex_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetCardGameBoardCardIndex(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardGameBoardCardIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetCardGameBoardCardIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameBoardCardIndex_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Card GetCard()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCard_Public_Card_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Card*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool GetIsGold()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsGold_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316390, XrefRangeEnd = 316391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetCardScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardScale_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316391, XrefRangeEnd = 316394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBaseSize(float width, float height)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&width);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &height;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBaseSize_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316394, XrefRangeEnd = 316397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnchoredPosition(Vector2 newAnchoredPosition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&newAnchoredPosition);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnchoredPosition_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 316404, RefRangeEnd = 316408, XrefRangeStart = 316397, XrefRangeEnd = 316404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAsLastSibling()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAsLastSibling_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetShouldAnimateHiddenHandCardPosition(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetShouldAnimateHiddenHandCardPosition_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool GetShouldAnimateHiddenHandCardPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShouldAnimateHiddenHandCardPosition_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 316408, RefRangeEnd = 316425, XrefRangeStart = 316408, XrefRangeEnd = 316408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetDefaultCardSize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCardSize_Public_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 316428, RefRangeEnd = 316430, XrefRangeStart = 316425, XrefRangeEnd = 316428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetDefaultTotalCardSize(bool isAtGame)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&isAtGame);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultTotalCardSize_Public_Vector2_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetSlotPressedCardType(CardType slotPressedCardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&slotPressedCardType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSlotPressedCardType_Public_Void_CardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe CardAnimation GetCurrentCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentCardAnimation_Public_CardAnimation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardAnimation*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 316436, RefRangeEnd = 316444, XrefRangeStart = 316430, XrefRangeEnd = 316436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateCardAnimation(CardAnimation cardAnimation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&cardAnimation);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateCardAnimation_Public_Void_CardAnimation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 316446, RefRangeEnd = 316454, XrefRangeStart = 316444, XrefRangeEnd = 316446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateCardAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateCardAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe Vector3 GetNormalEulerAngles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNormalEulerAngles_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Vector3 GetOpponentEulerAngles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOpponentEulerAngles_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316454, XrefRangeEnd = 316457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameCard()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameCard>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameCard(IntPtr pointer)
		: base(pointer)
	{
	}
}
