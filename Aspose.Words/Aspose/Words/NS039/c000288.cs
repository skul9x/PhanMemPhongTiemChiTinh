using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS039
{
	// Token: 0x02000374 RID: 884
	internal class c000288 : c00017c
	{
		// Token: 0x06002047 RID: 8263 RVA: 0x000AB9FC File Offset: 0x000A9BFC
		internal c000288(c00017f player)
		{
			this.f000129 = player;
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000ABA38 File Offset: 0x000A9C38
		internal override void m0004c5(PointF p0, string p1)
		{
			this.m000867(p0, p1);
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000ABA44 File Offset: 0x000A9C44
		internal override void m0004b7(PointF p0, string p1)
		{
			this.m000867(p0, p1);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000ABA50 File Offset: 0x000A9C50
		internal override void m0004c3(PointF p0, Color p1)
		{
			this.m00086c(p0, this.m00086b());
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000ABA60 File Offset: 0x000A9C60
		internal override void m0004ba(PointF p0)
		{
			float p = this.m00086b();
			this.m00086d(new PointF[]
			{
				this.f000129.p0000fe,
				p0
			}, p);
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000ABAA8 File Offset: 0x000A9CA8
		internal override void m0004c1(RectangleF p0)
		{
			this.m000868(p0);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000ABAB4 File Offset: 0x000A9CB4
		internal override void m0004b8(RectangleF p0)
		{
			this.m000868(p0);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000ABAC0 File Offset: 0x000A9CC0
		internal override void m0004b9(c00017d p0, Pen p1, Brush p2)
		{
			this.m000868(p0.p000132);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000ABAD0 File Offset: 0x000A9CD0
		internal override void m0004be(PointF[] p0)
		{
			this.m00086d(p0, this.m00086b());
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000ABAE0 File Offset: 0x000A9CE0
		internal override void m0004bc(PointF[] p0)
		{
			this.m00086d(p0, this.m00086b());
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x000ABAF0 File Offset: 0x000A9CF0
		internal override void m0004c0(PointF[][] p0)
		{
			this.m00086e(p0, this.m00086b());
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000ABB00 File Offset: 0x000A9D00
		internal override void m0004bd(PointF[] p0)
		{
			this.m00086d(p0, this.m00086b());
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000ABB10 File Offset: 0x000A9D10
		internal override void m0004bf(PointF[][] p0)
		{
			this.m00086e(p0, this.m00086b());
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000ABB20 File Offset: 0x000A9D20
		internal override void m0004b4(RectangleF p0, PointF p1, PointF p2)
		{
			this.m000869(p0, p1, p2);
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000ABB2C File Offset: 0x000A9D2C
		internal override void m0004b6(RectangleF p0)
		{
			this.m000868(p0);
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000ABB38 File Offset: 0x000A9D38
		internal override void m0004bb(RectangleF p0, PointF p1, PointF p2)
		{
			this.m000869(p0, p1, p2);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000ABB44 File Offset: 0x000A9D44
		internal override void m0004b5(RectangleF p0, PointF p1, PointF p2)
		{
			this.m000869(p0, p1, p2);
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x000ABB50 File Offset: 0x000A9D50
		internal override void m0004c2(RectangleF p0, SizeF p1)
		{
			this.m000868(p0);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x000ABB5C File Offset: 0x000A9D5C
		internal override void m0004c4(RectangleF p0, RectangleF p1, byte[] p2)
		{
			this.m000868(p1);
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000ABB68 File Offset: 0x000A9D68
		internal override void m0004c6(RectangleF p0, RectangleF p1, Matrix p2, Color p3, enum000196 p4, byte[] p5)
		{
			c000288.m000866();
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000ABB70 File Offset: 0x000A9D70
		internal override void m0004c7()
		{
			c000288.m000866();
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000ABB78 File Offset: 0x000A9D78
		internal override void m0004c8()
		{
			c000288.m000866();
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000ABB80 File Offset: 0x000A9D80
		internal override void m0004c9()
		{
			c000288.m000866();
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000ABB88 File Offset: 0x000A9D88
		internal override void m0004ca()
		{
			c000288.m000866();
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000ABB90 File Offset: 0x000A9D90
		internal override void m0004cb()
		{
			c000288.m000866();
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000ABB98 File Offset: 0x000A9D98
		internal override void m0004cc()
		{
			c000288.m000866();
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000ABBA0 File Offset: 0x000A9DA0
		internal override void m0004cd()
		{
			c000288.m000866();
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000ABBA8 File Offset: 0x000A9DA8
		internal override void m0004ce(enum000199 p0)
		{
			c000288.m000866();
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000ABBB0 File Offset: 0x000A9DB0
		internal override void m0004cf(enum00019c p0)
		{
			c000288.m000866();
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000ABBB8 File Offset: 0x000A9DB8
		private static void m000866()
		{
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000ABBBC File Offset: 0x000A9DBC
		private void m000867(PointF p0, string p1)
		{
			c00019d p0000fc = this.f000129.p0000fc;
			RectangleF rectangleF = new RectangleF(p0, p0000fc.m000559(p1));
			rectangleF.Width += (float)(p0000fc.p00011e * p1.Length);
			Matrix matrix = p0000fc.m000560(ref p0, rectangleF.Size, p0000fc.p000114);
			rectangleF.Location = p0;
			PointF[] array = new PointF[]
			{
				new PointF(rectangleF.X, rectangleF.Y),
				new PointF(rectangleF.X + rectangleF.Width, rectangleF.Y),
				new PointF(rectangleF.X, rectangleF.Y + rectangleF.Height),
				new PointF(rectangleF.X + rectangleF.Width, rectangleF.Y + rectangleF.Height)
			};
			matrix.TransformPoints(array);
			this.m00086f(array, 0f);
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000ABCDC File Offset: 0x000A9EDC
		private void m000868(RectangleF p0)
		{
			float p = this.m00086b();
			this.m00086d(new PointF[]
			{
				new PointF(p0.X, p0.Y),
				new PointF(p0.X + p0.Width, p0.Y + p0.Height)
			}, p);
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x000ABD50 File Offset: 0x000A9F50
		private void m000869(RectangleF p0, PointF p1, PointF p2)
		{
			float p3 = this.m00086b();
			this.m00086d(new PointF[]
			{
				p1,
				p2
			}, p3);
			PointF pointF = new PointF(p0.X, p0.Y);
			PointF pointF2 = new PointF(p0.X + p0.Width, p0.Y + p0.Height);
			PointF pointF3 = new PointF((pointF.X + pointF2.X) / 2f, (pointF.Y + pointF2.Y) / 2f);
			p1.X -= pointF3.X;
			p1.Y -= pointF3.Y;
			p2.X -= pointF3.X;
			p2.Y -= pointF3.Y;
			int num = c000288.m00086a(p1);
			int num2 = c000288.m00086a(p2);
			switch (num)
			{
			case 1:
				switch (num2)
				{
				case 1:
					if (p2.X < p1.X && p2.Y < p1.Y)
					{
						return;
					}
					this.m00086c(new PointF(pointF2.X, pointF3.Y), p3);
					break;
				case 2:
					goto IL_1B2;
				case 3:
					goto IL_198;
				case 4:
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown quarter."));
				}
				this.m00086c(new PointF(pointF3.X, pointF2.Y), p3);
				IL_198:
				this.m00086c(new PointF(pointF.X, pointF3.Y), p3);
				IL_1B2:
				this.m00086c(new PointF(pointF3.X, pointF.Y), p3);
				return;
			case 2:
				switch (num2)
				{
				case 1:
					break;
				case 2:
					if (p2.X < p1.X && p2.Y > p1.Y)
					{
						return;
					}
					this.m00086c(new PointF(pointF3.X, pointF.Y), p3);
					break;
				case 3:
					goto IL_270;
				case 4:
					goto IL_256;
				default:
					throw new InvalidOperationException(string.Intern("Unknown quarter."));
				}
				this.m00086c(new PointF(pointF2.X, pointF3.Y), p3);
				IL_256:
				this.m00086c(new PointF(pointF3.X, pointF2.Y), p3);
				IL_270:
				this.m00086c(new PointF(pointF.X, pointF3.Y), p3);
				return;
			case 3:
				switch (num2)
				{
				case 1:
					goto IL_314;
				case 2:
					break;
				case 3:
					if (p2.X > p1.X && p2.Y > p1.Y)
					{
						return;
					}
					this.m00086c(new PointF(pointF.X, pointF3.Y), p3);
					break;
				case 4:
					goto IL_32E;
				default:
					throw new InvalidOperationException(string.Intern("Unknown quarter."));
				}
				this.m00086c(new PointF(pointF3.X, pointF.Y), p3);
				IL_314:
				this.m00086c(new PointF(pointF2.X, pointF3.Y), p3);
				IL_32E:
				this.m00086c(new PointF(pointF3.X, pointF2.Y), p3);
				return;
			case 4:
				switch (num2)
				{
				case 1:
					goto IL_3EC;
				case 2:
					goto IL_3D2;
				case 3:
					break;
				case 4:
					if (p2.X > p1.X && p2.Y < p1.Y)
					{
						return;
					}
					this.m00086c(new PointF(pointF3.X, pointF2.Y), p3);
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown quarter."));
				}
				this.m00086c(new PointF(pointF.X, pointF3.Y), p3);
				IL_3D2:
				this.m00086c(new PointF(pointF3.X, pointF.Y), p3);
				IL_3EC:
				this.m00086c(new PointF(pointF2.X, pointF3.Y), p3);
				return;
			default:
				throw new InvalidOperationException(string.Intern("Unknown quarter."));
			}
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x000AC188 File Offset: 0x000AA388
		private static int m00086a(PointF p0)
		{
			if (p0.X > 0f && p0.Y >= 0f)
			{
				return 1;
			}
			if (p0.X <= 0f && p0.Y > 0f)
			{
				return 2;
			}
			if (p0.X < 0f && p0.Y <= 0f)
			{
				return 3;
			}
			return 4;
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x000AC1F0 File Offset: 0x000AA3F0
		private float m00086b()
		{
			Pen p = this.f000129.p0000fc.p000111;
			if (p == null)
			{
				return 0f;
			}
			return p.Width / 2f;
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000AC224 File Offset: 0x000AA424
		internal void m00086c(PointF p0, float p1)
		{
			PointF[] array = new PointF[]
			{
				p0
			};
			this.f000129.p0000fc.p000127.TransformPoints(array);
			p0 = array[0];
			this.m000870(p0, p1);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000AC274 File Offset: 0x000AA474
		internal void m00086d(PointF[] p0, float p1)
		{
			this.f000129.p0000fc.p000127.TransformPoints(p0);
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000870(p0[i], p1);
			}
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000AC2B8 File Offset: 0x000AA4B8
		internal void m00086e(PointF[][] p0, float p1)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.m00086d(p0[i], p1);
			}
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000AC2E0 File Offset: 0x000AA4E0
		internal void m00086f(PointF[] p0, float p1)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000870(p0[i], p1);
			}
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000AC310 File Offset: 0x000AA510
		private void m000870(PointF p0, float p1)
		{
			this.f000926 = Math.Min(this.f000926, p0.X - p1);
			this.f000927 = Math.Min(this.f000927, p0.Y - p1);
			this.f000928 = Math.Max(this.f000928, p0.X + p1);
			this.f000929 = Math.Max(this.f000929, p0.Y + p1);
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x000AC388 File Offset: 0x000AA588
		internal RectangleF p000132
		{
			get
			{
				return RectangleF.FromLTRB(this.f000926, this.f000927, this.f000928, this.f000929);
			}
		}

		// Token: 0x04001A64 RID: 6756
		private c00017f f000129;

		// Token: 0x04001A65 RID: 6757
		private float f000926 = float.MaxValue;

		// Token: 0x04001A66 RID: 6758
		private float f000927 = float.MaxValue;

		// Token: 0x04001A67 RID: 6759
		private float f000928 = float.MinValue;

		// Token: 0x04001A68 RID: 6760
		private float f000929 = float.MinValue;
	}
}
