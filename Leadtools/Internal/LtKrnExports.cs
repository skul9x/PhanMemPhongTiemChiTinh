using System;

namespace Leadtools.Internal
{
	// Token: 0x020002CD RID: 717
	internal static class LtKrnExports
	{
		// Token: 0x06000A9E RID: 2718 RVA: 0x0001B550 File Offset: 0x0001A950
		public unsafe static void* L_HeapInit(ulong uInitialHeapSize)
		{
			return <Module>.L_HeapInit(uInitialHeapSize);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0001B564 File Offset: 0x0001A964
		public unsafe static void L_HeapTerm(void* pHeap)
		{
			<Module>.L_HeapTerm((_HEAPDESC*)pHeap);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0001B578 File Offset: 0x0001A978
		public unsafe static void L_HeapFree(void* pHeap, ulong uBlock)
		{
			<Module>.L_HeapFree((_HEAPDESC*)pHeap, uBlock);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00013074 File Offset: 0x00012474
		public static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
		{
			return <Module>.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0001B58C File Offset: 0x0001A98C
		public unsafe static int L_CompareBitmapToPalette(void* pBitmap, void* pPalette, uint uColors)
		{
			return <Module>.L_CompareBitmapToPalette((_BITMAPHANDLE*)pBitmap, (tagRGBQUAD*)pPalette, uColors);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0001B5A4 File Offset: 0x0001A9A4
		public unsafe static int L_CopyGrayParams(void* pDstBitmap, void* pSrcBitmap, int bAllocCopyOfLUT)
		{
			return <Module>.L_CopyGrayParams((_BITMAPHANDLE*)pDstBitmap, (_BITMAPHANDLE*)pSrcBitmap, bAllocCopyOfLUT);
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0001B5BC File Offset: 0x0001A9BC
		public unsafe static int L_CopyPlaybackParms(void* pBitmapDst, void* pBitmapSrc)
		{
			return <Module>.L_CopyPlaybackParms((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0001B5D0 File Offset: 0x0001A9D0
		public static int L_CosValue(int nAngle)
		{
			return <Module>.L_CosValue(nAngle);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0001B5E4 File Offset: 0x0001A9E4
		public unsafe static int L_CreateBitmapFixedPalette(void* pBitmap)
		{
			return <Module>.L_CreateBitmapFixedPalette((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0001B5F8 File Offset: 0x0001A9F8
		public unsafe static int L_CreateBitmapGrayPalette(void* pBitmap)
		{
			return <Module>.L_CreateBitmapGrayPalette((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0001B60C File Offset: 0x0001AA0C
		public unsafe static void* L_CreateFixedPalette(uint uBitsPerPixel)
		{
			return <Module>.L_CreateFixedPalette(uBitsPerPixel);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0001B620 File Offset: 0x0001AA20
		public unsafe static void* L_CreateGrayPalette(uint uBitsPerPixel)
		{
			return <Module>.L_CreateGrayPalette(uBitsPerPixel);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0001B634 File Offset: 0x0001AA34
		public unsafe static void* L_CreatePalette(void* pPalette, uint uColors)
		{
			return <Module>.L_CreatePalette((tagRGBQUAD*)pPalette, uColors);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0001B648 File Offset: 0x0001AA48
		public unsafe static int L_SetBitmapNewPalette(void* pBitmap, void* pPalette, int nColors)
		{
			return <Module>.L_SetBitmapNewPalette((_BITMAPHANDLE*)pBitmap, (tagRGBQUAD*)pPalette, nColors);
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0001B660 File Offset: 0x0001AA60
		public unsafe static void* L_CreateNewPalette(void* pPalette, uint uColors)
		{
			return <Module>.L_CreateNewPalette((tagRGBQUAD*)pPalette, uColors);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0001B674 File Offset: 0x0001AA74
		public unsafe static void* L_CreateSystemPalette()
		{
			return <Module>.L_CreateSystemPalette();
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0001B688 File Offset: 0x0001AA88
		public unsafe static uint L_GetNearestPaletteIndex(void* pBitmap, uint crColor)
		{
			return <Module>.L_GetNearestPaletteIndex((_BITMAPHANDLE*)pBitmap, crColor);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0001B69C File Offset: 0x0001AA9C
		public unsafe static int L_DupBitmapNewDim(void* pDstBitmap, void* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
		{
			return <Module>.L_DupBitmapNewDim((_BITMAPHANDLE*)pDstBitmap, (_BITMAPHANDLE*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0001B6B8 File Offset: 0x0001AAB8
		public unsafe static void L_FilterIO(void** ppOpenFile, void** ppReadFile, void** ppWriteFile, void** ppSeekFile, void** ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
		{
			<Module>.L_FilterIO((method*)ppOpenFile, (method*)ppReadFile, (method*)ppWriteFile, (method*)ppSeekFile, (method*)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0001B6DC File Offset: 0x0001AADC
		public unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
		{
			<Module>.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0001B6F4 File Offset: 0x0001AAF4
		public unsafe static uint L_FindPaletteIndex(void* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
		{
			return <Module>.L_FindPaletteIndex((tagRGBQUAD*)pPalette, uColors, uRed, uGreen, uBlue);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0001B70C File Offset: 0x0001AB0C
		public unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
		{
			return <Module>.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0001B724 File Offset: 0x0001AB24
		public unsafe static int L_FreeDuplicateBitmap(void* pBitmap, uint ulFlags)
		{
			return <Module>.L_FreeDuplicateBitmap((_BITMAPHANDLE*)pBitmap, ulFlags);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0001B738 File Offset: 0x0001AB38
		public unsafe static void L_FreeGrayParams(void* pBitmap)
		{
			<Module>.L_FreeGrayParams((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0001B74C File Offset: 0x0001AB4C
		public unsafe static byte* L_Get1BitOnTable()
		{
			return <Module>.L_Get1BitOnTable();
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0001B760 File Offset: 0x0001AB60
		public unsafe static int L_GetBitmapColorCountExt(void* pBitmap, uint* puCount, void* pColors)
		{
			return <Module>.L_GetBitmapColorCountExt((_BITMAPHANDLE*)pBitmap, puCount, (tagRGBQUAD*)pColors);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0001B778 File Offset: 0x0001AB78
		public unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
		{
			return <Module>.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0001B790 File Offset: 0x0001AB90
		public unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
		{
			return <Module>.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, (tagRECT*)lprc);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0001B7A8 File Offset: 0x0001ABA8
		public static int L_GetDefaultXResolution()
		{
			return <Module>.L_GetDefaultXResolution();
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00003A40 File Offset: 0x00002E40
		public static int L_GetDefaultYResolution()
		{
			return <Module>.L_GetDefaultYResolution();
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0001B7BC File Offset: 0x0001ABBC
		public unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
		{
			<Module>.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0001B7D8 File Offset: 0x0001ABD8
		public unsafe static uint L_GetPaletteEntries(void* hPalette, uint uStart, uint uColors, void* pPalette)
		{
			return <Module>.L_GetPaletteEntries((HPALETTE__*)hPalette, uStart, uColors, (tagRGBQUAD*)pPalette);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0001B7F0 File Offset: 0x0001ABF0
		public unsafe static uint L_GetBitmapPaletteEntries(void* pBitmap, uint uStart, uint uColors, void* pPalette)
		{
			return <Module>.L_GetBitmapPaletteEntries((_BITMAPHANDLE*)pBitmap, uStart, uColors, (tagRGBQUAD*)pPalette);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0001B808 File Offset: 0x0001AC08
		public unsafe static uint L_GetPaletteSize(void* hPalette)
		{
			return <Module>.L_GetPaletteSize((HPALETTE__*)hPalette);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0001B81C File Offset: 0x0001AC1C
		public unsafe static int L_GrowBitmapHeap(void* pBitmap, ulong uSize)
		{
			return <Module>.L_GrowBitmapHeap((_BITMAPHANDLE*)pBitmap, uSize);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0001B830 File Offset: 0x0001AC30
		public unsafe static void L_InitGrayParams(void* pBitmap)
		{
			<Module>.L_InitGrayParams((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0001B844 File Offset: 0x0001AC44
		public unsafe static int L_IntChangeBitmapViewPerspective(void* pDestBitmap, void* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
		{
			return <Module>.L_IntChangeBitmapViewPerspective((_BITMAPHANDLE*)pDestBitmap, (_BITMAPHANDLE*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0001B85C File Offset: 0x0001AC5C
		public unsafe static int L_IntFlipBitmap(void* pBitmap)
		{
			return <Module>.L_IntFlipBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0001B870 File Offset: 0x0001AC70
		public unsafe static void* L_IntGetFixedPalette(int nBitsPerPixel)
		{
			return <Module>.L_IntGetFixedPalette(nBitsPerPixel);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0001B884 File Offset: 0x0001AC84
		public unsafe static void* L_IntGetNetscapePalette()
		{
			return <Module>.L_IntGetNetscapePalette();
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0001B898 File Offset: 0x0001AC98
		public unsafe static int L_IntReverseBitmap(void* pBitmap)
		{
			return <Module>.L_IntReverseBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0001B8AC File Offset: 0x0001ACAC
		public unsafe static int L_IntRotateBitmap(void* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
		{
			return <Module>.L_IntRotateBitmap((_BITMAPHANDLE*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0001B8CC File Offset: 0x0001ACCC
		public unsafe static int L_IntFlipBitmapViewPerspective(void* pBitmap)
		{
			return <Module>.L_IntFlipBitmapViewPerspective((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0001B8E0 File Offset: 0x0001ACE0
		public unsafe static int L_IntRotateBitmapViewPerspective(void* pBitmap, int degrees)
		{
			return <Module>.L_IntRotateBitmapViewPerspective((_BITMAPHANDLE*)pBitmap, degrees);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0001B8F4 File Offset: 0x0001ACF4
		public unsafe static int L_IntReverseBitmapViewPerspective(void* pBitmap)
		{
			return <Module>.L_IntReverseBitmapViewPerspective((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0001B908 File Offset: 0x0001AD08
		public unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
		{
			return <Module>.L_MirrorLine(pLine, Width, BitsPerPixel);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0001B920 File Offset: 0x0001AD20
		public unsafe static int L_MirrorFromDIB(void* pBitmap, uint uStructSize, void* hDIB)
		{
			return <Module>.L_MirrorFromDIB((_BITMAPHANDLE*)pBitmap, uStructSize, hDIB);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0001B938 File Offset: 0x0001AD38
		public unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
		{
			return <Module>.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0001B950 File Offset: 0x0001AD50
		public unsafe static int L_OsClose(void* hFile, void* pUserData)
		{
			return <Module>.L_OsClose((L_HFILE__*)hFile, pUserData);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0001B964 File Offset: 0x0001AD64
		public unsafe static void* L_OsCreat(char* pFile, int nAttr)
		{
			return <Module>.L_OsCreat(pFile, nAttr);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0001B978 File Offset: 0x0001AD78
		public unsafe static int L_OsDelete(char* pFile)
		{
			return <Module>.L_OsDelete(pFile);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0001B98C File Offset: 0x0001AD8C
		public unsafe static int L_OsSetFileSize(void* hFile, ulong uSize)
		{
			return <Module>.L_OsSetFileSize((L_HFILE__*)hFile, uSize);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0001B9A0 File Offset: 0x0001ADA0
		public unsafe static int L_OsGetTempName(char* pName)
		{
			return <Module>.L_OsGetTempName(pName);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0001B9B4 File Offset: 0x0001ADB4
		public unsafe static void* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
		{
			return <Module>.L_OsOpen(pFile, mode, share, pUserData);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0001B9CC File Offset: 0x0001ADCC
		public unsafe static uint L_OsRead(void* fd, byte* pBuffer, uint nSize, void* pUserData)
		{
			return <Module>.L_OsRead((L_HFILE__*)fd, pBuffer, nSize, pUserData);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0001B9E4 File Offset: 0x0001ADE4
		public unsafe static ulong L_OsReadBig(void* fd, byte* pBuffer, ulong nSize, void* pUserData)
		{
			return <Module>.L_OsReadBig((L_HFILE__*)fd, pBuffer, nSize, pUserData);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0001B9FC File Offset: 0x0001ADFC
		public unsafe static long L_OsSeek(void* fd, long pos, int origin, void* pUserData)
		{
			return <Module>.L_OsSeek((L_HFILE__*)fd, pos, origin, pUserData);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0001BA14 File Offset: 0x0001AE14
		public unsafe static uint L_OsWrite(void* fd, byte* pBuffer, uint nSize, void* pUserData)
		{
			return <Module>.L_OsWrite((L_HFILE__*)fd, pBuffer, nSize, pUserData);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0001BA2C File Offset: 0x0001AE2C
		public unsafe static ulong L_OsWriteBig(void* fd, byte* pBuffer, ulong nSize, void* pUserData)
		{
			return <Module>.L_OsWriteBig((L_HFILE__*)fd, pBuffer, nSize, pUserData);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0001BA44 File Offset: 0x0001AE44
		public unsafe static int L_PutBitmapRowSegments(void* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
		{
			return <Module>.L_PutBitmapRowSegments((_BITMAPHANDLE*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0001BA60 File Offset: 0x0001AE60
		public unsafe static int L_RedirectedClose(void* fd)
		{
			return <Module>.L_RedirectedClose((L_HFILE__*)fd);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0001BA74 File Offset: 0x0001AE74
		public unsafe static void* L_RedirectedOpen(char* pFile, int mode, int share)
		{
			return <Module>.L_RedirectedOpen(pFile, mode, share);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0001BA8C File Offset: 0x0001AE8C
		public unsafe static uint L_RedirectedRead(void* fd, byte* pBuffer, uint nSize)
		{
			return <Module>.L_RedirectedRead((L_HFILE__*)fd, pBuffer, nSize);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0001BAA4 File Offset: 0x0001AEA4
		public unsafe static ulong L_RedirectedReadBig(void* fd, byte* pBuffer, ulong nSize)
		{
			return <Module>.L_RedirectedReadBig((L_HFILE__*)fd, pBuffer, nSize);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0001BABC File Offset: 0x0001AEBC
		public unsafe static long L_RedirectedSeek(void* fd, long pos, int origin)
		{
			return <Module>.L_RedirectedSeek((L_HFILE__*)fd, pos, origin);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0001BAD4 File Offset: 0x0001AED4
		public unsafe static uint L_RedirectedWrite(void* fd, byte* pBuffer, uint nSize)
		{
			return <Module>.L_RedirectedWrite((L_HFILE__*)fd, pBuffer, nSize);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0001BAEC File Offset: 0x0001AEEC
		public unsafe static ulong L_RedirectedWriteBig(void* fd, byte* pBuffer, ulong nSize)
		{
			return <Module>.L_RedirectedWriteBig((L_HFILE__*)fd, pBuffer, nSize);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0001BB04 File Offset: 0x0001AF04
		public unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
		{
			return <Module>.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0001BB1C File Offset: 0x0001AF1C
		public static int L_OsGetLastError(int nDefaultError)
		{
			return <Module>.L_OsGetLastError(nDefaultError);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0001BB30 File Offset: 0x0001AF30
		public unsafe static int L_ResampleBitmap(void* pBitmap, int nWidth, int nHeight)
		{
			return <Module>.L_ResampleBitmap((_BITMAPHANDLE*)pBitmap, nWidth, nHeight);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0001BB48 File Offset: 0x0001AF48
		public unsafe static int L_ResampleBitmapInt(void* pBitmap, void* pNewBitmap, uint uStructSize)
		{
			return <Module>.L_ResampleBitmapInt((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE*)pNewBitmap, uStructSize);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0001BB60 File Offset: 0x0001AF60
		public unsafe static int L_BicubicResampleBitmap(void* pBitmap, int nWidth, int nHeight)
		{
			return <Module>.L_BicubicResampleBitmap((_BITMAPHANDLE*)pBitmap, nWidth, nHeight);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0001BB78 File Offset: 0x0001AF78
		public unsafe static int L_BicubicResampleBitmapInt(void* pBitmap, void* pNewBitmap, uint uStructSize)
		{
			return <Module>.L_BicubicResampleBitmapInt((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE*)pNewBitmap, uStructSize);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0001BB90 File Offset: 0x0001AF90
		public unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
		{
			return <Module>.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0001BBAC File Offset: 0x0001AFAC
		public unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
		{
			return <Module>.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0001BBC4 File Offset: 0x0001AFC4
		public unsafe static int L_TrimBitmapHeap(void* pBitmap)
		{
			return <Module>.L_TrimBitmapHeap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0001BBD8 File Offset: 0x0001AFD8
		public static int L_SetDefaultXResolution(int nXResolution)
		{
			return <Module>.L_SetDefaultXResolution(nXResolution);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0001BBEC File Offset: 0x0001AFEC
		public static int L_SetDefaultYResolution(int nYResolution)
		{
			return <Module>.L_SetDefaultYResolution(nYResolution);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0001BC00 File Offset: 0x0001B000
		public unsafe static uint L_SetPaletteEntries(void* hPalette, uint uStart, uint uColors, void* pPalette)
		{
			return <Module>.L_SetPaletteEntries((HPALETTE__*)hPalette, uStart, uColors, (tagRGBQUAD*)pPalette);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0001BC18 File Offset: 0x0001B018
		public static int L_SinValue(int nAngle)
		{
			return <Module>.L_SinValue(nAngle);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0001BC2C File Offset: 0x0001B02C
		public static uint L_SQRT(uint ulValue)
		{
			return <Module>.L_SQRT(ulValue);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0001BC40 File Offset: 0x0001B040
		public unsafe static int L_StartDitheringExt(void* pBitmap, void* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
		{
			return <Module>.L_StartDitheringExt((_BITMAPHANDLE*)pBitmap, (tagRGBQUAD*)pPalette, uColors, nBitsPerPixel, pMatchTable);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0001BC58 File Offset: 0x0001B058
		public unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
		{
			<Module>.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0001BC7C File Offset: 0x0001B07C
		public unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
		{
			<Module>.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0001BCA0 File Offset: 0x0001B0A0
		public unsafe static int L_IsGrayScalePalette(void* pPalette, uint nColors)
		{
			return <Module>.L_IsGrayScalePalette((tagRGBQUAD*)pPalette, nColors);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0001BCB4 File Offset: 0x0001B0B4
		public unsafe static int L_RotateBitmap90(void* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
		{
			return <Module>.L_RotateBitmap90((_BITMAPHANDLE*)pBitmap, fClockwise, nStatusStart, nStatusStop);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00003A68 File Offset: 0x00002E68
		public static uint L_GetDefaultDithering()
		{
			return <Module>.L_GetDefaultDithering();
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0001BCCC File Offset: 0x0001B0CC
		public unsafe static int L_StartRedirectToBuffer(void** ppHandle, void** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
		{
			return <Module>.L_StartRedirectToBuffer(ppHandle, (L_HFILE__**)phFile, uFlags, pBuffer, dwBufferSize);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0001BCE4 File Offset: 0x0001B0E4
		public unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
		{
			return <Module>.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0001BCFC File Offset: 0x0001B0FC
		public unsafe static int L_UpdateBitmapSize(void* pBitmap)
		{
			return <Module>.L_UpdateBitmapSize((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0001BD10 File Offset: 0x0001B110
		public unsafe static int L_CreateBitmapListOptPal(void* hList, void* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
		{
			return <Module>.L_CreateBitmapListOptPal((HBITMAPLIST__*)hList, (tagRGBQUAD*)pPalette, puColors, ppMatchTable, pbGenerated);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0001BD28 File Offset: 0x0001B128
		public static uint L_TlsAlloc()
		{
			return <Module>.L_TlsAlloc();
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0001BD3C File Offset: 0x0001B13C
		public unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
		{
			return <Module>.L_TlsSetValue(dwIndex, pValue);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0001BD50 File Offset: 0x0001B150
		public unsafe static void* L_TlsGetValue(uint dwIndex)
		{
			return <Module>.L_TlsGetValue(dwIndex);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0001BD64 File Offset: 0x0001B164
		public static int L_TlsFree(uint dwIndex)
		{
			return <Module>.L_TlsFree(dwIndex);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0001BD78 File Offset: 0x0001B178
		public unsafe static int L_DeleteLeadRgn(void* pRgn)
		{
			return <Module>.L_DeleteLeadRgn(pRgn);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0001BD8C File Offset: 0x0001B18C
		public unsafe static int L_KrnSizeBitmapRgn(void* pBitmap, int nWidth, int nHeight)
		{
			return <Module>.L_KrnSizeBitmapRgn((_BITMAPHANDLE*)pBitmap, nWidth, nHeight);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0001BDA4 File Offset: 0x0001B1A4
		public unsafe static int L_GetDisDispatch(void* pDispatchPtr)
		{
			return <Module>.L_GetDisDispatch(pDispatchPtr);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0001BDB8 File Offset: 0x0001B1B8
		public unsafe static int L_SetDisDispatch(void* pDispatchPtr)
		{
			return <Module>.L_SetDisDispatch(pDispatchPtr);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0001BDCC File Offset: 0x0001B1CC
		public static void L_ResetDisDispatch()
		{
			<Module>.L_ResetDisDispatch();
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0001BDE0 File Offset: 0x0001B1E0
		public unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
		{
			<Module>.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0001BDF8 File Offset: 0x0001B1F8
		public unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
		{
			<Module>.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0001BE10 File Offset: 0x0001B210
		public unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
		{
			<Module>.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0001BE28 File Offset: 0x0001B228
		public unsafe static int L_AccessBitmap(void* pBitmap)
		{
			return <Module>.L_AccessBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0001BE3C File Offset: 0x0001B23C
		public unsafe static int L_AllocateBitmap(void* pBitmap, uint uMemory)
		{
			return <Module>.L_AllocateBitmap((_BITMAPHANDLE*)pBitmap, uMemory);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0001BE50 File Offset: 0x0001B250
		public unsafe static int L_ChangeBitmapHeight(void* pBitmap, int nHeight)
		{
			return <Module>.L_ChangeBitmapHeight((_BITMAPHANDLE*)pBitmap, nHeight);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0001BE64 File Offset: 0x0001B264
		public unsafe static int L_ChangeBitmapViewPerspective(void* pDstBitmap, void* pSrcBitmap, uint uStructSize, int ViewPerspective)
		{
			return <Module>.L_ChangeBitmapViewPerspective((_BITMAPHANDLE*)pDstBitmap, (_BITMAPHANDLE*)pSrcBitmap, uStructSize, ViewPerspective);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0001BE7C File Offset: 0x0001B27C
		public unsafe static int L_ChangeFromDIB(void* pBitmap, uint uStructSize, void* hDIB)
		{
			return <Module>.L_ChangeFromDIB((_BITMAPHANDLE*)pBitmap, uStructSize, hDIB);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0001BE94 File Offset: 0x0001B294
		public unsafe static void* L_ChangeToDIB(void* pBitmap, uint uType)
		{
			return <Module>.L_ChangeToDIB((_BITMAPHANDLE*)pBitmap, uType);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0001BEA8 File Offset: 0x0001B2A8
		public unsafe static int L_ClearBitmap(void* pBitmap)
		{
			return <Module>.L_ClearBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0001BEBC File Offset: 0x0001B2BC
		public unsafe static int L_ClearNegativePixels(void* pBitmap)
		{
			return <Module>.L_ClearNegativePixels((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0001BED0 File Offset: 0x0001B2D0
		public unsafe static int L_ColorResBitmap(void* pBitmapSrc, void* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, void* pPalette, void* hPalette, uint uColors, void* pfnCallback, void* pUserData)
		{
			return <Module>.L_ColorResBitmap((_BITMAPHANDLE*)pBitmapSrc, (_BITMAPHANDLE*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (tagRGBQUAD*)pPalette, (HPALETTE__*)hPalette, uColors, pfnCallback, pUserData);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0001BEF4 File Offset: 0x0001B2F4
		public unsafe static int L_ColorResBitmapList(void* hList, int nBitsPerPixel, uint uFlags, void* pPalette, void* hPalette, uint uColors)
		{
			return <Module>.L_ColorResBitmapList((HBITMAPLIST__*)hList, nBitsPerPixel, uFlags, (tagRGBQUAD*)pPalette, (HPALETTE__*)hPalette, uColors);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0001BF10 File Offset: 0x0001B310
		public unsafe static int L_ColorResBitmapListExt(void* hList, int nBitsPerPixel, uint uFlags, void* pPalette, void* hPalette, uint uColors, void* pfnCallback, void* pUserData)
		{
			return <Module>.L_ColorResBitmapListExt((HBITMAPLIST__*)hList, nBitsPerPixel, uFlags, (tagRGBQUAD*)pPalette, (HPALETTE__*)hPalette, uColors, pfnCallback, pUserData);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0001BF30 File Offset: 0x0001B330
		public unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
		{
			return <Module>.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0001BF48 File Offset: 0x0001B348
		public unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
		{
			return <Module>.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0001BF60 File Offset: 0x0001B360
		public unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, void* pPaletteSrc, void* pPaletteDst)
		{
			return <Module>.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (tagRGBQUAD*)pPaletteSrc, (tagRGBQUAD*)pPaletteDst);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0001BF80 File Offset: 0x0001B380
		public unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, void* pPaletteSrc, void* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
		{
			return <Module>.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (tagRGBQUAD*)pPaletteSrc, (tagRGBQUAD*)pPaletteDst, uFlags, uLowBit, uHighBit);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0001BFA4 File Offset: 0x0001B3A4
		public unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
		{
			return <Module>.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0001BFCC File Offset: 0x0001B3CC
		public unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
		{
			return <Module>.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0001BFF8 File Offset: 0x0001B3F8
		public unsafe static int L_ConvertFromDIB(void* pBitmap, uint uStructSize, void* pInfo, byte* pBits)
		{
			return <Module>.L_ConvertFromDIB((_BITMAPHANDLE*)pBitmap, uStructSize, (tagBITMAPINFO*)pInfo, pBits);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0001C010 File Offset: 0x0001B410
		public unsafe static void* L_ConvertToDIB(void* pBitmap, uint uType)
		{
			return <Module>.L_ConvertToDIB((_BITMAPHANDLE*)pBitmap, uType);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0001C024 File Offset: 0x0001B424
		public unsafe static int L_CopyBitmap(void* pBitmapDst, void* pBitmapSrc, uint uStructSize)
		{
			return <Module>.L_CopyBitmap((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, uStructSize);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0001C03C File Offset: 0x0001B43C
		public unsafe static int L_CopyBitmap2(void* pBitmapDst, void* pBitmapSrc, uint uStructSize, uint uMemory)
		{
			return <Module>.L_CopyBitmap2((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, uStructSize, uMemory);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0001C054 File Offset: 0x0001B454
		public unsafe static int L_CopyBitmapData(void* pBitmapDst, void* pBitmapSrc)
		{
			return <Module>.L_CopyBitmapData((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0001C068 File Offset: 0x0001B468
		public unsafe static int L_CopyBitmapHandle(void* pBitmapDst, void* pBitmapSrc, uint uStructSize)
		{
			return <Module>.L_CopyBitmapHandle((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, uStructSize);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0001C080 File Offset: 0x0001B480
		public unsafe static int L_CopyBitmapListItems(void** phList, void* hList, uint uIndex, uint uCount)
		{
			return <Module>.L_CopyBitmapListItems((HBITMAPLIST__**)phList, (HBITMAPLIST__*)hList, uIndex, uCount);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0001C098 File Offset: 0x0001B498
		public unsafe static int L_CopyBitmapRect(void* pBitmapDst, void* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
		{
			return <Module>.L_CopyBitmapRect((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0001C0B4 File Offset: 0x0001B4B4
		public unsafe static int L_CopyBitmapRect2(void* pBitmapDst, void* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
		{
			return <Module>.L_CopyBitmapRect2((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0001C0D4 File Offset: 0x0001B4D4
		public unsafe static int L_CreateBitmap(void* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, void* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
		{
			return <Module>.L_CreateBitmap((_BITMAPHANDLE*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (tagRGBQUAD*)pPalette, uViewPerspective, pData, dwSize);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0001C0F8 File Offset: 0x0001B4F8
		public unsafe static int L_CreateBitmapList(void** phList)
		{
			return <Module>.L_CreateBitmapList((HBITMAPLIST__**)phList);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0001C10C File Offset: 0x0001B50C
		public unsafe static uint* L_CreateUserMatchTable(void* pPalette, uint uColors)
		{
			return <Module>.L_CreateUserMatchTable((tagRGBQUAD*)pPalette, uColors);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0001C120 File Offset: 0x0001B520
		public static int L_DefaultDithering(uint uMethod)
		{
			return <Module>.L_DefaultDithering(uMethod);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0001C134 File Offset: 0x0001B534
		public unsafe static int L_DeleteBitmapListItems(void* hList, uint uIndex, uint uCount)
		{
			return <Module>.L_DeleteBitmapListItems((HBITMAPLIST__*)hList, uIndex, uCount);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0001C14C File Offset: 0x0001B54C
		public unsafe static int L_DestroyBitmapList(void* hList)
		{
			return <Module>.L_DestroyBitmapList((HBITMAPLIST__*)hList);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0001C160 File Offset: 0x0001B560
		public unsafe static int L_DitherLine(void* pBitmap, byte* pBufferSrc, byte* pBufferDst)
		{
			return <Module>.L_DitherLine((_BITMAPHANDLE*)pBitmap, pBufferSrc, pBufferDst);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0001C178 File Offset: 0x0001B578
		public unsafe static int L_CopyBitmapPalette(void* pDstBitmap, void* pSrcBitmap)
		{
			return <Module>.L_CopyBitmapPalette((_BITMAPHANDLE*)pDstBitmap, (_BITMAPHANDLE*)pSrcBitmap);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0001C18C File Offset: 0x0001B58C
		public unsafe static void* L_DupBitmapPalette(void* pBitmap)
		{
			return <Module>.L_DupBitmapPalette((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0001C1A0 File Offset: 0x0001B5A0
		public unsafe static void* L_DupPalette(void* hPalette)
		{
			return <Module>.L_DupPalette((HPALETTE__*)hPalette);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0001C1B4 File Offset: 0x0001B5B4
		public unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
		{
			return <Module>.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0001C1CC File Offset: 0x0001B5CC
		public unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
		{
			return <Module>.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0001C1E4 File Offset: 0x0001B5E4
		public unsafe static int L_FillBitmap(void* pBitmap, uint crFill)
		{
			return <Module>.L_FillBitmap((_BITMAPHANDLE*)pBitmap, crFill);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0001C1F8 File Offset: 0x0001B5F8
		public unsafe static int L_FillBitmap2(void* pBitmap, uint crFill, byte bAlpha)
		{
			return <Module>.L_FillBitmap2((_BITMAPHANDLE*)pBitmap, crFill, bAlpha);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0001C210 File Offset: 0x0001B610
		public unsafe static int L_FlipBitmap(void* pBitmap)
		{
			return <Module>.L_FlipBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0001C224 File Offset: 0x0001B624
		public unsafe static void L_FreeBitmap(void* pBitmap)
		{
			<Module>.L_FreeBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0001C238 File Offset: 0x0001B638
		public unsafe static int L_FreeUserMatchTable(uint* pTable)
		{
			return <Module>.L_FreeUserMatchTable(pTable);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0001C24C File Offset: 0x0001B64C
		public unsafe static int L_GetBitmapColors(void* pBitmap, int nIndex, int nCount, void* pPalette)
		{
			return <Module>.L_GetBitmapColors((_BITMAPHANDLE*)pBitmap, nIndex, nCount, (tagRGBQUAD*)pPalette);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0001C264 File Offset: 0x0001B664
		public unsafe static int L_GetBitmapListCount(void* hList, uint* puCount)
		{
			return <Module>.L_GetBitmapListCount((HBITMAPLIST__*)hList, puCount);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0001C278 File Offset: 0x0001B678
		public unsafe static int L_GetBitmapListItem(void* hList, uint uIndex, void* pBitmap, uint uStructSize)
		{
			return <Module>.L_GetBitmapListItem((HBITMAPLIST__*)hList, uIndex, (_BITMAPHANDLE*)pBitmap, uStructSize);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0001C290 File Offset: 0x0001B690
		public unsafe static long L_GetBitmapRow(void* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
		{
			return <Module>.L_GetBitmapRow((_BITMAPHANDLE*)pBitmap, pBuffer, nRow, uBytes);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0001C2A8 File Offset: 0x0001B6A8
		public unsafe static long L_GetBitmapRowCol(void* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
		{
			return <Module>.L_GetBitmapRowCol((_BITMAPHANDLE*)pBitmap, pBuffer, nRow, nCol, uBytes);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0001C2C0 File Offset: 0x0001B6C0
		public unsafe static long L_GetBitmapRowColCompressed(void* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
		{
			return <Module>.L_GetBitmapRowColCompressed((_BITMAPHANDLE*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0001C2DC File Offset: 0x0001B6DC
		public unsafe static int L_GetBitmapRowCompressed(void* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
		{
			return <Module>.L_GetBitmapRowCompressed((_BITMAPHANDLE*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0001C2F4 File Offset: 0x0001B6F4
		public unsafe static int L_GetFixedPalette(void* pPalette, int nBitsPerPixel)
		{
			return <Module>.L_GetFixedPalette((tagRGBQUAD*)pPalette, nBitsPerPixel);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0001C308 File Offset: 0x0001B708
		public unsafe static uint L_GetPixelColor(void* pBitmap, int nRow, int nCol)
		{
			return <Module>.L_GetPixelColor((_BITMAPHANDLE*)pBitmap, nRow, nCol);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0001C320 File Offset: 0x0001B720
		public unsafe static method L_GetStatusCallBack(void** ppUserData)
		{
			return <Module>.L_GetStatusCallBack(ppUserData);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0001C334 File Offset: 0x0001B734
		public unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
		{
			<Module>.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0001C34C File Offset: 0x0001B74C
		public unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
		{
			<Module>.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0001C364 File Offset: 0x0001B764
		public unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
		{
			return <Module>.L_GetCopyStatusCallBack(ppUserData);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0001C378 File Offset: 0x0001B778
		public unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
		{
			<Module>.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0001C390 File Offset: 0x0001B790
		public unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
		{
			<Module>.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0001C3AC File Offset: 0x0001B7AC
		public unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
		{
			<Module>.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0001C3C8 File Offset: 0x0001B7C8
		public unsafe static int L_GrayScaleBitmap(void* pBitmap, int nBitsPerPixel)
		{
			return <Module>.L_GrayScaleBitmap((_BITMAPHANDLE*)pBitmap, nBitsPerPixel);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0001C3DC File Offset: 0x0001B7DC
		public unsafe static int L_InitBitmap(void* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
		{
			return <Module>.L_InitBitmap((_BITMAPHANDLE*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0001C3F4 File Offset: 0x0001B7F4
		public unsafe static int L_InsertBitmapListItem(void* hList, uint uIndex, void* pBitmap)
		{
			return <Module>.L_InsertBitmapListItem((HBITMAPLIST__*)hList, uIndex, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0001C40C File Offset: 0x0001B80C
		public unsafe static int L_IsGrayScaleBitmap(void* pBitmap)
		{
			return <Module>.L_IsGrayScaleBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0001C420 File Offset: 0x0001B820
		public static int L_IsSupportLocked(uint uType)
		{
			return <Module>.L_IsSupportLocked(uType);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0001C434 File Offset: 0x0001B834
		public unsafe static int L_PointFromBitmap(void* pBitmap, int ViewPerspective, int* px, int* py)
		{
			return <Module>.L_PointFromBitmap((_BITMAPHANDLE*)pBitmap, ViewPerspective, px, py);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0001C44C File Offset: 0x0001B84C
		public unsafe static int L_PointToBitmap(void* pBitmap, int ViewPerspective, int* px, int* py)
		{
			return <Module>.L_PointToBitmap((_BITMAPHANDLE*)pBitmap, ViewPerspective, px, py);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0001C464 File Offset: 0x0001B864
		public unsafe static int L_PutBitmapColors(void* pBitmap, int nIndex, int nCount, void* pPalette)
		{
			return <Module>.L_PutBitmapColors((_BITMAPHANDLE*)pBitmap, nIndex, nCount, (tagRGBQUAD*)pPalette);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0001C47C File Offset: 0x0001B87C
		public unsafe static long L_PutBitmapRow(void* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
		{
			return <Module>.L_PutBitmapRow((_BITMAPHANDLE*)pBitmap, pBuffer, nRow, uBytes);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0001C494 File Offset: 0x0001B894
		public unsafe static long L_PutBitmapRowCol(void* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
		{
			return <Module>.L_PutBitmapRowCol((_BITMAPHANDLE*)pBitmap, pBuffer, nRow, nCol, uBytes);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0001C4AC File Offset: 0x0001B8AC
		public unsafe static long L_PutBitmapRowColCompressed(void* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
		{
			return <Module>.L_PutBitmapRowColCompressed((_BITMAPHANDLE*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0001C4C8 File Offset: 0x0001B8C8
		public unsafe static int L_PutBitmapRowCompressed(void* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
		{
			return <Module>.L_PutBitmapRowCompressed((_BITMAPHANDLE*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0001C4E0 File Offset: 0x0001B8E0
		public unsafe static int L_PutPixelColor(void* pBitmap, int nRow, int nCol, uint crColor)
		{
			return <Module>.L_PutPixelColor((_BITMAPHANDLE*)pBitmap, nRow, nCol, crColor);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0001C4F8 File Offset: 0x0001B8F8
		public unsafe static int L_RectFromBitmap(void* pBitmap, int ViewPerspective, void* lprc)
		{
			return <Module>.L_RectFromBitmap((_BITMAPHANDLE*)pBitmap, ViewPerspective, (tagRECT*)lprc);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0001C510 File Offset: 0x0001B910
		public unsafe static int L_RectToBitmap(void* pBitmap, int nViewPerspective, void* lprc)
		{
			return <Module>.L_RectToBitmap((_BITMAPHANDLE*)pBitmap, nViewPerspective, (tagRECT*)lprc);
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0001C528 File Offset: 0x0001B928
		public unsafe static void L_RedirectIO(void* pfnOpen, void* pfnRead, void* pfnWrite, void* pfnSeek, void* pfnClose, void* pUserData)
		{
			<Module>.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0001C544 File Offset: 0x0001B944
		public unsafe static int L_ReleaseBitmap(void* pBitmap)
		{
			return <Module>.L_ReleaseBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0001C558 File Offset: 0x0001B958
		public unsafe static int L_RemoveBitmapListItem(void* hList, uint uIndex, void* pBitmap)
		{
			return <Module>.L_RemoveBitmapListItem((HBITMAPLIST__*)hList, uIndex, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0001C570 File Offset: 0x0001B970
		public unsafe static int L_ReplaceBitmapListItem(void* hList, uint uIndex, void* pNewBitmap, void* pOldBitmap, uint uStructSize)
		{
			return <Module>.L_ReplaceBitmapListItem((HBITMAPLIST__*)hList, uIndex, (_BITMAPHANDLE*)pNewBitmap, (_BITMAPHANDLE*)pOldBitmap, uStructSize);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0001C588 File Offset: 0x0001B988
		public unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
		{
			return <Module>.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0001C5A4 File Offset: 0x0001B9A4
		public unsafe static int L_ResizeBitmap(void* pBitmapSrc, void* pDestBitmap, uint uFlags)
		{
			return <Module>.L_ResizeBitmap((_BITMAPHANDLE*)pBitmapSrc, (_BITMAPHANDLE*)pDestBitmap, uFlags);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0001C5BC File Offset: 0x0001B9BC
		public unsafe static int L_ReverseBitmap(void* pBitmap)
		{
			return <Module>.L_ReverseBitmap((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0001C5D0 File Offset: 0x0001B9D0
		public unsafe static int L_RotateBitmap(void* pBitmap, int nAngle, uint uFlags, uint crFill)
		{
			return <Module>.L_RotateBitmap((_BITMAPHANDLE*)pBitmap, nAngle, uFlags, crFill);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0001C5E8 File Offset: 0x0001B9E8
		public unsafe static int L_RotateBitmapViewPerspective(void* pBitmap, int nAngle)
		{
			return <Module>.L_RotateBitmapViewPerspective((_BITMAPHANDLE*)pBitmap, nAngle);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0001C5FC File Offset: 0x0001B9FC
		public unsafe static int L_SetBitmapDataPointer(void* pBitmap, byte* pData, ulong dwSize)
		{
			return <Module>.L_SetBitmapDataPointer((_BITMAPHANDLE*)pBitmap, pData, dwSize);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0001C614 File Offset: 0x0001BA14
		public unsafe static int L_SetBitmapListItem(void* hList, uint uIndex, void* pBitmap)
		{
			return <Module>.L_SetBitmapListItem((HBITMAPLIST__*)hList, uIndex, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0001C62C File Offset: 0x0001BA2C
		public unsafe static uint* L_SetUserMatchTable(uint* pTable)
		{
			return <Module>.L_SetUserMatchTable(pTable);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0001C640 File Offset: 0x0001BA40
		public unsafe static int L_SizeBitmap(void* pBitmap, int nWidth, int nHeight, uint uFlags)
		{
			return <Module>.L_SizeBitmap((_BITMAPHANDLE*)pBitmap, nWidth, nHeight, uFlags);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0001C658 File Offset: 0x0001BA58
		public unsafe static int L_StartDithering(void* pBitmap, void* pPalette, uint uColors)
		{
			return <Module>.L_StartDithering((_BITMAPHANDLE*)pBitmap, (tagRGBQUAD*)pPalette, uColors);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0001C670 File Offset: 0x0001BA70
		public unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
		{
			return <Module>.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0001C688 File Offset: 0x0001BA88
		public unsafe static int L_StopDithering(void* pBitmap)
		{
			return <Module>.L_StopDithering((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0001C69C File Offset: 0x0001BA9C
		public unsafe static int L_StopResize(void* pResizeData)
		{
			return <Module>.L_StopResize(pResizeData);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0001C6B0 File Offset: 0x0001BAB0
		public unsafe static uint L_TranslateBitmapColor(void* pBitmapDst, void* pBitmapSrc, uint crColor)
		{
			return <Module>.L_TranslateBitmapColor((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, crColor);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0001C6C8 File Offset: 0x0001BAC8
		public unsafe static int L_ToggleBitmapCompression(void* pBitmap)
		{
			return <Module>.L_ToggleBitmapCompression((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0001C6DC File Offset: 0x0001BADC
		public unsafe static int L_TrimBitmap(void* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
		{
			return <Module>.L_TrimBitmap((_BITMAPHANDLE*)pBitmap, nCol, nRow, uWidth, uHeight);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0001C6F4 File Offset: 0x0001BAF4
		public unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
		{
			return <Module>.L_VersionInfo(pVersionInfo, uStructSize);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0001C708 File Offset: 0x0001BB08
		public unsafe static int L_SetLicenseFile(char* licenseFile, char* developerKey)
		{
			return <Module>.L_SetLicenseFile(licenseFile, developerKey);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0001C71C File Offset: 0x0001BB1C
		public unsafe static int L_SetLicenseBuffer(byte* licenseBuffer, long size, char* developerKey)
		{
			return <Module>.L_SetLicenseBuffer(licenseBuffer, size, developerKey);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0001C734 File Offset: 0x0001BB34
		public static int L_KernelHasExpired()
		{
			return <Module>.L_KernelHasExpired();
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0001C748 File Offset: 0x0001BB48
		public unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
		{
			return <Module>.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0001C760 File Offset: 0x0001BB60
		public unsafe static int L_FlipBitmapViewPerspective(void* pBitmap)
		{
			return <Module>.L_FlipBitmapViewPerspective((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0001C774 File Offset: 0x0001BB74
		public unsafe static int L_ReverseBitmapViewPerspective(void* pBitmap)
		{
			return <Module>.L_ReverseBitmapViewPerspective((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0001C788 File Offset: 0x0001BB88
		public unsafe static int L_StartResizeBitmap(void* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, void* pPalette, int nColors, uint uFlags, void* pfnCallback, void* pCallbackData, void** ppResizeData)
		{
			return <Module>.L_StartResizeBitmap((_BITMAPHANDLE*)pBitmap, nNewWidth, nNewHeight, nNewBits, (tagRGBQUAD*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0001C7AC File Offset: 0x0001BBAC
		public unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
		{
			return <Module>.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0001C7C4 File Offset: 0x0001BBC4
		public unsafe static int L_StopResizeBitmap(void* pResizeData)
		{
			return <Module>.L_StopResizeBitmap(pResizeData);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0001C7D8 File Offset: 0x0001BBD8
		public unsafe static int L_MoveBitmapListItems(void** phList, void* hList, uint uIndex, uint uCount)
		{
			return <Module>.L_MoveBitmapListItems((HBITMAPLIST__**)phList, (HBITMAPLIST__*)hList, uIndex, uCount);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0001C7F0 File Offset: 0x0001BBF0
		public unsafe static int L_ChangeBitmapCompression(void* pBitmap, int nComp)
		{
			return <Module>.L_ChangeBitmapCompression((_BITMAPHANDLE*)pBitmap, nComp);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0001C804 File Offset: 0x0001BC04
		public unsafe static int L_GetPixelData(void* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
		{
			return <Module>.L_GetPixelData((_BITMAPHANDLE*)pBitmap, pData, nRow, nCol, uBytes);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0001C81C File Offset: 0x0001BC1C
		public unsafe static int L_PutPixelData(void* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
		{
			return <Module>.L_PutPixelData((_BITMAPHANDLE*)pBitmap, pData, nRow, nCol, uBytes);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0001C834 File Offset: 0x0001BC34
		public static int L_SetDefaultMemoryType(uint uMemory)
		{
			return <Module>.L_SetDefaultMemoryType(uMemory);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0001C848 File Offset: 0x0001BC48
		public unsafe static int L_GetDefaultMemoryType(uint* puMemory)
		{
			return <Module>.L_GetDefaultMemoryType(puMemory);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0001C85C File Offset: 0x0001BC5C
		public static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
		{
			return <Module>.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0001C878 File Offset: 0x0001BC78
		public unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
		{
			<Module>.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0001C890 File Offset: 0x0001BC90
		public unsafe static int L_SetBitmapMemoryInfo(void* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
		{
			return <Module>.L_SetBitmapMemoryInfo((_BITMAPHANDLE*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0001C8B0 File Offset: 0x0001BCB0
		public unsafe static int L_GetBitmapMemoryInfo(void* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
		{
			return <Module>.L_GetBitmapMemoryInfo((_BITMAPHANDLE*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0001C8CC File Offset: 0x0001BCCC
		public unsafe static int L_SetTempDirectory(char* pszTempDir)
		{
			return <Module>.L_SetTempDirectory(pszTempDir);
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0001C8E0 File Offset: 0x0001BCE0
		public unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
		{
			return <Module>.L_GetTempDirectory(pszTempDir, uSize);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0001C8F4 File Offset: 0x0001BCF4
		public unsafe static int L_SetBitmapPalette(void* pBitmap, void* hPalette)
		{
			return <Module>.L_SetBitmapPalette((_BITMAPHANDLE*)pBitmap, (HPALETTE__*)hPalette);
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0001C908 File Offset: 0x0001BD08
		public unsafe static int L_ScrambleBitmap(void* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
		{
			return <Module>.L_ScrambleBitmap((_BITMAPHANDLE*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0001C924 File Offset: 0x0001BD24
		public unsafe static int L_CombineBitmapWarp(void* pBitmapDst, void* ptDstArray, void* pBitmapSrc, int srcX, int srcY, int nSrcWidth, int nSrcHeight, uint uFlags)
		{
			tagPOINT tagPOINT = srcX;
			*(ref tagPOINT + 4) = srcY;
			return <Module>.L_CombineBitmapWarp((_BITMAPHANDLE*)pBitmapDst, ptDstArray, (_BITMAPHANDLE*)pBitmapSrc, tagPOINT, nSrcWidth, nSrcHeight, uFlags);
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0001C94C File Offset: 0x0001BD4C
		public unsafe static int L_SetOverlayBitmap(void* pBitmap, int nIndex, void* pOverlayBitmap, uint uFlags)
		{
			return <Module>.L_SetOverlayBitmap((_BITMAPHANDLE*)pBitmap, nIndex, (_BITMAPHANDLE*)pOverlayBitmap, uFlags);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0001C964 File Offset: 0x0001BD64
		public unsafe static int L_GetOverlayBitmap(void* pBitmap, int nIndex, void* pOverlayBitmap, uint uStructSize, uint uFlags)
		{
			return <Module>.L_GetOverlayBitmap((_BITMAPHANDLE*)pBitmap, nIndex, (_BITMAPHANDLE*)pOverlayBitmap, uStructSize, uFlags);
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0001C97C File Offset: 0x0001BD7C
		public unsafe static int L_SetOverlayAttributes(void* pBitmap, int nIndex, void* pOverlayAttributes, uint uFlags)
		{
			return <Module>.L_SetOverlayAttributes((_BITMAPHANDLE*)pBitmap, nIndex, (_OVERLAYATTRIBUTES*)pOverlayAttributes, uFlags);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0001C994 File Offset: 0x0001BD94
		public unsafe static int L_GetOverlayAttributes(void* pBitmap, int nIndex, void* pOverlayAttributes, uint uStructSize, uint uFlags)
		{
			return <Module>.L_GetOverlayAttributes((_BITMAPHANDLE*)pBitmap, nIndex, (_OVERLAYATTRIBUTES*)pOverlayAttributes, uStructSize, uFlags);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0001C9AC File Offset: 0x0001BDAC
		public unsafe static int L_UpdateBitmapOverlayBits(void* pBitmap, int nIndex, uint uFlags)
		{
			return <Module>.L_UpdateBitmapOverlayBits((_BITMAPHANDLE*)pBitmap, nIndex, uFlags);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0001C9C4 File Offset: 0x0001BDC4
		public unsafe static int L_GetOverlayCount(void* pBitmap, uint* puCount, uint uFlags)
		{
			return <Module>.L_GetOverlayCount((_BITMAPHANDLE*)pBitmap, puCount, uFlags);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0001C9DC File Offset: 0x0001BDDC
		public unsafe static void* L_CreateLeadDC(void* pBitmap)
		{
			return <Module>.L_CreateLeadDC((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0001C9F0 File Offset: 0x0001BDF0
		public unsafe static int L_DeleteLeadDC(void* hDC)
		{
			return <Module>.L_DeleteLeadDC((HDC__*)hDC);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0001CA04 File Offset: 0x0001BE04
		public unsafe static int L_GetBitmapAlpha(void* pBitmap, void* pAlpha, uint uStructSize)
		{
			return <Module>.L_GetBitmapAlpha((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE*)pAlpha, uStructSize);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0001CA1C File Offset: 0x0001BE1C
		public unsafe static int L_SetBitmapAlpha(void* pBitmap, void* pAlpha)
		{
			return <Module>.L_SetBitmapAlpha((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE*)pAlpha);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0001CA30 File Offset: 0x0001BE30
		public unsafe static int L_SetBitmapAlphaValues(void* pBitmap, ushort uAlpha)
		{
			return <Module>.L_SetBitmapAlphaValues((_BITMAPHANDLE*)pBitmap, uAlpha);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0001CA44 File Offset: 0x0001BE44
		public unsafe static int L_ShearBitmap(void* pBitmap, int nAngle, int fHorizontal, uint crFill)
		{
			return <Module>.L_ShearBitmap((_BITMAPHANDLE*)pBitmap, nAngle, fHorizontal, crFill);
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0001CA5C File Offset: 0x0001BE5C
		public static int L_HasExpired()
		{
			return <Module>.L_HasExpired();
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0001CA70 File Offset: 0x0001BE70
		public unsafe static char* L_SkipPath(char* path)
		{
			return <Module>.L_SkipPath(path);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0001CA84 File Offset: 0x0001BE84
		public unsafe static int L_IsMissingFile(char* apiDllName)
		{
			return <Module>.L_IsMissingFile(apiDllName);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0001CA98 File Offset: 0x0001BE98
		public unsafe static int L_CombineBitmapKrn(void* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, void* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
		{
			return <Module>.L_CombineBitmapKrn((_BITMAPHANDLE*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (_BITMAPHANDLE*)pBitmapSrc, nXSrc, nYSrc, uFlags);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0001CAB8 File Offset: 0x0001BEB8
		public unsafe static int L_IntGetMinMaxValGray(void* pBitmap, long* pMinVal, long* pMaxVal)
		{
			return <Module>.L_IntGetMinMaxValGray((_BITMAPHANDLE*)pBitmap, pMinVal, pMaxVal);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0001CAD0 File Offset: 0x0001BED0
		public static uint SizeOfBitmapHandle()
		{
			return 284U;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0001CAE4 File Offset: 0x0001BEE4
		public static int L_IntCheckShutdown()
		{
			return <Module>.L_IntCheckShutdown();
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0001CAF8 File Offset: 0x0001BEF8
		public static void L_IntShutdown2(uint uType)
		{
			<Module>.L_IntShutdown2(uType);
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0001CB0C File Offset: 0x0001BF0C
		public unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
		{
			return <Module>.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0001CB24 File Offset: 0x0001BF24
		public unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
		{
			return <Module>.L_IsBitmapLUTLengthValid(pBitmap);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0001CB38 File Offset: 0x0001BF38
		public unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
		{
			return <Module>.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0001CB4C File Offset: 0x0001BF4C
		public unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
		{
			return <Module>.L_AllocHugeMemory(uSize);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0001CB60 File Offset: 0x0001BF60
		public unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
		{
			<Module>.L_FreeHugeMemory(pHandle);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0001CB74 File Offset: 0x0001BF74
		public unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
		{
			return <Module>.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0001CB8C File Offset: 0x0001BF8C
		public unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
		{
			return <Module>.L_ZeroHugeMemory(pHandle, uOffset, uSize);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0001CBA4 File Offset: 0x0001BFA4
		public unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
		{
			return <Module>.L_BitmapHasMeaningfulAlpha(pBitmap);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0001CBB8 File Offset: 0x0001BFB8
		public unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
		{
			return <Module>.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0001CBD0 File Offset: 0x0001BFD0
		public unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
		{
			return <Module>.L_IntEndCopyBitmap(pSrcBitmap, uReason);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0001CBE4 File Offset: 0x0001BFE4
		public unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
		{
			return <Module>.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0001CBFC File Offset: 0x0001BFFC
		public unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
		{
			return <Module>.L_IntAccessBitmap(pBitmap, pbLocked);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0001CC10 File Offset: 0x0001C010
		public unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
		{
			return <Module>.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0001CC28 File Offset: 0x0001C028
		public unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
		{
			return <Module>.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0001CC50 File Offset: 0x0001C050
		public unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
		{
			return <Module>.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0001CC6C File Offset: 0x0001C06C
		public unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
		{
			return <Module>.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, dwSize, pDataCallbacks);
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0001CC94 File Offset: 0x0001C094
		public unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
		{
			return <Module>.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0001CCA8 File Offset: 0x0001C0A8
		public unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
		{
			return <Module>.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0001CCBC File Offset: 0x0001C0BC
		public unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
		{
			return <Module>.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0001CCD4 File Offset: 0x0001C0D4
		public unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
		{
			return <Module>.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0001CCF0 File Offset: 0x0001C0F0
		public unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
		{
			<Module>.L_WriteEvent(pszMessage, level);
		}
	}
}
