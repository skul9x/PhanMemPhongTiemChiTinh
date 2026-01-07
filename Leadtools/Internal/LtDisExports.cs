using System;

namespace Leadtools.Internal
{
	// Token: 0x020002CE RID: 718
	internal static class LtDisExports
	{
		// Token: 0x06000BA5 RID: 2981 RVA: 0x0001CD04 File Offset: 0x0001C104
		public unsafe static int L_CopyMetaBitmap(void* pDst, void* pSrc)
		{
			return <Module>.L_CopyMetaBitmap((_METABITMAP*)pDst, (_METABITMAP*)pSrc);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0001CD18 File Offset: 0x0001C118
		public unsafe static void* L_CopyMetafile(void* hwmf, int bEMF)
		{
			return <Module>.L_CopyMetafile((HMETAFILE__*)hwmf, bEMF);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0001CD2C File Offset: 0x0001C12C
		public unsafe static void L_DeleteMetaBitmap(void* pMetaBitmap)
		{
			<Module>.L_DeleteMetaBitmap((_METABITMAP*)pMetaBitmap);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0001CD40 File Offset: 0x0001C140
		public unsafe static int L_GetMetafileInfo(void* hMetafile, void* pMetaBitmap)
		{
			return <Module>.L_GetMetafileInfo((HMETAFILE__*)hMetafile, (_METABITMAP*)pMetaBitmap);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0001CD54 File Offset: 0x0001C154
		public unsafe static int L_PaintMetaBitmap(void* hDC, void* pMetaBitmap, void* lprc)
		{
			return <Module>.L_PaintMetaBitmap((HDC__*)hDC, (_METABITMAP*)pMetaBitmap, (tagRECT*)lprc);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0001CD6C File Offset: 0x0001C16C
		public unsafe static int L_AllocateMetaBitmapBits(void* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
		{
			return <Module>.L_AllocateMetaBitmapBits((_METABITMAP*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0001CD84 File Offset: 0x0001C184
		public unsafe static int L_LoadMetaBitmap(char* pFile, void* pMetaBitmap)
		{
			return <Module>.L_LoadMetaBitmap(pFile, (_METABITMAP*)pMetaBitmap);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0001CD98 File Offset: 0x0001C198
		public unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, void* pMetaBitmap, int bLoad)
		{
			return <Module>.L_ParseMetaBits(pData, dwSize, (_METABITMAP*)pMetaBitmap, bLoad);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0001CDB0 File Offset: 0x0001C1B0
		public unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
		{
			return <Module>.L_CopyLeadRgnPtr(pRgn, pnRet);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0001CDC4 File Offset: 0x0001C1C4
		public unsafe static int L_CopyBitmapRgn(void* pBitmapDst, void* pBitmapSrc, int nXOffset, int nYOffset)
		{
			return <Module>.L_CopyBitmapRgn((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pBitmapSrc, nXOffset, nYOffset);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0001CDDC File Offset: 0x0001C1DC
		public unsafe static int L_IntRotateBitmapRgn(void* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
		{
			return <Module>.L_IntRotateBitmapRgn((_BITMAPHANDLE*)pBitmap, nOldWidth, nOldHeight, nAngle);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0001CDF4 File Offset: 0x0001C1F4
		public unsafe static int L_FlipBitmapRgn(void* pBitmap)
		{
			return <Module>.L_FlipBitmapRgn((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0001CE08 File Offset: 0x0001C208
		public unsafe static int L_ReverseBitmapRgn(void* pBitmap)
		{
			return <Module>.L_ReverseBitmapRgn((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0001CE1C File Offset: 0x0001C21C
		public unsafe static int L_SizeBitmapRgn(void* pBitmap, int nWidth, int nHeight)
		{
			return <Module>.L_SizeBitmapRgn((_BITMAPHANDLE*)pBitmap, nWidth, nHeight);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001CE34 File Offset: 0x0001C234
		public unsafe static int L_CopyLeadRgn(void** ppRgnOut, void* pRgn)
		{
			return <Module>.L_CopyLeadRgn((_LEADRGN**)ppRgnOut, (_LEADRGN*)pRgn);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0001CE48 File Offset: 0x0001C248
		public unsafe static int L_ConvertHandleToRgn(void* hRgn, void** ppRgn, int bNoClip)
		{
			return <Module>.L_ConvertHandleToRgn((HRGN__*)hRgn, (_LEADRGN**)ppRgn, bNoClip);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0001CE60 File Offset: 0x0001C260
		public unsafe static int L_SetBitmapRgn(void* pBitmap, void* pXForm, void* pRgn, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgn((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (_LEADRGN*)pRgn, uCombineMode);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0001CE78 File Offset: 0x0001C278
		public unsafe static int L_OffsetLeadRgn(void* pRgn, int dx, int dy)
		{
			return <Module>.L_OffsetLeadRgn((_LEADRGN*)pRgn, dx, dy);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0001CE90 File Offset: 0x0001C290
		public unsafe static int L_IntShearBitmapRgn(void* pBitmap, int nAngle)
		{
			return <Module>.L_IntShearBitmapRgn((_BITMAPHANDLE*)pBitmap, nAngle);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0001CEA4 File Offset: 0x0001C2A4
		public unsafe static int L_IntSetBitmapRgnColor(void* pBitmap, uint crColor, uint uCombineMode)
		{
			return <Module>.L_IntSetBitmapRgnColor((_BITMAPHANDLE*)pBitmap, crColor, uCombineMode);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0001CEBC File Offset: 0x0001C2BC
		public unsafe static int L_IntSetBitmapRgnMagicWand(void* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
		{
			return <Module>.L_IntSetBitmapRgnMagicWand((_BITMAPHANDLE*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0001CEDC File Offset: 0x0001C2DC
		public unsafe static int L_IntSetBitmapRgnRect(void* pBitmap, void* pXForm, void* pRect, uint uCombineMode)
		{
			return <Module>.L_IntSetBitmapRgnRect((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagRECT*)pRect, uCombineMode);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0001CEF4 File Offset: 0x0001C2F4
		public unsafe static int L_FlipLeadRgn(void* pRgn, int nHeight)
		{
			return <Module>.L_FlipLeadRgn((_LEADRGN*)pRgn, nHeight);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0001CF08 File Offset: 0x0001C308
		public unsafe static int L_RotateLeadRgn(void* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
		{
			return <Module>.L_RotateLeadRgn((_LEADRGN*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0001CF24 File Offset: 0x0001C324
		public unsafe static int L_FrameBitmapRgn2(void* hDC, void* hRgn, void* prcRgnBox, uint uType)
		{
			return <Module>.L_FrameBitmapRgn2((HDC__*)hDC, (HRGN__*)hRgn, (tagRECT*)prcRgnBox, uType);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0001CF3C File Offset: 0x0001C33C
		public unsafe static void L_GetDitherFlags(void* hDC, void* pBitmap, int* pBitsPixel, int* pFlags)
		{
			<Module>.L_GetDitherFlags((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, pBitsPixel, pFlags);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0001CF54 File Offset: 0x0001C354
		public unsafe static int L_IntGetBitmapRgnHandle(void* pBitmap, void* pXForm, void** phRgn, int* pfCopy)
		{
			return <Module>.L_IntGetBitmapRgnHandle((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (HRGN__**)phRgn, pfCopy);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0001CF6C File Offset: 0x0001C36C
		public unsafe static void* L_ConvertToMetafile(void* pBitmap, int bEnhanced)
		{
			return <Module>.L_ConvertToMetafile((_BITMAPHANDLE*)pBitmap, bEnhanced);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0001CF80 File Offset: 0x0001C380
		public unsafe static int L_ConvertFromMetafile(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight)
		{
			return <Module>.L_ConvertFromMetafile((_BITMAPHANDLE*)pBitmap, uStructSize, (HMETAFILE__*)hWmf, uWidth, uHeight);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0001CF98 File Offset: 0x0001C398
		public unsafe static void* L_ChangeToMetafile(void* pBitmap, int bEnhanced)
		{
			return <Module>.L_ChangeToMetafile((_BITMAPHANDLE*)pBitmap, bEnhanced);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0001CFAC File Offset: 0x0001C3AC
		public unsafe static int L_ChangeFromMetafile(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight)
		{
			return <Module>.L_ChangeFromMetafile((_BITMAPHANDLE*)pBitmap, uStructSize, (HMETAFILE__*)hWmf, uWidth, uHeight);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0001CFC4 File Offset: 0x0001C3C4
		public unsafe static int L_GetResizedRgnHandle(void* pBitmap, void* pSrc, void* pDst, void** phRgn, int* pfCopy)
		{
			return <Module>.L_GetResizedRgnHandle((_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pDst, (HRGN__**)phRgn, pfCopy);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0001CFDC File Offset: 0x0001C3DC
		public unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
		{
			return <Module>.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0001CFF4 File Offset: 0x0001C3F4
		public unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
		{
			return <Module>.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0001D00C File Offset: 0x0001C40C
		public unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
		{
			<Module>.L_FreeRegionSegments(ppSegments, ppSegmentType);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0001D020 File Offset: 0x0001C420
		public unsafe static int L_DIBToLead(void* pBitmap, uint uStructSize, void* hDIB)
		{
			return <Module>.L_DIBToLead((_BITMAPHANDLE*)pBitmap, uStructSize, hDIB);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0001D038 File Offset: 0x0001C438
		public unsafe static int L_CheckPaintCallbackData(void* pSrcCallbackData, void* pDstCallbackData, void* pBitmap, void* prcDestClip)
		{
			return <Module>.L_CheckPaintCallbackData((_PAINTCALLBACKDATA*)pSrcCallbackData, (_PAINTCALLBACKDATA*)pDstCallbackData, (_BITMAPHANDLE*)pBitmap, (tagRECT*)prcDestClip);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0001D050 File Offset: 0x0001C450
		public unsafe static int L_AppendPlayback(void* hPlayback, void* pBitmap)
		{
			return <Module>.L_AppendPlayback((HPLAYBACK__*)hPlayback, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0001D064 File Offset: 0x0001C464
		public unsafe static int L_CancelPlaybackWait(void* hPlayback)
		{
			return <Module>.L_CancelPlaybackWait((HPLAYBACK__*)hPlayback);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0001D078 File Offset: 0x0001C478
		public unsafe static int L_ChangeFromDDB(void* hDC, void* pBitmap, uint uStructSize, void* hBitmap, void* hPalette)
		{
			return <Module>.L_ChangeFromDDB((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, uStructSize, (HBITMAP__*)hBitmap, (HPALETTE__*)hPalette);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0001D090 File Offset: 0x0001C490
		public unsafe static void* L_ChangeToDDB(void* hDC, void* pBitmap)
		{
			return <Module>.L_ChangeToDDB((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0001D0A4 File Offset: 0x0001C4A4
		public unsafe static int L_ClearPlaybackUpdateRect(void* hPlayback)
		{
			return <Module>.L_ClearPlaybackUpdateRect((HPLAYBACK__*)hPlayback);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0001D0B8 File Offset: 0x0001C4B8
		public static int L_ClipboardReady()
		{
			return <Module>.L_ClipboardReady();
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0001D0CC File Offset: 0x0001C4CC
		public unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
		{
			return <Module>.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0001D0E4 File Offset: 0x0001C4E4
		public unsafe static int L_ConvertFromDDB(void* hDC, void* pBitmap, uint uStructSize, void* hBitmap, void* hPalette)
		{
			return <Module>.L_ConvertFromDDB((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, uStructSize, (HBITMAP__*)hBitmap, (HPALETTE__*)hPalette);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0001D0FC File Offset: 0x0001C4FC
		public unsafe static void* L_ConvertToDDB(void* hDC, void* pBitmap)
		{
			return <Module>.L_ConvertToDDB((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0001D110 File Offset: 0x0001C510
		public unsafe static int L_CopyFromClipboard(void* hWnd, void* pBitmap, uint uStructSize)
		{
			return <Module>.L_CopyFromClipboard((HWND__*)hWnd, (_BITMAPHANDLE*)pBitmap, uStructSize);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0001D128 File Offset: 0x0001C528
		public unsafe static int L_CopyFromClipboard_IntPtr(IntPtr hWnd, IntPtr pBitmap, uint uStructSize)
		{
			return <Module>.L_CopyFromClipboard((HWND__*)hWnd.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), uStructSize);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0001D14C File Offset: 0x0001C54C
		public unsafe static int L_CopyToClipboard(void* hWnd, void* pBitmap, uint uFlags)
		{
			return <Module>.L_CopyToClipboard((HWND__*)hWnd, (_BITMAPHANDLE*)pBitmap, uFlags);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0001D164 File Offset: 0x0001C564
		public unsafe static int L_CopyToClipboard_IntPtr(IntPtr hWnd, IntPtr pBitmap, uint uFlags)
		{
			return <Module>.L_CopyToClipboard((HWND__*)hWnd.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), uFlags);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0001D188 File Offset: 0x0001C588
		public unsafe static void* L_CreatePaintPalette(void* hDC, void* pBitmap)
		{
			return <Module>.L_CreatePaintPalette((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0001D19C File Offset: 0x0001C59C
		public unsafe static int L_CreatePlayback(void** phPlayback, void* pBitmap, void* hList)
		{
			return <Module>.L_CreatePlayback((HPLAYBACK__**)phPlayback, (_BITMAPHANDLE*)pBitmap, (HBITMAPLIST__*)hList);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0001D1B4 File Offset: 0x0001C5B4
		public unsafe static int L_DestroyPlayback(void* hPlayback, void** phList)
		{
			return <Module>.L_DestroyPlayback((HPLAYBACK__*)hPlayback, (HBITMAPLIST__**)phList);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0001D1C8 File Offset: 0x0001C5C8
		public static uint L_GetDisplayMode()
		{
			return <Module>.L_GetDisplayMode();
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0001D1DC File Offset: 0x0001C5DC
		public unsafe static int L_GetPaintContrast(void* pBitmap)
		{
			return <Module>.L_GetPaintContrast((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0001D1F0 File Offset: 0x0001C5F0
		public unsafe static uint L_GetPaintGamma(void* pBitmap)
		{
			return <Module>.L_GetPaintGamma((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0001D204 File Offset: 0x0001C604
		public unsafe static int L_GetPaintIntensity(void* pBitmap)
		{
			return <Module>.L_GetPaintIntensity((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0001D218 File Offset: 0x0001C618
		public unsafe static int L_GetPlaybackDelay(void* hPlayback, uint* puDelay)
		{
			return <Module>.L_GetPlaybackDelay((HPLAYBACK__*)hPlayback, puDelay);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0001D22C File Offset: 0x0001C62C
		public unsafe static int L_GetPlaybackIndex(void* hPlayback, int* pnIndex)
		{
			return <Module>.L_GetPlaybackIndex((HPLAYBACK__*)hPlayback, pnIndex);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0001D240 File Offset: 0x0001C640
		public unsafe static int L_GetPlaybackState(void* hPlayback, uint* puState)
		{
			return <Module>.L_GetPlaybackState((HPLAYBACK__*)hPlayback, puState);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0001D254 File Offset: 0x0001C654
		public unsafe static int L_GetPlaybackUpdateRect(void* hPlayback, void* prcUpdate, int fClear)
		{
			return <Module>.L_GetPlaybackUpdateRect((HPLAYBACK__*)hPlayback, (tagRECT*)prcUpdate, fClear);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0001D26C File Offset: 0x0001C66C
		public unsafe static int L_PaintDC(void* hDC, void* pBitmap, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3)
		{
			return <Module>.L_PaintDC((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0001D288 File Offset: 0x0001C688
		public unsafe static int L_PaintDCBuffer(void* hDC, void* pBitmap, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
		{
			return <Module>.L_PaintDCBuffer((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3, pBuffer, nRow, nCount);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0001D2AC File Offset: 0x0001C6AC
		public unsafe static int L_PaintDCOverlayCallback(void* pCallbackData, void* pBitmap, int nIndex, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3)
		{
			return <Module>.L_PaintDCOverlayCallback((_PAINTCALLBACKDATA*)pCallbackData, (_BITMAPHANDLE*)pBitmap, nIndex, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0001D2CC File Offset: 0x0001C6CC
		public unsafe static int L_PaintDCBufferCallback(void* pCallbackData, void* pBitmap, void* pSrc, void* pSrcClip, void* pDest, void* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
		{
			return <Module>.L_PaintDCBufferCallback((_PAINTCALLBACKDATA*)pCallbackData, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pSrcClip, (tagRECT*)pDest, (tagRECT*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0001D2F0 File Offset: 0x0001C6F0
		public unsafe static int L_PaintDCCallback(void* pCallbackData, void* pBitmap, void* pSrc, void* pSrcClip, void* pDest, void* pDestClip, uint uROP3)
		{
			return <Module>.L_PaintDCCallback((_PAINTCALLBACKDATA*)pCallbackData, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pSrcClip, (tagRECT*)pDest, (tagRECT*)pDestClip, uROP3);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0001D30C File Offset: 0x0001C70C
		public unsafe static int L_PaintRgnDCCallback(void* pCallbackData, void* pBitmap, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3)
		{
			return <Module>.L_PaintRgnDCCallback((_PAINTCALLBACKDATA*)pCallbackData, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0001D328 File Offset: 0x0001C728
		public unsafe static int L_PaintRgnDCBufferCallback(void* pCallbackData, void* pBitmap, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
		{
			return <Module>.L_PaintRgnDCBufferCallback((_PAINTCALLBACKDATA*)pCallbackData, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3, pBuffer, nRow, nCount);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0001D34C File Offset: 0x0001C74C
		public unsafe static int L_ProcessPlayback(void* hPlayback, uint* puState)
		{
			return <Module>.L_ProcessPlayback((HPLAYBACK__*)hPlayback, puState);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0001D360 File Offset: 0x0001C760
		public unsafe static void L_RGBtoHSV(uint crColor, void* hsv)
		{
			_HSVREF hsvref = <Module>.L_RGBtoHSV(crColor);
			cpblk(hsv, ref hsvref, 4);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0001D380 File Offset: 0x0001C780
		public unsafe static uint L_HSVtoRGB(void* hsvColor)
		{
			return <Module>.L_HSVtoRGB(*(_HSVREF*)hsvColor);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0001D398 File Offset: 0x0001C798
		public static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
		{
			return <Module>.L_SetDisplayMode(uFlagPos, uFlagSet);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0001D3AC File Offset: 0x0001C7AC
		public unsafe static int L_SetPaintContrast(void* pBitmap, int nValue)
		{
			return <Module>.L_SetPaintContrast((_BITMAPHANDLE*)pBitmap, nValue);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0001D3C0 File Offset: 0x0001C7C0
		public unsafe static int L_SetPaintGamma(void* pBitmap, uint uValue)
		{
			return <Module>.L_SetPaintGamma((_BITMAPHANDLE*)pBitmap, uValue);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0001D3D4 File Offset: 0x0001C7D4
		public unsafe static int L_SetPaintIntensity(void* pBitmap, int nValue)
		{
			return <Module>.L_SetPaintIntensity((_BITMAPHANDLE*)pBitmap, nValue);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0001D3E8 File Offset: 0x0001C7E8
		public unsafe static int L_SetPlaybackIndex(void* hPlayback, int nIndex)
		{
			return <Module>.L_SetPlaybackIndex((HPLAYBACK__*)hPlayback, nIndex);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0001D3FC File Offset: 0x0001C7FC
		public unsafe static int L_UnderlayBitmap(void* pBitmapDst, void* pUnderlay, uint uFlags)
		{
			return <Module>.L_UnderlayBitmap((_BITMAPHANDLE*)pBitmapDst, (_BITMAPHANDLE*)pUnderlay, uFlags);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0001D414 File Offset: 0x0001C814
		public unsafe static int L_ValidatePlaybackLines(void* hPlayback, int nRow, int nLines)
		{
			return <Module>.L_ValidatePlaybackLines((HPLAYBACK__*)hPlayback, nRow, nLines);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0001D42C File Offset: 0x0001C82C
		public unsafe static int L_WindowLevel(void* pBitmap, int nLowBit, int nHighBit, void* pLUT, uint ulLUTLength, uint uFlags)
		{
			return <Module>.L_WindowLevel((_BITMAPHANDLE*)pBitmap, nLowBit, nHighBit, (tagRGBQUAD*)pLUT, ulLUTLength, uFlags);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0001D448 File Offset: 0x0001C848
		public unsafe static int L_WindowLevelExt(void* pBitmap, int nLowBit, int nHighBit, void* pLUT, uint ulLUTLength, uint uFlags)
		{
			return <Module>.L_WindowLevelExt((_BITMAPHANDLE*)pBitmap, nLowBit, nHighBit, (tagL_RGBQUAD16*)pLUT, ulLUTLength, uFlags);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0001D464 File Offset: 0x0001C864
		public unsafe static int L_WindowLevelFillLUT(void* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
		{
			return <Module>.L_WindowLevelFillLUT((tagRGBQUAD*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0001D48C File Offset: 0x0001C88C
		public unsafe static int L_WindowLevelFillLUT2(void* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
		{
			return <Module>.L_WindowLevelFillLUT2((tagRGBQUAD*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0001D4B4 File Offset: 0x0001C8B4
		public unsafe static int L_WindowLevelFillLUTExt(void* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
		{
			return <Module>.L_WindowLevelFillLUTExt((tagL_RGBQUAD16*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0001D4DC File Offset: 0x0001C8DC
		public unsafe static int L_GetBitmapClipSegments(void* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
		{
			return <Module>.L_GetBitmapClipSegments((_BITMAPHANDLE*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0001D4F4 File Offset: 0x0001C8F4
		public unsafe static int L_GetBitmapClipSegmentsMax(void* pBitmap, uint* puMaxSegments)
		{
			return <Module>.L_GetBitmapClipSegmentsMax((_BITMAPHANDLE*)pBitmap, puMaxSegments);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0001D508 File Offset: 0x0001C908
		public unsafe static void* L_PrintBitmap(void* hDC, void* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
		{
			return <Module>.L_PrintBitmap((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0001D524 File Offset: 0x0001C924
		public unsafe static void* L_PrintBitmapFast(void* hDC, void* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
		{
			return <Module>.L_PrintBitmapFast((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0001D540 File Offset: 0x0001C940
		public unsafe static int L_ScreenCaptureBitmap(void* hDC, void* pBitmap, uint uStructSize, void* pRect)
		{
			return <Module>.L_ScreenCaptureBitmap((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, uStructSize, (tagRECT*)pRect);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0001D558 File Offset: 0x0001C958
		public unsafe static int L_BitmapHasRgn(void* pBitmap)
		{
			return <Module>.L_BitmapHasRgn((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0001D56C File Offset: 0x0001C96C
		public unsafe static int L_CreateMaskFromBitmapRgn(void* pBitmap, void* pMask, uint uStructSize)
		{
			return <Module>.L_CreateMaskFromBitmapRgn((_BITMAPHANDLE*)pBitmap, (_BITMAPHANDLE*)pMask, uStructSize);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0001D584 File Offset: 0x0001C984
		public unsafe static int L_CurveToBezier(void* pCurve, int* pOutPointCount, void* OutPoint)
		{
			return <Module>.L_CurveToBezier((_CURVE*)pCurve, pOutPointCount, (tagPOINT*)OutPoint);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0001D59C File Offset: 0x0001C99C
		public unsafe static int L_FrameBitmapRgn(void* hDC, void* pBitmap, void* pXForm, uint uType)
		{
			return <Module>.L_FrameBitmapRgn((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, uType);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0001D5B4 File Offset: 0x0001C9B4
		public unsafe static int L_ColorBitmapRgn(void* hDC, void* pBitmap, void* pXForm, uint crRgnColor)
		{
			return <Module>.L_ColorBitmapRgn((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, crRgnColor);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0001D5CC File Offset: 0x0001C9CC
		public unsafe static int L_FreeBitmapRgn(void* pBitmap)
		{
			return <Module>.L_FreeBitmapRgn((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0001D5E0 File Offset: 0x0001C9E0
		public unsafe static int L_GetBitmapRgnArea(void* pBitmap, ulong* puArea)
		{
			return <Module>.L_GetBitmapRgnArea((_BITMAPHANDLE*)pBitmap, puArea);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0001D5F4 File Offset: 0x0001C9F4
		public unsafe static int L_GetBitmapRgnBounds(void* pBitmap, void* pXForm, void* pRect)
		{
			return <Module>.L_GetBitmapRgnBounds((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagRECT*)pRect);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0001D60C File Offset: 0x0001CA0C
		public unsafe static int L_GetBitmapRgnHandle(void* pBitmap, void* pXForm, void** phRgn)
		{
			return <Module>.L_GetBitmapRgnHandle((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (HRGN__**)phRgn);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0001D624 File Offset: 0x0001CA24
		public unsafe static int L_IsPtInBitmapRgn(void* pBitmap, int nRow, int nCol)
		{
			return <Module>.L_IsPtInBitmapRgn((_BITMAPHANDLE*)pBitmap, nRow, nCol);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0001D63C File Offset: 0x0001CA3C
		public unsafe static int L_OffsetBitmapRgn(void* pBitmap, int nRowOffset, int nColOffset)
		{
			return <Module>.L_OffsetBitmapRgn((_BITMAPHANDLE*)pBitmap, nRowOffset, nColOffset);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0001D654 File Offset: 0x0001CA54
		public unsafe static int L_PaintRgnDC(void* hDC, void* pBitmap, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3)
		{
			return <Module>.L_PaintRgnDC((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0001D670 File Offset: 0x0001CA70
		public unsafe static int L_PaintRgnDCBuffer(void* hDC, void* pBitmap, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
		{
			return <Module>.L_PaintRgnDCBuffer((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3, pBuffer, nRow, nCount);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0001D694 File Offset: 0x0001CA94
		public unsafe static int L_SetBitmapRgnColor(void* pBitmap, uint crColor, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnColor((_BITMAPHANDLE*)pBitmap, crColor, uCombineMode);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0001D6AC File Offset: 0x0001CAAC
		public unsafe static int L_SetBitmapRgnColorHSVRange(void* pBitmap, void* hsvLower, void* hsvUpper, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnColorHSVRange((_BITMAPHANDLE*)pBitmap, *(_HSVREF*)hsvLower, *(_HSVREF*)hsvUpper, uCombineMode);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0001D6CC File Offset: 0x0001CACC
		public unsafe static int L_SetBitmapRgnColorRGBRange(void* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnColorRGBRange((_BITMAPHANDLE*)pBitmap, crLower, crUpper, uCombineMode);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0001D6E4 File Offset: 0x0001CAE4
		public unsafe static int L_SetBitmapRgnMagicWand(void* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnMagicWand((_BITMAPHANDLE*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0001D700 File Offset: 0x0001CB00
		public unsafe static int L_SetBitmapRgnEllipse(void* pBitmap, void* pXForm, void* pRect, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnEllipse((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagRECT*)pRect, uCombineMode);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0001D718 File Offset: 0x0001CB18
		public unsafe static int L_SetBitmapRgnFromMask(void* pBitmap, void* pXForm, void* pMask, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnFromMask((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (_BITMAPHANDLE*)pMask, uCombineMode);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0001D730 File Offset: 0x0001CB30
		public unsafe static int L_SetBitmapRgnHandle(void* pBitmap, void* pXForm, void* hRgn, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnHandle((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (HRGN__*)hRgn, uCombineMode);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0001D748 File Offset: 0x0001CB48
		public unsafe static int L_SetBitmapRgnPolygon(void* pBitmap, void* pXForm, void* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnPolygon((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagPOINT*)pPoints, uPoints, uFillMode, uCombineMode);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0001D764 File Offset: 0x0001CB64
		public unsafe static int L_SetBitmapRgnRect(void* pBitmap, void* pXForm, void* pRect, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnRect((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagRECT*)pRect, uCombineMode);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0001D77C File Offset: 0x0001CB7C
		public unsafe static int L_SetBitmapRgnRoundRect(void* pBitmap, void* pXForm, void* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnRoundRect((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagRECT*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0001D798 File Offset: 0x0001CB98
		public unsafe static int L_SetBitmapRgnCurve(void* pBitmap, void* pXForm, void* pCurve, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnCurve((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (_CURVE*)pCurve, uCombineMode);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0001D7B0 File Offset: 0x0001CBB0
		public unsafe static int L_GetBitmapRgnData(void* pBitmap, void* pXForm, int nDataSize, void* pData)
		{
			return <Module>.L_GetBitmapRgnData((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, nDataSize, pData);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0001D7C8 File Offset: 0x0001CBC8
		public unsafe static int L_SetBitmapRgnData(void* pBitmap, void* pXForm, int nDataSize, void* pData, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnData((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, nDataSize, pData, uCombineMode);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0001D7E0 File Offset: 0x0001CBE0
		public unsafe static int L_SetBitmapRgnClip(void* pBitmap, int bClip)
		{
			return <Module>.L_SetBitmapRgnClip((_BITMAPHANDLE*)pBitmap, bClip);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0001D7F4 File Offset: 0x0001CBF4
		public unsafe static int L_GetBitmapRgnClip(void* pBitmap, int* pbClip)
		{
			return <Module>.L_GetBitmapRgnClip((_BITMAPHANDLE*)pBitmap, pbClip);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0001D808 File Offset: 0x0001CC08
		public unsafe static int L_GetBitmapRgnBoundsClip(void* pBitmap, void* pXForm, void* pRect)
		{
			return <Module>.L_GetBitmapRgnBoundsClip((_BITMAPHANDLE*)pBitmap, (_RGNXFORM*)pXForm, (tagRECT*)pRect);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0001D820 File Offset: 0x0001CC20
		public unsafe static int L_ConvertFromWMF(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight)
		{
			return <Module>.L_ConvertFromWMF((_BITMAPHANDLE*)pBitmap, uStructSize, (HMETAFILE__*)hWmf, uWidth, uHeight);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0001D838 File Offset: 0x0001CC38
		public unsafe static int L_ConvertFromWMF2(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight, uint clrBackground)
		{
			return <Module>.L_ConvertFromWMF2((_BITMAPHANDLE*)pBitmap, uStructSize, (HMETAFILE__*)hWmf, uWidth, uHeight, clrBackground);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0001D854 File Offset: 0x0001CC54
		public unsafe static int L_ChangeFromWMF(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight)
		{
			return <Module>.L_ChangeFromWMF((_BITMAPHANDLE*)pBitmap, uStructSize, (HMETAFILE__*)hWmf, uWidth, uHeight);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0001D86C File Offset: 0x0001CC6C
		public unsafe static int L_ChangeFromWMF2(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight, uint clrBackground)
		{
			return <Module>.L_ChangeFromWMF2((_BITMAPHANDLE*)pBitmap, uStructSize, (HMETAFILE__*)hWmf, uWidth, uHeight, clrBackground);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0001D888 File Offset: 0x0001CC88
		public unsafe static void* L_ConvertToWMF(void* pBitmap)
		{
			return <Module>.L_ConvertToWMF((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0001D89C File Offset: 0x0001CC9C
		public unsafe static void* L_ChangeToWMF(void* pBitmap)
		{
			return <Module>.L_ChangeToWMF((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0001D8B0 File Offset: 0x0001CCB0
		public unsafe static int L_ConvertFromEMF(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight)
		{
			return <Module>.L_ConvertFromEMF((_BITMAPHANDLE*)pBitmap, uStructSize, (HENHMETAFILE__*)hWmf, uWidth, uHeight);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001D8C8 File Offset: 0x0001CCC8
		public unsafe static int L_ConvertFromEMF2(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight, uint clrBackground)
		{
			return <Module>.L_ConvertFromEMF2((_BITMAPHANDLE*)pBitmap, uStructSize, (HENHMETAFILE__*)hWmf, uWidth, uHeight, clrBackground);
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0001D8E4 File Offset: 0x0001CCE4
		public unsafe static int L_ChangeFromEMF(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight)
		{
			return <Module>.L_ChangeFromEMF((_BITMAPHANDLE*)pBitmap, uStructSize, (HENHMETAFILE__*)hWmf, uWidth, uHeight);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0001D8FC File Offset: 0x0001CCFC
		public unsafe static int L_ChangeFromEMF2(void* pBitmap, uint uStructSize, void* hWmf, uint uWidth, uint uHeight, uint clrBackground)
		{
			return <Module>.L_ChangeFromEMF2((_BITMAPHANDLE*)pBitmap, uStructSize, (HENHMETAFILE__*)hWmf, uWidth, uHeight, clrBackground);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0001D918 File Offset: 0x0001CD18
		public unsafe static void* L_ConvertToEMF(void* pBitmap)
		{
			return <Module>.L_ConvertToEMF((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0001D92C File Offset: 0x0001CD2C
		public unsafe static void* L_ChangeToEMF(void* pBitmap)
		{
			return <Module>.L_ChangeToEMF((_BITMAPHANDLE*)pBitmap);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0001D940 File Offset: 0x0001CD40
		public unsafe static int L_PaintDCOverlay(void* hDC, void* pBitmap, int nIndex, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3)
		{
			return <Module>.L_PaintDCOverlay((HDC__*)hDC, (_BITMAPHANDLE*)pBitmap, nIndex, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0001D960 File Offset: 0x0001CD60
		public unsafe static int L_SetBitmapRgnBorder(void* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
		{
			return <Module>.L_SetBitmapRgnBorder((_BITMAPHANDLE*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0001D97C File Offset: 0x0001CD7C
		public unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, void* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
		{
			return <Module>.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (tagRECT*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0001D998 File Offset: 0x0001CD98
		public unsafe static int L_PaintDCCMYKArray(void* hDC, void** ppBitmapArray, uint uBitmapArrayCount, void* pSrc, void* pClipSrc, void* pDst, void* pClipDst, uint uROP3, void* hClrHandle)
		{
			return <Module>.L_PaintDCCMYKArray((HDC__*)hDC, (_BITMAPHANDLE**)ppBitmapArray, uBitmapArrayCount, (tagRECT*)pSrc, (tagRECT*)pClipSrc, (tagRECT*)pDst, (tagRECT*)pClipDst, uROP3, hClrHandle);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0001D9B8 File Offset: 0x0001CDB8
		public unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
		{
			return <Module>.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0001D9CC File Offset: 0x0001CDCC
		public unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
		{
			return <Module>.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0001D9E0 File Offset: 0x0001CDE0
		public unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
		{
			return <Module>.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0001D9F4 File Offset: 0x0001CDF4
		public unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, void* hDC, int cx, int cy)
		{
			return <Module>.L_DoubleBufferBegin(hDoubleBufferHandle, (HDC__*)hDC, cx, cy);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0001DA0C File Offset: 0x0001CE0C
		public unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, void* hDC)
		{
			return <Module>.L_DoubleBufferEnd(hDoubleBufferHandle, (HDC__*)hDC);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0001DA20 File Offset: 0x0001CE20
		public unsafe static int L_StartMagGlass(void* hWnd, void* pBitmap, void* prcDst, void* pMagGlassOptions, void* pfnCallback, void* pUserData)
		{
			return <Module>.L_StartMagGlass((HWND__*)hWnd, (_BITMAPHANDLE*)pBitmap, (tagRECT*)prcDst, (_MAGGLASSOPTIONS*)pMagGlassOptions, pfnCallback, pUserData);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0001DA3C File Offset: 0x0001CE3C
		public unsafe static int L_StopMagGlass(void* hWnd)
		{
			return <Module>.L_StopMagGlass((HWND__*)hWnd);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0001DA50 File Offset: 0x0001CE50
		public unsafe static int L_UpdateMagGlassRect(void* hWnd, void* prcDst)
		{
			return <Module>.L_UpdateMagGlassRect((HWND__*)hWnd, (tagRECT*)prcDst);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0001DA64 File Offset: 0x0001CE64
		public unsafe static int L_UpdateMagGlassPaintFlags(void* hWnd, uint uPaintFlags)
		{
			return <Module>.L_UpdateMagGlassPaintFlags((HWND__*)hWnd, uPaintFlags);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0001DA78 File Offset: 0x0001CE78
		public unsafe static int L_UpdateMagGlass(void* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
		{
			return <Module>.L_UpdateMagGlass((HWND__*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x0001DA94 File Offset: 0x0001CE94
		public unsafe static int L_UpdateMagGlassBitmap(void* hWnd, void* pBitmap, int bUpdateBitmap)
		{
			return <Module>.L_UpdateMagGlassBitmap((HWND__*)hWnd, (_BITMAPHANDLE*)pBitmap, bUpdateBitmap);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x0001DAAC File Offset: 0x0001CEAC
		public unsafe static int L_WindowHasMagGlass(void* hWnd)
		{
			return <Module>.L_WindowHasMagGlass((HWND__*)hWnd);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0001DAC0 File Offset: 0x0001CEC0
		public unsafe static int L_SetMagGlassOwnerDrawCallback(void* hWnd, void* pfnCallback, void* pUserData)
		{
			return <Module>.L_SetMagGlassOwnerDrawCallback((HWND__*)hWnd, pfnCallback, pUserData);
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0001DAD8 File Offset: 0x0001CED8
		public unsafe static int L_SetMagGlassPaintOptions(void* hWnd, void* pMagGlassPaintOptions)
		{
			return <Module>.L_SetMagGlassPaintOptions((HWND__*)hWnd, (_MAGGLASSPAINTOPTIONS*)pMagGlassPaintOptions);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0001DAEC File Offset: 0x0001CEEC
		public unsafe static int L_ShowMagGlass(void* hWnd, int bShowMagGlass)
		{
			return <Module>.L_ShowMagGlass((HWND__*)hWnd, bShowMagGlass);
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0001DB00 File Offset: 0x0001CF00
		public unsafe static int L_SetMagGlassPos(void* hWnd, int xPos, int yPos)
		{
			return <Module>.L_SetMagGlassPos((HWND__*)hWnd, xPos, yPos);
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0001DB18 File Offset: 0x0001CF18
		public unsafe static int L_UpdateMagGlassShape(void* hWnd, uint uMagGlassShape, void* hMagGlassRgn)
		{
			return <Module>.L_UpdateMagGlassShape((HWND__*)hWnd, uMagGlassShape, (HRGN__*)hMagGlassRgn);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0001DB30 File Offset: 0x0001CF30
		public unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
		{
			return <Module>.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0001DB48 File Offset: 0x0001CF48
		public unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
		{
			return <Module>.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
		}
	}
}
