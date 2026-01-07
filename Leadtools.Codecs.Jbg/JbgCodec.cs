using System;
using Leadtools.Internal;

namespace Leadtools.Codecs.Jbg
{
	// Token: 0x02000151 RID: 337
	internal class JbgCodec : DefaultCodec
	{
		// Token: 0x06000275 RID: 629 RVA: 0x00001014 File Offset: 0x00000414
		public unsafe override int fltInfo(IntPtr dispatch)
		{
			return <Module>.fltInfo((_INFODISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00001030 File Offset: 0x00000430
		public unsafe override int fltLoad(IntPtr dispatch)
		{
			return <Module>.fltLoad((_LOADDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000104C File Offset: 0x0000044C
		public unsafe override int fltSave(IntPtr dispatch)
		{
			return <Module>.fltSave((_SAVEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00001068 File Offset: 0x00000468
		public unsafe virtual int fltLoadBuffer(byte* pInput, ulong nLength, byte* pOutput, int nFormat, int nWidth, int nHeight, uint nBitsPerPixel, void* pLeadHdr, uint uFlags)
		{
			return <Module>.fltLoadBuffer(pInput, nLength, pOutput, nFormat, nWidth, nHeight, nBitsPerPixel, pLeadHdr, uFlags);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000108C File Offset: 0x0000048C
		public unsafe virtual int fltSaveBuffer(byte* pInput, tagBITMAPINFOHEADER* pbiInput, byte* pOutput, ulong* pdwSize, int nQFactor, uint uFlags, uint nFormat, byte* pTopBuffer, int nTopBufferHeight)
		{
			return <Module>.fltSaveBuffer(pInput, pbiInput, pOutput, pdwSize, nQFactor, uFlags, nFormat, pTopBuffer, nTopBufferHeight);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x000010B0 File Offset: 0x000004B0
		public unsafe override int fltGetDimension(IntPtr dispatch)
		{
			return <Module>.fltGetDimension((_GETDIMENSIONDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000010CC File Offset: 0x000004CC
		public unsafe override int fltEnumDimensions(IntPtr dispatch)
		{
			return <Module>.fltEnumDimensions((_ENUMDIMENSIONSDISPATCH*)dispatch.ToPointer());
		}
	}
}
