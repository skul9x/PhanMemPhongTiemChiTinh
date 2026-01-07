using System;
using Leadtools.Internal;

namespace Leadtools.Codecs.Fax
{
	// Token: 0x02000152 RID: 338
	internal class FaxCodec : DefaultCodec, ICodecLoadSaveBuffer, IFaxCodec
	{
		// Token: 0x06000273 RID: 627 RVA: 0x00001014 File Offset: 0x00000414
		public unsafe override int fltInfo(IntPtr dispatch)
		{
			return <Module>.fltInfoFAX((_INFODISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00001030 File Offset: 0x00000430
		public unsafe override int fltLoad(IntPtr dispatch)
		{
			return <Module>.fltLoadFAX((_LOADDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000104C File Offset: 0x0000044C
		public unsafe override int fltSave(IntPtr dispatch)
		{
			return <Module>.fltSaveFAX((_SAVEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00001068 File Offset: 0x00000468
		public unsafe virtual int fltLoadBuffer(byte* pInput, ulong nLength, byte* pOutput, int nFormat, int nWidth, int nHeight, uint nBitsPerPixel, void* pLeadHdr, uint uFlags)
		{
			return <Module>.fltLoadBufferFAX(pInput, nLength, pOutput, nFormat, nWidth, nHeight, nBitsPerPixel, pLeadHdr, uFlags);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000108C File Offset: 0x0000048C
		public unsafe virtual int fltSaveBuffer(byte* pInput, void* pbiInput, byte* pOutput, ulong* pdwSize, int nQFactor, uint uFlags, uint nFormat, byte* pTopBuffer, int nTopBufferHeight)
		{
			return <Module>.fltSaveBufferFAX(pInput, (tagBITMAPINFOHEADER*)pbiInput, pOutput, pdwSize, nQFactor, uFlags, nFormat, pTopBuffer, nTopBufferHeight);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000010B0 File Offset: 0x000004B0
		public unsafe virtual int L_SaveRawFax(IntPtr pDispatch, IntPtr fd, IntPtr pBitmap, int nBitsPerPixel, int nFormat, uint uFlags, IntPtr pFunction, void* lpUserData, uint* pSize, uint uEngFlags, IntPtr pfnIconCB, void* pIconData)
		{
			return <Module>.L_SaveRawFax((_SAVEDISPATCH*)pDispatch.ToPointer(), (L_HFILE__*)fd.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), nBitsPerPixel, nFormat, uFlags, pFunction.ToPointer(), lpUserData, pSize, uEngFlags, pfnIconCB.ToPointer(), pIconData);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x000010F4 File Offset: 0x000004F4
		public unsafe virtual int L_LoadRawFax(IntPtr pDispatch, IntPtr fd, IntPtr pLoadInfo, IntPtr pFileInfo, IntPtr pBitmap, IntPtr pFunction, int nBitsPerPixel, void* lpUserData)
		{
			return <Module>.L_LoadRawFax((_LOADDISPATCH*)pDispatch.ToPointer(), (L_HFILE__*)fd.ToPointer(), (_LOADINFO*)pLoadInfo.ToPointer(), (_FILEINFO*)pFileInfo.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), pFunction.ToPointer(), nBitsPerPixel, lpUserData);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00001134 File Offset: 0x00000534
		public unsafe virtual int L_LoadTiledFax(IntPtr pDispatch, IntPtr fd, IntPtr pLoadInfo, IntPtr pTileInfo, IntPtr pFileInfo, IntPtr pBitmap, IntPtr pFunction, int nBitsPerPixel, void* lpUserData, byte* pNegCompression)
		{
			return <Module>.L_LoadTiledFax((_LOADDISPATCH*)pDispatch.ToPointer(), (L_HFILE__*)fd.ToPointer(), (_LOADINFO*)pLoadInfo.ToPointer(), (_FAXTILEINFO*)pTileInfo.ToPointer(), (_FILEINFO*)pFileInfo.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), pFunction.ToPointer(), nBitsPerPixel, lpUserData, pNegCompression);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00001180 File Offset: 0x00000580
		public unsafe virtual int L_SaveTiledFax(IntPtr pDispatch, IntPtr fd, IntPtr pBitmap, IntPtr pTileInfo, byte* pNegCompression, uint uDummyBytes, int nBitsPerPixel, int nFormat, uint uFlags, IntPtr pFunction, void* lpUserData, uint* pSize, uint uEngFlags)
		{
			return <Module>.L_SaveTiledFax((_SAVEDISPATCH*)pDispatch.ToPointer(), (L_HFILE__*)fd.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), (_FAXTILEINFO*)pTileInfo.ToPointer(), pNegCompression, uDummyBytes, nBitsPerPixel, nFormat, uFlags, pFunction.ToPointer(), lpUserData, pSize, uEngFlags);
		}
	}
}
