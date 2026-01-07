using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS003;
using Aspose.Words.NS008;
using Aspose.Words.NS011;
using Aspose.Words.NS012;
using Aspose.Words.NS014;
using Aspose.Words.NS055;

namespace Aspose.Words.NS021
{
	// Token: 0x0200029A RID: 666
	internal class c0000b7
	{
		// Token: 0x060016CE RID: 5838 RVA: 0x00063BD8 File Offset: 0x00061DD8
		internal c0000b7(c000096 docWriter)
		{
			this.f0004df = docWriter;
			this.f0004de = new c000057(docWriter.p00001f);
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x00063C04 File Offset: 0x00061E04
		internal VisitorAction m0001bf(GroupShape p0)
		{
			this.m0001c5(p0);
			return VisitorAction.Continue;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x00063C10 File Offset: 0x00061E10
		internal VisitorAction m0001c0(GroupShape p0)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x00063C14 File Offset: 0x00061E14
		internal VisitorAction m0001c1(Shape p0)
		{
			this.m0001c5(p0);
			if (p0.HasChildNodes)
			{
				this.m0001c3(p0);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x00063C30 File Offset: 0x00061E30
		internal VisitorAction m0001c2(Shape p0)
		{
			if (p0.HasChildNodes)
			{
				this.m0001c4(p0);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x00063C44 File Offset: 0x00061E44
		private void m0001c3(Shape p0)
		{
			this.f0004df.m0001d3(c00002c.m00005e(this.f0004df.p000078));
			c00001e c00001e = new c00001e();
			c00001e.f001df9 = 1;
			c00001e.f001dfc = -1;
			c00001e.f000370 = p0.p0000a6;
			int num = this.f0004df.m0012ae(c00001e);
			c000019 c = new c000019();
			c.f001df6 = num;
			this.f0004df.m0012af(c);
			int num2 = Convert.ToInt32(num + 1 << 16);
			if (p0.p0001bb)
			{
				p0.OleFormat.p0002e8 = num2;
				return;
			}
			p0.p0001ad = num2;
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x00063CDC File Offset: 0x00061EDC
		private void m0001c4(Shape p0)
		{
			Paragraph paragraph = new Paragraph(p0.Document);
			paragraph.Accept(this.f0004df);
			this.f0004df.m0001d4();
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x00063D10 File Offset: 0x00061F10
		private void m0001c5(ShapeBase p0)
		{
			if (p0.IsInline)
			{
				this.m0001c6(p0);
				return;
			}
			this.m0001cd(p0);
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00063D2C File Offset: 0x00061F2C
		private void m0001c6(ShapeBase p0)
		{
			ShapeType shapeType = p0.ShapeType;
			if (shapeType != ShapeType.OleObject)
			{
				if (shapeType == ShapeType.Image)
				{
					this.m0001c7((Shape)p0);
					return;
				}
				if (shapeType != ShapeType.OleControl)
				{
					if (p0.p00061f)
					{
						this.m0001c9(p0);
						return;
					}
					this.m0001cb(p0);
					return;
				}
			}
			this.m0001ca((Shape)p0);
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x00063D88 File Offset: 0x00061F88
		private void m0001c7(Shape p0)
		{
			if (p0.p00062d)
			{
				this.f0004df.m0012a8(FieldType.FieldHyperlink, c0000b7.f0004e0);
				c0004d5 c0004d = new c0004d5(p0.p00062e, p0.p00062f, p0.ScreenTip, p0.Target);
				this.f0004df.m0001d9(c0004d.ToString(), c0000b7.f0004e0);
				this.f0004df.m0012a9(c0000b7.f0004e0);
			}
			if (p0.ImageData.IsLink)
			{
				this.m0001c8(p0);
			}
			else
			{
				this.m0001cb(p0);
			}
			if (p0.p00062d)
			{
				this.f0004df.m0012ac(FieldType.FieldHyperlink, c0000b7.f0004e0, true);
			}
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x00063E2C File Offset: 0x0006202C
		private void m0001c8(Shape p0)
		{
			this.f0004df.m0012a8(FieldType.FieldIncludePicture, c0000b7.f0004e0);
			string text = string.Format(" INCLUDEPICTURE {0} \\* MERGEFORMAT ", c00007f.m00013b(p0.ImageData.SourceFullName));
			if (p0.ImageData.IsLinkOnly)
			{
				text += "\\d ";
			}
			this.f0004df.m0001d9(text, c0000b7.f0004e0);
			this.f0004df.m0012a9(c0000b7.f0004e0);
			this.m0001cb(p0);
			this.f0004df.m0012ac(FieldType.FieldIncludePicture, c0000b7.f0004e0, true);
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x00063EBC File Offset: 0x000620BC
		private void m0001c9(ShapeBase p0)
		{
			this.f0004df.m0012a8(FieldType.FieldShape, c0000b7.f0004e0);
			this.f0004df.m0001d9(" SHAPE  \\* MERGEFORMAT ", c0000b7.f0004e0);
			this.f0004df.m0012a9(c0000b7.f0004e0);
			this.m0001ce(p0);
			this.m0001cb(p0);
			this.f0004df.m0012ac(FieldType.FieldShape, c0000b7.f0004e0, true);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x00063F24 File Offset: 0x00062124
		private void m0001ca(Shape p0)
		{
			ShapeType shapeType = p0.ShapeType;
			FieldType p;
			string p2;
			if (shapeType != ShapeType.OleObject)
			{
				if (shapeType != ShapeType.OleControl)
				{
					throw new InvalidOperationException(string.Intern("Unexpected shape type."));
				}
				p = FieldType.FieldOCX;
				p2 = c0004cb.m000c9b(p0.OleFormat.ProgId);
			}
			else if (p0.OleFormat.IsLink)
			{
				p = FieldType.FieldLink;
				p2 = c0004e0.m000c9b(p0.OleFormat);
			}
			else
			{
				p = FieldType.FieldEmbed;
				p2 = c0004df.m000c9b(p0.OleFormat.ProgId);
			}
			this.f0004df.m0012a8(p, c0000b7.f0004e0);
			this.f0004df.m0001d9(p2, c0000b7.f0004e0);
			c0001f0 p0002e = p0.OleFormat.p0002e7;
			if (p0002e != null)
			{
				this.f0004df.m0012aa(c0000b7.f0004e0, p0002e.p0000a6);
				if (p0002e.p000167 && p0002e.p000163 != null)
				{
					this.m0001cc(p0002e);
				}
				else
				{
					this.m0001cb(p0);
				}
			}
			else
			{
				this.f0004df.m0012aa(c0000b7.f0004e0, 0);
				this.m0001cb(p0);
			}
			this.f0004df.m0012ac(p, c0000b7.f0004e0, true);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x00064038 File Offset: 0x00062238
		private void m0001cb(ShapeBase p0)
		{
			Stream baseStream = this.f0004df.p00056d.BaseStream;
			BinaryWriter p00056d = this.f0004df.p00056d;
			int num = (int)baseStream.Position;
			c00005c c00005c = new c00005c();
			c00005c.f0000dc = true;
			c00005c.f0000e0 = num;
			c0001fe p = p0.p00061f ? c0000b7.f0004e0 : p0.p00017e;
			this.f0004df.m0001d9(ControlChar.f0008eb, p, c00005c);
			c00022e c00022e = new c00022e(p0);
			c00022e.m000006(p00056d);
			if (p0.CanHaveImage)
			{
				Shape shape = (Shape)p0;
				if (shape.ImageData.IsLinkOnly)
				{
					c00002c.m000050(shape.ImageData.SourceFullName, p00056d, false, false);
				}
			}
			c00025c.m0001c6(p0, p00056d);
			int num2 = (int)baseStream.Position;
			c00022e.f000b22 = num2 - num;
			baseStream.Position = (long)num;
			c00022e.m000006(p00056d);
			baseStream.Position = (long)num2;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x00064120 File Offset: 0x00062320
		private void m0001cc(c0001f0 p0)
		{
			c00005c c00005c = new c00005c();
			c00005c.f0000dc = true;
			c00005c.f0000df = true;
			c00005c.f0000e0 = p0.p0000a6;
			this.f0004df.m0001d9(ControlChar.f0008eb, c0000b7.f0004e0, c00005c);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00064164 File Offset: 0x00062364
		private void m0001cd(ShapeBase p0)
		{
			if (p0.IsTopLevel)
			{
				this.m0001ce(p0);
			}
			if (p0.p0001bb)
			{
				Shape shape = (Shape)p0;
				this.m0001c3(shape);
				Paragraph paragraph = new Paragraph(p0.Document);
				this.f0004df.VisitParagraphStart(paragraph);
				WrapType wrapType = shape.WrapType;
				shape.WrapType = WrapType.Inline;
				this.m0001ca(shape);
				shape.WrapType = wrapType;
				this.f0004df.VisitParagraphEnd(paragraph);
				this.m0001c4(shape);
			}
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000641E0 File Offset: 0x000623E0
		private void m0001ce(ShapeBase p0)
		{
			this.f0004de.m0000c6(p0, c00002c.m00005f(this.f0004df.p000078));
			c000023 p = new c000023(p0);
			this.f0004df.m0012ad(p);
			this.f0004df.m0001d9(c0000b8.f0004fb, p0.p00017e, c000096.f001e3e);
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00064238 File Offset: 0x00062438
		internal c000057 p000077
		{
			get
			{
				return this.f0004de;
			}
		}

		// Token: 0x0400160F RID: 5647
		private readonly c000096 f0004df;

		// Token: 0x04001610 RID: 5648
		private readonly c000057 f0004de;

		// Token: 0x04001611 RID: 5649
		private static readonly c0001fe f0004e0 = new c0001fe();
	}
}
