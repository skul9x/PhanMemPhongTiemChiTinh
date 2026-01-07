using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;

namespace Aspose.Words.Tables
{
	// Token: 0x0200066D RID: 1645
	public class RowFormat : i000274
	{
		// Token: 0x06003F9A RID: 16282 RVA: 0x00147428 File Offset: 0x00145628
		internal RowFormat(i00019f parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x00147438 File Offset: 0x00145638
		static RowFormat()
		{
			RowFormat.f0016c4.Add(BorderType.Top, 4050);
			RowFormat.f0016c4.Add(BorderType.Left, 4060);
			RowFormat.f0016c4.Add(BorderType.Bottom, 4070);
			RowFormat.f0016c4.Add(BorderType.Right, 4080);
			RowFormat.f0016c4.Add(BorderType.Horizontal, 4090);
			RowFormat.f0016c4.Add(BorderType.Vertical, 4100);
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x001474EC File Offset: 0x001456EC
		public void ClearFormatting()
		{
			this.f000a4c.m0005aa();
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x001474FC File Offset: 0x001456FC
		// (set) Token: 0x06003F9E RID: 16286 RVA: 0x00147510 File Offset: 0x00145710
		internal c0001b8 p000030
		{
			get
			{
				return (c0001b8)this.m0006a1(4230);
			}
			set
			{
				this.f000a4c.m0005a9(4230, value);
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06003F9F RID: 16287 RVA: 0x00147524 File Offset: 0x00145724
		// (set) Token: 0x06003FA0 RID: 16288 RVA: 0x00147538 File Offset: 0x00145738
		public RowAlignment Alignment
		{
			get
			{
				return (RowAlignment)this.m0006a1(4010);
			}
			set
			{
				this.f000a4c.m0005a9(4010, value);
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06003FA1 RID: 16289 RVA: 0x00147550 File Offset: 0x00145750
		// (set) Token: 0x06003FA2 RID: 16290 RVA: 0x00147564 File Offset: 0x00145764
		public bool AllowAutoFit
		{
			get
			{
				return (bool)this.m0006a1(4240);
			}
			set
			{
				this.f000a4c.m0005a9(4240, value);
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x0014757C File Offset: 0x0014577C
		public BorderCollection Borders
		{
			get
			{
				if (this.f000f61 == null)
				{
					this.f000f61 = new BorderCollection(this, RowFormat.f0016c4);
				}
				return this.f000f61;
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06003FA4 RID: 16292 RVA: 0x001475A0 File Offset: 0x001457A0
		// (set) Token: 0x06003FA5 RID: 16293 RVA: 0x001475B4 File Offset: 0x001457B4
		public bool Bidi
		{
			get
			{
				return (bool)this.m0006a1(4380);
			}
			set
			{
				this.f000a4c.m0005a9(4380, value);
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06003FA6 RID: 16294 RVA: 0x001475CC File Offset: 0x001457CC
		// (set) Token: 0x06003FA7 RID: 16295 RVA: 0x001475E4 File Offset: 0x001457E4
		public double LeftPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4020));
			}
			set
			{
				this.f000a4c.m0005a9(4020, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06003FA8 RID: 16296 RVA: 0x00147604 File Offset: 0x00145804
		// (set) Token: 0x06003FA9 RID: 16297 RVA: 0x0014761C File Offset: 0x0014581C
		public double RightPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4320));
			}
			set
			{
				this.f000a4c.m0005a9(4320, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06003FAA RID: 16298 RVA: 0x0014763C File Offset: 0x0014583C
		// (set) Token: 0x06003FAB RID: 16299 RVA: 0x00147654 File Offset: 0x00145854
		public double TopPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4300));
			}
			set
			{
				this.f000a4c.m0005a9(4300, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06003FAC RID: 16300 RVA: 0x00147674 File Offset: 0x00145874
		// (set) Token: 0x06003FAD RID: 16301 RVA: 0x0014768C File Offset: 0x0014588C
		public double BottomPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4310));
			}
			set
			{
				this.f000a4c.m0005a9(4310, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06003FAE RID: 16302 RVA: 0x001476AC File Offset: 0x001458AC
		// (set) Token: 0x06003FAF RID: 16303 RVA: 0x001476C4 File Offset: 0x001458C4
		public double CellSpacing
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4290));
			}
			set
			{
				this.f000a4c.m0005a9(4290, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06003FB0 RID: 16304 RVA: 0x001476E4 File Offset: 0x001458E4
		// (set) Token: 0x06003FB1 RID: 16305 RVA: 0x001476FC File Offset: 0x001458FC
		public double Height
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4120));
			}
			set
			{
				this.f000a4c.m0005a9(4120, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06003FB2 RID: 16306 RVA: 0x0014771C File Offset: 0x0014591C
		// (set) Token: 0x06003FB3 RID: 16307 RVA: 0x00147730 File Offset: 0x00145930
		public HeightRule HeightRule
		{
			get
			{
				return (HeightRule)this.m0006a1(4110);
			}
			set
			{
				this.f000a4c.m0005a9(4110, value);
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06003FB4 RID: 16308 RVA: 0x00147748 File Offset: 0x00145948
		// (set) Token: 0x06003FB5 RID: 16309 RVA: 0x0014775C File Offset: 0x0014595C
		public bool AllowBreakAcrossPages
		{
			get
			{
				return (bool)this.m0006a1(4360);
			}
			set
			{
				this.f000a4c.m0005a9(4360, value);
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x00147774 File Offset: 0x00145974
		// (set) Token: 0x06003FB7 RID: 16311 RVA: 0x00147788 File Offset: 0x00145988
		public bool HeadingFormat
		{
			get
			{
				return (bool)this.m0006a1(4040);
			}
			set
			{
				this.f000a4c.m0005a9(4040, value);
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x001477A0 File Offset: 0x001459A0
		// (set) Token: 0x06003FB9 RID: 16313 RVA: 0x001477B8 File Offset: 0x001459B8
		public double LeftIndent
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(4340));
			}
			set
			{
				this.f000a4c.m0005a9(4340, c00026e.m00040b(value));
			}
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x001477D8 File Offset: 0x001459D8
		public void ClearCellPadding()
		{
			this.LeftPadding = 0.0;
			this.TopPadding = 0.0;
			this.RightPadding = 0.0;
			this.BottomPadding = 0.0;
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x00147818 File Offset: 0x00145A18
		private object m0006a1(int p0)
		{
			object obj = this.f000a4c.m0005a7(p0);
			if (obj == null)
			{
				return this.f000a4c.m0005a8(p0);
			}
			return obj;
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x00147844 File Offset: 0x00145A44
		object i000274.m000818(int p0)
		{
			return this.f000a4c.m0005a7(p0);
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x00147854 File Offset: 0x00145A54
		object i000274.m000819(int p0)
		{
			return this.f000a4c.m0005a8(p0);
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x00147864 File Offset: 0x00145A64
		void i000274.m00081a(int p0, object p1)
		{
			this.f000a4c.m0005a9(p0, p1);
		}

		// Token: 0x04002E4A RID: 11850
		private readonly i00019f f000a4c;

		// Token: 0x04002E4B RID: 11851
		private BorderCollection f000f61;

		// Token: 0x04002E4C RID: 11852
		private static readonly SortedList f0016c4 = new SortedList();
	}
}
