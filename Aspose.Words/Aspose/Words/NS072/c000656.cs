using System;
using System.Drawing;
using System.Text;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D6 RID: 1494
	internal class c000656 : c000623
	{
		// Token: 0x060039D5 RID: 14805 RVA: 0x00135B2C File Offset: 0x00133D2C
		internal c000656(c000624 context, RectangleF activeRect, string target, bool isLocal) : base(context)
		{
			this.f001b04 = activeRect;
			this.f00094a = target;
			this.f001b05 = isLocal;
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x00135B4C File Offset: 0x00133D4C
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m000006("/Type/Annot");
			writer.m000006("/Subtype/Link");
			if (this.f000129.p0004ea)
			{
				writer.m00113a("/F", 28);
			}
			writer.m00113a("/Rect", this.f001b04);
			if (!this.f000129.p0004e8.p0004d9)
			{
				writer.m00113a("/BS", "<</Type/Border/S/S/W 0>>");
			}
			if (this.f001b05)
			{
				if (this.f001c81 != null)
				{
					writer.m000006("/Dest");
					this.f001c81.m00118e(writer);
				}
			}
			else
			{
				writer.m000006("/A");
				writer.m001138();
				writer.m000006("/Type/Action");
				writer.m000006("/S/URI");
				writer.m000006("/URI");
				writer.m000006("(");
				writer.m00113c(Encoding.UTF8.GetBytes(this.f00094a));
				writer.m000006(")");
				writer.m001139();
			}
			writer.m001139();
			writer.m0013e5();
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x060039D7 RID: 14807 RVA: 0x00135C68 File Offset: 0x00133E68
		// (set) Token: 0x060039D8 RID: 14808 RVA: 0x00135C70 File Offset: 0x00133E70
		internal c00064d p000522
		{
			get
			{
				return this.f001c81;
			}
			set
			{
				this.f001c81 = value;
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x060039D9 RID: 14809 RVA: 0x00135C7C File Offset: 0x00133E7C
		internal string p000138
		{
			get
			{
				return this.f00094a;
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x060039DA RID: 14810 RVA: 0x00135C84 File Offset: 0x00133E84
		internal bool p000494
		{
			get
			{
				return this.f001b05;
			}
		}

		// Token: 0x0400295F RID: 10591
		private RectangleF f001b04;

		// Token: 0x04002960 RID: 10592
		private bool f001b05;

		// Token: 0x04002961 RID: 10593
		private string f00094a;

		// Token: 0x04002962 RID: 10594
		private c00064d f001c81;
	}
}
