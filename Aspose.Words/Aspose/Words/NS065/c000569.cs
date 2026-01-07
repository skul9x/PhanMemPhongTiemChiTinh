using System;
using System.Collections;
using System.Drawing;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS016;

namespace Aspose.Words.NS065
{
	// Token: 0x020004F2 RID: 1266
	internal class c000569
	{
		// Token: 0x06002E69 RID: 11881 RVA: 0x0010C974 File Offset: 0x0010AB74
		internal c000569(c000568 paraWriter)
		{
			this.f001a01 = paraWriter;
			this.f0019dd = new c000153(this.p0003e1.p00012c.f000adf, null, this.p0003e1.p00001f.SaveOptions.PdfExportImagesFolder, string.Empty, false, "Image file cannot be written to disk. When saving the document to a stream either PdfExportImagesFolder should be specified or custom streams should be provided via PdfExportImageSaving event handler. Please see documentation for details.");
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x0010C9E0 File Offset: 0x0010ABE0
		internal VisitorAction m0001bf(GroupShape p0)
		{
			if (this.p0003e1.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (p0.IsInline)
			{
				this.m000efb(p0);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x0010CA04 File Offset: 0x0010AC04
		internal VisitorAction m0001c0(GroupShape p0)
		{
			if (this.p0003e1.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (p0.IsInline)
			{
				this.m000efc(p0);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x0010CA28 File Offset: 0x0010AC28
		internal VisitorAction m0001c1(Shape p0)
		{
			if (this.p0003e1.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (p0.p000142.Hidden)
			{
				return VisitorAction.SkipThisNode;
			}
			if (p0.IsInline)
			{
				this.m000cf5(p0);
			}
			else if (!this.f001a04)
			{
				if (!this.m000efd(p0))
				{
					this.m000f05(p0);
				}
				return VisitorAction.SkipThisNode;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x0010CA80 File Offset: 0x0010AC80
		internal VisitorAction m0001c2(Shape p0)
		{
			if (this.p0003e1.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (p0.IsInline)
			{
				this.m000cf6(p0);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x0010CAA4 File Offset: 0x0010ACA4
		private static bool m000efa(double p0, double p1)
		{
			return Math.Abs(p0 - p1) < 0.5;
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x0010CABC File Offset: 0x0010ACBC
		private void m000efb(GroupShape p0)
		{
			this.m000eff(p0);
			this.p000277.m000abb("Canvas");
			this.p000277.m0009c8("Width", p0.Width);
			this.p000277.m0009c8("Height", p0.Height);
			Paragraph parentParagraph = p0.ParentParagraph;
			if (parentParagraph != null && parentParagraph.ParagraphFormat.KeepWithNext)
			{
				this.p000277.m0009c8("IsKeptWithNext", true);
			}
			Shape shape = p0.FirstChild as Shape;
			if (shape != null)
			{
				Point coordOrigin = p0.CoordOrigin;
				Size coordSize = p0.CoordSize;
				double left = shape.Left;
				double top = shape.Top;
				double width = shape.Width;
				double height = shape.Height;
				if (c000569.m000efa((double)coordOrigin.X, left) && c000569.m000efa((double)coordOrigin.Y, top) && c000569.m000efa((double)coordSize.Width, width) && c000569.m000efa((double)coordSize.Height, height))
				{
					this.m000f10("Border", shape);
					this.m000f12("FillColor", shape);
				}
			}
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x0010CBD4 File Offset: 0x0010ADD4
		private void m000efc(GroupShape p0)
		{
			this.p000277.m000abd();
			this.m000f00(p0);
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x0010CBE8 File Offset: 0x0010ADE8
		private bool m000efd(Shape p0)
		{
			GroupShape groupShape = c000569.m000efe(p0);
			bool flag = groupShape != null && groupShape.IsInline;
			if (flag)
			{
				bool flag2 = true;
				bool p0002fe = p0.p0002fe;
				Point coordOrigin = groupShape.CoordOrigin;
				Size coordSize = groupShape.CoordSize;
				double left = p0.Left;
				double top = p0.Top;
				double width = p0.Width;
				double height = p0.Height;
				if (p0002fe)
				{
					flag2 = (!c000569.m000efa((double)coordOrigin.X, left) || !c000569.m000efa((double)coordOrigin.Y, top) || !c000569.m000efa((double)coordSize.Width, width) || !c000569.m000efa((double)coordSize.Height, height));
				}
				if (flag2)
				{
					bool flag3 = this.f001a04;
					this.f001a04 = true;
					RectangleF p = p0.m001381(new RectangleF((float)left, (float)top, (float)width, (float)height));
					this.m0001cd(p0, p, false, null);
					this.f001a04 = flag3;
				}
			}
			return flag;
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x0010CCD4 File Offset: 0x0010AED4
		private static GroupShape m000efe(ShapeBase p0)
		{
			GroupShape groupShape = null;
			for (GroupShape groupShape2 = p0.ParentNode as GroupShape; groupShape2 != null; groupShape2 = (groupShape.ParentNode as GroupShape))
			{
				groupShape = groupShape2;
			}
			return groupShape;
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x0010CD04 File Offset: 0x0010AF04
		private void m000eff(ShapeBase p0)
		{
			Paragraph p = (Paragraph)p0.GetAncestor(NodeType.Paragraph);
			this.f001a01.m000e1a(p);
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x0010CD2C File Offset: 0x0010AF2C
		private void m000f00(ShapeBase p0)
		{
			Paragraph p = (Paragraph)p0.GetAncestor(NodeType.Paragraph);
			this.f001a01.m000af1(p);
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x0010CD54 File Offset: 0x0010AF54
		private void m000cf5(Shape p0)
		{
			if (p0.HasImage)
			{
				this.m000f01(p0);
				return;
			}
			this.m000eff(p0);
			this.p000277.m000abb("Table");
			Paragraph parentParagraph = p0.ParentParagraph;
			if (parentParagraph != null)
			{
				ParagraphAlignment alignment = parentParagraph.ParagraphFormat.Alignment;
				if (alignment == ParagraphAlignment.Center || alignment == ParagraphAlignment.Right)
				{
					this.p000277.m0009c8("Alignment", alignment);
				}
			}
			SizeF sizeInPoints = p0.SizeInPoints;
			this.p000277.m0009c8("ColumnWidths", (double)sizeInPoints.Width);
			this.p000277.m000abb("Row");
			this.p000277.m0009c8("FixedRowHeight", (double)sizeInPoints.Height);
			this.p000277.m000abb("Cell");
			if (p0.HasChildNodes)
			{
				this.m000f14(p0.TextBox);
				this.m000f15(p0.TextBox.LayoutFlow);
				this.m000f11("Border", p0);
				this.m000f12("BackgroundColor", p0);
				return;
			}
			this.m000f08(p0);
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x0010CE54 File Offset: 0x0010B054
		private void m000cf6(Shape p0)
		{
			if (p0.HasImage)
			{
				return;
			}
			this.p000277.m000abd();
			this.p000277.m000abd();
			this.p000277.m000abd();
			this.m000f00(p0);
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x0010CE88 File Offset: 0x0010B088
		private void m000f01(Shape p0)
		{
			this.p000277.m000abb("Segment");
			this.m0007c5(p0);
			this.p000277.m000abd();
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x0010CEAC File Offset: 0x0010B0AC
		private void m0007c5(Shape p0)
		{
			if (this.f001a05 == null)
			{
				this.f001a05 = new c000152();
				this.f001a05.f0006e2 = true;
				this.f001a05.f0006e3 = false;
				SaveOptions saveOptions = this.p0003e1.p00001f.SaveOptions;
				this.f001a05.f0006e4 = saveOptions.PdfExportMetafileResolution;
				this.f001a05.f0006e5 = saveOptions.m000c55();
			}
			this.m000f03("Image", p0, this.f001a05, p0.SizeInPoints);
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x0010CF30 File Offset: 0x0010B130
		internal void m000f02(Shape p0, SizeF p1)
		{
			if (this.f001a06 == null)
			{
				this.f001a06 = new c000152();
				this.f001a06.f0006e2 = true;
				this.f001a06.f0006e3 = true;
				this.f001a06.f0006e4 = 72;
				this.f001a06.f0006e5 = this.p0003e1.p00001f.SaveOptions.m000c55();
			}
			this.m000f03("ImageLabel", p0, this.f001a06, p1);
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x0010CFA8 File Offset: 0x0010B1A8
		private void m000f03(string p0, Shape p1, c000152 p2, SizeF p3)
		{
			this.p000277.m000abb(p0);
			Color p4 = Color.Empty;
			if (p1.IsInline && !c000569.m000f0c(p1))
			{
				p4 = this.p000277.m000ebe();
				if (p4.IsEmpty)
				{
					p4 = this.p0003e1.m000e9f();
				}
			}
			string text = this.f0019dd.m0003ec(p1, p2, p3, p4);
			this.p000277.m0009c8("File", text);
			this.m000f04(text);
			this.p000277.m0009c8("IsImageNotFoundErrorIgnored", true);
			this.p000277.m0009c8("FixWidth", (double)p3.Width);
			this.p000277.m0009c8("FixHeight", (double)p3.Height);
			ImageData imageData = p1.ImageData;
			if (imageData.BiLevel || imageData.GrayScale)
			{
				this.p000277.m0009c8("IsBlackWhite", true);
			}
			if (Math.Abs(imageData.Brightness - 0.85) < 0.0001 && Math.Abs(imageData.Contrast - 0.15) < 0.0001)
			{
				this.p000277.m0009c8("Opacity", 0.15);
			}
			if (c0001c3.m00064e(p1.HRef))
			{
				this.p0003e1.m000eaf(p1.HRef);
			}
			else
			{
				this.p0003e1.m000eaf();
			}
			this.m000f11("ImageBorder", p1);
			this.p000277.m000abd();
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x0010D128 File Offset: 0x0010B328
		private void m000f04(string p0)
		{
			string extension = Path.GetExtension(p0);
			if (c0001c3.m00064e(extension))
			{
				string text = extension.Substring(1);
				if (string.Compare(text, "jpg", true) == 0)
				{
					text = "jpeg";
				}
				this.p000277.m0009c8("Type", text);
				return;
			}
			this.p000277.m0009c8("Type", "png");
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x0010D188 File Offset: 0x0010B388
		private void m000f05(Shape p0)
		{
			if (p0.IsTopLevel)
			{
				this.f001a02.Add(p0);
				return;
			}
			this.f001a03.Add(p0);
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x0010D1B0 File Offset: 0x0010B3B0
		internal void m000f06(string p0)
		{
			this.f001a02.Sort(new c00003e());
			this.m000f07(this.f001a02, p0);
			this.m000f07(this.f001a03, p0);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x0010D1DC File Offset: 0x0010B3DC
		private void m000f07(ArrayList p0, string p1)
		{
			this.f001a04 = true;
			for (int i = 0; i < p0.Count; i++)
			{
				Shape shape = (Shape)p0[i];
				this.m0001cd(shape, shape.BoundsInPoints, true, p1);
			}
			p0.Clear();
			this.f001a04 = false;
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x0010D22C File Offset: 0x0010B42C
		private void m0001cd(Shape p0, RectangleF p1, bool p2, string p3)
		{
			if (p0.HasImage)
			{
				this.m000f0e(p0, p1, p2, p3);
				this.m000f12("BackgroundColor", p0);
				this.m0007c5(p0);
				this.m000f0f();
				return;
			}
			if (p0.IsWordArt || c000569.m000f0b(p0) || c000569.m000f0c(p0))
			{
				this.m000f0e(p0, p1, p2, p3);
				this.m000f08(p0);
				this.m000f0f();
			}
			if (p0.HasChildNodes)
			{
				this.m000f13(p0, p1, p2, p3);
			}
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x0010D2AC File Offset: 0x0010B4AC
		private void m000f08(Shape p0)
		{
			if (p0.IsWordArt)
			{
				this.m000f09(p0);
				return;
			}
			this.m000f0a(p0);
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x0010D2C8 File Offset: 0x0010B4C8
		private void m000f09(Shape p0)
		{
			Paragraph paragraph = new Paragraph(this.p0003e1.p00001f);
			switch (p0.TextPath.TextPathAlignment)
			{
			case TextPathAlignment.Center:
				paragraph.ParagraphFormat.Alignment = ParagraphAlignment.Center;
				break;
			case TextPathAlignment.Left:
				paragraph.ParagraphFormat.Alignment = ParagraphAlignment.Left;
				break;
			case TextPathAlignment.Right:
				paragraph.ParagraphFormat.Alignment = ParagraphAlignment.Right;
				break;
			default:
				paragraph.ParagraphFormat.Alignment = ParagraphAlignment.Justify;
				break;
			}
			Run run = new Run(this.p0003e1.p00001f);
			paragraph.AppendChild(run);
			TextPath textPath = p0.TextPath;
			Font font = run.Font;
			run.Text = textPath.Text;
			font.Name = textPath.FontFamily;
			font.Size = ((textPath.Size == 1.0) ? 36.0 : textPath.Size);
			if (c000569.m000f0b(p0))
			{
				font.Outline = true;
				font.Color = p0.StrokeColor;
			}
			else if (c000569.m000f0c(p0))
			{
				font.Color = p0.FillColor;
			}
			font.Bold = textPath.Bold;
			font.Italic = textPath.Italic;
			font.StrikeThrough = textPath.StrikeThrough;
			font.SmallCaps = textPath.SmallCaps;
			if (textPath.Underline)
			{
				font.Underline = Underline.Single;
			}
			paragraph.Accept(this.p0003e1);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x0010D430 File Offset: 0x0010B630
		private void m000f0a(Shape p0)
		{
			bool flag = c000569.m000f0b(p0);
			bool flag2 = c000569.m000f0c(p0);
			if (!flag && !flag2)
			{
				return;
			}
			this.p000277.m000abb("Graph");
			ShapeType shapeType = p0.ShapeType;
			FlipOrientation flipOrientation = p0.FlipOrientation;
			SizeF sizeInPoints = p0.SizeInPoints;
			double num = (double)sizeInPoints.Width;
			double num2 = (double)sizeInPoints.Height;
			this.p000277.m0009c8("Width", num);
			this.p000277.m0009c8("Height", num2);
			if (p0.Rotation != 0.0)
			{
				this.p000277.m0009c8("RotationAngle", -p0.Rotation);
			}
			c00056a c00056a = c00056a.m000f17(shapeType);
			bool flag3 = c00056a != null && c00056a.p0003e4;
			if (flag3)
			{
				this.p000277.m000abb("Line");
				double[] p = c00056a.m000f18(num, num2, flipOrientation);
				this.p000277.m0009c8("Position", p);
			}
			ShapeType shapeType2 = shapeType;
			if (shapeType2 <= ShapeType.Line)
			{
				switch (shapeType2)
				{
				case ShapeType.RoundRectangle:
				{
					this.p000277.m000abb("Rectangle");
					this.p000277.m0009c8("Position", new double[]
					{
						0.0,
						0.0,
						num,
						num2
					});
					double num3 = 0.16666666666666666;
					object obj = p0.m000557(327);
					if (obj != null)
					{
						int num4 = (int)obj;
						if (num4 != 0)
						{
							num3 = c00026e.m000811(num4) * 3.0;
						}
					}
					double p2 = num3 * Math.Min(num, num2);
					this.p000277.m0009c8("RadiusForRoundCorner", p2);
					goto IL_32F;
				}
				case ShapeType.Ellipse:
					this.p000277.m000abb("Ellipse");
					this.p000277.m0009c8("Position", new double[]
					{
						0.0,
						0.0,
						num,
						num2
					});
					goto IL_32F;
				default:
					if (shapeType2 != ShapeType.Line)
					{
						goto IL_2CE;
					}
					break;
				}
			}
			else
			{
				switch (shapeType2)
				{
				case ShapeType.f0015b4:
				case ShapeType.BentConnector2:
				case ShapeType.BentConnector3:
				case ShapeType.BentConnector4:
				case ShapeType.BentConnector5:
				case ShapeType.f0015b5:
				case ShapeType.f0015b6:
				case ShapeType.f0015b7:
				case ShapeType.f0015b8:
					break;
				default:
				{
					if (shapeType2 != ShapeType.FlowChartSummingJunction)
					{
						goto IL_2CE;
					}
					double num5 = num / 2.0;
					double num6 = num2 / 2.0;
					this.p000277.m000abb("Circle");
					this.p000277.m0009c8("CenterPosition", new double[]
					{
						num5,
						num6
					});
					this.p000277.m0009c8("Radius", num5);
					goto IL_32F;
				}
				}
			}
			if (c000569.m000f0d(p0.Stroke.StartArrowType))
			{
				this.p000277.m0009c8("IsAddedArrowAtStart", true);
			}
			if (c000569.m000f0d(p0.Stroke.EndArrowType))
			{
				this.p000277.m0009c8("IsAddedArrowAtEnd", true);
				goto IL_32F;
			}
			goto IL_32F;
			IL_2CE:
			if (!flag3)
			{
				this.p000277.m000abb("Rectangle");
				if (!flag)
				{
					num = Math.Max(num, 1.8);
					num2 = Math.Max(num2, 1.8);
				}
				this.p000277.m0009c8("Position", new double[]
				{
					0.0,
					0.0,
					num,
					num2
				});
			}
			IL_32F:
			if (flag)
			{
				this.p000277.m0009c8("LineWidth", p0.StrokeWeight);
				this.p000277.m0009c8("Color", p0.StrokeColor);
				float[] array = Stroke.m000bd1(p0.Stroke.DashStyle, (float)p0.StrokeWeight);
				if (array != null)
				{
					this.p000277.m0009c8("PolyDash", array);
				}
			}
			else
			{
				this.p000277.m0009c8("LineWidth", 0);
				this.p000277.m0009c8("Color", p0.FillColor);
			}
			if (flag2)
			{
				this.p000277.m0009c8("IsFilled", true);
				this.p000277.m0009c8("FillColor", p0.FillColor);
			}
			this.p000277.m000abd();
			this.p000277.m000abd();
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x0010D834 File Offset: 0x0010BA34
		private static bool m000f0b(Shape p0)
		{
			Stroke stroke = p0.Stroke;
			return stroke.On && stroke.Color.A > 0;
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x0010D864 File Offset: 0x0010BA64
		private static bool m000f0c(Shape p0)
		{
			Fill fill = p0.Fill;
			return fill.On && fill.Color.A > 0 && fill.Opacity > 0.0;
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x0010D8A4 File Offset: 0x0010BAA4
		private static bool m000f0d(ArrowType p0)
		{
			return p0 == ArrowType.Arrow || p0 == ArrowType.Stealth || p0 == ArrowType.Open;
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x0010D8B4 File Offset: 0x0010BAB4
		private void m000f0e(ShapeBase p0, RectangleF p1, bool p2, string p3)
		{
			this.p000277.m000abb("FloatingBox");
			this.p000277.m0009c8("Width", (double)p1.Width);
			this.p000277.m0009c8("Height", (double)p1.Height);
			if (p0.IsTopLevel && !p0.IsInline)
			{
				this.p000277.m0009c8("ZIndex", p0.p000627);
			}
			bool flag = p2 && c0001c3.m00064e(p3);
			ShapeBase shapeBase = c000569.m000efe(p0);
			if (shapeBase == null || shapeBase.HorizontalAlignment != HorizontalAlignment.None || shapeBase.VerticalAlignment != VerticalAlignment.None)
			{
				shapeBase = p0;
			}
			HorizontalAlignment horizontalAlignment = p0.HorizontalAlignment;
			VerticalAlignment verticalAlignment = p0.VerticalAlignment;
			if (p2)
			{
				this.p000277.m0009c8("BoxHorizontalAlignment", c000565.m000ecb(horizontalAlignment));
				this.p000277.m0009c8("BoxHorizontalPositioning", c000565.m000eca(shapeBase.RelativeHorizontalPosition));
				RelativeVerticalPosition relativeVerticalPosition = shapeBase.RelativeVerticalPosition;
				this.p000277.m0009c8("BoxVerticalAlignment", c000565.m000ecc(verticalAlignment));
				if (flag || relativeVerticalPosition != RelativeVerticalPosition.Paragraph)
				{
					this.p000277.m0009c8("BoxVerticalPositioning", c000565.m000ec9(relativeVerticalPosition));
				}
			}
			if (horizontalAlignment == HorizontalAlignment.None)
			{
				this.p000277.m0009c8("Left", (double)p1.Left);
			}
			if (verticalAlignment == VerticalAlignment.None)
			{
				this.p000277.m0009c8("Top", (double)p1.Top);
			}
			if (flag)
			{
				this.p000277.m0009c8("ReferenceParagraphID", p3);
			}
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x0010DA1C File Offset: 0x0010BC1C
		private void m000f0f()
		{
			this.p000277.m000abd();
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x0010DA2C File Offset: 0x0010BC2C
		private bool m000f10(string p0, Shape p1)
		{
			Stroke stroke = p1.Stroke;
			bool flag = c000569.m000f0b(p1);
			if (flag)
			{
				Border border = new Border();
				border.LineStyle = c000569.m000f16(stroke.DashStyle);
				border.m000bc8(stroke.Weight);
				border.Color = stroke.Color;
				this.p000277.m000ec0(p0, border);
			}
			return flag;
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x0010DA88 File Offset: 0x0010BC88
		private void m000f11(string p0, Shape p1)
		{
			if (!this.m000f10(p0, p1) && p1.IsInline)
			{
				ImageData imageData = p1.ImageData;
				if (imageData != null)
				{
					BorderCollection borders = imageData.Borders;
					this.p000277.m000ec2(p0, borders.Top, borders.Left, borders.Bottom, borders.Right);
				}
			}
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x0010DADC File Offset: 0x0010BCDC
		private void m000f12(string p0, Shape p1)
		{
			if (c000569.m000f0c(p1))
			{
				Shading shading = new Shading();
				shading.Texture = TextureIndex.TextureSolid;
				shading.ForegroundPatternColor = p1.FillColor;
				shading.BackgroundPatternColor = c00019b.f00009e;
				this.p000277.m000ebd(p0, shading);
				this.p000277.m000727(shading);
			}
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x0010DB30 File Offset: 0x0010BD30
		private void m000f13(Shape p0, RectangleF p1, bool p2, string p3)
		{
			c00056a c00056a = c00056a.m000f17(p0.ShapeType);
			if (c00056a != null && c00056a.p0003e5)
			{
				p1 = c00056a.m000f19(p1, p0.FlipOrientation);
			}
			else if (p0.ShapeType == ShapeType.RoundRectangle)
			{
				p1 = c00056a.m000f1c(p1, p0.m000557(327));
			}
			this.m000f0e(p0, p1, p2, p3);
			this.m000f14(p0.TextBox);
			this.m000f15(p0.TextBox.LayoutFlow);
			p0.Accept(this.p0003e1);
			this.m000f0f();
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x0010DBBC File Offset: 0x0010BDBC
		private void m000f14(TextBox p0)
		{
			this.p000277.m0009c8("PaddingTop", p0.InternalMarginTop);
			this.p000277.m0009c8("PaddingLeft", p0.InternalMarginLeft);
			this.p000277.m0009c8("PaddingBottom", p0.InternalMarginBottom);
			this.p000277.m0009c8("PaddingRight", p0.InternalMarginRight);
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x0010DC24 File Offset: 0x0010BE24
		private void m000f15(LayoutFlow p0)
		{
			switch (p0)
			{
			case LayoutFlow.TopToBottomIdeographic:
			case LayoutFlow.TopToBottom:
			case LayoutFlow.Vertical:
				this.p000277.m0009c8("RotationAngle", "ClockWise");
				break;
			case LayoutFlow.BottomToTop:
				this.p000277.m0009c8("RotationAngle", "AntiClockWise");
				return;
			case LayoutFlow.HorizontalIdeographic:
				break;
			default:
				return;
			}
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x0010DC7C File Offset: 0x0010BE7C
		private static LineStyle m000f16(DashStyle p0)
		{
			switch (p0)
			{
			case DashStyle.Solid:
				return LineStyle.Single;
			case DashStyle.ShortDash:
				return LineStyle.DashSmallGap;
			case DashStyle.ShortDot:
				return LineStyle.Dot;
			case DashStyle.ShortDashDot:
				return LineStyle.DotDash;
			case DashStyle.ShortDashDotDot:
				return LineStyle.DotDotDash;
			case DashStyle.Dot:
				return LineStyle.Dot;
			case DashStyle.Dash:
				return LineStyle.DashLargeGap;
			case DashStyle.LongDash:
				return LineStyle.DashLargeGap;
			case DashStyle.DashDot:
				return LineStyle.DotDash;
			case DashStyle.LongDashDot:
				return LineStyle.DotDash;
			case DashStyle.LongDashDotDot:
				return LineStyle.DotDotDash;
			default:
				return LineStyle.Single;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002E8F RID: 11919 RVA: 0x0010DCDC File Offset: 0x0010BEDC
		internal bool p0003e3
		{
			get
			{
				bool flag = this.f001a02.Count > 0 || this.f001a03.Count > 0;
				return flag && !this.f001a04;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x0010DD18 File Offset: 0x0010BF18
		private c000564 p0003e1
		{
			get
			{
				return this.f001a01.p0003e1;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x0010DD28 File Offset: 0x0010BF28
		private c000565 p000277
		{
			get
			{
				return this.f001a01.p000277;
			}
		}

		// Token: 0x0400250F RID: 9487
		private readonly c000568 f001a01;

		// Token: 0x04002510 RID: 9488
		private readonly c000153 f0019dd;

		// Token: 0x04002511 RID: 9489
		private readonly ArrayList f001a02 = new ArrayList();

		// Token: 0x04002512 RID: 9490
		private readonly ArrayList f001a03 = new ArrayList();

		// Token: 0x04002513 RID: 9491
		private bool f001a04;

		// Token: 0x04002514 RID: 9492
		private c000152 f001a05;

		// Token: 0x04002515 RID: 9493
		private c000152 f001a06;
	}
}
