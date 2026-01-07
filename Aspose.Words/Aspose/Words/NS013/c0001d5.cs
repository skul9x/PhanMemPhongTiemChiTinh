using System;
using System.Drawing;
using Aspose.Words.NS038;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B7 RID: 439
	internal class c0001d5 : IDisposable
	{
		// Token: 0x0600101D RID: 4125 RVA: 0x0003D3A0 File Offset: 0x0003B5A0
		public c0001d5()
		{
			this.f000a0f = c0001c1.m000633(1, 1);
			this.f000a10 = Graphics.FromImage(this.f000a0f);
			this.f000a10.PageUnit = GraphicsUnit.Point;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
		static c0001d5()
		{
			c0001d5.f000a11.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0003D3F8 File Offset: 0x0003B5F8
		public void Dispose()
		{
			if (this.f000a0f != null)
			{
				this.f000a0f.Dispose();
				this.f000a0f = null;
			}
			if (this.f000a10 != null)
			{
				this.f000a10.Dispose();
				this.f000a10 = null;
			}
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0003D430 File Offset: 0x0003B630
		public SizeF m000559(string p0, Font p1)
		{
			return this.f000a10.MeasureString(p0, p1, PointF.Empty, c0001d5.f000a11);
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0003D44C File Offset: 0x0003B64C
		public SizeF m000559(string p0, Font p1, SizeF p2, StringFormat p3, out int p4, out int p5)
		{
			return this.f000a10.MeasureString(p0, p1, p2, p3, out p4, out p5);
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0003D464 File Offset: 0x0003B664
		public float m000696(char p0, Font p1)
		{
			return this.m000559(p0.ToString(), p1).Width;
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0003D488 File Offset: 0x0003B688
		public static StringFormat p000143
		{
			get
			{
				return c0001d5.f000a11;
			}
		}

		// Token: 0x04000ED9 RID: 3801
		private Bitmap f000a0f;

		// Token: 0x04000EDA RID: 3802
		private Graphics f000a10;

		// Token: 0x04000EDB RID: 3803
		private static readonly StringFormat f000a11 = StringFormat.GenericTypographic;
	}
}
