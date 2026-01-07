using System;
using System.Collections;
using Aspose.Words.Lists;

namespace Aspose.Words.NS012
{
	// Token: 0x0200016E RID: 366
	internal class c000293
	{
		// Token: 0x06000EBA RID: 3770 RVA: 0x0003A210 File Offset: 0x00038410
		internal c000293(DocumentBase srcDoc, DocumentBase dstDoc, ImportFormatMode importFormatMode)
		{
			this.f000c89 = srcDoc;
			this.f000c8a = dstDoc;
			this.f000c8b = importFormatMode;
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x0003A264 File Offset: 0x00038464
		internal DocumentBase p0001d6
		{
			get
			{
				return this.f000c89;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x0003A26C File Offset: 0x0003846C
		internal DocumentBase p0001d7
		{
			get
			{
				return this.f000c8a;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0003A274 File Offset: 0x00038474
		internal StyleCollection p0001d8
		{
			get
			{
				return this.f000c89.Styles;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0003A284 File Offset: 0x00038484
		internal StyleCollection p0001d9
		{
			get
			{
				return this.f000c8a.Styles;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0003A294 File Offset: 0x00038494
		internal ListCollection p0001da
		{
			get
			{
				return this.f000c89.Lists;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0003A2A4 File Offset: 0x000384A4
		internal ListCollection p0001db
		{
			get
			{
				return this.f000c8a.Lists;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0003A2B4 File Offset: 0x000384B4
		internal ImportFormatMode p0001dc
		{
			get
			{
				return this.f000c8b;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x0003A2BC File Offset: 0x000384BC
		internal Hashtable p0001dd
		{
			get
			{
				return this.f000c8c;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0003A2C4 File Offset: 0x000384C4
		internal Hashtable p0001de
		{
			get
			{
				return this.f000c8d;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x0003A2CC File Offset: 0x000384CC
		internal Hashtable p0001df
		{
			get
			{
				return this.f000c8e;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0003A2D4 File Offset: 0x000384D4
		internal Hashtable p0001e0
		{
			get
			{
				return this.f000c8f;
			}
		}

		// Token: 0x04000B3E RID: 2878
		private readonly DocumentBase f000c89;

		// Token: 0x04000B3F RID: 2879
		private readonly DocumentBase f000c8a;

		// Token: 0x04000B40 RID: 2880
		private readonly ImportFormatMode f000c8b;

		// Token: 0x04000B41 RID: 2881
		private readonly Hashtable f000c8c = new Hashtable();

		// Token: 0x04000B42 RID: 2882
		private readonly Hashtable f000c8d = new Hashtable();

		// Token: 0x04000B43 RID: 2883
		private readonly Hashtable f000c8e = new Hashtable();

		// Token: 0x04000B44 RID: 2884
		private readonly Hashtable f000c8f = new Hashtable();
	}
}
