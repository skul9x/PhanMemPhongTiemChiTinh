using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000053 RID: 83
	internal static class LtImgClrExports
	{
		// Token: 0x06000325 RID: 805 RVA: 0x00001000 File Offset: 0x00000400
		public unsafe static int L_ChangeBitmapContrast(void* pBitmap, int nChange, uint uFlags)
		{
			return <Module>.L_ChangeBitmapContrast((_BITMAPHANDLE*)pBitmap, nChange, uFlags);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00001018 File Offset: 0x00000418
		public unsafe static int L_ChangeBitmapHue(void* pBitmap, int nAngle, uint uFlags)
		{
			return <Module>.L_ChangeBitmapHue((_BITMAPHANDLE*)pBitmap, nAngle, uFlags);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00001030 File Offset: 0x00000430
		public unsafe static int L_ChangeBitmapIntensity(void* pBitmap, int nChange, uint uFlags)
		{
			return <Module>.L_ChangeBitmapIntensity((_BITMAPHANDLE*)pBitmap, nChange, uFlags);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00001048 File Offset: 0x00000448
		public unsafe static int L_ChangeBitmapSaturation(void* pBitmap, int nChange, uint uFlags)
		{
			return <Module>.L_ChangeBitmapSaturation((_BITMAPHANDLE*)pBitmap, nChange, uFlags);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00001060 File Offset: 0x00000460
		public unsafe static int L_InvertBitmap(void* pBitmap, uint uFlags)
		{
			return <Module>.L_InvertBitmap((_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00001074 File Offset: 0x00000474
		public unsafe static int L_GetBitmapColorCount(void* pBitmap, uint* puCount, uint uFlags)
		{
			return <Module>.L_GetBitmapColorCount((_BITMAPHANDLE*)pBitmap, puCount, uFlags);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000108C File Offset: 0x0000048C
		public unsafe static int L_IntensityDetectBitmap(void* pBitmap, uint uLow, uint uHigh, uint crInColor, uint crOutColor, uint uChannel, uint uFlags)
		{
			return <Module>.L_IntensityDetectBitmap((_BITMAPHANDLE*)pBitmap, uLow, uHigh, crInColor, crOutColor, uChannel, uFlags);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000010A8 File Offset: 0x000004A8
		public unsafe static int L_GammaCorrectBitmap(void* pBitmap, uint uGamma, uint uFlags)
		{
			return <Module>.L_GammaCorrectBitmap((_BITMAPHANDLE*)pBitmap, uGamma, uFlags);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000010C0 File Offset: 0x000004C0
		public unsafe static int L_HistoContrastBitmap(void* pBitmap, int nChange, uint uFlags)
		{
			return <Module>.L_HistoContrastBitmap((_BITMAPHANDLE*)pBitmap, nChange, uFlags);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000010D8 File Offset: 0x000004D8
		public unsafe static int L_PosterizeBitmap(void* pBitmap, uint uLevels, uint uFlags)
		{
			return <Module>.L_PosterizeBitmap((_BITMAPHANDLE*)pBitmap, uLevels, uFlags);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000010F0 File Offset: 0x000004F0
		public unsafe static int L_LineProfile(void* pBitmap, tagPOINT FirstPoint, tagPOINT SecondPoint, int** pRed, int** pGreen, int** pBlue, uint uFlags)
		{
			return <Module>.L_LineProfile((_BITMAPHANDLE*)pBitmap, FirstPoint, SecondPoint, pRed, pGreen, pBlue, uFlags);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000110C File Offset: 0x0000050C
		public unsafe static int L_GrayScaleBitmapExt(void* pBitmap, int RedFact, int GreenFact, int BlueFact, uint uFlags)
		{
			return <Module>.L_GrayScaleBitmapExt((_BITMAPHANDLE*)pBitmap, RedFact, GreenFact, BlueFact, uFlags);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00001124 File Offset: 0x00000524
		public unsafe static int L_SwapColors(void* pBitmap, uint uFlags)
		{
			return <Module>.L_SwapColors((_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00001138 File Offset: 0x00000538
		public unsafe static int L_BalanceColors(void* pBitmap, void* pRedFact, void* pGreenFact, void* pBlueFact, uint uFlags)
		{
			return <Module>.L_BalanceColors((_BITMAPHANDLE*)pBitmap, (_BALANCING*)pRedFact, (_BALANCING*)pGreenFact, (_BALANCING*)pBlueFact, uFlags);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00001150 File Offset: 0x00000550
		public unsafe static int L_ConvertToColoredGray(void* pBitmap, int RedFact, int GreenFact, int BlueFact, int RedGrayFact, int GreenGrayFact, int BlueGrayFact, uint uFlags)
		{
			return <Module>.L_ConvertToColoredGray((_BITMAPHANDLE*)pBitmap, RedFact, GreenFact, BlueFact, RedGrayFact, GreenGrayFact, BlueGrayFact, uFlags);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00001170 File Offset: 0x00000570
		public unsafe static int L_HistoEqualizeBitmap(void* pBitmap, uint uFlags)
		{
			return <Module>.L_HistoEqualizeBitmap((_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00001184 File Offset: 0x00000584
		public unsafe static int L_RemapBitmapHue(void* pBitmap, uint* pMask, uint* pHTable, uint* pSTable, uint* pVTable, uint uLUTLen, uint uFlags)
		{
			return <Module>.L_RemapBitmapHue((_BITMAPHANDLE*)pBitmap, pMask, pHTable, pSTable, pVTable, uLUTLen, uFlags);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000011A0 File Offset: 0x000005A0
		public unsafe static int L_MultiplyBitmap(void* pBitmap, uint uFactor, uint uFlags)
		{
			return <Module>.L_MultiplyBitmap((_BITMAPHANDLE*)pBitmap, uFactor, uFlags);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000011B8 File Offset: 0x000005B8
		public unsafe static int L_LocalHistoEqualizeBitmap(void* pBitmap, int nWidth, int nHeight, int nxExt, int nyExt, uint uType, uint uSmooth, uint uFlags)
		{
			return <Module>.L_LocalHistoEqualizeBitmap((_BITMAPHANDLE*)pBitmap, nWidth, nHeight, nxExt, nyExt, uType, uSmooth, uFlags);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000011D8 File Offset: 0x000005D8
		public unsafe static int L_SolarizeBitmap(void* pBitmap, uint uThreshold, uint uFlags)
		{
			return <Module>.L_SolarizeBitmap((_BITMAPHANDLE*)pBitmap, uThreshold, uFlags);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000011F0 File Offset: 0x000005F0
		public unsafe static int L_StretchBitmapIntensity(void* pBitmap, uint uFlags)
		{
			return <Module>.L_StretchBitmapIntensity((_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00001204 File Offset: 0x00000604
		public unsafe static int L_RemoveRedeyeBitmap(void* pBitmap, uint rcNewColor, uint uThreshold, int nLightness, uint uFlags)
		{
			return <Module>.L_RemoveRedeyeBitmap((_BITMAPHANDLE*)pBitmap, rcNewColor, uThreshold, nLightness, uFlags);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000121C File Offset: 0x0000061C
		public unsafe static int L_DesaturateBitmap(void* pBitmap, uint uFlags)
		{
			return <Module>.L_DesaturateBitmap((_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00001230 File Offset: 0x00000630
		public unsafe static int L_AutoBinaryBitmap(void* pBitmap, uint uFlags)
		{
			return <Module>.L_AutoBinaryBitmap((_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00001244 File Offset: 0x00000644
		public unsafe static int L_ChannelMix(void* pBitmap, void* pRedFactor, void* pGreenFactor, void* pBlueFactor, uint uFlags)
		{
			return <Module>.L_ChannelMix((_BITMAPHANDLE*)pBitmap, (_COLORDATA*)pRedFactor, (_COLORDATA*)pGreenFactor, (_COLORDATA*)pBlueFactor, uFlags);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000125C File Offset: 0x0000065C
		public unsafe static int L_SelectiveColorBitmap(void* pBitmap, void* pSelClr, uint uFlags)
		{
			return <Module>.L_SelectiveColorBitmap((_BITMAPHANDLE*)pBitmap, (_SELCLR*)pSelClr, uFlags);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00001274 File Offset: 0x00000674
		public unsafe static int L_ColorReplaceBitmap(void* pBitmap, void* pColorReplace, uint uColorCount, int nHue, int nSaturation, int nBrightness, uint uFlags)
		{
			return <Module>.L_ColorReplaceBitmap((_BITMAPHANDLE*)pBitmap, (_COLORREPLACE*)pColorReplace, uColorCount, nHue, nSaturation, nBrightness, uFlags);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00001290 File Offset: 0x00000690
		public unsafe static int L_ChangeHueSatIntBitmap(void* pBitmap, int nHue, int nSaturation, int nIntensity, void* pHsiData, uint uHsiDataCount, uint uFlags)
		{
			return <Module>.L_ChangeHueSatIntBitmap((_BITMAPHANDLE*)pBitmap, nHue, nSaturation, nIntensity, (_HSIDATA*)pHsiData, uHsiDataCount, uFlags);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000012AC File Offset: 0x000006AC
		public unsafe static int L_ColorReplaceWeightsBitmap(void* pBitmap, void* pColorReplace, uint uColorCount, uint uFlags)
		{
			return <Module>.L_ColorReplaceWeightsBitmap((_BITMAPHANDLE*)pBitmap, (_COLORREPLACE*)pColorReplace, uColorCount, uFlags);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000012C4 File Offset: 0x000006C4
		public unsafe static int L_MathFunctionBitmap(void* pBitmap, uint uMType, uint uFactor, uint uFlags)
		{
			return <Module>.L_MathFunctionBitmap((_BITMAPHANDLE*)pBitmap, uMType, uFactor, uFlags);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000012DC File Offset: 0x000006DC
		public unsafe static int L_ColorThresholdBitmap(void* pBitmap, uint uColorSpace, void* pCompData, uint uFlags)
		{
			return <Module>.L_ColorThresholdBitmap((_BITMAPHANDLE*)pBitmap, uColorSpace, (_COMPDATA*)pCompData, uFlags);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000012F4 File Offset: 0x000006F4
		public unsafe static int L_DynamicBinaryBitmap(void* pBitmap, uint uDim, uint uLocalContrast, uint uFlags)
		{
			return <Module>.L_DynamicBinaryBitmap((_BITMAPHANDLE*)pBitmap, uDim, uLocalContrast, uFlags);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000130C File Offset: 0x0000070C
		public unsafe static int L_ColorIntensityBalance(void* pBitmap, void* pShadows, void* pMidTone, void* pHighLight, int bLuminance, uint uFlags)
		{
			return <Module>.L_ColorIntensityBalance((_BITMAPHANDLE*)pBitmap, (_BALANCEDATA*)pShadows, (_BALANCEDATA*)pMidTone, (_BALANCEDATA*)pHighLight, bLuminance, uFlags);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00001328 File Offset: 0x00000728
		public unsafe static int L_ContBrightIntBitmap(void* pBitmap, int nContrast, int nBrightness, int nIntensity, uint uFlags)
		{
			return <Module>.L_ContBrightIntBitmap((_BITMAPHANDLE*)pBitmap, nContrast, nBrightness, nIntensity, uFlags);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00001340 File Offset: 0x00000740
		public unsafe static int L_AdjustBitmapTint(void* pBitmap, int nAngleA, int nAngleB, uint uFlags)
		{
			return <Module>.L_AdjustBitmapTint((_BITMAPHANDLE*)pBitmap, nAngleA, nAngleB, uFlags);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00001358 File Offset: 0x00000758
		public unsafe static int L_RemapBitmapIntensity(void* pBitmap, int* pLUT, uint uLUTLen, uint uChannel)
		{
			return <Module>.L_RemapBitmapIntensity((_BITMAPHANDLE*)pBitmap, pLUT, uLUTLen, uChannel);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00001370 File Offset: 0x00000770
		public unsafe static int L_ColorMergeBitmap(void* pBitmap, void** ppBitmap, uint uStructSize, uint uFlags)
		{
			return <Module>.L_ColorMergeBitmap((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE**)ppBitmap, uStructSize, uFlags);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00001388 File Offset: 0x00000788
		public unsafe static int L_ColorSeparateBitmap(void* pBitmap, void** ppBitmap, uint uStructSize, uint uFlags)
		{
			return <Module>.L_ColorSeparateBitmap((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE**)ppBitmap, uStructSize, uFlags);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000013A0 File Offset: 0x000007A0
		public unsafe static int L_GetBitmapHistogram(void* pBitmap, ulong* pHisto, ulong uHistoLen, uint uFlags)
		{
			return <Module>.L_GetBitmapHistogram((_BITMAPHANDLE*)pBitmap, pHisto, uHistoLen, uFlags);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000013B8 File Offset: 0x000007B8
		public unsafe static int L_AddBitmaps(void* pBitmap, uint uStructSize, void* hList, uint uFlag)
		{
			return <Module>.L_AddBitmaps((_BITMAPHANDLE*)pBitmap, uStructSize, (HBITMAPLIST__*)hList, uFlag);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000013D0 File Offset: 0x000007D0
		public unsafe static int L_AddWeightedBitmaps(void* pBitmap, uint uStructSize, void* hList, uint* puFactor, uint uFlag)
		{
			return <Module>.L_AddWeightedBitmaps((_BITMAPHANDLE*)pBitmap, uStructSize, (HBITMAPLIST__*)hList, puFactor, uFlag);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000013E8 File Offset: 0x000007E8
		public unsafe static int L_SampleTargetBitmap(void* pBitmap, uint crSample, uint crTarget, uint uFlags)
		{
			return <Module>.L_SampleTargetBitmap((_BITMAPHANDLE*)pBitmap, crSample, crTarget, uFlags);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00001400 File Offset: 0x00000800
		public unsafe static int L_LightControlBitmap(void* pBitmap, uint* puLowerAvr, uint* puAvrage, uint* puUpperAvr, uint uFlag)
		{
			return <Module>.L_LightControlBitmap((_BITMAPHANDLE*)pBitmap, puLowerAvr, puAvrage, puUpperAvr, uFlag);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00001418 File Offset: 0x00000818
		public unsafe static int L_GrayScaleToDuotone(void* pBitmap, tagRGBQUAD* pNewColor, uint crColor, uint uFlags)
		{
			return <Module>.L_GrayScaleToDuotone((_BITMAPHANDLE*)pBitmap, pNewColor, crColor, uFlags);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00001430 File Offset: 0x00000830
		public unsafe static int L_GrayScaleToMultitone(void* pBitmap, uint uToneType, uint uDistType, uint* pColor, tagRGBQUAD** pGradient, uint uFlags)
		{
			return <Module>.L_GrayScaleToMultitone((_BITMAPHANDLE*)pBitmap, uToneType, uDistType, pColor, pGradient, uFlags);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000144C File Offset: 0x0000084C
		public unsafe static int L_ColorLevelBitmap(void* pBitmap, _LVLCLR* pLvlClr, uint uFlags)
		{
			return <Module>.L_ColorLevelBitmap((_BITMAPHANDLE*)pBitmap, pLvlClr, uFlags);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00001464 File Offset: 0x00000864
		public unsafe static int L_AutoColorLevelBitmap(void* pBitmap, void* pLvlClr, uint uBlackClip, uint uWhiteClip, uint uFlags)
		{
			return <Module>.L_AutoColorLevelBitmap((_BITMAPHANDLE*)pBitmap, (_LVLCLR*)pLvlClr, uBlackClip, uWhiteClip, uFlags);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000147C File Offset: 0x0000087C
		public unsafe static int L_SegmentBitmap(void* pBitmap, uint uThreshold, uint uFlag)
		{
			return <Module>.L_SegmentBitmap((_BITMAPHANDLE*)pBitmap, uThreshold, uFlag);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00001494 File Offset: 0x00000894
		public unsafe static int L_AdaptiveContrastBitmap(void* pBitmap, uint uDim, uint uAmount, uint uFlag)
		{
			return <Module>.L_AdaptiveContrastBitmap((_BITMAPHANDLE*)pBitmap, uDim, uAmount, uFlag);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000014AC File Offset: 0x000008AC
		public unsafe static int L_ApplyMathLogicBitmap(void* pBitmap, int nFactor, uint uFlags)
		{
			return <Module>.L_ApplyMathLogicBitmap((_BITMAPHANDLE*)pBitmap, nFactor, uFlags);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000014C4 File Offset: 0x000008C4
		public unsafe static int L_GammaCorrectBitmapExt(void* pBitmap, uint uGamma, uint uFlag)
		{
			return <Module>.L_GammaCorrectBitmapExt((_BITMAPHANDLE*)pBitmap, uGamma, uFlag);
		}
	}
}
