using System;
using Leadtools.Internal;

namespace Leadtools.Codecs.Bmp
{
	// Token: 0x02000151 RID: 337
	internal class BmpCodec : DefaultCodec
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000104C File Offset: 0x0000044C
		public unsafe override int fltInfo(IntPtr dispatch)
		{
			return <Module>.fltInfoBMP((_INFODISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00001014 File Offset: 0x00000414
		public unsafe override int fltLoad(IntPtr dispatch)
		{
			return <Module>.fltLoadBMP((_LOADDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00001030 File Offset: 0x00000430
		public unsafe override int fltSave(IntPtr dispatch)
		{
			return <Module>.fltSaveBMP((_SAVEDISPATCH*)dispatch.ToPointer());
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00001068 File Offset: 0x00000468
		public unsafe override int fltDeletePage(IntPtr dispatch)
		{
			return <Module>.fltDeletePageBMP((_DELETEPAGEDISPATCH*)dispatch.ToPointer());
		}
	}
}
