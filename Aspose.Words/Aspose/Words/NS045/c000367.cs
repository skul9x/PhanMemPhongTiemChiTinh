using System;
using System.Drawing;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS037;

namespace Aspose.Words.NS045
{
	// Token: 0x020003C0 RID: 960
	internal class c000367 : c00021c
	{
		// Token: 0x06002221 RID: 8737 RVA: 0x000B5158 File Offset: 0x000B3358
		protected c000367(Stream stream, Encoding encoding, bool isPrettyFormat) : base(stream, encoding, isPrettyFormat)
		{
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x000B5164 File Offset: 0x000B3364
		internal c000367(Stream stream, bool isPrettyFormat) : base(stream, isPrettyFormat)
		{
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x000B5170 File Offset: 0x000B3370
		internal void m000a33(string p0, object p1)
		{
			if (p1 == null)
			{
				return;
			}
			if (p1 is bool)
			{
				this.m000a33(p0, (bool)p1);
				return;
			}
			if (p1 is string)
			{
				this.m000a33(p0, (string)p1);
				return;
			}
			if (p1 is int)
			{
				this.m000a33(p0, (int)p1);
				return;
			}
			if (p1 is Color)
			{
				this.m000a33(p0, (Color)p1);
			}
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x000B51D8 File Offset: 0x000B33D8
		internal void m000a33(string p0, string p1)
		{
			this.m000a33(p0, p1, null);
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x000B51E4 File Offset: 0x000B33E4
		internal void m000a33(string p0, string p1, string p2)
		{
			if (c0001c3.m00064e(p1) && p1 != p2)
			{
				base.m000708(p0);
				base.m000710(c000367.m000a3d(p0) + "val", p1);
				base.m000709();
			}
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x000B521C File Offset: 0x000B341C
		internal void m000a34(string p0, string p1)
		{
			if (p1 != null)
			{
				base.m000708(p0);
				base.m000710(c000367.m000a3d(p0) + "val", p1);
				base.m000709();
			}
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x000B5248 File Offset: 0x000B3448
		internal void m000a33(string p0, Color p1)
		{
			this.m000a33(p0, c0001b6.m0005f9(p1));
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000B5258 File Offset: 0x000B3458
		internal void m000a33(string p0, int p1)
		{
			this.m000a33(p0, c000239.m00076b(p1));
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x000B5268 File Offset: 0x000B3468
		internal void m000a35(string p0, int p1)
		{
			if (p1 > 0)
			{
				this.m000a33(p0, c000239.m00076b(p1));
			}
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x000B527C File Offset: 0x000B347C
		internal virtual void m000a33(string p0, bool p1)
		{
			if (p1)
			{
				base.m00070c(p0);
				return;
			}
			this.m000a33(p0, "off");
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x000B5298 File Offset: 0x000B3498
		internal void m000a36(string p0, bool p1)
		{
			if (p1)
			{
				base.m00070c(p0);
			}
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x000B52A4 File Offset: 0x000B34A4
		internal void m000a33(string p0, int p1, int p2)
		{
			if (p1 != p2)
			{
				this.m000a33(p0, p1);
			}
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x000B52B4 File Offset: 0x000B34B4
		internal void m000a37(string p0, params object[] p1)
		{
			if (this.m000a38(p0, p1))
			{
				base.m000709();
			}
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x000B52C8 File Offset: 0x000B34C8
		internal bool m000a38(string p0, params object[] p1)
		{
			int num = p1.Length / 2;
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				object obj = p1[i * 2 + 1];
				if (obj != null && (!(obj is string) || !((string)obj == "")))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
			base.m000708(p0);
			for (int j = 0; j < num; j++)
			{
				string p2 = (string)p1[j * 2];
				object p3 = p1[j * 2 + 1];
				this.m000a3a(p2, p3);
			}
			return true;
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x000B5350 File Offset: 0x000B3550
		internal void m000a39(string p0, object p1, object p2)
		{
			if (p1 != null && !p1.Equals(p2))
			{
				this.m000a39(p0, p1);
			}
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x000B5368 File Offset: 0x000B3568
		internal void m000a39(string p0, object p1)
		{
			if (p1 is bool)
			{
				this.m000a3a(p0, ((bool)p1) ? "t" : "f");
				return;
			}
			if (p1 is Color)
			{
				this.m000a3a(p0, c000183.m0004ec((Color)p1));
				return;
			}
			this.m000a3a(p0, p1);
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x000B53BC File Offset: 0x000B35BC
		internal void m000a39(string p0, bool p1, bool p2)
		{
			if (p1 != p2)
			{
				base.m000710(p0, p1 ? "t" : "f");
			}
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x000B53D8 File Offset: 0x000B35D8
		internal void m000a3a(string p0, object p1)
		{
			if (p1 == null)
			{
				return;
			}
			if (p1 is string)
			{
				this.m000a3a(p0, (string)p1);
				return;
			}
			if (p1 is int)
			{
				this.m000a3a(p0, (int)p1);
				return;
			}
			if (p1 is double)
			{
				this.m000a3a(p0, (double)p1);
				return;
			}
			if (p1 is bool)
			{
				this.m000a3a(p0, (bool)p1);
				return;
			}
			if (p1 is Color)
			{
				this.m000a3a(p0, c0001b6.m0005f9((Color)p1));
				return;
			}
			if (p1 is DateTime)
			{
				this.m000a3a(p0, c000239.m000769((DateTime)p1));
			}
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x000B5478 File Offset: 0x000B3678
		internal void m000a3a(string p0, object p1, object p2)
		{
			if (p1 == null)
			{
				p1 = p2;
			}
			this.m000a3a(p0, p1);
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000B5488 File Offset: 0x000B3688
		internal void m000a3a(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				base.m000710(p0, p1);
			}
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000B549C File Offset: 0x000B369C
		internal void m000a3a(string p0, string p1, string p2)
		{
			if (p1 != p2)
			{
				this.m000a3a(p0, p1);
			}
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x000B54B0 File Offset: 0x000B36B0
		internal void m000a3a(string p0, Color p1)
		{
			base.m000710(p0, c0001b6.m0005f9(p1));
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000B54C0 File Offset: 0x000B36C0
		internal void m000a3a(string p0, int p1)
		{
			base.m000710(p0, c000239.m00076b(p1));
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000B54D0 File Offset: 0x000B36D0
		internal void m000a3a(string p0, double p1)
		{
			base.m000710(p0, c000239.m00076e(p1));
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x000B54E0 File Offset: 0x000B36E0
		internal virtual void m000a3a(string p0, bool p1)
		{
			base.m000710(p0, p1 ? "on" : "off");
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000B54F8 File Offset: 0x000B36F8
		internal virtual void m000a3b(string p0, bool p1)
		{
			if (p1)
			{
				base.m000710(p0, "on");
			}
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000B550C File Offset: 0x000B370C
		protected static object m000a3c(bool p0)
		{
			if (p0)
			{
				return p0;
			}
			return null;
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x000B551C File Offset: 0x000B371C
		private static string m000a3d(string p0)
		{
			int num = p0.IndexOf(':');
			if (num > 0)
			{
				return p0.Substring(0, num + 1);
			}
			return "";
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000B5548 File Offset: 0x000B3748
		internal void m000a3e(string p0, params object[] p1)
		{
			int num = p1.Length / 2;
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				Border border = (Border)p1[i * 2 + 1];
				if (border != null && !border.p0002cc)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			base.m000708(p0);
			for (int j = 0; j < num; j++)
			{
				this.m000a3f((string)p1[j * 2], (Border)p1[j * 2 + 1]);
			}
			base.m000709();
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000B55C4 File Offset: 0x000B37C4
		internal void m000a3f(string p0, Border p1)
		{
			if (p1 == null || p1.p0002cc)
			{
				return;
			}
			if (p1.LineStyle == LineStyle.None)
			{
				this.m000a37(p0, new object[]
				{
					"w:val",
					"nil"
				});
				return;
			}
			this.WriteBorderCore(p0, p1);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x000B5610 File Offset: 0x000B3810
		protected internal virtual void WriteBorderCore(string elementName, Border border)
		{
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000B5614 File Offset: 0x000B3814
		internal virtual void m000a40(Shading p0)
		{
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x000B5618 File Offset: 0x000B3818
		internal void m000a41(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				this.m000a41(p0, p1, "dxa");
			}
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000B5630 File Offset: 0x000B3830
		protected void m000a41(string p0, string p1, string p2)
		{
			this.m000a37(p0, new object[]
			{
				"w:w",
				p1,
				"w:type",
				p2
			});
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000B5664 File Offset: 0x000B3864
		internal void m000a42(string p0, string p1, string p2, string p3, string p4)
		{
			if (c0001c3.m00064e(p1) || c0001c3.m00064e(p2) || c0001c3.m00064e(p3) || c0001c3.m00064e(p4))
			{
				base.m000708(p0);
				this.m000a41("w:top", p1);
				this.m000a41("w:left", p2);
				this.m000a41("w:bottom", p3);
				this.m000a41("w:right", p4);
				base.m000709();
			}
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x000B56D4 File Offset: 0x000B38D4
		internal void m000a43(string p0, string p1, string p2)
		{
			this.m000a3a(p0, string.Format("{0},{1}", p1, p2).TrimEnd(new char[]
			{
				','
			}));
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x000B5708 File Offset: 0x000B3908
		internal void m000a43(string p0, string p1, string p2, string p3)
		{
			this.m000a3a(p0, string.Format("{0},{1},{2}", p1, p2, p3).TrimEnd(new char[]
			{
				','
			}));
		}
	}
}
