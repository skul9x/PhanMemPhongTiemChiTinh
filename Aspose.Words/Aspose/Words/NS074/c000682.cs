using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;
using Aspose.Words.NS040;
using Aspose.Words.NS068;
using Aspose.Words.NS073;

namespace Aspose.Words.NS074
{
	// Token: 0x0200060B RID: 1547
	internal class c000682
	{
		// Token: 0x06003B12 RID: 15122 RVA: 0x0013BF10 File Offset: 0x0013A110
		internal c000682(c000683 xpsContext, int pageNumber, float width, float height)
		{
			xpsContext.p00054a = this;
			this.f001d85 = xpsContext;
			this.f001d81 = pageNumber;
			this.m001132(width, height);
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x0013BF38 File Offset: 0x0013A138
		internal void m001133()
		{
			this.f001d89.m000709();
			this.f001d89.m000707();
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x0013BF50 File Offset: 0x0013A150
		internal void m001207(c0005f9 p0)
		{
			this.f001d89.m000708("Canvas");
			if (p0.p000495 != null)
			{
				this.f001d89.m000710("FixedPage.NavigateUri", this.m00120c(p0.p000495));
			}
			if (p0.p000489 != null)
			{
				this.f001d89.m000710("RenderTransform", c000686.m00121b(p0.p000489));
			}
			if (p0.p00048a != null)
			{
				c000687 c = new c000687();
				this.f001d89.m000710("Clip", c.m001221(p0.p00048a));
			}
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x0013BFE0 File Offset: 0x0013A1E0
		internal void m0011a1()
		{
			this.f001d89.m000709();
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x0013BFF0 File Offset: 0x0013A1F0
		internal void m001208(c0005f1 p0)
		{
			c000688.m001208(this.f001d89, this.f001d85, p0);
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x0013C004 File Offset: 0x0013A204
		internal void m0011a3()
		{
			c000688.m0011a3(this.f001d89);
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x0013C014 File Offset: 0x0013A214
		internal void m001209(c0005fa p0)
		{
			this.f001d89.m000708("Path");
			if (p0.p000495 != null)
			{
				this.f001d89.m000710("FixedPage.NavigateUri", this.m00120c(p0.p000495));
			}
			PointF p0001ed = p0.p0001ed;
			PointF pointF = new PointF(p0.p0001ed.X + p0.p00013c.Width, p0.p0001ed.Y);
			PointF pointF2 = new PointF(p0.p0001ed.X + p0.p00013c.Width, p0.p0001ed.Y + p0.p00013c.Height);
			PointF pointF3 = new PointF(p0.p0001ed.X, p0.p0001ed.Y + p0.p00013c.Height);
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f2.m000063(new c0005f3(new PointF[]
			{
				p0001ed,
				pointF,
				pointF2,
				pointF3
			}));
			c0005f.m000063(c0005f2);
			c000687 c = new c000687();
			this.f001d89.m000710("Data", c.m001221(c0005f));
			this.f001d89.m000708("Path.Fill");
			c000689.m001223(this.f001d89, this.f001d85, p0);
			this.f001d89.m000709();
			this.f001d89.m000709();
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x0013C1CC File Offset: 0x0013A3CC
		internal void m00120a(c0005ef p0)
		{
			c00066d c00066d = c000685.m001215(p0.p000237);
			string text = this.f001d89.m000712(p0.Text);
			text = this.f001d85.m00120e(c00066d, text);
			if (c0001c3.m00064e(text))
			{
				text = (text.StartsWith("{") ? ("{}" + text) : text);
				this.f001d89.m000708("Glyphs");
				this.f001d89.m000710("OriginX", c000686.m001144(p0.p0001ed.X));
				this.f001d89.m000710("OriginY", c000686.m001144(p0.p0001ed.Y));
				this.f001d89.m000710("UnicodeString", text);
				Color p = p0.p0000e8.IsEmpty ? (p0.p00069b.IsEmpty ? Color.Black : p0.p00069b) : p0.p0000e8;
				this.f001d89.m000710("Fill", c000686.m001146(p));
				this.f001d89.m000710("FontRenderingEmSize", c000686.m001144(p0.p000237.p00013c));
				string p2 = this.f001d85.m00120d(c00066d);
				this.f001d89.m000710("FontUri", p2);
				enum00068c enum00068c = this.m00120b(p0.p000237, c00066d);
				if (!enum00068c.Equals(enum00068c.f0000e3))
				{
					this.f001d89.m000710("StyleSimulations", enum00068c.ToString());
				}
				if (p0.p000489 != null)
				{
					this.f001d89.m000710("RenderTransform", c000686.m00121b(p0.p000489));
				}
				if (p0.p00048a != null)
				{
					c000687 c = new c000687();
					this.f001d89.m000710("Clip", c.m001221(p0.p00048a));
				}
				if (p0.p000495 != null)
				{
					this.f001d89.m000710("FixedPage.NavigateUri", this.m00120c(p0.p000495));
				}
				this.f001d89.m000709();
			}
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x0013C3E0 File Offset: 0x0013A5E0
		internal void m001203(c0005fb p0)
		{
			this.f001d89.m000708("Path");
			this.f001d89.m000710("Name", this.f001d85.m0011ae(p0.p0000a1));
			this.f001d89.m000710("Data", string.Format("M {0}", c000686.m001141(p0.p0001ed)));
			this.f001d89.m000710("Fill", c000686.m001146(Color.Empty));
			this.f001d89.m000709();
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x0013C468 File Offset: 0x0013A668
		private enum00068c m00120b(c0001d4 p0, c00066d p1)
		{
			enum00068c result = enum00068c.f0000e3;
			if (!p1.p0000ce.Equals(p0.p0000ce))
			{
				if (p0.p00013d && p0.p00013e)
				{
					result = enum00068c.f001d9a;
				}
				else if (p0.p00013d)
				{
					result = enum00068c.f001d99;
				}
				else if (p0.p00013e)
				{
					result = enum00068c.f001d98;
				}
			}
			return result;
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x0013C4C0 File Offset: 0x0013A6C0
		private void m001132(float p0, float p1)
		{
			this.f001d88 = new c0001f2(string.Format("/Documents/1/Pages/{0}.fpage", this.f001d81), "application/vnd.ms-package.xps-fixedpage+xml");
			this.f001d85.p000549.p000089.m000063(this.f001d88);
			this.f001d89 = new c00021c(this.f001d88.p0000a4, true);
			this.f001d89.m000706("FixedPage");
			this.f001d89.m000710("xmlns", "http://schemas.microsoft.com/xps/2005/06");
			this.f001d89.m000710("xmlns:x", "http://schemas.microsoft.com/xps/2005/06/resourcedictionary-key");
			this.f001d89.m000710("xml:lang", "en-us");
			this.f001d89.m000710("Width", c000686.m00121a((double)p0));
			this.f001d89.m000710("Height", c000686.m00121a((double)p1));
			this.f001d89.m000710("Name", string.Format("Page{0}", this.f001d81));
			if (c0001c3.m00064e(this.f001d85.p000264.p00054b))
			{
				this.f001d89.p000185.WriteComment(string.Format("Generated by {0}", this.f001d85.p000264.p00054b));
			}
			this.f001d89.m000708("Canvas");
			Matrix matrix = new Matrix();
			matrix.Scale(1.3333334f, 1.3333334f);
			this.f001d89.m000710("RenderTransform", c000686.m00121b(matrix));
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x0013C644 File Offset: 0x0013A844
		private string m00120c(c0005f8 p0)
		{
			if (!p0.p000494)
			{
				return p0.p000138;
			}
			return string.Format("../FixedDocument.fdoc#{0}", this.f001d85.m0011ae(p0.p000138));
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003B1E RID: 15134 RVA: 0x0013C670 File Offset: 0x0013A870
		internal c0001f2 p000548
		{
			get
			{
				return this.f001d88;
			}
		}

		// Token: 0x04002B04 RID: 11012
		private readonly int f001d81;

		// Token: 0x04002B05 RID: 11013
		private readonly c000683 f001d85;

		// Token: 0x04002B06 RID: 11014
		private c0001f2 f001d88;

		// Token: 0x04002B07 RID: 11015
		private c00021c f001d89;
	}
}
