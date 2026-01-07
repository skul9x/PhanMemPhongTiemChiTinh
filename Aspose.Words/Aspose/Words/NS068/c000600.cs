using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS068
{
	// Token: 0x02000587 RID: 1415
	internal class c000600 : c0005fd
	{
		// Token: 0x06003633 RID: 13875 RVA: 0x0012603C File Offset: 0x0012423C
		public c000600(PointF origin, string name, ArrayList items, int defValue) : base(origin, name)
		{
			this.f0001e8 = items;
			this.f000a82 = defValue;
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x00126078 File Offset: 0x00124278
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitFormComboBox(this);
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06003636 RID: 13878 RVA: 0x00126084 File Offset: 0x00124284
		// (set) Token: 0x06003637 RID: 13879 RVA: 0x0012608C File Offset: 0x0012428C
		internal c0001d4 p00049b
		{
			get
			{
				return this.f001b0d;
			}
			set
			{
				this.f001b0d = value;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x00126098 File Offset: 0x00124298
		internal ArrayList p00049d
		{
			get
			{
				return this.f0001e8;
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x001260A0 File Offset: 0x001242A0
		internal int p000158
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x001260A8 File Offset: 0x001242A8
		internal override RectangleF p000496
		{
			get
			{
				RectangleF result;
				using (c0001d5 c0001d = new c0001d5())
				{
					SizeF size = new SizeF(this.f001b0d.p00013c, this.f001b0d.p00013c);
					foreach (object obj in this.f0001e8)
					{
						string p = (string)obj;
						SizeF sizeF = c0001d.m000559(p, this.f001b0d.p000142);
						if (sizeF.Width > size.Width)
						{
							size.Width = sizeF.Width;
						}
						if (sizeF.Height > size.Height)
						{
							size.Height = sizeF.Height;
						}
					}
					result = new RectangleF(base.p0001ed, size);
				}
				return result;
			}
		}

		// Token: 0x04002799 RID: 10137
		private readonly int f000a82;

		// Token: 0x0400279A RID: 10138
		private readonly ArrayList f0001e8;

		// Token: 0x0400279B RID: 10139
		private c0001d4 f001b0d = c000600.f001b0e;

		// Token: 0x0400279C RID: 10140
		private static readonly c0001d4 f001b0e = new c0001d4("Times New Roman", 10f, FontStyle.Regular);
	}
}
