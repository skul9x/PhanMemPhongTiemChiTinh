using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000053 RID: 83
	internal static class LtImgSfxExports
	{
		// Token: 0x0600032D RID: 813 RVA: 0x00001000 File Offset: 0x00000400
		public unsafe static int L_LightBitmap(void* pBitmap, void* pLightInfo, uint uLightNo, uint uBright, uint uAmbient, uint crAmbientClr, uint uFlags)
		{
			return <Module>.L_LightBitmap((_BITMAPHANDLE*)pBitmap, (_LIGHTINFO*)pLightInfo, uLightNo, uBright, uAmbient, crAmbientClr, uFlags);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000101C File Offset: 0x0000041C
		public unsafe static int L_DryBitmap(void* pBitmap, uint uDim, uint uFlags)
		{
			return <Module>.L_DryBitmap((_BITMAPHANDLE*)pBitmap, uDim, uFlags);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00001034 File Offset: 0x00000434
		public unsafe static int L_DrawStarBitmap(void* pBitmap, void* pStarInfo, uint uFlags)
		{
			return <Module>.L_DrawStarBitmap((_BITMAPHANDLE*)pBitmap, (_STARINFO*)pStarInfo, uFlags);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000104C File Offset: 0x0000044C
		public unsafe static int L_RevEffectBitmap(void* pBitmap, uint uLineSpace, uint uMaximumHeight, uint uFlags)
		{
			return <Module>.L_RevEffectBitmap((_BITMAPHANDLE*)pBitmap, uLineSpace, uMaximumHeight, uFlags);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00001064 File Offset: 0x00000464
		public unsafe static int L_FunctionalLightBitmap(void* pBitmap, void* pLightParams, uint uFlags)
		{
			return <Module>.L_FunctionalLightBitmap((_BITMAPHANDLE*)pBitmap, (_LIGHTPARAMS*)pLightParams, uFlags);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000107C File Offset: 0x0000047C
		public unsafe static int L_FragmentBitmap(void* pBitmap, uint uOffset, uint uOpacity, uint uFlags)
		{
			return <Module>.L_FragmentBitmap((_BITMAPHANDLE*)pBitmap, uOffset, uOpacity, uFlags);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00001094 File Offset: 0x00000494
		public unsafe static int L_VignetteBitmap(void* pBitmap, void* pVignetteInfo, uint uFlags)
		{
			return <Module>.L_VignetteBitmap((_BITMAPHANDLE*)pBitmap, (_tagVIGNETTEINFO*)pVignetteInfo, uFlags);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000010AC File Offset: 0x000004AC
		public unsafe static int L_MosaicTilesBitmap(void* pBitmap, void* pMosaicTilesInfo, uint uFlags)
		{
			return <Module>.L_MosaicTilesBitmap((_BITMAPHANDLE*)pBitmap, (_tagMOSAICTILESINFO*)pMosaicTilesInfo, uFlags);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000010C4 File Offset: 0x000004C4
		public unsafe static int L_PlasmaFilterBitmap(void* pBitmap, void* pPlasmaInfo, uint uFlags)
		{
			return <Module>.L_PlasmaFilterBitmap((_BITMAPHANDLE*)pBitmap, (_PLASMAINFO*)pPlasmaInfo, uFlags);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000010DC File Offset: 0x000004DC
		public unsafe static int L_ColoredPencilBitmap(void* pBitmap, uint uRatio, uint uDim, uint uFlags)
		{
			return <Module>.L_ColoredPencilBitmap((_BITMAPHANDLE*)pBitmap, uRatio, uDim, uFlags);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000010F4 File Offset: 0x000004F4
		public unsafe static int L_DiffuseGlowBitmap(void* pBitmap, int nGlowAmount, uint uClearAmount, uint uSpreadAmount, uint uWhiteNoise, uint crGlowColor, uint uFlags)
		{
			return <Module>.L_DiffuseGlowBitmap((_BITMAPHANDLE*)pBitmap, nGlowAmount, uClearAmount, uSpreadAmount, uWhiteNoise, crGlowColor, uFlags);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00001110 File Offset: 0x00000510
		public unsafe static int L_CylindricalBitmap(void* pBitmap, int nValue, uint uType, uint uFlags)
		{
			return <Module>.L_CylindricalBitmap((_BITMAPHANDLE*)pBitmap, nValue, uType, uFlags);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00001128 File Offset: 0x00000528
		public unsafe static int L_RadialBlurBitmap(void* pBitmap, uint uDim, uint uStress, tagPOINT CenterPt, uint uFlags)
		{
			return <Module>.L_RadialBlurBitmap((_BITMAPHANDLE*)pBitmap, uDim, uStress, CenterPt, uFlags);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00001140 File Offset: 0x00000540
		public unsafe static int L_SwirlBitmap(void* pBitmap, int nAngle, tagPOINT CenterPt, uint uFlags)
		{
			return <Module>.L_SwirlBitmap((_BITMAPHANDLE*)pBitmap, nAngle, CenterPt, uFlags);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00001158 File Offset: 0x00000558
		public unsafe static int L_ZoomBlurBitmap(void* pBitmap, uint uDim, uint uStress, tagPOINT CenterPt, uint uFlags)
		{
			return <Module>.L_ZoomBlurBitmap((_BITMAPHANDLE*)pBitmap, uDim, uStress, CenterPt, uFlags);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00001170 File Offset: 0x00000570
		public unsafe static int L_ImpressionistBitmap(void* pBitmap, uint uHorzDim, uint uVertDim, uint uFlags)
		{
			return <Module>.L_ImpressionistBitmap((_BITMAPHANDLE*)pBitmap, uHorzDim, uVertDim, uFlags);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00001188 File Offset: 0x00000588
		public unsafe static int L_WindBitmap(void* pBitmap, uint uDim, int nAngle, uint uOpacity, uint uFlags)
		{
			return <Module>.L_WindBitmap((_BITMAPHANDLE*)pBitmap, uDim, nAngle, uOpacity, uFlags);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x000011A0 File Offset: 0x000005A0
		public unsafe static int L_BumpMapBitmap(void* pBitmapDst, void* pBumpBitmap, _BUMPDATA* pBumpData, uint uFlags)
		{
			return <Module>.L_BumpMapBitmap((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBumpBitmap, pBumpData, uFlags);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000011B8 File Offset: 0x000005B8
		public unsafe static int L_GlowFilterBitmap(void* pBitmap, uint uDim, uint uBright, uint uThreshold, uint uFlags)
		{
			return <Module>.L_GlowFilterBitmap((_BITMAPHANDLE*)pBitmap, uDim, uBright, uThreshold, uFlags);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x000011D0 File Offset: 0x000005D0
		public unsafe static int L_OceanBitmap(void* pBitmap, uint uAmplitude, uint uFrequency, int bLowerTrnsp, uint uFlags)
		{
			return <Module>.L_OceanBitmap((_BITMAPHANDLE*)pBitmap, uAmplitude, uFrequency, bLowerTrnsp, uFlags);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000011E8 File Offset: 0x000005E8
		public unsafe static int L_PixelateBitmap(void* pBitmap, uint uCellWidth, uint uCellHeight, uint uOpacity, tagPOINT CenterPt, uint uFlags)
		{
			return <Module>.L_PixelateBitmap((_BITMAPHANDLE*)pBitmap, uCellWidth, uCellHeight, uOpacity, CenterPt, uFlags);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00001204 File Offset: 0x00000604
		public unsafe static int L_SpherizeBitmap(void* pBitmap, int nValue, tagPOINT CenterPt, uint crFill, uint uFlags)
		{
			return <Module>.L_SpherizeBitmap((_BITMAPHANDLE*)pBitmap, nValue, CenterPt, crFill, uFlags);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000121C File Offset: 0x0000061C
		public unsafe static int L_BendingBitmap(void* pBitmap, int nValue, tagPOINT CenterPt, uint crFill, uint uFlags)
		{
			return <Module>.L_BendingBitmap((_BITMAPHANDLE*)pBitmap, nValue, CenterPt, crFill, uFlags);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00001234 File Offset: 0x00000634
		public unsafe static int L_PunchBitmap(void* pBitmap, int nValue, uint uStress, tagPOINT CenterPt, uint crFill, uint uFlags)
		{
			return <Module>.L_PunchBitmap((_BITMAPHANDLE*)pBitmap, nValue, uStress, CenterPt, crFill, uFlags);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00001250 File Offset: 0x00000650
		public unsafe static int L_PolarBitmap(void* pBitmap, uint crFill, uint uFlags)
		{
			return <Module>.L_PolarBitmap((_BITMAPHANDLE*)pBitmap, crFill, uFlags);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00001268 File Offset: 0x00000668
		public unsafe static int L_RippleBitmap(void* pBitmap, uint uAmplitude, uint uFrequency, int nPhase, uint uAttenuation, tagPOINT CenterPt, uint crFill, uint uFlag)
		{
			return <Module>.L_RippleBitmap((_BITMAPHANDLE*)pBitmap, uAmplitude, uFrequency, nPhase, uAttenuation, CenterPt, crFill, uFlag);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00001288 File Offset: 0x00000688
		public unsafe static int L_FreeHandWaveBitmap(void* pBitmap, int* pAmplitudes, uint uAmplitudesCount, uint uScale, uint uWaveLen, int nAngle, uint crFill, uint uFlags)
		{
			return <Module>.L_FreeHandWaveBitmap((_BITMAPHANDLE*)pBitmap, pAmplitudes, uAmplitudesCount, uScale, uWaveLen, nAngle, crFill, uFlags);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000012A8 File Offset: 0x000006A8
		public unsafe static int L_RadWaveBitmap(void* pBitmap, uint uAmplitude, uint uWaveLen, int nPhase, tagPOINT pCenter, uint crFill, uint uFlag)
		{
			return <Module>.L_RadWaveBitmap((_BITMAPHANDLE*)pBitmap, uAmplitude, uWaveLen, nPhase, pCenter, crFill, uFlag);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000012C4 File Offset: 0x000006C4
		public unsafe static int L_FreeHandShearBitmap(void* pBitmap, int* pAmplitudes, uint uAmplitudesCount, uint uScale, uint crFill, uint uFlags)
		{
			return <Module>.L_FreeHandShearBitmap((_BITMAPHANDLE*)pBitmap, pAmplitudes, uAmplitudesCount, uScale, crFill, uFlags);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x000012E0 File Offset: 0x000006E0
		public unsafe static int L_WaveBitmap(void* pBitmap, uint uAmplitude, uint uWaveLen, int nAngle, uint uHorzFact, uint uVertFact, uint crFill, uint uFlags)
		{
			return <Module>.L_WaveBitmap((_BITMAPHANDLE*)pBitmap, uAmplitude, uWaveLen, nAngle, uHorzFact, uVertFact, crFill, uFlags);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00001300 File Offset: 0x00000700
		public unsafe static int L_ZoomWaveBitmap(void* pBitmap, uint uAmplitude, uint uFrequency, int nPhase, uint uZomFact, tagPOINT CenterPt, uint crFill, uint uFlag)
		{
			return <Module>.L_ZoomWaveBitmap((_BITMAPHANDLE*)pBitmap, uAmplitude, uFrequency, nPhase, uZomFact, CenterPt, crFill, uFlag);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00001320 File Offset: 0x00000720
		public unsafe static int L_GlassEffectBitmap(void* pBitmap, uint uCellWidth, uint uCellHeight, uint uFlags)
		{
			return <Module>.L_GlassEffectBitmap((_BITMAPHANDLE*)pBitmap, uCellWidth, uCellHeight, uFlags);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00001338 File Offset: 0x00000738
		public unsafe static int L_LensFlareBitmap(void* pBitmap, tagPOINT ptCenter, uint uBright, uint uFlag, uint crColor)
		{
			return <Module>.L_LensFlareBitmap((_BITMAPHANDLE*)pBitmap, ptCenter, uBright, uFlag, crColor);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00001350 File Offset: 0x00000750
		public unsafe static int L_PlaneBitmap(void* pBitmap, tagPOINT ptCenterPoint, uint uZValue, int nDistance, uint uPlaneOffset, int nRepeat, int nPydAngle, uint uStretch, uint uStartBright, uint uEndBright, uint uBrightLength, uint crBright, uint crFill, uint uFlags)
		{
			return <Module>.L_PlaneBitmap((_BITMAPHANDLE*)pBitmap, ptCenterPoint, uZValue, nDistance, uPlaneOffset, nRepeat, nPydAngle, uStretch, uStartBright, uEndBright, uBrightLength, crBright, crFill, uFlags);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000137C File Offset: 0x0000077C
		public unsafe static int L_PlaneBendBitmap(void* pBitmap, tagPOINT ptCenterPoint, uint uZValue, int nDistance, uint uPlaneOffset, int nRepeat, int nPydAngle, uint uStretch, uint uBendFactor, uint uStartBright, uint uEndBright, uint uBrightLength, uint crBright, uint crFill, uint uFlags)
		{
			return <Module>.L_PlaneBendBitmap((_BITMAPHANDLE*)pBitmap, ptCenterPoint, uZValue, nDistance, uPlaneOffset, nRepeat, nPydAngle, uStretch, uBendFactor, uStartBright, uEndBright, uBrightLength, crBright, crFill, uFlags);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000013A8 File Offset: 0x000007A8
		public unsafe static int L_TunnelBitmap(void* pBitmap, tagPOINT ptCenterPoint, uint uZValue, int nDistance, uint uRad, int nRepeat, int nRotationOffset, uint uStretch, uint uStartBright, uint uEndBright, uint uBrightLength, uint crBright, uint crFill, uint uFlags)
		{
			return <Module>.L_TunnelBitmap((_BITMAPHANDLE*)pBitmap, ptCenterPoint, uZValue, nDistance, uRad, nRepeat, nRotationOffset, uStretch, uStartBright, uEndBright, uBrightLength, crBright, crFill, uFlags);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000013D4 File Offset: 0x000007D4
		public unsafe static int L_FreeRadBendBitmap(void* pBitmap, int* pnCurve, uint uCurveSize, uint uScale, tagPOINT CenterPt, uint crFill, uint uFlags)
		{
			return <Module>.L_FreeRadBendBitmap((_BITMAPHANDLE*)pBitmap, pnCurve, uCurveSize, uScale, CenterPt, crFill, uFlags);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000013F0 File Offset: 0x000007F0
		public unsafe static int L_FreePlaneBendBitmap(void* pBitmap, int* pnCurve, uint uCurveSize, uint uScale, uint crFill, uint uFlags)
		{
			return <Module>.L_FreePlaneBendBitmap((_BITMAPHANDLE*)pBitmap, pnCurve, uCurveSize, uScale, crFill, uFlags);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000140C File Offset: 0x0000080C
		public unsafe static int L_AddShadowBitmap(void* pBitmap, uint uAngle, uint uThreshold, uint uFlags)
		{
			return <Module>.L_AddShadowBitmap((_BITMAPHANDLE*)pBitmap, uAngle, uThreshold, uFlags);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00001424 File Offset: 0x00000824
		public unsafe static int L_AgingBitmap(void* pBitmap, uint uHScratchCount, uint uVScratchCount, uint uMaxScratchLen, uint uDustDensity, uint uPitsDensity, uint uMaxPitSize, uint crScratch, uint crDust, uint crPits, uint uFlags)
		{
			return <Module>.L_AgingBitmap((_BITMAPHANDLE*)pBitmap, uHScratchCount, uVScratchCount, uMaxScratchLen, uDustDensity, uPitsDensity, uMaxPitSize, crScratch, crDust, crPits, uFlags);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00001448 File Offset: 0x00000848
		public unsafe static int L_DiceEffectBitmap(void* pBitmap, uint uXBlock, uint uYBlock, uint uRandomize, uint uFlags, uint crColor)
		{
			return <Module>.L_DiceEffectBitmap((_BITMAPHANDLE*)pBitmap, uXBlock, uYBlock, uRandomize, uFlags, crColor);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00001464 File Offset: 0x00000864
		public unsafe static int L_PuzzleEffectBitmap(void* pBitmap, uint uXBlock, uint uYBlock, uint uRandomize, uint uFlags, uint crColor)
		{
			return <Module>.L_PuzzleEffectBitmap((_BITMAPHANDLE*)pBitmap, uXBlock, uYBlock, uRandomize, uFlags, crColor);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00001480 File Offset: 0x00000880
		public unsafe static int L_RingEffectBitmap(void* pBitmap, int nXOrigin, int nYOrigin, uint uRadius, uint uRingCount, uint uRandomize, uint crColor, int nAngle, uint uFlags)
		{
			return <Module>.L_RingEffectBitmap((_BITMAPHANDLE*)pBitmap, nXOrigin, nYOrigin, uRadius, uRingCount, uRandomize, crColor, nAngle, uFlags);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000014A0 File Offset: 0x000008A0
		public unsafe static int L_BricksTextureBitmap(void* pBitmap, uint uBricksWidth, uint uBricksHeight, uint uOffsetX, uint uOffsetY, uint uEdgeWidth, uint uMortarWidth, uint uShadeAngle, uint uRowDifference, uint uMortarRoughness, uint uMortarRoughnessEevenness, uint uBricksRoughness, uint uBricksRoughnessEevenness, uint crMortarColor, uint uFlags)
		{
			return <Module>.L_BricksTextureBitmap((_BITMAPHANDLE*)pBitmap, uBricksWidth, uBricksHeight, uOffsetX, uOffsetY, uEdgeWidth, uMortarWidth, uShadeAngle, uRowDifference, uMortarRoughness, uMortarRoughnessEevenness, uBricksRoughness, uBricksRoughnessEevenness, crMortarColor, uFlags);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000014CC File Offset: 0x000008CC
		public unsafe static int L_CanvasBitmap(void* pBitmap, void* pThumbBitmap, uint uTransparency, uint uEmboss, int nXOffset, int nYOffset, uint uTilesOffset, uint uFlags)
		{
			return <Module>.L_CanvasBitmap((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE*)pThumbBitmap, uTransparency, uEmboss, nXOffset, nYOffset, uTilesOffset, uFlags);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000014EC File Offset: 0x000008EC
		public unsafe static int L_CloudsBitmap(void* pBitmap, uint uSeed, uint uFrequency, uint uDensity, uint uOpacity, uint cBackColor, uint crCloudsColor, uint uFlag)
		{
			return <Module>.L_CloudsBitmap((_BITMAPHANDLE*)pBitmap, uSeed, uFrequency, uDensity, uOpacity, cBackColor, crCloudsColor, uFlag);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000150C File Offset: 0x0000090C
		public unsafe static int L_RomanMosaicBitmap(void* pBitmap, uint uTileWidth, uint uTileHeight, uint uBorder, uint uShadowAngle, uint uShadowThresh, uint crColor, uint uFlags)
		{
			return <Module>.L_RomanMosaicBitmap((_BITMAPHANDLE*)pBitmap, uTileWidth, uTileHeight, uBorder, uShadowAngle, uShadowThresh, crColor, uFlags);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000152C File Offset: 0x0000092C
		public unsafe static int L_PerlinBitmap(void* pBitmap, uint uSeed, uint uFrequency, uint uDensity, uint uOpacity, uint cBackColor, uint Perlin, int nxCircle, int nyCircle, int nFreqLayout, int nDenLayout, uint uFlag)
		{
			return <Module>.L_PerlinBitmap((_BITMAPHANDLE*)pBitmap, uSeed, uFrequency, uDensity, uOpacity, cBackColor, Perlin, nxCircle, nyCircle, nFreqLayout, nDenLayout, uFlag);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00001554 File Offset: 0x00000954
		public unsafe static int L_ZigZagBitmap(void* pBitmap, uint uAmplitude, uint uAttenuation, uint uFrequency, int nPhase, tagPOINT CenterPt, uint crFill, uint uFlags)
		{
			return <Module>.L_ZigZagBitmap((_BITMAPHANDLE*)pBitmap, uAmplitude, uAttenuation, uFrequency, nPhase, CenterPt, crFill, uFlags);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00001574 File Offset: 0x00000974
		public unsafe static int L_ColoredBallsBitmap(void* pBitmap, uint uNumBalls, uint uSize, uint uSizeVariation, int nHighLightAng, uint crHighLight, uint crBkgColor, uint crShadingColor, uint* pBallColors, uint uNumOfBallColors, uint uAvrBallClrOpacity, uint uBallClrOpacityVariation, uint uRipple, uint uFlags)
		{
			return <Module>.L_ColoredBallsBitmap((_BITMAPHANDLE*)pBitmap, uNumBalls, uSize, uSizeVariation, nHighLightAng, crHighLight, crBkgColor, crShadingColor, pBallColors, uNumOfBallColors, uAvrBallClrOpacity, uBallClrOpacityVariation, uRipple, uFlags);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000015A0 File Offset: 0x000009A0
		public unsafe static int L_PerspectiveBitmap(void* pBitmap, tagPOINT* pPoints, uint crBkgColor, uint uFlags)
		{
			return <Module>.L_PerspectiveBitmap((_BITMAPHANDLE*)pBitmap, pPoints, crBkgColor, uFlags);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000015B8 File Offset: 0x000009B8
		public unsafe static int L_PointillistBitmap(void* pBitmap, uint uSize, uint crColor, uint uFlag)
		{
			return <Module>.L_PointillistBitmap((_BITMAPHANDLE*)pBitmap, uSize, crColor, uFlag);
		}
	}
}
