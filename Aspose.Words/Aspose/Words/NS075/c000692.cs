using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS075
{
	// Token: 0x0200061B RID: 1563
	internal class c000692 : c0005ed
	{
		// Token: 0x06003B82 RID: 15234 RVA: 0x0013DBB8 File Offset: 0x0013BDB8
		public void m000931(c0005eb p0, Graphics p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("node");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("graphics");
			}
			if (p1.PageUnit != GraphicsUnit.Point)
			{
				throw new ArgumentException(string.Intern("PageUnit of the Graphics object must be points."), "graphics");
			}
			if (p1.PageScale != 1f)
			{
				throw new ArgumentException(string.Intern("PageScale of the Graphics object must be 1."), "graphics");
			}
			this.f001dbc = p1;
			p0.Accept(this);
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x0013DC34 File Offset: 0x0013BE34
		public SizeF m00122e(c0005ee p0, Graphics p1, float p2, float p3, float p4)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("page");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("graphics");
			}
			if (p4 <= 0f)
			{
				throw new ArgumentOutOfRangeException("scale");
			}
			Matrix matrix = c000692.m001230(p1, p2, p3);
			matrix.Scale(p4, p4);
			this.m001231(p0, p1, matrix);
			PointF pointF = c000692.m001233(new PointF(p0.p0000e9, p0.p0000b3), p1);
			return new SizeF(pointF.X * p4, pointF.Y * p4);
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x0013DCC0 File Offset: 0x0013BEC0
		public float m00122f(c0005ee p0, Graphics p1, float p2, float p3, float p4, float p5)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("page");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("graphics");
			}
			if (p4 <= 0f)
			{
				throw new ArgumentOutOfRangeException("width");
			}
			if (p5 <= 0f)
			{
				throw new ArgumentOutOfRangeException("height");
			}
			Matrix matrix = c000692.m001230(p1, p2, p3);
			PointF pointF = c000692.m001232(new PointF(p4, p5), p1);
			float val = pointF.X / p0.p0000e9;
			float val2 = pointF.Y / p0.p0000b3;
			float num = Math.Min(val, val2);
			matrix.Scale(num, num);
			this.m001231(p0, p1, matrix);
			return num;
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x0013DD68 File Offset: 0x0013BF68
		private static Matrix m001230(Graphics p0, float p1, float p2)
		{
			Matrix transform = p0.Transform;
			PointF pointF = c000692.m001232(new PointF(transform.OffsetX, transform.OffsetY), p0);
			float[] elements = transform.Elements;
			Matrix matrix = new Matrix(elements[0], elements[1], elements[2], elements[3], pointF.X, pointF.Y);
			PointF pointF2 = c000692.m001232(new PointF(p1, p2), p0);
			matrix.Translate(pointF2.X, pointF2.Y);
			return matrix;
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x0013DDE0 File Offset: 0x0013BFE0
		private void m001231(c0005eb p0, Graphics p1, Matrix p2)
		{
			Matrix transform = p1.Transform;
			p1.Transform = p2;
			GraphicsUnit pageUnit = p1.PageUnit;
			p1.PageUnit = GraphicsUnit.Point;
			float pageScale = p1.PageScale;
			p1.PageScale = 1f;
			this.m000931(p0, p1);
			p1.PageScale = pageScale;
			p1.PageUnit = pageUnit;
			p1.Transform = transform;
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x0013DE38 File Offset: 0x0013C038
		private static PointF m001232(PointF p0, Graphics p1)
		{
			switch (p1.PageUnit)
			{
			case GraphicsUnit.World:
			case GraphicsUnit.Point:
				break;
			case GraphicsUnit.Display:
				p0.X = (float)c00026e.m0007f8((double)p0.X, 96.0);
				p0.Y = (float)c00026e.m0007f8((double)p0.Y, 96.0);
				break;
			case GraphicsUnit.Pixel:
				p0.X = (float)c00026e.m0007f8((double)p0.X, (double)p1.DpiX);
				p0.Y = (float)c00026e.m0007f8((double)p0.Y, (double)p1.DpiY);
				break;
			case GraphicsUnit.Inch:
				p0.X = (float)c00026e.m0007fb((double)p0.X);
				p0.Y = (float)c00026e.m0007fb((double)p0.Y);
				break;
			case GraphicsUnit.Document:
				p0.X = (float)c00026e.m0007f8((double)p0.X, 300.0);
				p0.Y = (float)c00026e.m0007f8((double)p0.Y, 300.0);
				break;
			case GraphicsUnit.Millimeter:
				p0.X = (float)c00026e.m0007fd((double)p0.X);
				p0.Y = (float)c00026e.m0007fd((double)p0.Y);
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown graphics unit."));
			}
			return new PointF(p0.X * p1.PageScale, p0.Y * p1.PageScale);
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x0013DFC0 File Offset: 0x0013C1C0
		private static PointF m001233(PointF p0, Graphics p1)
		{
			PointF pointF = c000692.m001232(new PointF(1f, 1f), p1);
			return new PointF(p0.X / pointF.X, p0.Y / pointF.Y);
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x0013E008 File Offset: 0x0013C208
		public override void VisitGlyphs(c0005ef glyphs)
		{
			if (glyphs.p000237.p00013c < 0.1f)
			{
				return;
			}
			this.m0011ab(glyphs);
			PointF pointF = new PointF(glyphs.p0001ed.X, glyphs.p0001ed.Y - glyphs.p000237.p000140);
			if (glyphs.p0000e8 != Color.Empty)
			{
				Brush brush = new SolidBrush(glyphs.p0000e8);
				this.f001dbc.DrawString(glyphs.Text, glyphs.p000237.p000142, brush, pointF, c0001d5.p000143);
			}
			if (glyphs.p00069b != Color.Empty)
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				Font p = glyphs.p000237.p000142;
				graphicsPath.AddString(glyphs.Text, p.FontFamily, (int)p.Style, glyphs.p000237.p00013c, pointF, c0001d5.p000143);
				Pen pen = new Pen(glyphs.p00069b);
				this.f001dbc.DrawPath(pen, graphicsPath);
			}
			this.m0011ac(glyphs);
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x0013E114 File Offset: 0x0013C314
		public override void VisitCanvasStart(c0005f9 canvas)
		{
			this.m0011ab(canvas);
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x0013E120 File Offset: 0x0013C320
		public override void VisitCanvasEnd(c0005f9 canvas)
		{
			this.m0011ac(canvas);
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x0013E12C File Offset: 0x0013C32C
		public override void VisitPathStart(c0005f1 path)
		{
			this.m0011ab(path);
			this.f001c76.VisitPathStart(path);
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x0013E144 File Offset: 0x0013C344
		public override void VisitPathEnd(c0005f1 path)
		{
			this.f001c76.VisitPathEnd(path);
			if (path.p000112 != null)
			{
				this.f001dbc.FillPath(path.p000112, this.f001c76.p000552);
			}
			if (path.p000111 != null)
			{
				this.f001dbc.DrawPath(path.p000111, this.f001c76.p000552);
			}
			this.m0011ac(path);
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x0013E1AC File Offset: 0x0013C3AC
		public override void VisitPathFigureStart(c0005f2 pathFigure)
		{
			this.f001c76.VisitPathFigureStart(pathFigure);
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x0013E1BC File Offset: 0x0013C3BC
		public override void VisitPathFigureEnd(c0005f2 pathFigure)
		{
			this.f001c76.VisitPathFigureEnd(pathFigure);
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x0013E1CC File Offset: 0x0013C3CC
		public override void VisitPolyLineSegment(c0005f3 segment)
		{
			this.f001c76.VisitPolyLineSegment(segment);
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x0013E1DC File Offset: 0x0013C3DC
		public override void VisitBezierSegment(c0005f6 segment)
		{
			this.f001c76.VisitBezierSegment(segment);
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x0013E1EC File Offset: 0x0013C3EC
		public override void VisitImage(c0005fa imageNode)
		{
			try
			{
				using (Image image = Image.FromStream(new MemoryStream(imageNode.p00003d)))
				{
					this.f001dbc.DrawImage(image, imageNode.p0001ed.X, imageNode.p0001ed.Y, imageNode.p00013c.Width, imageNode.p00013c.Height);
				}
			}
			catch (object obj)
			{
			}
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x0013E27C File Offset: 0x0013C47C
		private void m0011ab(i0005f0 p0)
		{
			if (c000601.m001082(p0))
			{
				this.f001dbd.Push(this.f001dbc.Transform.Clone());
				this.f001dbc.MultiplyTransform(p0.p000489);
			}
			if (c000601.m001083(p0))
			{
				this.f001dbe.Push(this.f001dbc.Clip.Clone());
				p0.p00048a.Accept(this.f001c76);
				this.f001dbc.SetClip(this.f001c76.p000552, CombineMode.Intersect);
			}
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x0013E308 File Offset: 0x0013C508
		private void m0011ac(i0005f0 p0)
		{
			if (c000601.m001083(p0))
			{
				this.f001dbc.Clip = (Region)this.f001dbe.Pop();
			}
			if (c000601.m001082(p0))
			{
				this.f001dbc.Transform = (Matrix)this.f001dbd.Pop();
			}
		}

		// Token: 0x04002B5A RID: 11098
		private Graphics f001dbc;

		// Token: 0x04002B5B RID: 11099
		private readonly c000693 f001c76 = new c000693();

		// Token: 0x04002B5C RID: 11100
		private readonly Stack f001dbd = new Stack();

		// Token: 0x04002B5D RID: 11101
		private readonly Stack f001dbe = new Stack();
	}
}
