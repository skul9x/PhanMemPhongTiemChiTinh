using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D0 RID: 1488
	internal class c000650 : c000623
	{
		// Token: 0x0600397F RID: 14719 RVA: 0x001345EC File Offset: 0x001327EC
		public c000650(c000624 context) : base(context)
		{
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06003980 RID: 14720 RVA: 0x001345F8 File Offset: 0x001327F8
		// (set) Token: 0x06003981 RID: 14721 RVA: 0x00134600 File Offset: 0x00132800
		public string p000230
		{
			get
			{
				return this.f000f60;
			}
			set
			{
				this.f000f60 = value;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06003982 RID: 14722 RVA: 0x0013460C File Offset: 0x0013280C
		// (set) Token: 0x06003983 RID: 14723 RVA: 0x00134614 File Offset: 0x00132814
		public string p0000a8
		{
			get
			{
				return this.f0005be;
			}
			set
			{
				this.f0005be = value;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06003984 RID: 14724 RVA: 0x00134620 File Offset: 0x00132820
		// (set) Token: 0x06003985 RID: 14725 RVA: 0x00134628 File Offset: 0x00132828
		public string p00051a
		{
			get
			{
				return this.f001c53;
			}
			set
			{
				this.f001c53 = value;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06003986 RID: 14726 RVA: 0x00134634 File Offset: 0x00132834
		// (set) Token: 0x06003987 RID: 14727 RVA: 0x0013463C File Offset: 0x0013283C
		public string p00051b
		{
			get
			{
				return this.f001c54;
			}
			set
			{
				this.f001c54 = value;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06003988 RID: 14728 RVA: 0x00134648 File Offset: 0x00132848
		// (set) Token: 0x06003989 RID: 14729 RVA: 0x00134650 File Offset: 0x00132850
		public string p00051c
		{
			get
			{
				return this.f001c55;
			}
			set
			{
				this.f001c55 = value;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x0600398A RID: 14730 RVA: 0x0013465C File Offset: 0x0013285C
		// (set) Token: 0x0600398B RID: 14731 RVA: 0x00134664 File Offset: 0x00132864
		public string p00051d
		{
			get
			{
				return this.f001c56;
			}
			set
			{
				this.f001c56 = value;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x0600398C RID: 14732 RVA: 0x00134670 File Offset: 0x00132870
		// (set) Token: 0x0600398D RID: 14733 RVA: 0x00134678 File Offset: 0x00132878
		public DateTime p00051e
		{
			get
			{
				return this.f001c57;
			}
			set
			{
				this.f001c57 = value;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600398E RID: 14734 RVA: 0x00134684 File Offset: 0x00132884
		// (set) Token: 0x0600398F RID: 14735 RVA: 0x0013468C File Offset: 0x0013288C
		public DateTime p00051f
		{
			get
			{
				return this.f001c58;
			}
			set
			{
				this.f001c58 = value;
			}
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x00134698 File Offset: 0x00132898
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113b("/Title", this.f000f60);
			writer.m00113b("/Author", this.f0005be);
			writer.m00113b("/Subject", this.f001c53);
			writer.m00113b("/Keywords", this.f001c54);
			writer.m00113b("/Creator", this.f001c55);
			writer.m00113b("/Producer", this.f001c56);
			writer.m00113a("/CreationDate", this.f001c57);
			writer.m00113a("/ModDate", this.f001c58);
			writer.m001139();
			writer.m0013e5();
		}

		// Token: 0x04002924 RID: 10532
		private string f000f60;

		// Token: 0x04002925 RID: 10533
		private string f0005be;

		// Token: 0x04002926 RID: 10534
		private string f001c53;

		// Token: 0x04002927 RID: 10535
		private string f001c54;

		// Token: 0x04002928 RID: 10536
		private string f001c55;

		// Token: 0x04002929 RID: 10537
		private string f001c56;

		// Token: 0x0400292A RID: 10538
		private DateTime f001c57;

		// Token: 0x0400292B RID: 10539
		private DateTime f001c58;
	}
}
