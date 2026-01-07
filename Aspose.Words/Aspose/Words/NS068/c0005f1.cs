using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS050;

namespace Aspose.Words.NS068
{
	// Token: 0x02000579 RID: 1401
	internal class c0005f1 : c0005ec, i0005f0
	{
		// Token: 0x060035BA RID: 13754 RVA: 0x00125248 File Offset: 0x00123448
		public c0005f1()
		{
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00125250 File Offset: 0x00123450
		public c0005f1(Pen pen)
		{
			this.f0008cd = new c0003c8(pen);
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x00125264 File Offset: 0x00123464
		// (set) Token: 0x060035BD RID: 13757 RVA: 0x0012527C File Offset: 0x0012347C
		public Pen p000111
		{
			get
			{
				if (this.f0008cd != null)
				{
					return this.f0008cd.p00029e;
				}
				return null;
			}
			set
			{
				this.f0008cd = ((value == null) ? null : new c0003c8(value));
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x00125290 File Offset: 0x00123490
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x001252A8 File Offset: 0x001234A8
		public Brush p000112
		{
			get
			{
				if (this.f0008ce != null)
				{
					return this.f0008ce.p00029f;
				}
				return null;
			}
			set
			{
				this.f0008ce = ((value == null) ? null : c0005f1.m001074(value));
			}
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x001252BC File Offset: 0x001234BC
		protected internal static c0003c9 m001074(Brush p0)
		{
			c0003c9 result = null;
			string name;
			if ((name = p0.GetType().Name) != null)
			{
				if (!(name == "SolidBrush"))
				{
					if (!(name == "HatchBrush"))
					{
						if (!(name == "LinearGradientBrush"))
						{
							if (!(name == "TextureBrush"))
							{
								if (name == "PathGradientBrush")
								{
									result = new c0003cf((PathGradientBrush)p0);
								}
							}
							else
							{
								result = new c0003cb((TextureBrush)p0);
							}
						}
						else
						{
							result = new c0003ce((LinearGradientBrush)p0);
						}
					}
					else
					{
						result = new c0003cd((HatchBrush)p0);
					}
				}
				else
				{
					result = new c0003ca((SolidBrush)p0);
				}
			}
			return result;
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x060035C1 RID: 13761 RVA: 0x00125368 File Offset: 0x00123568
		// (set) Token: 0x060035C2 RID: 13762 RVA: 0x00125370 File Offset: 0x00123570
		public c0005f1 p00048a
		{
			get
			{
				return this.f001afb;
			}
			set
			{
				this.f001afb = value;
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x0012537C File Offset: 0x0012357C
		// (set) Token: 0x060035C4 RID: 13764 RVA: 0x00125394 File Offset: 0x00123594
		public Matrix p000489
		{
			get
			{
				if (this.f001afc != null)
				{
					return this.f001afc.p0002a0;
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this.f001afc = null;
					return;
				}
				this.f001afc = new c0003cc(value);
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x001253B0 File Offset: 0x001235B0
		// (set) Token: 0x060035C6 RID: 13766 RVA: 0x001253B8 File Offset: 0x001235B8
		public FillMode p00011b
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

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x001253C4 File Offset: 0x001235C4
		public bool p00048b
		{
			get
			{
				c0005f2 c0005f = (base.p000006 > 0) ? ((c0005f2)base.get_p000013(base.p000006 - 1)) : null;
				return c0005f != null && c0005f.p00048c;
			}
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x001253FC File Offset: 0x001235FC
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitPathStart(this);
			base.Accept(visitor);
			visitor.VisitPathEnd(this);
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x00125414 File Offset: 0x00123614
		protected override bool CanInsert(c0005eb node)
		{
			return node is c0005f2 || base.CanInsert(node);
		}

		// Token: 0x060035CA RID: 13770 RVA: 0x00125428 File Offset: 0x00123628
		public static c0005f1 m001075(PointF[] p0, bool p1)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f.m000063(c0005f2.m001075(p0, p1));
			return c0005f;
		}

		// Token: 0x060035CB RID: 13771 RVA: 0x0012544C File Offset: 0x0012364C
		public static c0005f1 m001076(RectangleF p0)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f.m000063(c0005f2.m001076(p0));
			return c0005f;
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x00125470 File Offset: 0x00123670
		public static c0005f1 m001077(PointF p0, PointF p1)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f.m000063(c0005f2.m001077(p0, p1));
			return c0005f;
		}

		// Token: 0x060035CD RID: 13773 RVA: 0x00125494 File Offset: 0x00123694
		public void m000027(Matrix p0)
		{
			foreach (object obj in this)
			{
				c0005f2 c0005f = (c0005f2)obj;
				c0005f.m000027(p0);
			}
		}

		// Token: 0x0400276E RID: 10094
		private c0003c8 f0008cd;

		// Token: 0x0400276F RID: 10095
		private c0003c9 f0008ce;

		// Token: 0x04002770 RID: 10096
		private c0005f1 f001afb;

		// Token: 0x04002771 RID: 10097
		private c0003cc f001afc;

		// Token: 0x04002772 RID: 10098
		private FillMode f0008bd;
	}
}
