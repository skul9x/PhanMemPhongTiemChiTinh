using System;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B8 RID: 696
	internal class c0002c5
	{
		// Token: 0x06001850 RID: 6224 RVA: 0x000709A0 File Offset: 0x0006EBA0
		internal c0002c5(ShapeBase shape, c000367 builder)
		{
			this.f00012d = builder;
			this.f00012c = shape;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000709E0 File Offset: 0x0006EBE0
		internal void m000131(int p0, object p1)
		{
			switch (p0)
			{
			case 325:
				this.f000755 = (c0002a3[])p1;
				return;
			case 326:
				this.f000754 = (c0002a2[])p1;
				return;
			case 327:
			case 328:
			case 329:
			case 330:
			case 331:
			case 332:
			case 333:
			case 334:
			case 335:
			case 336:
				this.f000f0c[p0 - 327] = c0002a1.m000885(p1);
				return;
			case 337:
				this.f000f0a = (c0002a3[])p1;
				return;
			case 338:
				this.f000f0b = (int[])p1;
				return;
			case 339:
				this.f000f05 = (int)p1;
				return;
			case 340:
				this.f000f06 = (int)p1;
				return;
			case 341:
				this.f000f0e = (c000191[])p1;
				return;
			case 342:
				this.f000f0d = (c000193[])p1;
				return;
			case 343:
				this.f000f08 = true;
				this.f000f09 = (c000190)p1;
				return;
			case 344:
				this.f000f07 = c000185.m000502((enum0001ac)p1);
				return;
			default:
				switch (p0)
				{
				case 378:
					this.f000f01 = (bool)p1;
					return;
				case 379:
					this.f000f02 = (bool)p1;
					return;
				case 380:
					this.f000f00 = (bool)p1;
					return;
				case 381:
					this.f000f04 = (bool)p1;
					return;
				case 382:
					this.f000f03 = (bool)p1;
					return;
				case 383:
					this.f000eff = (bool)p1;
					return;
				default:
					if (p0 != 507)
					{
						return;
					}
					this.f000efe = (bool)p1;
					return;
				}
				break;
			}
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00070B78 File Offset: 0x0006ED78
		internal void m0008e2()
		{
			if (this.f00012c.ShapeType == ShapeType.RoundRectangle)
			{
				return;
			}
			if (this.f00012c.ShapeType == ShapeType.CustomShape)
			{
				if (this.f000f0c[0] == null)
				{
					this.f000f0c[0] = "-11796480";
				}
				if (this.f000f0c[2] == null)
				{
					this.f000f0c[2] = "5400";
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i <= 9; i++)
			{
				if (this.f000f0c[i] != null)
				{
					stringBuilder.Append(this.f000f0c[i]);
				}
				stringBuilder.Append(',');
			}
			this.f00012d.m000a39("adj", stringBuilder.ToString().TrimEnd(new char[]
			{
				','
			}));
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x00070C30 File Offset: 0x0006EE30
		internal void m0008e3()
		{
			if (this.f000755 == null || this.f000755.Length == 0)
			{
				return;
			}
			if (this.f000754 == null || this.f000754.Length == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = 0; i < this.f000754.Length; i++)
			{
				c0002a2 c0002a = this.f000754[i];
				stringBuilder.Append(c000185.m000536(c0002a.f000cda));
				int num2 = c0002a.m00089c();
				for (int j = 0; j < num2; j++)
				{
					if (num >= this.f000755.Length)
					{
						throw new InvalidOperationException(string.Intern("Not enough parameters in geometry path."));
					}
					c0002a3 c0002a2 = this.f000755[num];
					stringBuilder.Append(c0002c5.m0008e4(c0002a2.f000cdc));
					stringBuilder.Append(',');
					stringBuilder.Append(c0002c5.m0008e4(c0002a2.f000cdd));
					stringBuilder.Append(',');
					num++;
				}
				if (num2 > 0)
				{
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			this.f00012d.m000a3a("path", stringBuilder.ToString());
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x00070D60 File Offset: 0x0006EF60
		private static string m0008e4(c000182 p0)
		{
			if (p0.f00075e)
			{
				return "@" + p0.f00075f;
			}
			return p0.f00075f.ToString("#");
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x00070D94 File Offset: 0x0006EF94
		internal void m0008e5()
		{
			if (this.f000f0d != null)
			{
				this.f00012d.m000708("v:formulas");
				for (int i = 0; i < this.f000f0d.Length; i++)
				{
					c000193 p = this.f000f0d[i];
					this.f00012d.m000708("v:f");
					this.f00012d.m000710("eqn", c0002c5.m0008ee(p));
					this.f00012d.m000709();
				}
				this.f00012d.m000709();
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00070E1C File Offset: 0x0006F01C
		internal void m0008e6()
		{
			if (this.f000efe || !this.f000eff || !this.f000f00 || !this.f000f01 || !this.f000f02 || this.f000f03 || this.f000f04 || (this.f000f07 != null && this.f000f07 != "none") || (this.f000f0a != null && this.f000f0a.Length > 0) || (this.f000f0b != null && this.f000f0b.Length > 0) || this.f000f08)
			{
				this.f00012d.m000708("v:path");
				this.f00012d.m000a39("arrowok", this.f000efe, false);
				this.f00012d.m000a39("fillok", this.f000eff, true);
				this.f00012d.m000a39("strokeok", this.f000f00, true);
				this.f00012d.m000a39("shadowok", this.f000f01, true);
				this.f00012d.m000a39("o:extrusionok", this.f000f02, true);
				this.f00012d.m000a39("gradientshapeok", this.f000f03, false);
				this.f00012d.m000a39("textpathok", this.f000f04, false);
				if (this.f000f05 != 0 || this.f000f06 != 0)
				{
					this.f00012d.m000a3a("limo", string.Format("{0},{1}", this.f000f05, this.f000f06));
				}
				if (this.f000f0a != null && this.f000f0a.Length > 0 && this.f000f07 == null)
				{
					this.f00012d.m000a3a("o:connecttype", "custom");
				}
				else
				{
					this.f00012d.m000a3a("o:connecttype", this.f000f07, "none");
				}
				this.m0008e7();
				this.m0008e8();
				this.m0008e9();
				this.f00012d.m000709();
			}
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00071010 File Offset: 0x0006F210
		private void m0008e7()
		{
			if (this.f000f0a != null && this.f000f0a.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.f000f0a.Length; i++)
				{
					c0002a3 c0002a = this.f000f0a[i];
					stringBuilder.Append(c0002c5.m0008ea(c0002a.f000cdc));
					stringBuilder.Append(',');
					stringBuilder.Append(c0002c5.m0008ea(c0002a.f000cdd));
					stringBuilder.Append(';');
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				this.f00012d.m000a3a("o:connectlocs", stringBuilder.ToString());
			}
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x000710C0 File Offset: 0x0006F2C0
		private void m0008e8()
		{
			if (this.f000f0b != null && this.f000f0b.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(32);
				for (int i = 0; i < this.f000f0b.Length; i++)
				{
					int p = this.f000f0b[i];
					stringBuilder.Append(c0002a1.m00088d(p));
					stringBuilder.Append(',');
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				this.f00012d.m000a3a("o:connectangles", stringBuilder.ToString());
			}
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x00071140 File Offset: 0x0006F340
		private void m0008e9()
		{
			if (this.f000f08)
			{
				StringBuilder stringBuilder = new StringBuilder(32);
				stringBuilder.Append(c0002c5.m0008ea(this.f000f09.f0007d2));
				stringBuilder.Append(',');
				stringBuilder.Append(c0002c5.m0008ea(this.f000f09.f000098));
				stringBuilder.Append(',');
				stringBuilder.Append(c0002c5.m0008ea(this.f000f09.f0007d3));
				stringBuilder.Append(',');
				stringBuilder.Append(c0002c5.m0008ea(this.f000f09.f0007d4));
				this.f00012d.m000a3a("textboxrect", stringBuilder.ToString());
				return;
			}
			if (!this.f00012c.IsGroup && this.f00012c.HasChildNodes)
			{
				this.f00012d.m000a3a("textboxrect", "3163,3163,18437,18437");
			}
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x00071220 File Offset: 0x0006F420
		private static string m0008ea(c000182 p0)
		{
			if (p0.f00075e)
			{
				return "@" + c000239.m00076b(p0.f00075f);
			}
			return c000239.m00076b(p0.f00075f);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00071250 File Offset: 0x0006F450
		internal void m0008eb()
		{
			if (this.f000f0e != null && this.f000f0e.Length > 0)
			{
				this.f00012d.m000708("v:handles");
				for (int i = 0; i < this.f000f0e.Length; i++)
				{
					c000191 c = this.f000f0e[i];
					this.f00012d.m000708("v:h");
					this.m0008ec("position", c.f0007dc, c.f0007dd);
					if (c.f0007d9)
					{
						this.f00012d.m000710("switch", "");
					}
					if (c.f0007d8)
					{
						this.m0008ec("polar", c.f0007de, c.f0007df);
					}
					if (c.f0007d7)
					{
						this.m0008ec("map", c.f0007de, c.f0007df);
					}
					if (c.f0007d5)
					{
						this.m0008ec("radiusrange", c.f0007e0, c.f0007e1);
					}
					if (c.f0007d6)
					{
						if (c.f0007e0.f00075f != -2147483648 || c.f0007e1.f00075f != 2147483647)
						{
							this.m0008ec("xrange", c.f0007e0, c.f0007e1);
						}
						if (c.f0007e2.f00075f != -2147483648 || c.f0007e3.f00075f != 2147483647)
						{
							this.m0008ec("yrange", c.f0007e2, c.f0007e3);
						}
					}
					this.f00012d.m000709();
				}
				this.f00012d.m000709();
			}
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x00071400 File Offset: 0x0006F600
		private void m0008ec(string p0, c000182 p1, c000182 p2)
		{
			this.f00012d.m000710(p0, c0002c5.m0008ed(c0002c5.m000586(p1), c0002c5.m000586(p2)));
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00071420 File Offset: 0x0006F620
		private static string m0008ed(string p0, string p1)
		{
			return string.Format("{0},{1}", p0, p1);
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x00071430 File Offset: 0x0006F630
		private static string m000586(c000182 p0)
		{
			if (!p0.f00075e)
			{
				return p0.f00075f.ToString();
			}
			switch (p0.f00075f)
			{
			case 0:
				return "topLeft";
			case 1:
				return "bottomRight";
			case 2:
				return "center";
			default:
				if (p0.f00075f < 256)
				{
					return "@" + (p0.f00075f - 3);
				}
				return "#" + (p0.f00075f - 256);
			}
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000714C4 File Offset: 0x0006F6C4
		private static string m0008ee(c000193 p0)
		{
			if (p0.f000897 == enum000189.f0007ae && p0.f000899 == 0 && p0.f00089a == 0)
			{
				return c0002c5.m0008ef(new string[]
				{
					"val",
					c0002c5.m0008f0(p0.f000898, p0.p00010d)
				});
			}
			string text = c000185.m0004f8(p0.f000897);
			switch (p0.f000897)
			{
			case enum000189.f0007b0:
			case enum000189.f0007b2:
			case enum000189.f0007b3:
			case enum000189.f0007b6:
			case enum000189.f0007b7:
			case enum000189.f0007b8:
				return c0002c5.m0008ef(new string[]
				{
					text,
					c0002c5.m0008f0(p0.f000898, p0.p00010d),
					c0002c5.m0008f0(p0.f000899, p0.p00010e)
				});
			case enum000189.f0007b1:
			case enum000189.f0007bb:
				return c0002c5.m0008ef(new string[]
				{
					text,
					c0002c5.m0008f0(p0.f000898, p0.p00010d)
				});
			}
			return c0002c5.m0008ef(new string[]
			{
				text,
				c0002c5.m0008f0(p0.f000898, p0.p00010d),
				c0002c5.m0008f0(p0.f000899, p0.p00010e),
				c0002c5.m0008f0(p0.f00089a, p0.p00010f)
			});
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0007162C File Offset: 0x0006F82C
		private static string m0008ef(params string[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			stringBuilder.Append(p0[0]);
			for (int i = 1; i < p0.Length; i++)
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(p0[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x00071674 File Offset: 0x0006F874
		private static string m0008f0(int p0, bool p1)
		{
			if (!p1)
			{
				return c000239.m00076b(p0);
			}
			if (p0 <= 340)
			{
				switch (p0)
				{
				case 320:
					return "xcenter";
				case 321:
					return "ycenter";
				case 322:
					return "width";
				case 323:
					return "height";
				default:
					switch (p0)
					{
					case 339:
						return "xlimo";
					case 340:
						return "ylimo";
					}
					break;
				}
			}
			else
			{
				if (p0 == 508)
				{
					return "lineDrawn";
				}
				switch (p0)
				{
				case 1271:
					return "pixelLineWidth";
				case 1272:
					return "pixelWidth";
				case 1273:
					return "pixelHeight";
				case 1276:
					return "emuWidth";
				case 1277:
					return "emuHeight";
				case 1278:
					return "emuWidth2";
				case 1279:
					return "emuHeight2";
				}
			}
			if (p0 >= 1024)
			{
				return "@" + (p0 - 1024);
			}
			if (p0 >= 327 && p0 < 334)
			{
				return "#" + (p0 - 327);
			}
			throw new InvalidOperationException(string.Intern("Unrecognized operand value in the formula."));
		}

		// Token: 0x04001746 RID: 5958
		private readonly c000367 f00012d;

		// Token: 0x04001747 RID: 5959
		private readonly ShapeBase f00012c;

		// Token: 0x04001748 RID: 5960
		private bool f000efe;

		// Token: 0x04001749 RID: 5961
		private bool f000eff = true;

		// Token: 0x0400174A RID: 5962
		private bool f000f00 = true;

		// Token: 0x0400174B RID: 5963
		private bool f000f01 = true;

		// Token: 0x0400174C RID: 5964
		private bool f000f02 = true;

		// Token: 0x0400174D RID: 5965
		private bool f000f03;

		// Token: 0x0400174E RID: 5966
		private bool f000f04;

		// Token: 0x0400174F RID: 5967
		private int f000f05;

		// Token: 0x04001750 RID: 5968
		private int f000f06;

		// Token: 0x04001751 RID: 5969
		private string f000f07;

		// Token: 0x04001752 RID: 5970
		private bool f000f08;

		// Token: 0x04001753 RID: 5971
		private c000190 f000f09;

		// Token: 0x04001754 RID: 5972
		private c0002a3[] f000f0a;

		// Token: 0x04001755 RID: 5973
		private int[] f000f0b;

		// Token: 0x04001756 RID: 5974
		private c0002a3[] f000755;

		// Token: 0x04001757 RID: 5975
		private c0002a2[] f000754;

		// Token: 0x04001758 RID: 5976
		private readonly string[] f000f0c = new string[10];

		// Token: 0x04001759 RID: 5977
		private c000193[] f000f0d;

		// Token: 0x0400175A RID: 5978
		private c000191[] f000f0e;
	}
}
