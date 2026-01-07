using System;
using Leadtools.Internal;

namespace Leadtools.Barcode.OneD
{
	// Token: 0x02000054 RID: 84
	internal class BarcodeWrite : IBarcodeWrite
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00001C38 File Offset: 0x00001038
		public virtual int ltbarw_GetVersion()
		{
			return <Module>.LTBarGetVersion32();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00001C4C File Offset: 0x0000104C
		public unsafe virtual int ltbarw_Init(void* pBar, int nSize, int* pLTParam)
		{
			return <Module>.LTBarInit32((tagAXBAR32*)pBar, nSize, pLTParam);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00001C64 File Offset: 0x00001064
		public unsafe virtual int ltbarw_Write(void* A_1, void* A_2, int* A_3)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00001C78 File Offset: 0x00001078
		public unsafe virtual int ltbarw_WriteBitmap(void* A_1, void* A_2, void* A_3, int* A_4)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00001C8C File Offset: 0x0000108C
		public unsafe virtual int ltbarw_WriteDib(void* pImage, void* pBar, tagBITMAPINFO* pbmi, int* pLTParam)
		{
			return <Module>.LTBarDIB32((tagAXIMAGE32*)pImage, (tagAXBAR32*)pBar, pbmi, pLTParam);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00001CA4 File Offset: 0x000010A4
		public unsafe virtual int ltbarw_GetSize(void* pImage, void* pBar, int* pLTParam)
		{
			return <Module>.LTBarWriteGetSize((tagAXIMAGE32*)pImage, (tagAXBAR32*)pBar, pLTParam);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00001CBC File Offset: 0x000010BC
		public unsafe virtual void ltbarw_WritePassword(sbyte* pPassword)
		{
			<Module>.LTBarPassword(pPassword);
		}
	}
}
