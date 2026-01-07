using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS039
{
	// Token: 0x02000365 RID: 869
	internal abstract class c00017f
	{
		// Token: 0x06001F3B RID: 7995 RVA: 0x000A80EC File Offset: 0x000A62EC
		internal static c00017f m0004d0(enum00017a p0)
		{
			switch (p0)
			{
			case enum00017a.f000741:
			case enum00017a.f000742:
				return new c00017e();
			case enum00017a.f000743:
			case enum00017a.f000744:
			case enum00017a.f000745:
				return new c000282();
			default:
				throw new InvalidOperationException("Unknown metafile type.");
			}
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x000A8130 File Offset: 0x000A6330
		internal void m0004d1(c000179 p0, c00017c p1)
		{
			this.f00074c = p0;
			this.f0000d6 = p1;
			switch (this.f00074c.p0000ed)
			{
			case enum00017a.f000741:
			case enum00017a.f000742:
				this.f00074f = new c000283(false);
				this.m0004d2();
				break;
			case enum00017a.f000743:
			case enum00017a.f000744:
			case enum00017a.f000745:
				this.f00074f = new c000283(true);
				this.m0004db();
				break;
			default:
				throw new InvalidOperationException("Unknown metafile type.");
			}
			this.f00074d = new c00019d(this);
			this.f00074e = new Stack();
			this.f000750 = new RectangleF(new PointF(0f, 0f), c000179.f00073f);
			if (this.f0000d6 != null)
			{
				this.f0000d6.m0001af();
			}
			this.DoPlay();
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x000A81F8 File Offset: 0x000A63F8
		private void m0004d2()
		{
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.f00074c.p0000eb))
			{
				this.f00074f.m000063(null);
				num += 1U;
			}
		}

		// Token: 0x06001F3E RID: 7998
		protected abstract void DoPlay();

		// Token: 0x06001F3F RID: 7999 RVA: 0x000A822C File Offset: 0x000A642C
		internal void m0004d3()
		{
			this.f00074e.Push(this.f00074d);
			this.f00074d = this.f00074d.m0000f3();
			this.f0000d6.m0004b2();
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x000A825C File Offset: 0x000A645C
		internal void m0004d4()
		{
			this.f0000d6.m0004b3();
			this.f00074d = (c00019d)this.f00074e.Pop();
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000A8280 File Offset: 0x000A6480
		internal void m0004d5(PointF p0)
		{
			this.f000750.Location = p0;
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x000A8290 File Offset: 0x000A6490
		internal void m0004d6(SizeF p0)
		{
			this.f000750.Size = p0;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x000A82A0 File Offset: 0x000A64A0
		private void m0004d7(Color p0)
		{
			c000281 c = new c000281();
			if (p0 == Color.Empty)
			{
				c.p0000ce = enum00027f.f0007ca;
			}
			else
			{
				c.p0001cc = p0;
			}
			this.f00074f.m000063(c);
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x000A82DC File Offset: 0x000A64DC
		private void m0004d8(Color p0)
		{
			c0001fd c0001fd = new c0001fd();
			if (p0 == Color.Empty)
			{
				c0001fd.p0000ce = enum000275.f0007ca;
			}
			else
			{
				c0001fd.p0000e8 = p0;
			}
			this.f00074f.m000063(c0001fd);
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x000A8318 File Offset: 0x000A6518
		private void m0004d9(string p0)
		{
			c0001d8 c0001d = new c0001d8();
			c0001d.p000147 = p0;
			this.f00074f.m000063(c0001d);
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x000A8340 File Offset: 0x000A6540
		private void m0004da()
		{
			c00018e p = new c00018e();
			this.f00074f.m000063(p);
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x000A8360 File Offset: 0x000A6560
		private void m0004db()
		{
			this.m0004d7(Color.White);
			this.m0004d7(Color.Black);
			this.m0004d7(Color.FromArgb(128, 128, 128));
			this.m0004d7(Color.FromArgb(64, 64, 64));
			this.m0004d7(Color.Black);
			this.m0004d7(Color.Empty);
			this.m0004d8(Color.White);
			this.m0004d8(Color.Black);
			this.m0004d8(Color.Empty);
			this.m0004d8(Color.Empty);
			this.m0004d9("MS Sans Serif");
			this.m0004d9("Courier");
			this.m0004d9("MS Sans Serif");
			this.m0004d9("Tahoma");
			this.m0004d9("MS Sans Serif");
			this.f00074f.m000063(new c00018f());
			this.m0004d9("MS Sans Serif");
			this.m0004d9("MS Sans Serif");
			this.m0004da();
			this.m0004da();
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x000A845C File Offset: 0x000A665C
		internal c000179 p0000fb
		{
			get
			{
				return this.f00074c;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001F49 RID: 8009 RVA: 0x000A8464 File Offset: 0x000A6664
		internal c00019d p0000fc
		{
			get
			{
				return this.f00074d;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x000A846C File Offset: 0x000A666C
		internal RectangleF p0000fd
		{
			get
			{
				return this.f000750;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001F4B RID: 8011 RVA: 0x000A8474 File Offset: 0x000A6674
		// (set) Token: 0x06001F4C RID: 8012 RVA: 0x000A847C File Offset: 0x000A667C
		internal PointF p0000fe
		{
			get
			{
				return this.f000751;
			}
			set
			{
				this.f000751 = value;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001F4D RID: 8013 RVA: 0x000A8488 File Offset: 0x000A6688
		internal c000283 p0000ff
		{
			get
			{
				return this.f00074f;
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000A8490 File Offset: 0x000A6690
		internal static FillMode m0004dc(enum00019c p0)
		{
			switch (p0)
			{
			case enum00019c.f0008b3:
				return FillMode.Alternate;
			case enum00019c.f0008b4:
				return FillMode.Winding;
			default:
				throw new InvalidOperationException(string.Format(string.Intern("Unknown GDI fill mode[{0}]."), p0));
			}
		}

		// Token: 0x04001A07 RID: 6663
		private c000179 f00074c;

		// Token: 0x04001A08 RID: 6664
		protected c00017c f0000d6;

		// Token: 0x04001A09 RID: 6665
		private c00019d f00074d;

		// Token: 0x04001A0A RID: 6666
		private Stack f00074e;

		// Token: 0x04001A0B RID: 6667
		private c000283 f00074f;

		// Token: 0x04001A0C RID: 6668
		private RectangleF f000750;

		// Token: 0x04001A0D RID: 6669
		private PointF f000751;
	}
}
