using System;
using Leadtools.Internal;

namespace Leadtools.Barcode.OneD
{
	// Token: 0x02000053 RID: 83
	internal class BarcodeRead : IBarcodeRead
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x00001B48 File Offset: 0x00000F48
		public virtual int ltbarr_GetVersion()
		{
			return <Module>.LTBarGetVersion32();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00001B5C File Offset: 0x00000F5C
		public unsafe virtual int ltbarr_Init(void* pBar, int nSize, int* pLTParam)
		{
			return <Module>.LTBarInit32((tagAXBAR32*)pBar, nSize, pLTParam);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00001B74 File Offset: 0x00000F74
		public unsafe virtual int ltbarr_Read(void* A_1, void* A_2, int* A_3)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00001B88 File Offset: 0x00000F88
		public unsafe virtual int ltbarr_ReadBitmap(void* A_1, void* A_2, void* A_3, int* A_4)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00001B9C File Offset: 0x00000F9C
		public unsafe virtual int ltbarr_ReadDib(void* pImage, void* pBar, tagBITMAPINFO* pbmi, int* pLTParam)
		{
			return <Module>.LTBarDIB32((tagAXIMAGE32*)pImage, (tagAXBAR32*)pBar, pbmi, pLTParam);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00001BB4 File Offset: 0x00000FB4
		public unsafe virtual int ltbarr_ReadFile(void* pBar, sbyte* pFileName, int Subfile, int* pLTParam)
		{
			return <Module>.LTBarReadFile((tagAXBAR32*)pBar, (char*)pFileName, Subfile, pLTParam);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00001BCC File Offset: 0x00000FCC
		public unsafe virtual void ltbarr_ReadPassword(sbyte* pPassword)
		{
			<Module>.LTBarPassword(pPassword);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00001BE0 File Offset: 0x00000FE0
		public unsafe virtual void ltbarr_FreeMemory(void* A_1, void* A_2)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00001BF4 File Offset: 0x00000FF4
		public unsafe virtual uint ltbarr_GetStartPosition(void* A_1)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00001C08 File Offset: 0x00001008
		public unsafe virtual void* ltbarr_GetNextSymbol(uint* A_1)
		{
			throw new NotSupportedException();
		}
	}
}
