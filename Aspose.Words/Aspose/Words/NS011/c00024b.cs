using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x0200010A RID: 266
	internal class c00024b : c000039
	{
		// Token: 0x06000ACF RID: 2767 RVA: 0x0002A8B8 File Offset: 0x00028AB8
		internal c00024b() : base(enum00003a.f000070, 0)
		{
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0002A8C8 File Offset: 0x00028AC8
		protected override void DoRead(BinaryReader reader)
		{
			this.f000926 = reader.ReadInt32();
			this.f000927 = reader.ReadInt32();
			int num = reader.ReadInt32();
			this.p0000e9 = num - this.f000926;
			int num2 = reader.ReadInt32();
			this.p0000b3 = num2 - this.f000927;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0002A918 File Offset: 0x00028B18
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000926);
			writer.Write(this.f000927);
			writer.Write(this.f000926 + this.f00072f);
			writer.Write(this.f000927 + this.f0006b6);
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0002A958 File Offset: 0x00028B58
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x0002A960 File Offset: 0x00028B60
		internal int p000171
		{
			get
			{
				return this.f000926;
			}
			set
			{
				this.f000926 = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0002A96C File Offset: 0x00028B6C
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x0002A974 File Offset: 0x00028B74
		internal int p000172
		{
			get
			{
				return this.f000927;
			}
			set
			{
				this.f000927 = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0002A980 File Offset: 0x00028B80
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x0002A988 File Offset: 0x00028B88
		internal int p0000e9
		{
			get
			{
				return this.f00072f;
			}
			set
			{
				this.f00072f = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0002A994 File Offset: 0x00028B94
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x0002A99C File Offset: 0x00028B9C
		internal int p0000b3
		{
			get
			{
				return this.f0006b6;
			}
			set
			{
				this.f0006b6 = value;
			}
		}

		// Token: 0x040008CF RID: 2255
		private int f000926;

		// Token: 0x040008D0 RID: 2256
		private int f000927;

		// Token: 0x040008D1 RID: 2257
		private int f00072f;

		// Token: 0x040008D2 RID: 2258
		private int f0006b6;
	}
}
