using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;

namespace Aspose.Words.Tables
{
	// Token: 0x02000667 RID: 1639
	public class CellFormat : i0001d9, i000274
	{
		// Token: 0x06003F5C RID: 16220 RVA: 0x00146D94 File Offset: 0x00144F94
		internal CellFormat(i0001ab parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x00146DA4 File Offset: 0x00144FA4
		static CellFormat()
		{
			CellFormat.f0016c3.Add(BorderType.Top, 3110);
			CellFormat.f0016c3.Add(BorderType.Left, 3120);
			CellFormat.f0016c3.Add(BorderType.Bottom, 3130);
			CellFormat.f0016c3.Add(BorderType.Right, 3140);
			CellFormat.f0016c3.Add(BorderType.DiagonalDown, 3150);
			CellFormat.f0016c3.Add(BorderType.DiagonalUp, 3160);
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x00146E58 File Offset: 0x00145058
		public void ClearFormatting()
		{
			object obj = this.f000a4c.m0005b5(3010);
			object obj2 = this.f000a4c.m0005b5(3020);
			this.f000a4c.m0005b8();
			if (obj != null)
			{
				this.f000a4c.m0005b7(3010, obj);
			}
			if (obj2 != null)
			{
				this.f000a4c.m0005b7(3020, obj2);
			}
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x00146EBC File Offset: 0x001450BC
		internal void m000c74()
		{
			this.f000a4c.m0005b8();
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x00146ECC File Offset: 0x001450CC
		// (set) Token: 0x06003F61 RID: 16225 RVA: 0x00146EE0 File Offset: 0x001450E0
		internal c0001b8 p000030
		{
			get
			{
				return (c0001b8)this.m0006a1(3020);
			}
			set
			{
				this.f000a4c.m0005b7(3020, value);
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x00146EF4 File Offset: 0x001450F4
		// (set) Token: 0x06003F63 RID: 16227 RVA: 0x00146F0C File Offset: 0x0014510C
		internal double p00034b
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(3010));
			}
			set
			{
				this.f000a4c.m0005b7(3010, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x00146F2C File Offset: 0x0014512C
		// (set) Token: 0x06003F65 RID: 16229 RVA: 0x00146F44 File Offset: 0x00145144
		public double LeftPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(3090));
			}
			set
			{
				this.f000a4c.m0005b7(3090, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x00146F64 File Offset: 0x00145164
		// (set) Token: 0x06003F67 RID: 16231 RVA: 0x00146F7C File Offset: 0x0014517C
		public double RightPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(3100));
			}
			set
			{
				this.f000a4c.m0005b7(3100, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003F68 RID: 16232 RVA: 0x00146F9C File Offset: 0x0014519C
		// (set) Token: 0x06003F69 RID: 16233 RVA: 0x00146FB4 File Offset: 0x001451B4
		public double TopPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(3070));
			}
			set
			{
				this.f000a4c.m0005b7(3070, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x00146FD4 File Offset: 0x001451D4
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x00146FEC File Offset: 0x001451EC
		public double BottomPadding
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(3080));
			}
			set
			{
				this.f000a4c.m0005b7(3080, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x0014700C File Offset: 0x0014520C
		public BorderCollection Borders
		{
			get
			{
				if (this.f000f61 == null)
				{
					this.f000f61 = new BorderCollection(this, CellFormat.f0016c3);
				}
				return this.f000f61;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06003F6D RID: 16237 RVA: 0x00147030 File Offset: 0x00145230
		public Shading Shading
		{
			get
			{
				Shading shading = (Shading)this.f000a4c.m0005b5(3170);
				if (shading == null)
				{
					shading = new Shading(this, 3170);
					this.f000a4c.m0005b7(3170, shading);
				}
				return shading;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x00147074 File Offset: 0x00145274
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x00147088 File Offset: 0x00145288
		public CellVerticalAlignment VerticalAlignment
		{
			get
			{
				return (CellVerticalAlignment)this.m0006a1(3060);
			}
			set
			{
				this.f000a4c.m0005b7(3060, value);
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x001470A0 File Offset: 0x001452A0
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x001470A8 File Offset: 0x001452A8
		public double Width
		{
			get
			{
				return this.p00034b;
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.p00034b = value;
				this.p000030 = c0001b8.m001085(value);
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x001470D4 File Offset: 0x001452D4
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x001470E8 File Offset: 0x001452E8
		public CellMerge VerticalMerge
		{
			get
			{
				return (CellMerge)this.m0006a1(3030);
			}
			set
			{
				this.f000a4c.m0005b7(3030, value);
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x00147100 File Offset: 0x00145300
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x00147114 File Offset: 0x00145314
		public CellMerge HorizontalMerge
		{
			get
			{
				return (CellMerge)this.m0006a1(3040);
			}
			set
			{
				this.f000a4c.m0005b7(3040, value);
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x0014712C File Offset: 0x0014532C
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x00147140 File Offset: 0x00145340
		public TextOrientation Orientation
		{
			get
			{
				return (TextOrientation)this.m0006a1(3050);
			}
			set
			{
				this.f000a4c.m0005b7(3050, value);
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x00147158 File Offset: 0x00145358
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x0014716C File Offset: 0x0014536C
		public bool FitText
		{
			get
			{
				return (bool)this.m0006a1(3190);
			}
			set
			{
				this.f000a4c.m0005b7(3190, value);
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06003F7A RID: 16250 RVA: 0x00147184 File Offset: 0x00145384
		// (set) Token: 0x06003F7B RID: 16251 RVA: 0x00147198 File Offset: 0x00145398
		public bool WrapText
		{
			get
			{
				return (bool)this.m0006a1(3180);
			}
			set
			{
				this.f000a4c.m0005b7(3180, value);
			}
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x001471B0 File Offset: 0x001453B0
		private object m0006a1(int p0)
		{
			object obj = this.f000a4c.m0005b5(p0);
			if (obj == null)
			{
				return this.f000a4c.m0005b6(p0);
			}
			return obj;
		}

		// Token: 0x06003F7D RID: 16253 RVA: 0x001471DC File Offset: 0x001453DC
		object i000274.m000818(int p0)
		{
			return this.f000a4c.m0005b5(p0);
		}

		// Token: 0x06003F7E RID: 16254 RVA: 0x001471EC File Offset: 0x001453EC
		object i000274.m000819(int p0)
		{
			return this.f000a4c.m0005b6(p0);
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x001471FC File Offset: 0x001453FC
		void i000274.m00081a(int p0, object p1)
		{
			this.f000a4c.m0005b7(p0, p1);
		}

		// Token: 0x06003F80 RID: 16256 RVA: 0x0014720C File Offset: 0x0014540C
		object i0001d9.m00069c(int p0)
		{
			return this.f000a4c.m0005b6(p0);
		}

		// Token: 0x04002E38 RID: 11832
		private readonly i0001ab f000a4c;

		// Token: 0x04002E39 RID: 11833
		private BorderCollection f000f61;

		// Token: 0x04002E3A RID: 11834
		private static readonly SortedList f0016c3 = new SortedList();
	}
}
