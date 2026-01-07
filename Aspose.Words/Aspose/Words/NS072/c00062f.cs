using System;
using System.Drawing.Drawing2D;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B4 RID: 1460
	internal class c00062f : c000623
	{
		// Token: 0x060038B5 RID: 14517 RVA: 0x001319F4 File Offset: 0x0012FBF4
		public c00062f(c000624 context, bool isWriteLength1) : base(context)
		{
			this.f001bde = isWriteLength1;
			this.f000560 = new MemoryStream();
			this.f0000c2 = new c000622(this.f000560);
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x060038B6 RID: 14518 RVA: 0x00131A20 File Offset: 0x0012FC20
		internal Stream p000110
		{
			get
			{
				return this.f000560;
			}
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x00131A28 File Offset: 0x0012FC28
		internal void m000006(string p0)
		{
			this.f0000c2.m000006(p0);
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x00131A38 File Offset: 0x0012FC38
		internal void m000006(string p0, object p1)
		{
			this.f0000c2.m000006(p0, p1);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x00131A48 File Offset: 0x0012FC48
		internal void m000006(string p0, object p1, object p2)
		{
			this.f0000c2.m000006(p0, p1, p2);
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x00131A58 File Offset: 0x0012FC58
		public void m0007c7(string p0)
		{
			this.f0000c2.m0007c7(p0);
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x00131A68 File Offset: 0x0012FC68
		internal void m0007c7(string p0, object p1)
		{
			this.f0000c2.m0007c7(p0, p1);
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x00131A78 File Offset: 0x0012FC78
		internal void m0007c7(string p0, object p1, object p2)
		{
			this.f0000c2.m0007c7(p0, p1, p2);
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x00131A88 File Offset: 0x0012FC88
		internal void m001137(string p0)
		{
			this.f0000c2.m001137(p0);
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x00131A98 File Offset: 0x0012FC98
		internal void m001137(string p0, object p1)
		{
			this.f0000c2.m001137(p0, p1);
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x00131AA8 File Offset: 0x0012FCA8
		internal void m001137(string p0, object p1, object p2)
		{
			this.f0000c2.m001137(p0, p1, p2);
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x00131AB8 File Offset: 0x0012FCB8
		internal void m000006(byte[] p0, int p1, int p2)
		{
			this.f0000c2.m000006(p0, p1, p2);
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x00131AC8 File Offset: 0x0012FCC8
		internal void m0000a5(byte p0)
		{
			this.f0000c2.m000006(p0);
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x00131AD8 File Offset: 0x0012FCD8
		internal void m00116d(float p0, float p1, float p2, float p3, float p4, float p5, string p6)
		{
			this.m001137(string.Format("{0} {1} {2} {3} {4} {5} {6}", new object[]
			{
				c000622.m001144(p0),
				c000622.m001144(p1),
				c000622.m001144(p2),
				c000622.m001144(p3),
				c000622.m001144(p4),
				c000622.m001144(p5),
				p6
			}));
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x00131B3C File Offset: 0x0012FD3C
		internal void m00116d(float[] p0, string p1)
		{
			this.m00116d(p0[0], p0[1], p0[2], p0[3], p0[4], p0[5], p1);
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x00131B64 File Offset: 0x0012FD64
		internal void m00116d(Matrix p0, string p1)
		{
			this.m00116d(p0.Elements, p1);
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x00131B74 File Offset: 0x0012FD74
		internal void m0007c3(string p0)
		{
			this.f0000c2.m00113c(p0);
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x00131B84 File Offset: 0x0012FD84
		public void m00113d(int p0)
		{
			this.f0000c2.m00113d(p0);
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x00131B94 File Offset: 0x0012FD94
		internal virtual void m001162(c000621 p0)
		{
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x00131B98 File Offset: 0x0012FD98
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			this.m001162(writer);
			c000630 c = new c000630(this.f000129);
			writer.m00113a("/Length", c.p0004e4);
			if (this.f001bde)
			{
				writer.m00113a("/Length1", c.p0004e4);
			}
			c000631 c2 = this.m00116e();
			if (c2 != null)
			{
				c2.m001162(writer);
			}
			writer.m001139();
			writer.m0007c7("stream");
			long num;
			if (c2 != null)
			{
				num = writer.p000110.Length;
				c2.m00116f(this.f000560, writer.p000110);
				num = writer.p000110.Length - num;
			}
			else
			{
				this.f000560.WriteTo(writer.p000110);
				num = this.f000560.Length;
			}
			writer.m0007c7();
			writer.m0007c7("endstream");
			writer.m0013e5();
			c.p00001b = num;
			c.WriteToPdf(writer);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x00131C84 File Offset: 0x0012FE84
		internal virtual c000631 m00116e()
		{
			if (this.f000129.p0004ea)
			{
				return null;
			}
			if (this.f000560.Length < 200L)
			{
				return null;
			}
			switch (this.f000129.p0004e8.p0004d5)
			{
			case enum00061c.f0000e3:
				return null;
			case enum00061c.f0006c9:
				return new c00063a();
			case enum00061c.f0006ca:
				return new c000635();
			case enum00061c.f001ba2:
				return new c000632();
			default:
				throw new InvalidOperationException("Unknown text compression filter type.");
			}
		}

		// Token: 0x040028AE RID: 10414
		private readonly MemoryStream f000560;

		// Token: 0x040028AF RID: 10415
		private readonly c000622 f0000c2;

		// Token: 0x040028B0 RID: 10416
		private readonly bool f001bde;
	}
}
