using System;

namespace Leadtools.Internal
{
	// Token: 0x02000306 RID: 774
	internal interface IFaxCodec
	{
		// Token: 0x06000D32 RID: 3378
		unsafe int L_SaveRawFax(IntPtr pDispatch, IntPtr fd, IntPtr pBitmap, int nBitsPerPixel, int nFormat, uint uFlags, IntPtr pFunction, void* lpUserData, uint* pSize, uint uEngFlags, IntPtr pfnIconCB, void* pIconData);

		// Token: 0x06000D33 RID: 3379
		unsafe int L_LoadRawFax(IntPtr pDispatch, IntPtr fd, IntPtr pLoadInfo, IntPtr pFileInfo, IntPtr pBitmap, IntPtr pFunction, int nBitsPerPixel, void* lpUserData);

		// Token: 0x06000D34 RID: 3380
		unsafe int L_LoadTiledFax(IntPtr pDispatch, IntPtr fd, IntPtr pLoadInfo, IntPtr pTileInfo, IntPtr pFileInfo, IntPtr pBitmap, IntPtr pFunction, int nBitsPerPixel, void* lpUserData, byte* pNegCompression);

		// Token: 0x06000D35 RID: 3381
		unsafe int L_SaveTiledFax(IntPtr pDispatch, IntPtr fd, IntPtr pBitmap, IntPtr pTileInfo, byte* pNegCompression, uint uDummyBytes, int nBitsPerPixel, int nFormat, uint uFlags, IntPtr pFunction, void* lpUserData, uint* pSize, uint uEngFlags);
	}
}
