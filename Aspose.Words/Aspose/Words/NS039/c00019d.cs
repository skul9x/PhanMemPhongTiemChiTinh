using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;

namespace Aspose.Words.NS039
{
	// Token: 0x0200036C RID: 876
	internal class c00019d : IDisposable
	{
		// Token: 0x06001F86 RID: 8070 RVA: 0x000A8C38 File Offset: 0x000A6E38
		internal c00019d(c00017f context)
		{
			this.f000129 = context;
			this.m000561();
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000A8C58 File Offset: 0x000A6E58
		public void Dispose()
		{
			if (this.f000160 != null)
			{
				this.f000160.Dispose();
				this.f000160 = null;
			}
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x000A8C74 File Offset: 0x000A6E74
		public SizeF m000559(string p0)
		{
			SizeF result = this.f000160.m000559(p0, this.p000114.p000142);
			result.Width += (float)(p0.Length * this.f0008bc);
			return result;
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x000A8CB8 File Offset: 0x000A6EB8
		internal void m00055a(uint p0)
		{
			i0001d7 i0001d = this.f000129.p0000ff.get_p000013(p0);
			if (i0001d == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("No Gdi object for handle {0}=0x{1:x}"), p0, p0));
			}
			enum00018a p00000a = i0001d.p00000a;
			switch (p00000a)
			{
			case enum00018a.f0007bf:
				this.f0008cb = (c000281)i0001d;
				this.m000562();
				return;
			case enum00018a.f0007c0:
				this.f0008ca = (c0001fd)i0001d;
				this.f0008cd = null;
				return;
			default:
				if (p00000a == enum00018a.f0007c4)
				{
					this.f0008cc = (c0001d8)i0001d;
					this.f0008cf = null;
					return;
				}
				switch (p00000a)
				{
				case enum00018a.f0007c8:
				case enum00018a.f0007c9:
					return;
				default:
					throw new InvalidOperationException(string.Intern("Unknown GDI object type."));
				}
				break;
			}
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x000A8D78 File Offset: 0x000A6F78
		internal void m00055b(PointF p0)
		{
			this.f0008b6.Location = p0;
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x000A8D88 File Offset: 0x000A6F88
		internal void m00055c(SizeF p0)
		{
			this.f0008b6.Size = p0;
			this.f0008d1 = true;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x000A8DA0 File Offset: 0x000A6FA0
		internal void m00055d(SizeF p0)
		{
			this.f0008d0 = c00019d.m000569(p0);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000A8DB0 File Offset: 0x000A6FB0
		internal c00019d m0000f3()
		{
			c00019d c00019d = (c00019d)base.MemberwiseClone();
			if (this.f0008c7 != null)
			{
				c00019d.f0008c7 = this.f0008c7.Clone();
			}
			if (this.f0008c8 != null)
			{
				c00019d.f0008c8 = this.f0008c8.Clone();
			}
			if (this.f0008c9 != null)
			{
				c00019d.f0008c9 = this.f0008c9.Clone();
			}
			return c00019d;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x000A8E18 File Offset: 0x000A7018
		private float m00055e(SizeF p0)
		{
			enum000278 @enum = enum000278.f000931 & this.f0008bb;
			if (@enum == enum000278.f0007d3)
			{
				return p0.Width;
			}
			if (@enum != enum000278.f000931)
			{
				return 0f;
			}
			return p0.Width / 2f;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x000A8E54 File Offset: 0x000A7054
		private float m00055f(c0001d4 p0)
		{
			enum000278 @enum = enum000278.f0000e8 & this.f0008bb;
			if (@enum == enum000278.f000bf9)
			{
				return p0.p000140;
			}
			if (@enum != enum000278.f0007d4)
			{
				return 0f;
			}
			return -p0.p000141;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000A8E8C File Offset: 0x000A708C
		internal Matrix m000560(ref PointF p0, SizeF p1, c0001d4 p2)
		{
			Matrix matrix = this.p000127.Clone();
			matrix.Translate(-this.m00055e(p1), this.m00055f(p2));
			float[] elements = matrix.Elements;
			float[] array = new float[]
			{
				(float)Math.Sign(elements[0]),
				(float)Math.Sign(elements[3]),
				(float)Math.Sign(elements[4]),
				(float)Math.Sign(elements[5])
			};
			array[2] = ((array[0] < 0f) ? array[2] : 1f);
			array[3] = ((array[1] < 0f) ? array[3] : 1f);
			p0 = new PointF(array[0] * p0.X, array[1] * p0.Y);
			matrix = new Matrix(array[0] * elements[0], elements[1], elements[2], array[1] * elements[3], array[2] * elements[4], array[3] * elements[5]);
			matrix.RotateAt(-this.f0008cc.p000146, new PointF(p0.X, p0.Y - this.m00055f(p2)));
			return matrix;
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000A8F9C File Offset: 0x000A719C
		private void m000561()
		{
			this.f0008b6 = c000179.f00073e;
			this.f0008b7 = enum000276.f000bf0;
			this.f0008b8 = enum000277.f000bf7;
			this.f0008b9 = Color.White;
			this.f0008ba = Color.Black;
			this.f0008bb = enum000278.f000bf9;
			this.f0008bc = 0;
			this.f0008bd = enum00019c.f0008b3;
			this.f0008be = enum000279.f000bfd;
			this.f0008bf = enum00027a.f000c01;
			this.f0008c0 = enum00027b.f00059c;
			this.f0008c1 = enum00027c.f000c0b;
			this.f0008c2 = enum00027d.f00059c;
			this.f0008c3 = enum00027e.f000c0e;
			this.f0008c4 = enum0001e3.f000a62;
			this.f0008c5 = 4;
			this.f0008c6 = 1;
			this.f0008c7 = new Matrix();
			this.f0008c9 = null;
			this.f0008ca = new c0001fd();
			this.f0008cb = new c000281();
			this.f0008cc = new c0001d8();
			this.f0008cd = new Pen(this.f0008ba);
			this.f0008cd.StartCap = LineCap.Round;
			this.f0008cd.EndCap = LineCap.Round;
			this.f0008cd.LineJoin = LineJoin.Round;
			this.f0008ce = new SolidBrush(this.f0008b9);
			this.f0008cf = c0001d4.m000694("Microsoft Sans Serif", 12f, FontStyle.Regular);
			this.f0008d0 = c000179.f00073f;
			this.f0008d1 = false;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x000A90D0 File Offset: 0x000A72D0
		private void m000562()
		{
			if (this.f0008cb != null && this.f0008cb.p0000ce == enum00027f.f000ad4)
			{
				this.f0008cb.p0001cd = ((this.p000117 == enum000276.f000bf0) ? this.f0008b9 : Color.Empty);
			}
			this.f0008ce = null;
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001F93 RID: 8083 RVA: 0x000A9110 File Offset: 0x000A7310
		internal Pen p000111
		{
			get
			{
				if (this.f0008cd == null)
				{
					this.f0008cd = this.f0008ca.m0006c8(this.p000116);
				}
				return this.f0008cd;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x000A9138 File Offset: 0x000A7338
		internal Brush p000112
		{
			get
			{
				if (this.f0008ce == null)
				{
					this.f0008ce = this.f0008cb.m00081e(this.m000564());
				}
				return this.f0008ce;
			}
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x000A9160 File Offset: 0x000A7360
		internal Brush m000563(uint p0)
		{
			c000281 c = (c000281)this.f000129.p0000ff.get_p000013(p0);
			return c.m00081e(this.m000564());
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000A9190 File Offset: 0x000A7390
		private Matrix m000564()
		{
			Matrix matrix = new Matrix();
			enum00017a p0000ed = this.f000129.p0000fb.p0000ed;
			if (p0000ed == enum00017a.f000742)
			{
				float num = this.f000129.p0000fb.p0000f4 / 96f;
				matrix.Scale(num, num);
			}
			else
			{
				matrix.Scale(1f / this.p000127.Elements[0], 1f / this.p000127.Elements[3]);
			}
			return matrix;
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x000A9208 File Offset: 0x000A7408
		internal c0001d8 p000113
		{
			get
			{
				return this.f0008cc;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001F98 RID: 8088 RVA: 0x000A9210 File Offset: 0x000A7410
		internal c0001d4 p000114
		{
			get
			{
				if (this.f0008cf == null)
				{
					this.f0008cf = this.f0008cc.m000699();
				}
				return this.f0008cf;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x000A9234 File Offset: 0x000A7434
		internal RectangleF p000115
		{
			get
			{
				return this.f0008b6;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x000A923C File Offset: 0x000A743C
		// (set) Token: 0x06001F9B RID: 8091 RVA: 0x000A925C File Offset: 0x000A745C
		internal Color p000116
		{
			get
			{
				if (this.f0008b7 == enum000276.f000bef)
				{
					return Color.FromArgb(0, this.f0008b9);
				}
				return this.f0008b9;
			}
			set
			{
				this.f0008b9 = value;
				this.m000562();
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001F9C RID: 8092 RVA: 0x000A926C File Offset: 0x000A746C
		// (set) Token: 0x06001F9D RID: 8093 RVA: 0x000A9274 File Offset: 0x000A7474
		internal enum000276 p000117
		{
			get
			{
				return this.f0008b7;
			}
			set
			{
				this.f0008b7 = value;
				this.m000562();
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x000A9284 File Offset: 0x000A7484
		// (set) Token: 0x06001F9F RID: 8095 RVA: 0x000A928C File Offset: 0x000A748C
		internal Color p000118
		{
			get
			{
				return this.f0008ba;
			}
			set
			{
				this.f0008ba = value;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001FA0 RID: 8096 RVA: 0x000A9298 File Offset: 0x000A7498
		// (set) Token: 0x06001FA1 RID: 8097 RVA: 0x000A92A0 File Offset: 0x000A74A0
		internal enum000278 p000119
		{
			get
			{
				return this.f0008bb;
			}
			set
			{
				this.f0008bb = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x000A92AC File Offset: 0x000A74AC
		// (set) Token: 0x06001FA3 RID: 8099 RVA: 0x000A92B4 File Offset: 0x000A74B4
		internal enum000277 p00011a
		{
			get
			{
				return this.f0008b8;
			}
			set
			{
				this.f0008b8 = value;
				this.f0008d0 = c000179.f00073f;
				this.f0008d1 = false;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x000A92D0 File Offset: 0x000A74D0
		// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x000A92D8 File Offset: 0x000A74D8
		internal enum00019c p00011b
		{
			get
			{
				return this.f0008bd;
			}
			set
			{
				this.f0008bd = value;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x000A92E4 File Offset: 0x000A74E4
		// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x000A92EC File Offset: 0x000A74EC
		internal enum000279 p00011c
		{
			get
			{
				return this.f0008be;
			}
			set
			{
				this.f0008be = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x000A92F8 File Offset: 0x000A74F8
		// (set) Token: 0x06001FA9 RID: 8105 RVA: 0x000A9300 File Offset: 0x000A7500
		internal enum00027a p00011d
		{
			get
			{
				return this.f0008bf;
			}
			set
			{
				this.f0008bf = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x000A930C File Offset: 0x000A750C
		// (set) Token: 0x06001FAB RID: 8107 RVA: 0x000A9314 File Offset: 0x000A7514
		internal int p00011e
		{
			get
			{
				return this.f0008bc;
			}
			set
			{
				this.f0008bc = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x000A9320 File Offset: 0x000A7520
		// (set) Token: 0x06001FAD RID: 8109 RVA: 0x000A9328 File Offset: 0x000A7528
		internal enum00027b p00011f
		{
			get
			{
				return this.f0008c0;
			}
			set
			{
				this.f0008c0 = value;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x000A9334 File Offset: 0x000A7534
		// (set) Token: 0x06001FAF RID: 8111 RVA: 0x000A933C File Offset: 0x000A753C
		internal enum00027c p000120
		{
			get
			{
				return this.f0008c1;
			}
			set
			{
				this.f0008c1 = value;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x000A9348 File Offset: 0x000A7548
		// (set) Token: 0x06001FB1 RID: 8113 RVA: 0x000A9350 File Offset: 0x000A7550
		internal enum00027d p000121
		{
			get
			{
				return this.f0008c2;
			}
			set
			{
				this.f0008c2 = value;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x000A935C File Offset: 0x000A755C
		// (set) Token: 0x06001FB3 RID: 8115 RVA: 0x000A9364 File Offset: 0x000A7564
		internal enum00027e p000122
		{
			get
			{
				return this.f0008c3;
			}
			set
			{
				this.f0008c3 = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x000A9370 File Offset: 0x000A7570
		// (set) Token: 0x06001FB5 RID: 8117 RVA: 0x000A9378 File Offset: 0x000A7578
		internal int p000123
		{
			get
			{
				return this.f0008c5;
			}
			set
			{
				this.f0008c5 = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x000A9384 File Offset: 0x000A7584
		// (set) Token: 0x06001FB7 RID: 8119 RVA: 0x000A938C File Offset: 0x000A758C
		internal enum0001e3 p000124
		{
			get
			{
				return this.f0008c4;
			}
			set
			{
				this.f0008c4 = value;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x000A9398 File Offset: 0x000A7598
		// (set) Token: 0x06001FB9 RID: 8121 RVA: 0x000A93A0 File Offset: 0x000A75A0
		internal int p000125
		{
			get
			{
				return this.f0008c6;
			}
			set
			{
				this.f0008c6 = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x000A93AC File Offset: 0x000A75AC
		private Matrix p000126
		{
			get
			{
				if (this.f0008c8 == null)
				{
					this.m000565();
				}
				return this.f0008c8;
			}
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x000A93C4 File Offset: 0x000A75C4
		internal void m000565()
		{
			this.f0008c8 = new Matrix();
			switch (this.f0008b8)
			{
			case enum000277.f000aba:
				return;
			case enum000277.f000bf1:
				this.f0008c8.Scale(0.28346458f, -0.28346458f);
				return;
			case enum000277.f000bf2:
				this.f0008c8.Scale(0.028346457f, -0.028346457f);
				return;
			case enum000277.f000bf3:
				this.f0008c8.Scale(0.71999997f, -0.71999997f);
				return;
			case enum000277.f000bf4:
				this.f0008c8.Scale(0.072000004f, -0.072000004f);
				return;
			case enum000277.f000bf5:
				this.f0008c8.Scale(0.05f, -0.05f);
				return;
			case enum000277.f000bf6:
				this.m000566();
				if (this.f0008d1)
				{
					SizeF sizeF = c00019d.m000569(this.f0008b6.Size);
					float num = this.f0008d0.Width / sizeF.Width;
					float num2 = this.f0008d0.Height / sizeF.Height;
					this.f0008c8.Translate(-this.p000115.X * num + this.f000129.p0000fd.X, -this.p000115.Y * num2 + this.f000129.p0000fd.Y);
					this.f0008c8.Scale(num, num2);
					return;
				}
				this.f0008c8.Scale(0.28346458f, -0.28346458f);
				return;
			case enum000277.f000bf7:
			{
				this.m000566();
				float num = this.f000129.p0000fd.Width / this.f0008b6.Width;
				float num2 = this.f000129.p0000fd.Height / this.f0008b6.Height;
				this.f0008c8.Translate(-this.p000115.X * num + this.f000129.p0000fd.X, -this.p000115.Y * num2 + this.f000129.p0000fd.Y);
				this.f0008c8.Scale(num, num2);
				return;
			}
			default:
				throw new InvalidOperationException(string.Intern("Unknown mapping mode."));
			}
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000A9608 File Offset: 0x000A7808
		private void m000566()
		{
			if (this.f0008b6.Width == 0f)
			{
				throw new InvalidOperationException(string.Intern("Window width is invalid."));
			}
			if (this.f0008b6.Height == 0f)
			{
				throw new InvalidOperationException(string.Intern("Window height is invalid."));
			}
			if (this.f000129.p0000fd.Width == 0f)
			{
				throw new InvalidOperationException("Viewport width is invalid.");
			}
			if (this.f000129.p0000fd.Height == 0f)
			{
				throw new InvalidOperationException("Viewport height is invalid.");
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x000A96A8 File Offset: 0x000A78A8
		internal Matrix p000127
		{
			get
			{
				Matrix matrix = this.p000126.Clone();
				matrix.Multiply(this.f0008c7);
				return matrix;
			}
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000A96D0 File Offset: 0x000A78D0
		internal void m000567(Matrix p0)
		{
			this.f0008c7 = p0;
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000A96DC File Offset: 0x000A78DC
		internal void m000568(Matrix p0, enum0001f1 p1)
		{
			switch (p1)
			{
			case enum0001f1.f000aa1:
				this.f0008c7 = new Matrix();
				return;
			case enum0001f1.f000aa2:
				this.f0008c7.Multiply(p0, MatrixOrder.Prepend);
				return;
			case enum0001f1.f000aa3:
				this.f0008c7.Multiply(p0, MatrixOrder.Append);
				return;
			case enum0001f1.f000a43:
				this.m000567(p0);
				return;
			default:
				return;
			}
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000A9734 File Offset: 0x000A7934
		private static SizeF m000569(SizeF p0)
		{
			float num = Math.Abs(p0.Width);
			float num2 = Math.Abs(p0.Height);
			float num3 = (num < num2) ? num : num2;
			num = (float)Math.Sign(p0.Width) * num3;
			num2 = (float)Math.Sign(p0.Height) * num3;
			return new SizeF(num, num2);
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x000A978C File Offset: 0x000A798C
		// (set) Token: 0x06001FC2 RID: 8130 RVA: 0x000A97A8 File Offset: 0x000A79A8
		internal Region p000128
		{
			get
			{
				if (this.f0008c9 == null)
				{
					this.f0008c9 = new Region();
				}
				return this.f0008c9;
			}
			set
			{
				this.f0008c9 = value;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x000A97B4 File Offset: 0x000A79B4
		internal bool p000129
		{
			get
			{
				return this.f0008c9 != null;
			}
		}

		// Token: 0x04001A16 RID: 6678
		internal Matrix f0008b5;

		// Token: 0x04001A17 RID: 6679
		private readonly c00017f f000129;

		// Token: 0x04001A18 RID: 6680
		private RectangleF f0008b6;

		// Token: 0x04001A19 RID: 6681
		private enum000276 f0008b7;

		// Token: 0x04001A1A RID: 6682
		private enum000277 f0008b8;

		// Token: 0x04001A1B RID: 6683
		private Color f0008b9;

		// Token: 0x04001A1C RID: 6684
		private Color f0008ba;

		// Token: 0x04001A1D RID: 6685
		private enum000278 f0008bb;

		// Token: 0x04001A1E RID: 6686
		private int f0008bc;

		// Token: 0x04001A1F RID: 6687
		private enum00019c f0008bd;

		// Token: 0x04001A20 RID: 6688
		private enum000279 f0008be;

		// Token: 0x04001A21 RID: 6689
		private enum00027a f0008bf;

		// Token: 0x04001A22 RID: 6690
		private enum00027b f0008c0;

		// Token: 0x04001A23 RID: 6691
		private enum00027c f0008c1;

		// Token: 0x04001A24 RID: 6692
		private enum00027d f0008c2;

		// Token: 0x04001A25 RID: 6693
		private enum00027e f0008c3;

		// Token: 0x04001A26 RID: 6694
		private enum0001e3 f0008c4;

		// Token: 0x04001A27 RID: 6695
		private int f0008c5;

		// Token: 0x04001A28 RID: 6696
		private int f0008c6;

		// Token: 0x04001A29 RID: 6697
		private Matrix f0008c7;

		// Token: 0x04001A2A RID: 6698
		private Matrix f0008c8;

		// Token: 0x04001A2B RID: 6699
		private Region f0008c9;

		// Token: 0x04001A2C RID: 6700
		private c0001fd f0008ca;

		// Token: 0x04001A2D RID: 6701
		private c000281 f0008cb;

		// Token: 0x04001A2E RID: 6702
		private c0001d8 f0008cc;

		// Token: 0x04001A2F RID: 6703
		private Pen f0008cd;

		// Token: 0x04001A30 RID: 6704
		private Brush f0008ce;

		// Token: 0x04001A31 RID: 6705
		private c0001d4 f0008cf;

		// Token: 0x04001A32 RID: 6706
		private SizeF f0008d0;

		// Token: 0x04001A33 RID: 6707
		private bool f0008d1;

		// Token: 0x04001A34 RID: 6708
		private c0001d5 f000160 = new c0001d5();
	}
}
