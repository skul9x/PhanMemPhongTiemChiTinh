using System;
using Leadtools.Internal;

namespace Leadtools.Codecs.Tif
{
	// Token: 0x02000153 RID: 339
	internal class TifCodec : DefaultCodec, ITifLoadSaveRegion
	{
		// Token: 0x060002D4 RID: 724 RVA: 0x00001068 File Offset: 0x00000468
		public unsafe override int fltInfo(IntPtr dispatch)
		{
			return <Module>.fltInfoTIF((_INFODISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00001084 File Offset: 0x00000484
		public unsafe override int fltLoad(IntPtr dispatch)
		{
			return <Module>.fltLoadTIF((_LOADDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000010A0 File Offset: 0x000004A0
		public unsafe override int fltSave(IntPtr dispatch)
		{
			return <Module>.fltSaveTIF((_SAVEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000010BC File Offset: 0x000004BC
		public unsafe override int fltGetStamp(IntPtr dispatch)
		{
			return <Module>.fltGetStampTIF((_GETSTAMPDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000010D8 File Offset: 0x000004D8
		public unsafe override int fltCompact(IntPtr dispatch)
		{
			return <Module>.fltCompact((_COMPACTDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000010F4 File Offset: 0x000004F4
		public unsafe override int fltDeletePage(IntPtr dispatch)
		{
			return <Module>.fltDeletePageTIF((_DELETEPAGEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00001110 File Offset: 0x00000510
		public unsafe override int fltComment(IntPtr dispatch)
		{
			return <Module>.fltCommentTIF((_COMMENTDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000112C File Offset: 0x0000052C
		public unsafe override int fltSetComment(IntPtr dispatch)
		{
			return <Module>.fltSetCommentTIF((_SETCOMMENTDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00001148 File Offset: 0x00000548
		public unsafe override int fltGetTag(IntPtr dispatch)
		{
			return <Module>.fltGetTagTIF((_GETTAGDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00001164 File Offset: 0x00000564
		public unsafe override int fltSetTag(IntPtr dispatch)
		{
			return <Module>.fltSetTagTIF((_SETTAGDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00001180 File Offset: 0x00000580
		public unsafe override int fltEnumGeoKeys(IntPtr dispatch)
		{
			return <Module>.fltEnumGeoKeysTIF((_ENUMGEOKEYSDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000119C File Offset: 0x0000059C
		public unsafe override int fltSetGeoKey(IntPtr dispatch)
		{
			return <Module>.fltSetGeoKeyTIF((_SETGEOKEYDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000011B8 File Offset: 0x000005B8
		public unsafe override int fltLoadCMYKArray(IntPtr dispatch)
		{
			return <Module>.fltLoadCMYKArrayTIF((_LOADCMYKARRAYDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000011D4 File Offset: 0x000005D4
		public unsafe override int fltSaveCMYKArray(IntPtr dispatch)
		{
			return <Module>.fltSaveCMYKArrayTIF((_SAVECMYKARRAYDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000011F0 File Offset: 0x000005F0
		public unsafe override int fltStartSaveData(IntPtr dispatch)
		{
			return <Module>.fltStartSaveDataTIF((_SAVEDATADISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000120C File Offset: 0x0000060C
		public unsafe override int fltSaveData(IntPtr dispatch)
		{
			return <Module>.fltSaveDataTIF((_SAVEDATADISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00001228 File Offset: 0x00000628
		public unsafe override int fltStopSaveData(IntPtr dispatch)
		{
			return <Module>.fltStopSaveDataTIF((_SAVEDATADISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00001244 File Offset: 0x00000644
		public unsafe virtual int TifSaveRegion(IntPtr pDispatch, IntPtr pHeader, IntPtr pBitmap, IntPtr pTags, uint* puIndex)
		{
			return <Module>.TifSaveRegion((_SAVEDISPATCH*)pDispatch.ToPointer(), (TIFHEADER*)pHeader.ToPointer(), (_BITMAPHANDLE*)pBitmap.ToPointer(), (_TIFF_TAG*)pTags.ToPointer(), puIndex);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00001274 File Offset: 0x00000674
		public unsafe virtual int TifLoadRegion(IntPtr pDispatch, IntPtr pFileInfo, uint ulRgnIFD)
		{
			return <Module>.TifLoadRegion((_LOADDISPATCH*)pDispatch.ToPointer(), (_FILEINFO*)pFileInfo.ToPointer(), ulRgnIFD);
		}
	}
}
