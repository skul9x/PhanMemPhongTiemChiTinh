using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS068;
using Aspose.Words.NS069;
using Aspose.Words.NS071;

namespace Aspose.Words.NS027
{
	// Token: 0x020002DA RID: 730
	internal class c0002d8 : c0002d4
	{
		// Token: 0x060019B6 RID: 6582 RVA: 0x00076F70 File Offset: 0x00075170
		internal c0002d8(c00057e part) : base(part)
		{
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x00076F7C File Offset: 0x0007517C
		static c0002d8()
		{
			Bitmap bitmap = new Bitmap(100, 100);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.None;
			graphics.PageUnit = GraphicsUnit.Pixel;
			graphics.Clear(Color.WhiteSmoke);
			graphics.DrawRectangle(Pens.Red, 1, 1, 98, 98);
			using (Font font = new Font("Tahoma", 8f))
			{
				graphics.DrawString("Image", font, Brushes.Coral, new RectangleF(0f, 0f, 100f, 100f));
			}
			MemoryStream memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, ImageFormat.Png);
			c0002d8.f000f6a = new byte[(int)memoryStream.Length];
			Array.Copy(memoryStream.GetBuffer(), c0002d8.f000f6a, c0002d8.f000f6a.Length);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x00077054 File Offset: 0x00075254
		internal override void m0005dd(c0002d0 p0)
		{
			p0.m00092d(this);
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x00077060 File Offset: 0x00075260
		internal SizeF p000241
		{
			get
			{
				if (this.f00010d.IsEmpty)
				{
					this.f00010d = new SizeF(c000603.m00109b(base.p000027.p000239), c000603.m00109b(base.p000027.p000308));
				}
				return this.f00010d;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x000770A0 File Offset: 0x000752A0
		internal byte[] p00003d
		{
			get
			{
				Shape shape = (Shape)((c0005ac)this.f000f20).f000ca6;
				if (!shape.ImageData.HasImage)
				{
					return new byte[1];
				}
				return shape.ImageData.ToByteArray();
			}
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000770E4 File Offset: 0x000752E4
		public c0005f9 m000931(c0000ba p0)
		{
			this.f000f6b = this.m000932(this.p000242);
			c000615 c = new c000615();
			c0005f9 result = c.m000931(this.p000243, new c000617(this.m000934), p0);
			this.f000f6b = null;
			return result;
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0007712C File Offset: 0x0007532C
		private Hashtable m000932(c0005ac p0)
		{
			Hashtable hashtable = new Hashtable();
			this.m000933(p0, hashtable);
			return hashtable;
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x00077148 File Offset: 0x00075348
		private void m000933(c0005ac p0, Hashtable p1)
		{
			if (NodeType.GroupShape == p0.f000ca6.NodeType)
			{
				c0005b2 c0005b = (c0005b2)p0.p00065f.get_p000013(StoryType.Textbox);
				c0005b.p000407.Reset();
				while (c0005b.p000407.MoveNext())
				{
					if (c0005b.p000407.p000200)
					{
						return;
					}
					this.m000933((c0005ac)c0005b.p000407.Current, p1);
				}
			}
			else if (p0.f000ca6.HasChildNodes)
			{
				p1.Add(p0.f000ca6, p0.p00065f.get_p000013(StoryType.Textbox));
			}
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x000771DC File Offset: 0x000753DC
		private c0005f9 m000934(Shape p0, SizeF p1, object p2)
		{
			c0005b2 c0005b = this.f000f6b[p0] as c0005b2;
			if (c0005b == null)
			{
				return null;
			}
			c0005b.p0003f9.p000434.p00043a = (c0000ba)p2;
			c0005b4 c0005b2 = c0005b.m000fb9(p1);
			return (c0005f9)c0005b2.p0003f6;
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0007722C File Offset: 0x0007542C
		private c0005ac p000242
		{
			get
			{
				return (c0005ac)this.f000f20;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x0007723C File Offset: 0x0007543C
		private ShapeBase p000243
		{
			get
			{
				return this.p000242.f000ca6;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x0007724C File Offset: 0x0007544C
		internal bool p000244
		{
			get
			{
				return this.p000243.NodeType == NodeType.Shape && ((Shape)this.p000243).HasImage && !this.p000243.HasChildNodes;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x00077280 File Offset: 0x00075480
		internal override PointF p0001ed
		{
			get
			{
				if (base.p000027.p00027b.p000326 == WrapType.Inline)
				{
					return base.p0001ed;
				}
				PointF result = c000603.m00109b(base.p000027.m000f33());
				result.Y += this.p000241.Height;
				return result;
			}
		}

		// Token: 0x040017D2 RID: 6098
		private SizeF f00010d;

		// Token: 0x040017D3 RID: 6099
		private static readonly byte[] f000f6a;

		// Token: 0x040017D4 RID: 6100
		private Hashtable f000f6b;
	}
}
