using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;

namespace Aspose.Words.NS042
{
	// Token: 0x020003B0 RID: 944
	internal class c0002c3
	{
		// Token: 0x0600215D RID: 8541 RVA: 0x000B0918 File Offset: 0x000AEB18
		private c0002c3(object value, enum0002bf valueType, enum0002be CssUnitType)
		{
			this.f000a82 = value;
			this.f000ecd = valueType;
			this.f000ece = CssUnitType;
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000B0938 File Offset: 0x000AEB38
		private c0002c3(string css)
		{
			if (this.m0008d4(css))
			{
				return;
			}
			string p = css.ToLower();
			if (this.m0008d5(p))
			{
				return;
			}
			if (this.m0008d7(p))
			{
				return;
			}
			if (this.m0008d9(p))
			{
				return;
			}
			if (this.m0008da(p))
			{
				return;
			}
			this.f000a82 = css;
			this.f000ecd = enum0002bf.f000ec8;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000B0994 File Offset: 0x000AEB94
		static c0002c3()
		{
			c0002c3.f000ecf = CollectionsUtil.CreateCaseInsensitiveHashtable();
			c0002c3.f000ecf.Add("background-position", null);
			c0002c3.f000ecf.Add("background", null);
			c0002c3.f000ecf.Add("border-color", null);
			c0002c3.f000ecf.Add("border-spacing", null);
			c0002c3.f000ecf.Add("border-style", null);
			c0002c3.f000ecf.Add("border-top", null);
			c0002c3.f000ecf.Add("border-right", null);
			c0002c3.f000ecf.Add("border-bottom", null);
			c0002c3.f000ecf.Add("border-left", null);
			c0002c3.f000ecf.Add("border-width", null);
			c0002c3.f000ecf.Add("border", null);
			c0002c3.f000ecf.Add("content", null);
			c0002c3.f000ecf.Add("counter-increment", null);
			c0002c3.f000ecf.Add("counter-reset", null);
			c0002c3.f000ecf.Add("cue", null);
			c0002c3.f000ecf.Add("cursor", null);
			c0002c3.f000ecf.Add("font-family", null);
			c0002c3.f000ecf.Add("font", null);
			c0002c3.f000ecf.Add("list-style", null);
			c0002c3.f000ecf.Add("margin", null);
			c0002c3.f000ecf.Add("outline", null);
			c0002c3.f000ecf.Add("padding", null);
			c0002c3.f000ecf.Add("pause", null);
			c0002c3.f000ecf.Add("play-during", null);
			c0002c3.f000ecf.Add("quotes", null);
			c0002c3.f000ecf.Add("size", null);
			c0002c3.f000ecf.Add("text-decoration", null);
			c0002c3.f000ecf.Add("voice-family", null);
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x000B0BA0 File Offset: 0x000AEDA0
		internal static c0002c3 m0008cc(string p0)
		{
			return new c0002c3(p0, enum0002bf.f000ec8, enum0002be.f0000e3);
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x000B0BAC File Offset: 0x000AEDAC
		internal static c0002c3 m0008cd(string p0)
		{
			return new c0002c3(p0, enum0002bf.f000ec9, enum0002be.f0000e3);
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x000B0BB8 File Offset: 0x000AEDB8
		internal static c0002c3 m0008ce(double p0)
		{
			return new c0002c3(p0, enum0002bf.f000ad9, enum0002be.f0000e3);
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x000B0BC8 File Offset: 0x000AEDC8
		internal static c0002c3 m0008cf(double p0)
		{
			return new c0002c3(p0, enum0002bf.f000ecb, enum0002be.f0000e3);
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x000B0BD8 File Offset: 0x000AEDD8
		internal static c0002c3 m0008d0(double p0, enum0002be p1)
		{
			return new c0002c3(p0, enum0002bf.f000eca, p1);
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x000B0BE8 File Offset: 0x000AEDE8
		internal static c0002c3 m0008d1(Color p0)
		{
			return new c0002c3(p0, enum0002bf.f0008dd, enum0002be.f0000e3);
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000B0BF8 File Offset: 0x000AEDF8
		internal static c0002c3 m0008d2(c0002c2 p0)
		{
			return new c0002c3(p0, enum0002bf.f000b62, enum0002be.f0000e3);
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000B0C04 File Offset: 0x000AEE04
		internal static c0002c3 m0008d3(double p0, double p1, double p2, double p3, enum0002be p4)
		{
			c0002c3 c0002c = null;
			c0002c2 c0002c2 = null;
			if (p3 == p1)
			{
				if (p0 == p2)
				{
					if (p3 == p0)
					{
						c0002c = c0002c3.m0008d0(p3, p4);
					}
					else
					{
						c0002c2 = new c0002c2();
						c0002c2.Add(c0002c3.m0008d0(p0, p4));
						c0002c2.Add(c0002c3.m0008d0(p3, p4));
					}
				}
				else
				{
					c0002c2 = new c0002c2();
					c0002c2.Add(c0002c3.m0008d0(p0, p4));
					c0002c2.Add(c0002c3.m0008d0(p3, p4));
					c0002c2.Add(c0002c3.m0008d0(p2, p4));
				}
			}
			else
			{
				c0002c2 = new c0002c2();
				c0002c2.Add(c0002c3.m0008d0(p0, p4));
				c0002c2.Add(c0002c3.m0008d0(p1, p4));
				c0002c2.Add(c0002c3.m0008d0(p2, p4));
				c0002c2.Add(c0002c3.m0008d0(p3, p4));
			}
			if (c0002c == null)
			{
				c0002c = c0002c3.m0008d2(c0002c2);
			}
			return c0002c;
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000B0CD8 File Offset: 0x000AEED8
		internal static c0002c3 m000171(string p0, string p1)
		{
			if (c0002c3.m0008e1(p0))
			{
				MatchCollection matchCollection = c0002c3.f000ed1.Matches(p1);
				c0002c2 c0002c = new c0002c2(matchCollection.Count);
				foreach (object obj in matchCollection)
				{
					Match match = (Match)obj;
					c0002c.Add(new c0002c3(match.Value));
				}
				return c0002c3.m0008d2(c0002c);
			}
			return new c0002c3(p1);
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000B0D68 File Offset: 0x000AEF68
		private bool m0008d4(string p0)
		{
			if ((p0.StartsWith("'") || p0.StartsWith("\"")) && p0.Length > 1)
			{
				this.f000a82 = p0.Substring(1, p0.Length - 2);
				this.f000ecd = enum0002bf.f000ec9;
				return true;
			}
			return false;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000B0DB8 File Offset: 0x000AEFB8
		private bool m0008d5(string p0)
		{
			Match match = c0002c3.f000ed0.Match(p0);
			if (match.Success)
			{
				Group group = match.Groups["code"];
				if (group.Success)
				{
					string value = group.Value;
					if (value.Length == 6)
					{
						this.f000a82 = Color.FromArgb(-16777216 + int.Parse(value, NumberStyles.AllowHexSpecifier));
					}
					else
					{
						int num = c0001c3.m000664(value[0]);
						int num2 = c0001c3.m000664(value[1]);
						int num3 = c0001c3.m000664(value[2]);
						this.f000a82 = Color.FromArgb(num * 17, num2 * 17, num3 * 17);
					}
				}
				else
				{
					int red = c0002c3.m0008d6(match.Groups["r"].Value, match.Groups["rp"].Success);
					int green = c0002c3.m0008d6(match.Groups["g"].Value, match.Groups["gp"].Success);
					int blue = c0002c3.m0008d6(match.Groups["b"].Value, match.Groups["bp"].Success);
					this.f000a82 = Color.FromArgb(red, green, blue);
				}
				this.f000ecd = enum0002bf.f0008dd;
				return true;
			}
			if (p0.EndsWith("grey"))
			{
				p0 = p0.Substring(0, p0.Length - "grey".Length) + "gray";
			}
			Color color = Color.FromName(p0);
			if (color.ToArgb() != 0)
			{
				this.f000a82 = color;
				this.f000ecd = enum0002bf.f0008dd;
				return true;
			}
			return false;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000B0F88 File Offset: 0x000AF188
		private static int m0008d6(string p0, bool p1)
		{
			double val = double.Parse(p0, CultureInfo.InvariantCulture);
			return (int)(p1 ? (Math.Max(Math.Min(val, 100.0), 0.0) * 255.0 / 100.0) : Math.Max(Math.Min(val, 255.0), 0.0));
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000B0FF8 File Offset: 0x000AF1F8
		private bool m0008d7(string p0)
		{
			return this.m0008d8(p0, "in", enum0002be.f000ec2) || this.m0008d8(p0, "cm", enum0002be.f000ec3) || this.m0008d8(p0, "mm", enum0002be.f000ec4) || this.m0008d8(p0, "pt", enum0002be.f000ec5) || this.m0008d8(p0, "pc", enum0002be.f000ec6) || this.m0008d8(p0, "px", enum0002be.f000ec7);
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x000B106C File Offset: 0x000AF26C
		private bool m0008d8(string p0, string p1, enum0002be p2)
		{
			if (p0.EndsWith(p1))
			{
				string p3 = p0.Substring(0, p0.Length - p1.Length);
				double num;
				if (c0001c3.m000654(p3, out num))
				{
					this.f000a82 = num;
					this.f000ecd = enum0002bf.f000eca;
					this.f000ece = p2;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x000B10C0 File Offset: 0x000AF2C0
		private bool m0008d9(string p0)
		{
			if (p0.EndsWith("%"))
			{
				string p = p0.Substring(0, p0.Length - 1);
				double num;
				if (c0001c3.m000654(p, out num))
				{
					this.f000a82 = num;
					this.f000ecd = enum0002bf.f000ecb;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x000B110C File Offset: 0x000AF30C
		private bool m0008da(string p0)
		{
			double num;
			if (c0001c3.m000654(p0, out num))
			{
				this.f000a82 = num;
				this.f000ecd = enum0002bf.f000ad9;
				return true;
			}
			return false;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x000B113C File Offset: 0x000AF33C
		internal void m0008a9(StringBuilder p0)
		{
			switch (this.f000ecd)
			{
			case enum0002bf.f000ec8:
				p0.Append(this.m000017());
				return;
			case enum0002bf.f000b62:
			{
				c0002c2 c0002c = this.m0008dc();
				if (c0002c.Count > 0)
				{
					c0002c.get_p000013(0).m0008a9(p0);
					for (int i = 1; i < c0002c.Count; i++)
					{
						p0.Append(" ");
						c0002c.get_p000013(i).m0008a9(p0);
					}
					return;
				}
				break;
			}
			case enum0002bf.f000ec9:
				p0.AppendFormat("'{0}'", this.m000017());
				return;
			case enum0002bf.f0008dd:
			{
				Color color = this.m0008de();
				p0.AppendFormat("#{0:x2}{1:x2}{2:x2}", color.R, color.G, color.B);
				return;
			}
			case enum0002bf.f000ad9:
				p0.Append(c0001c3.m00065d(this.m00071d()));
				return;
			case enum0002bf.f000eca:
				p0.AppendFormat("{0}{1}", c0001c3.m00065d(this.m00071d()), c0002c3.m0008db(this.f000ece));
				return;
			case enum0002bf.f000ecb:
				p0.AppendFormat("{0}%", c0001c3.m00065d(this.m00071d()));
				break;
			default:
				return;
			}
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x000B1264 File Offset: 0x000AF464
		private static string m0008db(enum0002be p0)
		{
			switch (p0)
			{
			case enum0002be.f000ec2:
				return "in";
			case enum0002be.f000ec3:
				return "cm";
			case enum0002be.f000ec4:
				return "mm";
			case enum0002be.f000ec5:
				return "pt";
			case enum0002be.f000ec6:
				return "pc";
			case enum0002be.f000ec7:
				return "px";
			default:
				return "";
			}
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000B12C0 File Offset: 0x000AF4C0
		internal string m000017()
		{
			if (this.f000ecd == enum0002bf.f000ec8 || this.f000ecd == enum0002bf.f000ec9)
			{
				return (string)this.f000a82;
			}
			return string.Empty;
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000B12E4 File Offset: 0x000AF4E4
		internal c0002c2 m0008dc()
		{
			if (this.f000ecd == enum0002bf.f000b62)
			{
				return (c0002c2)this.f000a82;
			}
			return null;
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x000B12FC File Offset: 0x000AF4FC
		internal double m00071d()
		{
			if (this.f000ecd == enum0002bf.f000ad9 || this.f000ecd == enum0002bf.f000ecb || this.f000ecd == enum0002bf.f000eca)
			{
				return (double)this.f000a82;
			}
			return 0.0;
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x000B1330 File Offset: 0x000AF530
		internal double m000031(enum0002be p0)
		{
			if (this.f000ecd == enum0002bf.f000eca)
			{
				double p = c0002c3.m0008df((double)this.f000a82, this.f000ece);
				return c0002c3.m0008e0(p, p0);
			}
			if (this.f000ecd == enum0002bf.f000ad9)
			{
				double p2 = c0002c3.m0008df((double)this.f000a82, enum0002be.f000ec7);
				return c0002c3.m0008e0(p2, p0);
			}
			return 0.0;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x000B1394 File Offset: 0x000AF594
		internal double m0008dd(enum0002be p0, double p1)
		{
			if (this.f000ecd != enum0002bf.f000ecb)
			{
				return this.m000031(p0);
			}
			return (double)this.f000a82 * p1 / 100.0;
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000B13C0 File Offset: 0x000AF5C0
		internal Color m0008de()
		{
			if (this.f000ecd == enum0002bf.f0008dd)
			{
				return (Color)this.f000a82;
			}
			return Color.Black;
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x000B13DC File Offset: 0x000AF5DC
		internal object p000158
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x000B13E4 File Offset: 0x000AF5E4
		internal enum0002bf p0001e8
		{
			get
			{
				return this.f000ecd;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x000B13EC File Offset: 0x000AF5EC
		internal enum0002be p0001e9
		{
			get
			{
				return this.f000ece;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x000B13F4 File Offset: 0x000AF5F4
		internal bool p0001ea
		{
			get
			{
				return this.f000ecd == enum0002bf.f000eca || this.f000ecd == enum0002bf.f000ad9;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x000B140C File Offset: 0x000AF60C
		internal bool p0001eb
		{
			get
			{
				return this.f000ecd == enum0002bf.f000eca || this.f000ecd == enum0002bf.f000ad9 || this.f000ecd == enum0002bf.f000ecb;
			}
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x000B142C File Offset: 0x000AF62C
		private static double m0008df(double p0, enum0002be p1)
		{
			return p0 / c0002c3.f000ecc[(int)p1];
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x000B1438 File Offset: 0x000AF638
		private static double m0008e0(double p0, enum0002be p1)
		{
			return p0 * c0002c3.f000ecc[(int)p1];
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000B1444 File Offset: 0x000AF644
		private static bool m0008e1(string p0)
		{
			return c0002c3.f000ecf.ContainsKey(p0);
		}

		// Token: 0x04001D0B RID: 7435
		private static readonly double[] f000ecc = new double[]
		{
			1.0,
			1.0,
			2.54,
			25.4,
			72.0,
			6.0,
			96.0
		};

		// Token: 0x04001D0C RID: 7436
		private object f000a82;

		// Token: 0x04001D0D RID: 7437
		private enum0002bf f000ecd;

		// Token: 0x04001D0E RID: 7438
		private enum0002be f000ece;

		// Token: 0x04001D0F RID: 7439
		private static readonly Hashtable f000ecf;

		// Token: 0x04001D10 RID: 7440
		private static readonly Regex f000ed0 = new Regex("^((#(?<code>[0-9a-f]{3}([0-9a-f]{3})?))|(rgb\\(\\s*(?<r>[-+]?\\d+(\\.\\d*)?)(?<rp>%)?\\s*,\\s*(?<g>[-+]?\\d+(\\.\\d*)?)(?<gp>%)?\\s*,\\s*(?<b>[-+]?\\d+(\\.\\d*)?)(?<bp>%)?\\s*\\)))$", RegexOptions.Compiled);

		// Token: 0x04001D11 RID: 7441
		private static readonly Regex f000ed1 = new Regex("((rgb\\([^\\)]*\\))|(url\\([^\\)]*\\))|(\"[^\"]*\")|('[^']*')|([^\\s,/]+))");
	}
}
