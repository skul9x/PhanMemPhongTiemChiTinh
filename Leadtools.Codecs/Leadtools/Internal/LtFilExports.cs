using System;

namespace Leadtools.Internal
{
	// Token: 0x0200028B RID: 651
	internal abstract class LtFilExports
	{
		// Token: 0x06000A4D RID: 2637 RVA: 0x00026128 File Offset: 0x00025528
		public unsafe static int L_GetLoadInfo(L_HFILE__* fd, _LOADINFO* pLoadInfo)
		{
			return <Module>.L_GetLoadInfo(fd, pLoadInfo);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002613C File Offset: 0x0002553C
		public unsafe static void L_StartRedirectMemory(_MEMFILE* pMemFile, byte* pBuffer, ulong dwBufferSize)
		{
			<Module>.L_StartRedirectMemory(pMemFile, pBuffer, dwBufferSize);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00026154 File Offset: 0x00025554
		public unsafe static void L_StopRedirectMemory(_MEMFILE* pMemFile, void** pHandle, ulong* pBufferSize, int nRet)
		{
			<Module>.L_StopRedirectMemory(pMemFile, pHandle, pBufferSize, nRet);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0002616C File Offset: 0x0002556C
		public unsafe static void L_StartSaveRedirectMemory(_MEMFILE* pMemFile, void** phHandle, ulong* pSize)
		{
			<Module>.L_StartSaveRedirectMemory(pMemFile, phHandle, pSize);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00026184 File Offset: 0x00025584
		public unsafe static void L_StartRedirectOffset(_OFFSETFILE* pOffsetFile, L_HFILE__* fd, long lOffsetBegin, long lSize)
		{
			<Module>.L_StartRedirectOffset(pOffsetFile, fd, lOffsetBegin, lSize);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002619C File Offset: 0x0002559C
		public unsafe static void L_StopRedirectOffset(_OFFSETFILE* pOffsetFile, long* pnSizeWritten)
		{
			<Module>.L_StopRedirectOffset(pOffsetFile, pnSizeWritten);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x000261B0 File Offset: 0x000255B0
		public unsafe static int L_MakeThumbnail(_BITMAPHANDLE* pBitmap, uint uStructSize, int nThumbWidth, int nThumbHeight, int nBits, uint uCRFlags, int bMaintainAspect, int bForceSize, uint crBackColor, int bResample)
		{
			return <Module>.L_MakeThumbnail(pBitmap, uStructSize, nThumbWidth, nThumbHeight, nBits, uCRFlags, bMaintainAspect, bForceSize, crBackColor, bResample);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x000261D4 File Offset: 0x000255D4
		public unsafe static void L_SetTIFOptions(_FILETIFOPTIONS* pTIFOptions)
		{
			<Module>.L_SetTIFOptions(pTIFOptions);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x000261E8 File Offset: 0x000255E8
		public unsafe static int L_CompressBuffer(byte* pBuffer)
		{
			return <Module>.L_CompressBuffer(pBuffer);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000261FC File Offset: 0x000255FC
		public unsafe static int L_DeletePage(char* pszFile, int nPage, uint uFlags, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_DeletePage(pszFile, nPage, uFlags, pSaveOptions);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00026214 File Offset: 0x00025614
		public static int L_EndCompressBuffer()
		{
			return <Module>.L_EndCompressBuffer();
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00026228 File Offset: 0x00025628
		public unsafe static int L_ReadLoadResolutions(char* pszFile, _DIMENSION* pDimensions, int* pDimensionCount, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadLoadResolutions(pszFile, pDimensions, pDimensionCount, pLoadOptions);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00026240 File Offset: 0x00025640
		public unsafe static int L_FeedLoad(void* hLoad, byte* pBuffer, ulong dwBufferSize)
		{
			return <Module>.L_FeedLoad(hLoad, pBuffer, dwBufferSize);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00026258 File Offset: 0x00025658
		public unsafe static int L_FileConvert(char* pszFileSrc, char* pszFileDst, int nType, int nWidth, int nHeight, int nBitsPerPixel, int nQFactor, _LOADFILEOPTION* pLoadOptions, _SAVEFILEOPTION* pSaveOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_FileConvert(pszFileSrc, pszFileDst, nType, nWidth, nHeight, nBitsPerPixel, nQFactor, pLoadOptions, pSaveOptions, pFileInfo);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0002627C File Offset: 0x0002567C
		public unsafe static int L_FileInfo(char* pszFile, _FILEINFO* pFileInfo, uint uStructSize, uint uFlags, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_FileInfo(pszFile, pFileInfo, uStructSize, uFlags, pLoadOptions);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00026294 File Offset: 0x00025694
		public unsafe static int L_FileInfoMemory(byte* pBuffer, _FILEINFO* pFileInfo, uint uStructSize, long nBufferSize, uint uFlags, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_FileInfoMemory(pBuffer, pFileInfo, uStructSize, nBufferSize, uFlags, pLoadOptions);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000262B0 File Offset: 0x000256B0
		public unsafe static int L_GetComment(uint uType, byte* pComment, uint uLength)
		{
			return <Module>.L_GetComment(uType, pComment, uLength);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x000262C8 File Offset: 0x000256C8
		public unsafe static int L_GetLoadResolution(int nFormat, uint* pWidth, uint* pHeight, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_GetLoadResolution(nFormat, pWidth, pHeight, pLoadOptions);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x000262E0 File Offset: 0x000256E0
		public unsafe static int L_GetFileCommentSize(char* pszFile, uint uType, uint* uLength, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_GetFileCommentSize(pszFile, uType, uLength, pLoadOptions);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000262F8 File Offset: 0x000256F8
		public unsafe static int L_GetTag(ushort uTag, ushort* pType, uint* pCount, void* pData)
		{
			return <Module>.L_GetTag(uTag, pType, pCount, pData);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00026310 File Offset: 0x00025710
		public unsafe static int L_LoadBitmap(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadBitmap(pszFile, pBitmap, uStructSize, nBitsPerPixel, nOrder, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0002632C File Offset: 0x0002572C
		public unsafe static int L_LoadBitmapList(char* lpszFile, HBITMAPLIST__** phList, int nBitsTo, int nColorOrder, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadBitmapList(lpszFile, phList, nBitsTo, nColorOrder, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00026348 File Offset: 0x00025748
		public unsafe static int L_LoadBitmapMemory(byte* pBuffer, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, long nBufferSize, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadBitmapMemory(pBuffer, pBitmap, uStructSize, nBitsPerPixel, nOrder, nBufferSize, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00026368 File Offset: 0x00025768
		public unsafe static int L_LoadFile(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, uint uFlags, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadFile(pszFile, pBitmap, uStructSize, nBitsPerPixel, nOrder, uFlags, pfnCallback, pUserData, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002638C File Offset: 0x0002578C
		public unsafe static int L_LoadFileTile(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, int nBitsPerPixel, int nOrder, uint uFlags, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadFileTile(pszFile, pBitmap, uStructSize, nCol, nRow, uWidth, uHeight, nBitsPerPixel, nOrder, uFlags, pfnCallback, pUserData, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000263B8 File Offset: 0x000257B8
		public unsafe static int L_LoadMemoryTile(byte* pBuffer, _BITMAPHANDLE* pBitmap, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, int nBitsPerPixel, int nOrder, uint uFlags, method pfnCallback, void* pUserData, long nBufferSize, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadMemoryTile(pBuffer, pBitmap, uStructSize, nCol, nRow, uWidth, uHeight, nBitsPerPixel, nOrder, uFlags, pfnCallback, pUserData, nBufferSize, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x000263E4 File Offset: 0x000257E4
		public unsafe static int L_LoadFileOffset(L_HFILE__* fd, long nOffsetBegin, long nBytesToLoad, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, uint uFlags, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadFileOffset(fd, nOffsetBegin, nBytesToLoad, pBitmap, uStructSize, nBitsPerPixel, nOrder, uFlags, pfnCallback, pUserData, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0002640C File Offset: 0x0002580C
		public unsafe static int L_LoadMemory(byte* pBuffer, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, uint uFlags, method pfnCallback, void* pUserData, long nBufferSize, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadMemory(pBuffer, pBitmap, uStructSize, nBitsPerPixel, nOrder, uFlags, pfnCallback, pUserData, nBufferSize, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00026430 File Offset: 0x00025830
		public unsafe static int L_ReadFileComment(char* pszFile, uint uType, byte* pComment, uint uLength, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileComment(pszFile, uType, pComment, uLength, pLoadOptions);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00026448 File Offset: 0x00025848
		public unsafe static int L_ReadFileCommentExt(char* pszFile, uint uType, _FILECOMMENTS* pComments, byte* pBuffer, uint* uLength, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileCommentExt(pszFile, uType, pComments, pBuffer, uLength, pLoadOptions);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00026464 File Offset: 0x00025864
		public unsafe static int L_ReadFileCommentMemory(byte* pBuffer, uint uType, byte* pComment, uint uLength, long nBufferSize, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileCommentMemory(pBuffer, uType, pComment, uLength, nBufferSize, pLoadOptions);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00026480 File Offset: 0x00025880
		public unsafe static int L_ReadFileTag(char* pFile, ushort uTag, ushort* pType, uint* pCount, void* pData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileTag(pFile, uTag, pType, pCount, pData, pLoadOptions);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0002649C File Offset: 0x0002589C
		public unsafe static int L_ReadFileTagMemory(byte* pBuffer, ushort uTag, ushort* pType, uint* pCount, void* pData, long nBufferSize, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileTagMemory(pBuffer, uTag, pType, pCount, pData, nBufferSize, pLoadOptions);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000264B8 File Offset: 0x000258B8
		public unsafe static int L_ReadFileStamp(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileStamp(pszFile, pBitmap, uStructSize, pLoadOptions);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000264D0 File Offset: 0x000258D0
		public unsafe static int L_SaveBitmap(char* pszFile, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveBitmap(pszFile, pBitmap, nFormat, nBitsPerPixel, nQFactor, pSaveOptions);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x000264EC File Offset: 0x000258EC
		public unsafe static int L_SaveBitmapBuffer(byte* pBuffer, ulong uInitialBufferSize, ulong* puFinalFileSize, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, method pfnSaveBufferCB, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveBitmapBuffer(pBuffer, uInitialBufferSize, puFinalFileSize, pBitmap, nFormat, nBitsPerPixel, nQFactor, pfnSaveBufferCB, pUserData, pSaveOptions);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00026510 File Offset: 0x00025910
		public unsafe static int L_SaveBitmapList(char* lpszFile, HBITMAPLIST__* hList, int nFormat, int nBits, int nQFactor, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveBitmapList(lpszFile, hList, nFormat, nBits, nQFactor, pSaveOptions);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0002652C File Offset: 0x0002592C
		public unsafe static int L_SaveBitmapMemory(void** phHandle, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, ulong* puSize, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveBitmapMemory(phHandle, pBitmap, nFormat, nBitsPerPixel, nQFactor, puSize, pSaveOptions);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00026548 File Offset: 0x00025948
		public unsafe static int L_SaveFile(char* pszFile, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, uint uFlags, method pfnCallback, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveFile(pszFile, pBitmap, nFormat, nBitsPerPixel, nQFactor, uFlags, pfnCallback, pUserData, pSaveOptions);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00026568 File Offset: 0x00025968
		public unsafe static int L_SaveFileBuffer(byte* pBuffer, ulong uInitialBufferSize, ulong* puFinalFileSize, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, uint uFlags, method pfnFileSaveCB, method pfnSaveBufferCB, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveFileBuffer(pBuffer, uInitialBufferSize, puFinalFileSize, pBitmap, nFormat, nBitsPerPixel, nQFactor, uFlags, pfnFileSaveCB, pfnSaveBufferCB, pUserData, pSaveOptions);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00026590 File Offset: 0x00025990
		public unsafe static int L_SaveFileMemory(void** hHandle, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, uint uFlags, method pFunction, void* lpUserData, ulong* uSize, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveFileMemory(hHandle, pBitmap, nFormat, nBitsPerPixel, nQFactor, uFlags, pFunction, lpUserData, uSize, pSaveOptions);
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000265B4 File Offset: 0x000259B4
		public unsafe static int L_SaveFileTile(char* pszFile, _BITMAPHANDLE* pBitmap, int nCol, int nRow, method pfnCallback, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveFileTile(pszFile, pBitmap, nCol, nRow, pfnCallback, pUserData, pSaveOptions);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x000265D0 File Offset: 0x000259D0
		public unsafe static int L_SaveFileOffset(L_HFILE__* fd, long nOffsetBegin, long* nSizeWritten, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, uint uFlags, method pfnCallback, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveFileOffset(fd, nOffsetBegin, nSizeWritten, pBitmap, nFormat, nBitsPerPixel, nQFactor, uFlags, pfnCallback, pUserData, pSaveOptions);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000265F4 File Offset: 0x000259F4
		public unsafe static int L_SetComment(uint uType, byte* pComment, uint uLength)
		{
			return <Module>.L_SetComment(uType, pComment, uLength);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0002660C File Offset: 0x00025A0C
		public unsafe static method L_SetLoadInfoCallback(method pfnCallback, void* pUserData)
		{
			return <Module>.L_SetLoadInfoCallback(pfnCallback, pUserData);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00026620 File Offset: 0x00025A20
		public unsafe static void* L_GetLoadInfoCallbackData()
		{
			return <Module>.L_GetLoadInfoCallbackData();
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00026634 File Offset: 0x00025A34
		public static int L_SetLoadResolution(int nFormat, uint nWidth, uint nHeight)
		{
			return <Module>.L_SetLoadResolution(nFormat, nWidth, nHeight);
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0002664C File Offset: 0x00025A4C
		public unsafe static int L_SetTag(ushort uTag, ushort uType, uint uCount, void* pData)
		{
			return <Module>.L_SetTag(uTag, uType, uCount, pData);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00026664 File Offset: 0x00025A64
		public unsafe static int L_StartCompressBuffer(_BITMAPHANDLE* pBitmap, method pfnCallback, ulong uInputBytes, ulong uOutputBytes, byte* pOutputBuffer, int nOutputType, int nQFactor, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_StartCompressBuffer(pBitmap, pfnCallback, uInputBytes, uOutputBytes, pOutputBuffer, nOutputType, nQFactor, pUserData, pSaveOptions);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00026684 File Offset: 0x00025A84
		public unsafe static int L_StartFeedLoad(_BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, uint uFlags, method pfnCallback, void* pUserData, void** phLoad, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_StartFeedLoad(pBitmap, uStructSize, nBitsPerPixel, nOrder, uFlags, pfnCallback, pUserData, phLoad, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000266A8 File Offset: 0x00025AA8
		public unsafe static int L_StopFeedLoad(void* hLoad)
		{
			return <Module>.L_StopFeedLoad(hLoad);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x000266BC File Offset: 0x00025ABC
		public unsafe static int L_WriteFileCommentExt(char* pszFile, uint uType, _FILECOMMENTS* pComments, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_WriteFileCommentExt(pszFile, uType, pComments, pSaveOptions);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000266D4 File Offset: 0x00025AD4
		public unsafe static int L_WriteFileStamp(char* pszFile, _BITMAPHANDLE* pBitmap, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_WriteFileStamp(pszFile, pBitmap, pSaveOptions);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000266EC File Offset: 0x00025AEC
		public unsafe static int L_SetSaveResolution(uint uCount, _DIMENSION* pResolutions)
		{
			return <Module>.L_SetSaveResolution(uCount, pResolutions);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00026700 File Offset: 0x00025B00
		public unsafe static int L_GetSaveResolution(uint* puCount, _DIMENSION* pResolutions)
		{
			return <Module>.L_GetSaveResolution(puCount, pResolutions);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00026714 File Offset: 0x00025B14
		public unsafe static int L_GetDefaultLoadFileOption(_LOADFILEOPTION* pLoadOptions, uint uStructSize)
		{
			return <Module>.L_GetDefaultLoadFileOption(pLoadOptions, uStructSize);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00026728 File Offset: 0x00025B28
		public unsafe static int L_GetDefaultSaveFileOption(_SAVEFILEOPTION* pSaveOptions, uint uStructSize)
		{
			return <Module>.L_GetDefaultSaveFileOption(pSaveOptions, uStructSize);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0002673C File Offset: 0x00025B3C
		public unsafe static int L_WriteFileTag(char* pszFile, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_WriteFileTag(pszFile, pSaveOptions);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00026750 File Offset: 0x00025B50
		public unsafe static int L_WriteFileComment(char* pszFile, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_WriteFileComment(pszFile, pSaveOptions);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00026764 File Offset: 0x00025B64
		public unsafe static int L_CreateThumbnailFromFile(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, _THUMBOPTIONS* pThumbOptions, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_CreateThumbnailFromFile(pszFile, pBitmap, uStructSize, pThumbOptions, pfnCallback, pUserData, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00026784 File Offset: 0x00025B84
		public unsafe static int L_GetJ2KOptions(_FILEJ2KOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetJ2KOptions(pOptions, uStructSize);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00026798 File Offset: 0x00025B98
		public unsafe static int L_GetDefaultJ2KOptions(_FILEJ2KOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetDefaultJ2KOptions(pOptions, uStructSize);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x000267AC File Offset: 0x00025BAC
		public unsafe static int L_SetJ2KOptions(_FILEJ2KOPTIONS* pOptions)
		{
			return <Module>.L_SetJ2KOptions(pOptions);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000267C0 File Offset: 0x00025BC0
		public unsafe static int L_MarkerCallbackProxy(method pfnCallback, uint uMarker, uint uMarkerSize, byte* pMarkerData, void* pLEADUserData)
		{
			return <Module>.L_MarkerCallbackProxy(pfnCallback, uMarker, uMarkerSize, pMarkerData, pLEADUserData);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000267D8 File Offset: 0x00025BD8
		public unsafe static int L_TransformFile(char* pszFileSrc, char* pszFileDst, uint uTransform, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_TransformFile(pszFileSrc, pszFileDst, uTransform, pfnCallback, pUserData, pLoadOptions);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000267F4 File Offset: 0x00025BF4
		public unsafe static int L_ReadFileExtensions(char* pszFile, _EXTENSIONLIST** ppExtensionList, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileExtensions(pszFile, ppExtensionList, pLoadOptions);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0002680C File Offset: 0x00025C0C
		public unsafe static int L_FreeExtensions(_EXTENSIONLIST* pExtensionList)
		{
			return <Module>.L_FreeExtensions(pExtensionList);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00026820 File Offset: 0x00025C20
		public unsafe static int L_LoadExtensionStamp(_EXTENSIONLIST* pExtensionList, _BITMAPHANDLE* pBitmap, uint uStructSize)
		{
			return <Module>.L_LoadExtensionStamp(pExtensionList, pBitmap, uStructSize);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00026838 File Offset: 0x00025C38
		public unsafe static int L_GetExtensionAudio(_EXTENSIONLIST* pExtensionList, int nStream, byte** ppBuffer, ulong* puSize)
		{
			return <Module>.L_GetExtensionAudio(pExtensionList, nStream, ppBuffer, puSize);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00026850 File Offset: 0x00025C50
		public unsafe static int L_StartDecompressBuffer(void** phDecompress, _STARTDECOMPRESSDATA* pStartDecompressData)
		{
			return <Module>.L_StartDecompressBuffer(phDecompress, pStartDecompressData);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00026864 File Offset: 0x00025C64
		public unsafe static int L_StopDecompressBuffer(void* hDecompress)
		{
			return <Module>.L_StopDecompressBuffer(hDecompress);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00026878 File Offset: 0x00025C78
		public unsafe static int L_DecompressBuffer(void* hDecompress, _DECOMPRESSDATA* pDecompressData)
		{
			return <Module>.L_DecompressBuffer(hDecompress, pDecompressData);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0002688C File Offset: 0x00025C8C
		public static int L_EnableFastFileInfo(int bEnable)
		{
			return <Module>.L_EnableFastFileInfo(bEnable);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000268A0 File Offset: 0x00025CA0
		public unsafe static int L_IgnoreFilters(char* pszFilters)
		{
			return <Module>.L_IgnoreFilters(pszFilters);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000268B4 File Offset: 0x00025CB4
		public unsafe static int L_PreLoadFilters(int nFixedFilters, int nCachedFilters, char* pszFilters)
		{
			return <Module>.L_PreLoadFilters(nFixedFilters, nCachedFilters, pszFilters);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000268CC File Offset: 0x00025CCC
		public unsafe static long L_GetIgnoreFilters(char* pszFilters, ulong uSize)
		{
			return <Module>.L_GetIgnoreFilters(pszFilters, uSize);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000268E0 File Offset: 0x00025CE0
		public unsafe static long L_GetPreLoadFilters(char* pszFilters, ulong uSize, int* pnFixedFilters, int* pnCachedFilters)
		{
			return <Module>.L_GetPreLoadFilters(pszFilters, uSize, pnFixedFilters, pnCachedFilters);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000268F8 File Offset: 0x00025CF8
		public unsafe static int L_GetJBIG2Options(_FILEJBIG2OPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetJBIG2Options(pOptions, uStructSize);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0002690C File Offset: 0x00025D0C
		public unsafe static int L_SetJBIG2Options(_FILEJBIG2OPTIONS* pOptions)
		{
			return <Module>.L_SetJBIG2Options(pOptions);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00026920 File Offset: 0x00025D20
		public unsafe static int L_CreateMarkers(void** phMarkers)
		{
			return <Module>.L_CreateMarkers(phMarkers);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00026934 File Offset: 0x00025D34
		public unsafe static int L_LoadMarkers(char* pszFilename, void** phMarkers, uint uFlags)
		{
			return <Module>.L_LoadMarkers(pszFilename, phMarkers, uFlags);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0002694C File Offset: 0x00025D4C
		public unsafe static int L_FreeMarkers(void* hMarkers)
		{
			return <Module>.L_FreeMarkers(hMarkers);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00026960 File Offset: 0x00025D60
		public unsafe static int L_SetMarkers(void* hMarkers, uint uFlags)
		{
			return <Module>.L_SetMarkers(hMarkers, uFlags);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00026974 File Offset: 0x00025D74
		public unsafe static int L_GetMarkers(void** phMarkers, uint uFlags)
		{
			return <Module>.L_GetMarkers(phMarkers, uFlags);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00026988 File Offset: 0x00025D88
		public unsafe static int L_EnumMarkers(void* hMarkers, uint uFlags, method pfnCallback, void* pUserData)
		{
			return <Module>.L_EnumMarkers(hMarkers, uFlags, pfnCallback, pUserData);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000269A0 File Offset: 0x00025DA0
		public unsafe static int L_DeleteMarker(void* hMarkers, uint uMarker, int nCount)
		{
			return <Module>.L_DeleteMarker(hMarkers, uMarker, nCount);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000269B8 File Offset: 0x00025DB8
		public unsafe static int L_InsertMarker(void* hMarkers, uint uIndex, uint uMarker, uint uMarkerSize, byte* pMarkerData)
		{
			return <Module>.L_InsertMarker(hMarkers, uIndex, uMarker, uMarkerSize, pMarkerData);
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000269D0 File Offset: 0x00025DD0
		public unsafe static int L_CopyMarkers(void** phMarkersDst, void* hMarkersSrc)
		{
			return <Module>.L_CopyMarkers(phMarkersDst, hMarkersSrc);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x000269E4 File Offset: 0x00025DE4
		public unsafe static int L_GetMarkerCount(void* hMarkers, uint* puCount)
		{
			return <Module>.L_GetMarkerCount(hMarkers, puCount);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000269F8 File Offset: 0x00025DF8
		public unsafe static int L_GetMarker(void* hMarkers, uint uIndex, uint* puMarker, uint* puMarkerSize, byte* pMarkerData)
		{
			return <Module>.L_GetMarker(hMarkers, uIndex, puMarker, puMarkerSize, pMarkerData);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00026A10 File Offset: 0x00025E10
		public unsafe static int L_DeleteMarkerIndex(void* hMarkers, uint uIndex)
		{
			return <Module>.L_DeleteMarkerIndex(hMarkers, uIndex);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00026A24 File Offset: 0x00025E24
		public unsafe static int L_WriteFileMetaData(char* pFile, uint uFlags, _SAVEFILEOPTION* pSaveFileOption)
		{
			return <Module>.L_WriteFileMetaData(pFile, uFlags, pSaveFileOption);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00026A3C File Offset: 0x00025E3C
		public unsafe static int L_StartSaveData(void** ppStruct, char* pszFileName, int nCompression, int nPlanarConfig, int nOrder, uint uWidth, uint uHeight, int nBitsPerPixel, tagRGBQUAD* pPalette, uint uPaletteEntries, int XResolution, int YResolution, int bSaveMulti, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_StartSaveData(ppStruct, pszFileName, nCompression, nPlanarConfig, nOrder, uWidth, uHeight, nBitsPerPixel, pPalette, uPaletteEntries, XResolution, YResolution, bSaveMulti, pSaveOptions);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00026A68 File Offset: 0x00025E68
		public unsafe static int L_SaveData(void* pStruct, byte* pDataBuffer, ulong ulBytes)
		{
			return <Module>.L_SaveData(pStruct, pDataBuffer, ulBytes);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00026A80 File Offset: 0x00025E80
		public unsafe static int L_StopSaveData(void* pStruct)
		{
			return <Module>.L_StopSaveData(pStruct);
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00026A94 File Offset: 0x00025E94
		public unsafe static int L_SetOverlayCallback(method pfnCallback, void* pUserData, uint uFlags)
		{
			return <Module>.L_SetOverlayCallback(pfnCallback, pUserData, uFlags);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00026AAC File Offset: 0x00025EAC
		public unsafe static int L_GetOverlayCallback(method* ppfnCallback, void** ppUserData, uint* puFlags)
		{
			return <Module>.L_GetOverlayCallback(ppfnCallback, ppUserData, puFlags);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00026AC4 File Offset: 0x00025EC4
		public unsafe static int L_GetFilterListInfo(_FILTERINFO** ppFilterList, uint* pFilterCount)
		{
			return <Module>.L_GetFilterListInfo(ppFilterList, pFilterCount);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00026AD8 File Offset: 0x00025ED8
		public unsafe static int L_GetFilterInfo(char* pFilterName, _FILTERINFO* pFilterInfo, uint uStructSize)
		{
			return <Module>.L_GetFilterInfo(pFilterName, pFilterInfo, uStructSize);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00026AF0 File Offset: 0x00025EF0
		public unsafe static int L_FreeFilterInfo(_FILTERINFO* pFilterInfo, uint uFilterCount, uint uFlags)
		{
			return <Module>.L_FreeFilterInfo(pFilterInfo, uFilterCount, uFlags);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00026B08 File Offset: 0x00025F08
		public unsafe static int L_SetFilterInfo(_FILTERINFO* pFilterInfo, uint uFilterCount, uint uFlags)
		{
			return <Module>.L_SetFilterInfo(pFilterInfo, uFilterCount, uFlags);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00026B20 File Offset: 0x00025F20
		public unsafe static int L_GetTXTOptions(_FILETXTOPTIONS* pTxtOptions, uint uStructSize)
		{
			return <Module>.L_GetTXTOptions(pTxtOptions, uStructSize);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00026B34 File Offset: 0x00025F34
		public unsafe static int L_SetTXTOptions(_FILETXTOPTIONS* pTxtOptions)
		{
			return <Module>.L_SetTXTOptions(pTxtOptions);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00026B48 File Offset: 0x00025F48
		public unsafe static int L_GetXPSOptions(_FILEXPSOPTIONS* pXpsOptions, uint uStructSize)
		{
			return <Module>.L_GetXPSOptions(pXpsOptions, uStructSize);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00026B5C File Offset: 0x00025F5C
		public unsafe static int L_SetXPSOptions(_FILEXPSOPTIONS* pXpsOptions)
		{
			return <Module>.L_SetXPSOptions(pXpsOptions);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00026B70 File Offset: 0x00025F70
		public unsafe static int L_GetXLSOptions(_FILEXLSOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetXLSOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00026B84 File Offset: 0x00025F84
		public unsafe static int L_SetXLSOptions(_FILEXLSOPTIONS* pOptions)
		{
			return <Module>.L_SetXLSOptions(pOptions);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00026B98 File Offset: 0x00025F98
		public unsafe static int L_GetDOCOptions(_FILEDOCOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetDOCOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00026BAC File Offset: 0x00025FAC
		public unsafe static int L_SetDOCOptions(_FILEDOCOPTIONS* pOptions)
		{
			return <Module>.L_SetDOCOptions(pOptions);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00026BC0 File Offset: 0x00025FC0
		public unsafe static int L_GetRasterizeDocOptions(_RASTERIZEDOCOPTIONS* pRasterizeDocOptions, uint uStructSize)
		{
			return <Module>.L_GetRasterizeDocOptions(pRasterizeDocOptions, uStructSize);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00026BD4 File Offset: 0x00025FD4
		public unsafe static int L_SetRasterizeDocOptions(_RASTERIZEDOCOPTIONS* pRasterizeDocOptions)
		{
			return <Module>.L_SetRasterizeDocOptions(pRasterizeDocOptions);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00026BE8 File Offset: 0x00025FE8
		public unsafe static int L_GetANZOptions(_FILEANZOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetANZOptions(pOptions, uStructSize);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00026BFC File Offset: 0x00025FFC
		public unsafe static int L_SetANZOptions(_FILEANZOPTIONS* pOptions)
		{
			return <Module>.L_SetANZOptions(pOptions);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00026C10 File Offset: 0x00026010
		public unsafe static int L_GetVFFOptions(_FILEVFFOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetVFFOptions(pOptions, uStructSize);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00026C24 File Offset: 0x00026024
		public unsafe static int L_SetVFFOptions(_FILEVFFOPTIONS* pOptions)
		{
			return <Module>.L_SetVFFOptions(pOptions);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00026C38 File Offset: 0x00026038
		public unsafe static int L_GetPSTOptions(_FILEPSTOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetPSTOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00026C4C File Offset: 0x0002604C
		public unsafe static int L_SetPSTOptions(_FILEPSTOPTIONS* pOptions)
		{
			return <Module>.L_SetPSTOptions(pOptions);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00026C60 File Offset: 0x00026060
		public unsafe static int L_CompactFile(char* pszSrcFile, char* pszDstFile, uint uPages, _LOADFILEOPTION* pLoadFileOption, _SAVEFILEOPTION* pSaveFileOption)
		{
			return <Module>.L_CompactFile(pszSrcFile, pszDstFile, uPages, pLoadFileOption, pSaveFileOption);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00026C78 File Offset: 0x00026078
		public unsafe static int L_LoadFileCMYKArray(char* pszFile, _BITMAPHANDLE** ppBitmapArray, uint uArrayCount, uint uStructSize, int nBitsPerPixel, uint uFlags, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadFileOption, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadFileCMYKArray(pszFile, ppBitmapArray, uArrayCount, uStructSize, nBitsPerPixel, uFlags, pfnCallback, pUserData, pLoadFileOption, pFileInfo);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00026C9C File Offset: 0x0002609C
		public unsafe static int L_SaveFileCMYKArray(char* pszFile, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, int nFormat, int nBitsPerPixel, int nQFactor, uint uFlags, method pfnCallback, void* pUserData, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveFileCMYKArray(pszFile, ppBitmapArray, uBitmapArrayCount, nFormat, nBitsPerPixel, nQFactor, uFlags, pfnCallback, pUserData, pSaveOptions);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00026CC0 File Offset: 0x000260C0
		public unsafe static int L_EnumFileTags(char* pszFile, uint uFlags, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_EnumFileTags(pszFile, uFlags, pfnCallback, pUserData, pLoadOptions);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00026CD8 File Offset: 0x000260D8
		public unsafe static int L_DeleteComment(char* pszFile, uint uType, uint uFlags, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_DeleteComment(pszFile, uType, uFlags, pSaveOptions);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00026CF0 File Offset: 0x000260F0
		public unsafe static int L_DeleteTag(char* pszFile, int nPage, uint uTag, uint uFlags, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_DeleteTag(pszFile, nPage, uTag, uFlags, pSaveOptions);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00026D08 File Offset: 0x00026108
		public unsafe static int L_SetGeoKey(ushort uTag, uint uType, uint uCount, void* pData)
		{
			return <Module>.L_SetGeoKey(uTag, uType, uCount, pData);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00026D20 File Offset: 0x00026120
		public unsafe static int L_GetGeoKey(ushort uTag, uint* puType, uint* puCount, void* pData)
		{
			return <Module>.L_GetGeoKey(uTag, puType, puCount, pData);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00026D38 File Offset: 0x00026138
		public unsafe static int L_WriteFileGeoKey(char* pszFile, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_WriteFileGeoKey(pszFile, pSaveOptions);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00026D4C File Offset: 0x0002614C
		public unsafe static int L_ReadFileGeoKey(char* pszFile, ushort uTag, uint* puType, uint* pCount, void* pData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileGeoKey(pszFile, uTag, puType, pCount, pData, pLoadOptions);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00026D68 File Offset: 0x00026168
		public unsafe static int L_EnumFileGeoKeys(char* pszFile, uint uFlags, method pfnCallback, void* pUserData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_EnumFileGeoKeys(pszFile, uFlags, pfnCallback, pUserData, pLoadOptions);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00026D80 File Offset: 0x00026180
		public unsafe static int L_ReadFileCommentOffset(L_HFILE__* fd, long nOffsetBegin, long nBytesToLoad, uint uType, byte* pComment, uint uLength, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileCommentOffset(fd, nOffsetBegin, nBytesToLoad, uType, pComment, uLength, pLoadOptions);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00026D9C File Offset: 0x0002619C
		public static int L_GetLoadStatus()
		{
			return <Module>.L_GetLoadStatus();
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00026DB0 File Offset: 0x000261B0
		public unsafe static int L_DecodeABIC(byte* pInputData, long nLength, byte** ppOutputData, int nAlign, int nWidth, int nHeight, int bBiLevel)
		{
			return <Module>.L_DecodeABIC(pInputData, nLength, ppOutputData, nAlign, nWidth, nHeight, bBiLevel);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00026DCC File Offset: 0x000261CC
		public unsafe static int L_EncodeABIC(byte* pInputData, int nAlign, int nWidth, int nHeight, byte** ppOutputData, long* pnLength, int bBiLevel)
		{
			return <Module>.L_EncodeABIC(pInputData, nAlign, nWidth, nHeight, ppOutputData, pnLength, bBiLevel);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00026DE8 File Offset: 0x000261E8
		public unsafe static int L_SetPNGTRNS(byte* pData, uint uSize)
		{
			return <Module>.L_SetPNGTRNS(pData, uSize);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00026DFC File Offset: 0x000261FC
		public unsafe static uint L_GetPNGTRNS(byte* pData)
		{
			return <Module>.L_GetPNGTRNS(pData);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00026E10 File Offset: 0x00026210
		public unsafe static int L_LoadBitmapResize(char* pszFile, _BITMAPHANDLE* pSmallBitmap, uint uStructSize, int nDestWidth, int nDestHeight, int nDestBits, uint uFlags, int nOrder, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadBitmapResize(pszFile, pSmallBitmap, uStructSize, nDestWidth, nDestHeight, nDestBits, uFlags, nOrder, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00026E34 File Offset: 0x00026234
		public unsafe static int L_ReadFileTransforms(char* pszFile, _FILETRANSFORMS* pTransforms, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileTransforms(pszFile, pTransforms, pLoadOptions);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00026E4C File Offset: 0x0002624C
		public unsafe static int L_WriteFileTransforms(char* pszFile, _FILETRANSFORMS* pTransforms, int nFlags, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_WriteFileTransforms(pszFile, pTransforms, nFlags, pSaveOptions);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00026E64 File Offset: 0x00026264
		public unsafe static int L_GetPCDResolution(char* pszFile, _PCDINFO* pPCDInfo)
		{
			return <Module>.L_GetPCDResolution(pszFile, pPCDInfo);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00026E78 File Offset: 0x00026278
		public unsafe static int L_GetWMFResolution(int* lpXResolution, int* lpYResolution)
		{
			return <Module>.L_GetWMFResolution(lpXResolution, lpYResolution);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00026E8C File Offset: 0x0002628C
		public static int L_SetPCDResolution(int nResolution)
		{
			return <Module>.L_SetPCDResolution(nResolution);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00026EA0 File Offset: 0x000262A0
		public static int L_SetWMFResolution(int nXResolution, int nYResolution)
		{
			return <Module>.L_SetWMFResolution(nXResolution, nYResolution);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00026EB4 File Offset: 0x000262B4
		public unsafe static int L_SaveCustomFile(char* pszFilename, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, uint uFlags, _SAVEFILEOPTION* pSaveOptions, _SAVECUSTOMFILEOPTION* pSaveCustomFileOption, method pfnCallback, void* pUserData)
		{
			return <Module>.L_SaveCustomFile(pszFilename, pBitmap, nFormat, nBitsPerPixel, nQFactor, uFlags, pSaveOptions, pSaveCustomFileOption, pfnCallback, pUserData);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00026ED8 File Offset: 0x000262D8
		public unsafe static int L_LoadCustomFile(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, uint uFlags, method pfnFileReadCallback, void* pFileReadCallbackUserData, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo, _LOADCUSTOMFILEOPTION* pLoadCustomFileOption, method pfnLoadCustomFileCallback, void* pCustomCallbackUserData)
		{
			return <Module>.L_LoadCustomFile(pszFile, pBitmap, uStructSize, nBitsPerPixel, nOrder, uFlags, pfnFileReadCallback, pFileReadCallbackUserData, pLoadOptions, pFileInfo, pLoadCustomFileOption, pfnLoadCustomFileCallback, pCustomCallbackUserData);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00026F00 File Offset: 0x00026300
		public unsafe static int L_GetPDFInitDir(char* pszInitDir, ulong uBufSize)
		{
			return <Module>.L_GetPDFInitDir(pszInitDir, uBufSize);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00026F14 File Offset: 0x00026314
		public unsafe static int L_SetPDFInitDir(char* pszInitDir)
		{
			return <Module>.L_SetPDFInitDir(pszInitDir);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00026F28 File Offset: 0x00026328
		public unsafe static int L_GetRTFOptions(_FILERTFOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetRTFOptions(pOptions, uStructSize);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00026F3C File Offset: 0x0002633C
		public unsafe static int L_SetRTFOptions(_FILERTFOPTIONS* pOptions)
		{
			return <Module>.L_SetRTFOptions(pOptions);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00026F50 File Offset: 0x00026350
		public unsafe static int L_GetPTKOptions(_FILEPTKOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetPTKOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00026F64 File Offset: 0x00026364
		public unsafe static int L_SetPTKOptions(_FILEPTKOPTIONS* pOptions)
		{
			return <Module>.L_SetPTKOptions(pOptions);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00026F78 File Offset: 0x00026378
		public unsafe static int L_GetPDFOptions(_FILEPDFOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetPDFOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00026F8C File Offset: 0x0002638C
		public unsafe static int L_SetPDFOptions(_FILEPDFOPTIONS* pOptions)
		{
			return <Module>.L_SetPDFOptions(pOptions);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00026FA0 File Offset: 0x000263A0
		public unsafe static int L_GetPDFSaveOptions(_FILEPDFSAVEOPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetPDFSaveOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00026FB4 File Offset: 0x000263B4
		public unsafe static int L_SetPDFSaveOptions(_FILEPDFSAVEOPTIONS* pOptions)
		{
			return <Module>.L_SetPDFSaveOptions(pOptions);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00026FC8 File Offset: 0x000263C8
		public unsafe static int L_LoadLayer(char* pszFile, _BITMAPHANDLE* pBitmap, uint uStructSize, int nBitsPerPixel, int nOrder, int nLayer, _LAYERINFO* pLayerInfo, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_LoadLayer(pszFile, pBitmap, uStructSize, nBitsPerPixel, nOrder, nLayer, pLayerInfo, pLoadOptions);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00026FE8 File Offset: 0x000263E8
		public unsafe static int L_SaveBitmapWithLayers(char* pszFile, _BITMAPHANDLE* pBitmap, int nFormat, int nBitsPerPixel, int nQFactor, HBITMAPLIST__* hLayers, _LAYERINFO* pLayerInfo, int nLayers, _SAVEFILEOPTION* pSaveOptions)
		{
			return <Module>.L_SaveBitmapWithLayers(pszFile, pBitmap, nFormat, nBitsPerPixel, nQFactor, hLayers, pLayerInfo, nLayers, pSaveOptions);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00027008 File Offset: 0x00026408
		public static int L_TagsSupported(int nFormat)
		{
			return <Module>.L_TagsSupported(nFormat);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0002701C File Offset: 0x0002641C
		public static int L_GeoKeysSupported(int nFormat)
		{
			return <Module>.L_GeoKeysSupported(nFormat);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00027030 File Offset: 0x00026430
		public static int L_CommentsSupported(int nFormat)
		{
			return <Module>.L_CommentsSupported(nFormat);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00027044 File Offset: 0x00026444
		public static int L_MarkersSupported(int nFormat)
		{
			return <Module>.L_MarkersSupported(nFormat);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00027058 File Offset: 0x00026458
		public unsafe static int L_ReadFileTags(char* pszFile, uint uFlags, uint* puTagCount, _LEADFILETAG** ppTags, ulong* puDataSize, byte** ppData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileTags(pszFile, uFlags, puTagCount, ppTags, puDataSize, ppData, pLoadOptions);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00027074 File Offset: 0x00026474
		public unsafe static int L_ReadFileGeoKeys(char* pszFile, uint uFlags, uint* puTagCount, _LEADFILETAG** ppTags, ulong* puDataSize, byte** ppData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileGeoKeys(pszFile, uFlags, puTagCount, ppTags, puDataSize, ppData, pLoadOptions);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00027090 File Offset: 0x00026490
		public unsafe static int L_FreeFileTags(uint uTagCount, _LEADFILETAG* pTags, ulong uDataSize, byte* pData)
		{
			return <Module>.L_FreeFileTags(uTagCount, pTags, uDataSize, pData);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x000270A8 File Offset: 0x000264A8
		public unsafe static int L_ReadFileComments(char* pszFile, uint uFlags, uint* puCommentCount, _LEADFILECOMMENT** ppComments, ulong* puDataSize, byte** ppData, _LOADFILEOPTION* pLoadOptions)
		{
			return <Module>.L_ReadFileComments(pszFile, uFlags, puCommentCount, ppComments, puDataSize, ppData, pLoadOptions);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x000270C4 File Offset: 0x000264C4
		public unsafe static int L_FreeFileComments(uint uCommentCount, _LEADFILECOMMENT* pComments, ulong uDataSize, byte* pData)
		{
			return <Module>.L_FreeFileComments(uCommentCount, pComments, uDataSize, pData);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x000270DC File Offset: 0x000264DC
		public unsafe static int L_GetEmfHandleFromRtf(char* pRtfFileName, int nPageNumber, _FILERTFOPTIONS* pRtfOptions, _RASTERIZEDOCOPTIONS* pRasterizeDocOptions, HENHMETAFILE__** hEmfHandle)
		{
			return <Module>.L_GetEmfHandleFromRtf(pRtfFileName, nPageNumber, pRtfOptions, pRasterizeDocOptions, hEmfHandle);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x000270F4 File Offset: 0x000264F4
		public unsafe static int L_GetEmfHandleFromHtm(char* pFileName, int nPageNumber, _RASTERIZEDOCOPTIONS* pRasterizeDocOptions, HENHMETAFILE__** hEmfHandle)
		{
			return <Module>.L_GetEmfHandleFromHtm(pFileName, nPageNumber, pRasterizeDocOptions, hEmfHandle);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002710C File Offset: 0x0002650C
		public unsafe static int L_GetVectorOptions(_VECTOROPTIONS* pOptions, uint uStructSize)
		{
			return <Module>.L_GetVectorOptions(pOptions, uStructSize);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00027120 File Offset: 0x00026520
		public unsafe static int L_SetVectorOptions(_VECTOROPTIONS* pOptions)
		{
			return <Module>.L_SetVectorOptions(pOptions);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00027134 File Offset: 0x00026534
		public unsafe static int L_LoadBitmapMetafile(char* pszFile, _LOADBITMAPMETAFILEOPTIONS* pOptions, _LOADFILEOPTION* pLoadOptions, _FILEINFO* pFileInfo)
		{
			return <Module>.L_LoadBitmapMetafile(pszFile, pOptions, pLoadOptions, pFileInfo);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0001BD48 File Offset: 0x0001B148
		public LtFilExports()
		{
		}
	}
}
