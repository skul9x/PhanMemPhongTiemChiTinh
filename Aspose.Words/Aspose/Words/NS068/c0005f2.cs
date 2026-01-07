using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS068
{
	// Token: 0x0200057A RID: 1402
	internal class c0005f2 : c0005ec
	{
		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x001254F0 File Offset: 0x001236F0
		// (set) Token: 0x060035D0 RID: 13776 RVA: 0x001254F8 File Offset: 0x001236F8
		public bool p00048c
		{
			get
			{
				return this.f001afd;
			}
			set
			{
				this.f001afd = value;
			}
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x00125504 File Offset: 0x00123704
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitPathFigureStart(this);
			base.Accept(visitor);
			visitor.VisitPathFigureEnd(this);
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x0012551C File Offset: 0x0012371C
		public static c0005f2 m001075(PointF[] p0, bool p1)
		{
			c0005f2 c0005f = new c0005f2();
			c0005f.p00048c = p1;
			c0005f.m001079(p0);
			return c0005f;
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x00125540 File Offset: 0x00123740
		public static c0005f2 m001077(PointF p0, PointF p1)
		{
			c0005f2 c0005f = new c0005f2();
			c0005f.m00107a(p0, p1);
			return c0005f;
		}

		// Token: 0x060035D4 RID: 13780 RVA: 0x0012555C File Offset: 0x0012375C
		public static c0005f2 m001076(RectangleF p0)
		{
			c0005f2 c0005f = new c0005f2();
			c0005f.p00048c = true;
			c0005f.m00107b(p0);
			return c0005f;
		}

		// Token: 0x060035D5 RID: 13781 RVA: 0x00125580 File Offset: 0x00123780
		public static c0005f2 m001078(PointF[] p0)
		{
			c0005f2 c0005f = new c0005f2();
			c0005f.p00048c = false;
			c0005f.m00107c(p0);
			return c0005f;
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x001255A4 File Offset: 0x001237A4
		public void m001079(PointF[] p0)
		{
			c0005f3 p = new c0005f3(p0);
			base.m000063(p);
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x001255C0 File Offset: 0x001237C0
		public void m00107a(PointF p0, PointF p1)
		{
			base.m000063(new c0005f3
			{
				p000101 = 
				{
					p0,
					p1
				}
			});
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x00125600 File Offset: 0x00123800
		public void m00107b(RectangleF p0)
		{
			base.m000063(new c0005f3
			{
				p000101 = 
				{
					new PointF(p0.Left, p0.Top),
					new PointF(p0.Right, p0.Top),
					new PointF(p0.Right, p0.Bottom),
					new PointF(p0.Left, p0.Bottom)
				}
			});
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x001256AC File Offset: 0x001238AC
		public void m00107c(PointF[] p0)
		{
			int num = p0.Length;
			for (int i = 0; i < num - 3; i += 3)
			{
				PointF[] array = new PointF[4];
				for (int j = 0; j < 4; j++)
				{
					array[j] = p0[i + j];
				}
				c0005f6 p = new c0005f6(array);
				base.m000063(p);
			}
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x0012570C File Offset: 0x0012390C
		public void m00107d(c0005ea p0)
		{
			c0005f7[] array = p0.m00106f();
			foreach (c0005f7 bezier in array)
			{
				c0005f6 p = new c0005f6(bezier);
				base.m000063(p);
			}
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x00125750 File Offset: 0x00123950
		protected override bool CanInsert(c0005eb node)
		{
			return node is c0005f6 || node is c0005f3 || base.CanInsert(node);
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x00125770 File Offset: 0x00123970
		public void m000027(Matrix p0)
		{
			foreach (object obj in this)
			{
				i0005f4 i0005f = (i0005f4)obj;
				i0005f.m000027(p0);
			}
		}

		// Token: 0x04002773 RID: 10099
		private bool f001afd;
	}
}
