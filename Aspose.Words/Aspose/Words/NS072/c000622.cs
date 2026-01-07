using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005A8 RID: 1448
	internal class c000622
	{
		// Token: 0x06003803 RID: 14339 RVA: 0x0012FB08 File Offset: 0x0012DD08
		public c000622(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.f000560 = stream;
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x0012FB28 File Offset: 0x0012DD28
		public Stream p000110
		{
			get
			{
				return this.f000560;
			}
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x0012FB30 File Offset: 0x0012DD30
		public void m000011()
		{
			this.f000560.Close();
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x0012FB40 File Offset: 0x0012DD40
		public void m000006(byte p0)
		{
			this.f000560.WriteByte(p0);
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x0012FB50 File Offset: 0x0012DD50
		public void m000006(string p0)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.f000560.WriteByte((byte)p0[i]);
			}
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x0012FB84 File Offset: 0x0012DD84
		public void m000006(string p0, object p1)
		{
			this.m000006(string.Format(CultureInfo.InvariantCulture, p0, new object[]
			{
				p1
			}));
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x0012FBB0 File Offset: 0x0012DDB0
		public void m000006(string p0, object p1, object p2)
		{
			this.m000006(string.Format(CultureInfo.InvariantCulture, p0, new object[]
			{
				p1,
				p2
			}));
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x0012FBE0 File Offset: 0x0012DDE0
		public void m000006(string p0, object p1, object p2, object p3)
		{
			this.m000006(string.Format(CultureInfo.InvariantCulture, p0, new object[]
			{
				p1,
				p2,
				p3
			}));
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x0012FC14 File Offset: 0x0012DE14
		public void m000006(byte[] p0, int p1, int p2)
		{
			this.f000560.Write(p0, p1, p2);
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x0012FC24 File Offset: 0x0012DE24
		public void m001137(string p0)
		{
			this.m000006(p0);
			this.m000006(" ");
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x0012FC38 File Offset: 0x0012DE38
		public void m001137(string p0, object p1)
		{
			this.m000006(p0, p1);
			this.m000006(" ");
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x0012FC50 File Offset: 0x0012DE50
		public void m001137(string p0, object p1, object p2)
		{
			this.m000006(p0, p1, p2);
			this.m000006(" ");
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x0012FC68 File Offset: 0x0012DE68
		public void m0007c7()
		{
			this.m000006("\r\n");
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x0012FC78 File Offset: 0x0012DE78
		public void m0007c7(string p0)
		{
			this.m000006(p0);
			this.m0007c7();
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x0012FC88 File Offset: 0x0012DE88
		public void m0007c7(string p0, object p1)
		{
			this.m0007c7(string.Format(CultureInfo.InvariantCulture, p0, new object[]
			{
				p1
			}));
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x0012FCB4 File Offset: 0x0012DEB4
		public void m0007c7(string p0, object p1, object p2)
		{
			this.m0007c7(string.Format(CultureInfo.InvariantCulture, p0, new object[]
			{
				p1,
				p2
			}));
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x0012FCE4 File Offset: 0x0012DEE4
		public void m001138()
		{
			this.m000006("<<");
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x0012FCF4 File Offset: 0x0012DEF4
		public void m001139()
		{
			this.m000006(">>");
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x0012FD04 File Offset: 0x0012DF04
		public void m00113a(string p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			this.m000006(p0);
			this.m000006(" ");
			this.m000006(p1);
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x0012FD28 File Offset: 0x0012DF28
		public void m00113a(string p0, bool p1)
		{
			this.m00113a(p0, p1.ToString().ToLower());
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x0012FD40 File Offset: 0x0012DF40
		public void m00113a(string p0, bool[] p1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p1.Length; i++)
			{
				stringBuilder.Append(p1[i].ToString().ToLower());
				if (i != p1.Length - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			this.m00113a(p0, c000622.m001148(stringBuilder.ToString()));
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x0012FDA0 File Offset: 0x0012DFA0
		public void m00113a(string p0, float[] p1)
		{
			this.m00113a(p0, c000622.m001148(c000622.m001145(p1)));
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x0012FDB4 File Offset: 0x0012DFB4
		public void m00113b(string p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			this.m000006(p0);
			this.m000006("(");
			this.m000006(254);
			this.m000006(byte.MaxValue);
			foreach (int p2 in p1)
			{
				this.m00113d(p2);
			}
			this.m000006(")");
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x0012FE20 File Offset: 0x0012E020
		public void m00113a(string p0, RectangleF p1)
		{
			this.m00113a(p0, c000622.m001143(p1));
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x0012FE30 File Offset: 0x0012E030
		public void m00113a(string p0, DateTime p1)
		{
			if (p1 == DateTime.MinValue)
			{
				return;
			}
			this.m00113a(p0, c000622.m001140(p1));
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x0012FE50 File Offset: 0x0012E050
		public void m00113a(string p0, int p1)
		{
			this.m00113a(p0, p1.ToString());
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x0012FE60 File Offset: 0x0012E060
		public void m00113a(string p0, float p1)
		{
			this.m00113a(p0, c000622.m001144(p1));
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x0012FE70 File Offset: 0x0012E070
		public void m00113c(string p0)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.m00113c((byte)p0[i]);
			}
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x0012FE9C File Offset: 0x0012E09C
		public void m00113c(byte[] p0)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.m00113c(p0[i]);
			}
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x0012FEC0 File Offset: 0x0012E0C0
		public void m00113d(int p0)
		{
			this.m00113c((byte)(p0 >> 8 & 255));
			this.m00113c((byte)(p0 & 255));
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x0012FEE0 File Offset: 0x0012E0E0
		public void m00113c(byte p0)
		{
			if (p0 != 13)
			{
				switch (p0)
				{
				case 40:
				case 41:
					break;
				default:
					if (p0 != 92)
					{
						this.m000006(p0);
						return;
					}
					break;
				}
				this.m000006(92);
				this.m000006(p0);
				return;
			}
			this.m000006("\\015");
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x0012FF30 File Offset: 0x0012E130
		public static string m00113e(string p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			for (int i = 0; i < p0.Length; i++)
			{
				stringBuilder.Append(c000622.m00113f((byte)p0[i]));
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x0012FF88 File Offset: 0x0012E188
		public static string m00113f(byte p0)
		{
			string text = "";
			if (p0 != 13)
			{
				switch (p0)
				{
				case 40:
				case 41:
					break;
				default:
					if (p0 != 92)
					{
						return text + (char)p0;
					}
					break;
				}
				text = "\\";
				text += (char)p0;
			}
			else
			{
				text = "\\015";
			}
			return text;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x0012FFE4 File Offset: 0x0012E1E4
		public static string m001140(DateTime p0)
		{
			return string.Format("(D:{0:yyyyMMddHHmmss}Z)", p0);
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x0012FFF8 File Offset: 0x0012E1F8
		public static string m001141(PointF p0)
		{
			return string.Format("{0} {1}", c000622.m001144(p0.X), c000622.m001144(p0.Y));
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x0013001C File Offset: 0x0012E21C
		public static string m001142(PointF[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				stringBuilder.Append(c000622.m001141(p0[i]));
				if (i < p0.Length - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x00130070 File Offset: 0x0012E270
		public static string m001143(RectangleF p0)
		{
			return string.Format("[{0} {1} {2} {3}]", new object[]
			{
				c000622.m001144(p0.Left),
				c000622.m001144(p0.Top),
				c000622.m001144(p0.Right),
				c000622.m001144(p0.Bottom)
			});
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x001300CC File Offset: 0x0012E2CC
		public static string m001144(float p0)
		{
			return p0.ToString("0.########", CultureInfo.InvariantCulture);
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x001300E0 File Offset: 0x0012E2E0
		public static string m001145(float[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				stringBuilder.Append(c000622.m001144(p0[i]));
				if (i < p0.Length - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x0013012C File Offset: 0x0012E32C
		public static string m001146(Color p0)
		{
			return string.Format("{0} {1} {2}", c000622.m001144((float)p0.R / 255f), c000622.m001144((float)p0.G / 255f), c000622.m001144((float)p0.B / 255f));
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x0013017C File Offset: 0x0012E37C
		public static string m001147(string p0)
		{
			return "(" + p0 + ")";
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x00130190 File Offset: 0x0012E390
		public static string m001148(string p0)
		{
			return "[ " + p0 + " ]";
		}

		// Token: 0x04002876 RID: 10358
		private readonly Stream f000560;
	}
}
