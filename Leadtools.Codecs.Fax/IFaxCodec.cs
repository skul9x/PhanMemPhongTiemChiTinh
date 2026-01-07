using System;

namespace Leadtools.Codecs.Fax
{
	// Token: 0x02000151 RID: 337
	internal interface IFaxCodec
	{
		// Token: 0x0600026E RID: 622
		unsafe int L_SaveRawFax(IntPtr pDispatch, IntPtr fd, IntPtr pBitmap, int nBitsPerPixel, int nFormat, uint uFlags, IntPtr pFunction, void* lpUserData, uint* pSize, uint uEngFlags, IntPtr pfnIconCB, void* pIconData);

		// Token: 0x0600026F RID: 623
		unsafe int L_LoadRawFax(IntPtr pDispatch, IntPtr fd, IntPtr pLoadInfo, IntPtr pFileInfo, IntPtr pBitmap, IntPtr pFunction, int nBitsPerPixel, void* lpUserData);

		// Token: 0x06000270 RID: 624
		unsafe int L_LoadTiledFax(IntPtr pDispatch, IntPtr fd, IntPtr pLoadInfo, IntPtr pTileInfo, IntPtr pFileInfo, IntPtr pBitmap, IntPtr pFunction, int nBitsPerPixel, void* lpUserData, byte* pNegCompression);

		// Token: 0x06000271 RID: 625
		unsafe int L_SaveTiledFax(IntPtr pDispatch, IntPtr fd, IntPtr pBitmap, IntPtr pTileInfo, byte* pNegCompression, uint uDummyBytes, int nBitsPerPixel, int nFormat, uint uFlags, IntPtr pFunction, void* lpUserData, uint* pSize, uint uEngFlags);
	}
}
