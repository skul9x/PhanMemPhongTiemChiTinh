using System;
using Leadtools.Internal;

namespace Leadtools.Codecs.Cmp
{
	// Token: 0x02000153 RID: 339
	internal class CmpCodec : DefaultCodec, ICodecLoadSaveBuffer
	{
		// Token: 0x06000312 RID: 786 RVA: 0x00001014 File Offset: 0x00000414
		public unsafe override int fltInfo(IntPtr dispatch)
		{
			return <Module>.fltInfoCMP((_INFODISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00001030 File Offset: 0x00000430
		public unsafe override int fltLoad(IntPtr dispatch)
		{
			return <Module>.fltLoadCMP((_LOADDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000104C File Offset: 0x0000044C
		public unsafe override int fltSave(IntPtr dispatch)
		{
			return <Module>.fltSaveCMP((_SAVEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00001068 File Offset: 0x00000468
		public unsafe override int fltGetStamp(IntPtr pDispatch)
		{
			return <Module>.fltGetStampCMP((_GETSTAMPDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00001084 File Offset: 0x00000484
		public unsafe override int fltSetStamp(IntPtr pDispatch)
		{
			return <Module>.fltSetStampCMP((_SETSTAMPDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000010A0 File Offset: 0x000004A0
		public unsafe override int fltStartCompressBuffer(IntPtr pDispatch)
		{
			return <Module>.fltStartCompressBufferCMP((_STARTCOMPRESSBUFFERDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000010BC File Offset: 0x000004BC
		public unsafe override int fltCompressBuffer(IntPtr pDispatch)
		{
			return <Module>.fltCompressBufferCMP((_COMPRESSBUFFERDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000010D8 File Offset: 0x000004D8
		public unsafe override int fltEndCompressBuffer(IntPtr pDispatch)
		{
			return <Module>.fltEndCompressBufferCMP((_ENDCOMPRESSBUFFERDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000010F4 File Offset: 0x000004F4
		public unsafe override int fltComment(IntPtr pDispatch)
		{
			return <Module>.fltCommentCMP((_COMMENTDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00001110 File Offset: 0x00000510
		public unsafe override int fltSetComment(IntPtr pDispatch)
		{
			return <Module>.fltSetCommentCMP((_SETCOMMENTDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000112C File Offset: 0x0000052C
		public unsafe override int fltGetTag(IntPtr pDispatch)
		{
			return <Module>.fltGetTagCMP((_GETTAGDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00001148 File Offset: 0x00000548
		public unsafe override int fltSetTag(IntPtr pDispatch)
		{
			return <Module>.fltSetTagCMP((_SETTAGDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00001164 File Offset: 0x00000564
		public unsafe override int fltEnumTags(IntPtr pDispatch)
		{
			return <Module>.fltEnumTagsCMP((_ENUMTAGSDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00001180 File Offset: 0x00000580
		public unsafe override int fltDeleteTag(IntPtr pDispatch)
		{
			return <Module>.fltDeleteTagCMP((_DELETETAGDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000119C File Offset: 0x0000059C
		public unsafe override int fltDeleteComment(IntPtr pDispatch)
		{
			return <Module>.fltDeleteCommentCMP((_DELETECOMMENTDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000011B8 File Offset: 0x000005B8
		public unsafe override int fltGetMarkers(IntPtr pDispatch)
		{
			return <Module>.fltGetMarkersCMP((_GETMARKERSDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000011D4 File Offset: 0x000005D4
		public unsafe override int fltGetExtension(IntPtr pDispatch)
		{
			return <Module>.fltGetExtensionCMP((_GETEXTENSIONDISPATCH*)pDispatch.ToPointer());
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00001238 File Offset: 0x00000638
		public unsafe override int fltTransform(IntPtr dispatch)
		{
			return <Module>.fltTransform((_TRANSFORMDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00001254 File Offset: 0x00000654
		public unsafe override int fltDeletePage(IntPtr dispatch)
		{
			return <Module>.fltDeletePage((_DELETEPAGEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000011F0 File Offset: 0x000005F0
		public unsafe virtual int fltLoadBuffer(byte* pInput, ulong nLength, byte* pOutput, int nFormat, int nWidth, int nHeight, uint nBitsPerPixel, void* pLeadHdr, uint uFlags)
		{
			return <Module>.fltLoadBuffer(pInput, nLength, pOutput, nFormat, nWidth, nHeight, nBitsPerPixel, pLeadHdr, uFlags);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00001214 File Offset: 0x00000614
		public unsafe virtual int fltSaveBuffer(byte* pInput, void* pbiInput, byte* pOutput, ulong* pdwSize, int nQFactor, uint uFlags, uint nFormat, byte* pTopBuffer, int nTopBufferHeight)
		{
			return <Module>.fltSaveBuffer(pInput, (tagBITMAPINFOHEADER*)pbiInput, pOutput, pdwSize, nQFactor, uFlags, nFormat, pTopBuffer, nTopBufferHeight);
		}
	}
}
