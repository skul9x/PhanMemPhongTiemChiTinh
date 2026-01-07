using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS038;

namespace Aspose.Words.NS039
{
	// Token: 0x0200036F RID: 879
	internal class c0001fd : i0001d7
	{
		// Token: 0x06001FD7 RID: 8151 RVA: 0x000A9BE0 File Offset: 0x000A7DE0
		internal c0001fd()
		{
			this.f0006f4 = enum000275.f0008e8;
			this.f00072f = 1f;
			this.f000105 = Color.Black;
			this.f000abf = enum0001ce.f00094c;
			this.f000ac1 = c0001fd.enum000210.f0008e8;
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000A9C14 File Offset: 0x000A7E14
		internal void m000697(c000197 p0)
		{
			this.f0006f4 = (enum000275)p0.ReadInt16();
			this.f00072f = (float)Math.Max(p0.ReadInt16(), 1);
			p0.ReadInt16();
			this.f000105 = p0.m0002c7();
			this.m0006c9();
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000A9C50 File Offset: 0x000A7E50
		internal void m000698(c000198 p0)
		{
			this.f000925 = p0.ReadUInt32();
			this.f0006f4 = (enum000275)p0.ReadInt32();
			this.f00072f = (float)Math.Max(p0.ReadInt32(), 1);
			p0.ReadInt32();
			this.f000105 = p0.m0002c7();
			this.m0006c9();
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x000A9CA4 File Offset: 0x000A7EA4
		internal void m0006c7(c000198 p0)
		{
			this.f000925 = p0.ReadUInt32();
			p0.ReadInt32();
			int p = p0.ReadInt32();
			p0.ReadInt32();
			int p2 = p0.ReadInt32();
			this.f0006f4 = (enum000275)p0.ReadUInt32();
			this.f00072f = (float)Math.Max(p0.ReadInt32(), 1);
			enum00027f enum00027f = (enum00027f)p0.ReadUInt32();
			if (enum00027f == enum00027f.f0008e8 || enum00027f == enum00027f.f000ad4)
			{
				this.f000105 = p0.m0002c7();
			}
			else
			{
				p0.ReadInt32();
			}
			this.f000abf = (enum0001ce)p0.ReadInt32();
			if ((enum00027f & enum00027f.f000ad4) == enum00027f.f000ad4)
			{
				this.f000ac1 = c0001fd.enum000210.f000ad4;
			}
			p0.m000544();
			if (enum00027f == enum00027f.f000c17)
			{
				this.f000ac1 = c0001fd.enum000210.f000ad5;
				p0.ReadInt32();
				this.f000ac0 = c0001c1.m00061d(p0, p, p2);
			}
			this.m0006c9();
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000A9D64 File Offset: 0x000A7F64
		internal Pen m0006c8(Color p0)
		{
			Pen pen = null;
			switch (this.f000ac1)
			{
			case c0001fd.enum000210.f0000e3:
				return pen;
			case c0001fd.enum000210.f000ad4:
			{
				Brush brush = new HatchBrush((HatchStyle)this.f000abf, this.f000105, p0);
				pen = new Pen(brush, this.f00072f);
				goto IL_72;
			}
			case c0001fd.enum000210.f000ad5:
			{
				Brush brush = new TextureBrush(this.f000ac0);
				pen = new Pen(brush, this.f00072f);
				goto IL_72;
			}
			}
			pen = new Pen(this.f000105, this.f00072f);
			IL_72:
			c0001fd.m0006ca(pen, this.f0006f4 & enum000275.f000be4);
			c0001fd.m0006cb(pen, this.f0006f4 & enum000275.f000be8);
			c0001fd.m0006cc(pen, this.f0006f4 & enum000275.f000bec);
			return pen;
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000A9E18 File Offset: 0x000A8018
		private void m0006c9()
		{
			if ((this.f0006f4 & enum000275.f000be4) == enum000275.f0007ca)
			{
				this.f000ac1 = c0001fd.enum000210.f0000e3;
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000A9E30 File Offset: 0x000A8030
		private static void m0006ca(Pen p0, enum000275 p1)
		{
			switch (p1)
			{
			case enum000275.f0008e8:
				p0.DashStyle = DashStyle.Solid;
				return;
			case enum000275.f000bde:
				p0.DashStyle = DashStyle.Dash;
				return;
			case enum000275.f000bdf:
				p0.DashStyle = DashStyle.Dot;
				return;
			case enum000275.f000be0:
				p0.DashStyle = DashStyle.DashDot;
				return;
			case enum000275.f000be1:
				p0.DashStyle = DashStyle.DashDotDot;
				return;
			default:
				return;
			}
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000A9E84 File Offset: 0x000A8084
		private static void m0006cb(Pen p0, enum000275 p1)
		{
			LineCap lineCap;
			if (p1 != enum000275.f0008e8)
			{
				if (p1 != enum000275.f000be6)
				{
					if (p1 != enum000275.f000be7)
					{
						throw new InvalidOperationException(string.Intern("Unknown pen end cap style."));
					}
					lineCap = LineCap.Flat;
				}
				else
				{
					lineCap = LineCap.Square;
				}
			}
			else
			{
				lineCap = LineCap.Round;
			}
			p0.StartCap = lineCap;
			p0.EndCap = lineCap;
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000A9ED8 File Offset: 0x000A80D8
		private static void m0006cc(Pen p0, enum000275 p1)
		{
			if (p1 == enum000275.f0008e8)
			{
				p0.LineJoin = LineJoin.Round;
				return;
			}
			if (p1 == enum000275.f000bea)
			{
				p0.LineJoin = LineJoin.Bevel;
				return;
			}
			if (p1 != enum000275.f000beb)
			{
				throw new InvalidOperationException(string.Intern("Unknown pen join style."));
			}
			p0.LineJoin = LineJoin.Miter;
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x000A9F28 File Offset: 0x000A8128
		enum00018a i0001d7.p000145
		{
			get
			{
				return enum00018a.f0007c0;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x000A9F2C File Offset: 0x000A812C
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x000A9F34 File Offset: 0x000A8134
		public uint p000144
		{
			get
			{
				return this.f000925;
			}
			set
			{
				this.f000925 = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (set) Token: 0x06001FE3 RID: 8163 RVA: 0x000A9F40 File Offset: 0x000A8140
		internal enum000275 p0000ce
		{
			set
			{
				this.f0006f4 = value;
				this.m0006c9();
			}
		}

		// Token: 0x1700074D RID: 1869
		// (set) Token: 0x06001FE4 RID: 8164 RVA: 0x000A9F50 File Offset: 0x000A8150
		internal Color p0000e8
		{
			set
			{
				this.f000105 = value;
			}
		}

		// Token: 0x04001A4A RID: 6730
		private enum000275 f0006f4;

		// Token: 0x04001A4B RID: 6731
		private float f00072f;

		// Token: 0x04001A4C RID: 6732
		private Color f000105;

		// Token: 0x04001A4D RID: 6733
		private uint f000925;

		// Token: 0x04001A4E RID: 6734
		private enum0001ce f000abf;

		// Token: 0x04001A4F RID: 6735
		private Image f000ac0;

		// Token: 0x04001A50 RID: 6736
		private c0001fd.enum000210 f000ac1;

		// Token: 0x02000370 RID: 880
		private enum enum000210
		{
			// Token: 0x04001A52 RID: 6738
			f0000e3,
			// Token: 0x04001A53 RID: 6739
			f0008e8,
			// Token: 0x04001A54 RID: 6740
			f000ad4,
			// Token: 0x04001A55 RID: 6741
			f000ad5
		}
	}
}
