using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using Microsoft.Win32;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000E0 RID: 224
	[CLSCompliant(true)]
	public class PageRender
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x00008DEC File Offset: 0x00007DEC
		public PageRender()
		{
			this.m_CurPageOffset.X = 0;
			this.m_CurPageOffset.Y = 0;
			this.m_CurSectionOffset.X = 0;
			this.m_CurSectionOffset.Y = 0;
			this.m_layout = new SizeF(0f, 0f);
			this.m_stdStringFormat = new StringFormat(StringFormat.GenericTypographic);
			this.m_stdStringFormat.Alignment = StringAlignment.Near;
			this.m_stdStringFormat.Trimming = StringTrimming.Character;
			this.m_stdStringFormat.FormatFlags |= StringFormatFlags.NoWrap;
			this.m_stdStringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			this.m_tabDrawingLTRFormat = new StringFormat(StringFormat.GenericTypographic);
			this.m_tabDrawingLTRFormat.Alignment = StringAlignment.Near;
			this.m_tabDrawingLTRFormat.Trimming = StringTrimming.Character;
			this.m_tabDrawingLTRFormat.FormatFlags |= StringFormatFlags.NoWrap;
			this.m_tabDrawingLTRFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			this.m_tabDrawingLTRFormat.FormatFlags &= ~StringFormatFlags.FitBlackBox;
			this.m_justifyCalculationFormat = new StringFormat(StringFormat.GenericTypographic);
			this.m_justifyCalculationFormat.Alignment = StringAlignment.Near;
			this.m_justifyCalculationFormat.Trimming = StringTrimming.Character;
			this.m_justifyCalculationFormat.FormatFlags |= StringFormatFlags.NoWrap;
			if (this.m_language == 1 || this.m_language == 41)
			{
				string a = "0";
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\International");
					string defaultValue = "0";
					a = (string)registryKey.GetValue("NumShape", defaultValue);
				}
				catch
				{
					a = "0";
				}
				if (a == "0")
				{
					this.m_substitutionPreference = PageRender.digitSubstitutionPreference.Context;
				}
				else if (a == "1")
				{
					this.m_substitutionPreference = PageRender.digitSubstitutionPreference.None;
				}
				else
				{
					this.m_substitutionPreference = PageRender.digitSubstitutionPreference.Traditional;
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00009090 File Offset: 0x00008090
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x000090A8 File Offset: 0x000080A8
		public int TwipsPerPixel
		{
			get
			{
				return this.m_TwipsPerPixel;
			}
			set
			{
				this.m_TwipsPerPixel = value;
				this.adornmentRender.TwipsPerPixel = this.m_TwipsPerPixel;
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000090C4 File Offset: 0x000080C4
		public void Render(PageObject page, Graphics g)
		{
			g.TranslateTransform((float)page.Margins.leftMargin, (float)page.Margins.topMargin);
			this.m_PageWidth = page.Size.Width;
			this.m_PageHeight = page.Size.Height;
			this.m_CurPageOffset.X = 0;
			this.m_CurPageOffset.Y = 0;
			SectionInstances sectionInstances = page.SectionInstances;
			int i = 0;
			int num = sectionInstances.Count;
			while (i < num)
			{
				SectionInstance section = sectionInstances[i];
				this.draw_SectionBackground(section, g);
				i++;
			}
			Rectangle clipRect = new Rectangle(0, 0, page.Size.Width, page.Size.Height);
			i = 0;
			num = page.boxInstancesN;
			while (i < num)
			{
				BoxObjectInstance boxObjectInstance = page.getBoxObjectInstance(i);
				if (boxObjectInstance != null)
				{
					this.draw_BoxInstance(boxObjectInstance, g, clipRect);
				}
				i++;
			}
			i = 0;
			num = page.lineInstancesN;
			while (i < num)
			{
				LineObjectInstance lineObjectInstance = page.getLineObjectInstance(i);
				if (lineObjectInstance != null)
				{
					this.draw_LineInstance(lineObjectInstance, g, clipRect);
				}
				i++;
			}
			i = 0;
			num = sectionInstances.Count;
			while (i < num)
			{
				SectionInstance section = sectionInstances[i];
				this.draw_SectionInstance(section, g, clipRect);
				i++;
			}
			g.ResetTransform();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000922C File Offset: 0x0000822C
		private void draw_SectionBackground(SectionInstance section, Graphics g)
		{
			int num = section.Size.Width;
			int num2 = this.m_CurPageOffset.X + section.OffsetInPage.X + num;
			if (num2 > this.m_PageWidth)
			{
				num = section.Size.Width - (num2 - this.m_PageWidth);
			}
			Rectangle rect = new Rectangle(section.OffsetInPage.X, section.OffsetInPage.Y, num, section.Size.Height);
			if (g.IsVisible(rect))
			{
				if (section.BackColor != Color.Empty && section.BackColor != Color.Transparent)
				{
					Brush brush = new SolidBrush(section.BackColor);
					g.FillRectangle(brush, rect);
				}
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000930C File Offset: 0x0000830C
		private void draw_LineInstance(LineObjectInstance line, Graphics g, Rectangle clipRect)
		{
			LineStyle lineStyle = line.LineStyle;
			Color lineColor = line.LineColor;
			int lineWidth = line.LineWidth;
			int num = this.m_CurPageOffset.X + line.TopLeft.X;
			if (num < this.m_PageWidth)
			{
				int num2 = line.BottomRight.X - line.TopLeft.X;
				int num3 = this.m_CurPageOffset.X + line.TopLeft.X + num2;
				if (num3 > this.m_PageWidth)
				{
					if (line.BottomRight.X == line.TopLeft.X)
					{
						return;
					}
					num2 = line.BottomRight.X - line.TopLeft.X - (num3 - this.m_PageWidth);
					if (num2 <= 0)
					{
						return;
					}
				}
				int right = line.TopLeft.X + num2;
				Rectangle a = Rectangle.FromLTRB(line.TopLeft.X, line.TopLeft.Y, right, line.BottomRight.Y);
				Rectangle rectangle = Rectangle.Intersect(a, clipRect);
				if (!rectangle.IsEmpty)
				{
					Point start = new Point(rectangle.X, rectangle.Y);
					Point end = new Point(rectangle.Right, rectangle.Bottom);
					this.drawLine(g, lineWidth, lineColor, lineStyle, start, end);
				}
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00009490 File Offset: 0x00008490
		private void drawLine(Graphics g, int width, Color color, LineStyle style, Point start, Point end)
		{
			if (style != LineStyle.NoLine)
			{
				if (style == LineStyle.SingleLine)
				{
					if (width >= 2 * this.m_TwipsPerPixel)
					{
						SolidBrush solidBrush = new SolidBrush(color);
						int width2;
						int height;
						if (start.Y == end.Y)
						{
							width2 = end.X - start.X;
							height = width;
						}
						else
						{
							width2 = width;
							height = end.Y - start.Y;
						}
						Rectangle rect = new Rectangle(start.X, start.Y, width2, height);
						g.FillRectangle(solidBrush, rect);
						solidBrush.Dispose();
						return;
					}
				}
				Pen pen = new Pen(color, (float)this.m_TwipsPerPixel);
				if (style == LineStyle.DashLine)
				{
					pen.DashStyle = DashStyle.Dash;
				}
				else if (style == LineStyle.DotLine)
				{
					pen.DashStyle = DashStyle.Dot;
				}
				g.DrawLine(pen, start, end);
				pen.Dispose();
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000095A0 File Offset: 0x000085A0
		private GraphicsPath GetRoundedRect(RectangleF BaseRect, float CornerEllipseWidth, float CornerEllipseHeight)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			CornerEllipseWidth = Math.Min(CornerEllipseWidth, BaseRect.Width);
			CornerEllipseHeight = Math.Min(CornerEllipseHeight, BaseRect.Height);
			RectangleF rect = new RectangleF(BaseRect.Location, new SizeF(CornerEllipseWidth, CornerEllipseHeight));
			graphicsPath.AddArc(rect, 180f, 90f);
			rect.X = BaseRect.Right - CornerEllipseWidth;
			graphicsPath.AddArc(rect, 270f, 90f);
			rect.Y = BaseRect.Bottom - CornerEllipseHeight;
			graphicsPath.AddArc(rect, 0f, 90f);
			rect.X = BaseRect.Left;
			graphicsPath.AddArc(rect, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00009670 File Offset: 0x00008670
		private void draw_BoxInstance(BoxObjectInstance box, Graphics g, Rectangle clipRect)
		{
			if (clipRect.GetHashCode() == 0)
			{
			}
			int num = box.BottomRight.X - box.TopLeft.X;
			int num2 = this.m_CurPageOffset.X + box.TopLeft.X + num;
			Rectangle rectangle = new Rectangle(box.TopLeft.X, box.TopLeft.Y, num, box.BottomRight.Y - box.TopLeft.Y);
			if (rectangle.Width <= this.m_TwipsPerPixel || rectangle.Height <= this.m_TwipsPerPixel)
			{
				if (rectangle.Width > this.m_TwipsPerPixel || num2 <= this.m_PageWidth)
				{
					this.drawLine(g, this.m_TwipsPerPixel, box.LineColor, box.LineStyle, new Point(box.TopLeft.X, box.TopLeft.Y), new Point(box.BottomRight.X, box.BottomRight.Y));
				}
			}
			else
			{
				int lineWidth = box.LineWidth;
				if (box.CornerEllipseHeight != 0 && box.CornerEllipseWidth != 0 && rectangle.Height > 2 * box.LineWidth && rectangle.Width > 2 * box.LineWidth)
				{
					GraphicsPath roundedRect = this.GetRoundedRect(rectangle, (float)box.CornerEllipseWidth, (float)box.CornerEllipseHeight);
					Region region = new Region(roundedRect);
					if (box.FillColor != Color.Empty && box.FillColor != Color.Transparent)
					{
						SolidBrush solidBrush = new SolidBrush(box.FillColor);
						g.FillRegion(solidBrush, region);
					}
					if (box.LineColor != Color.Empty && box.LineColor != Color.Transparent && box.LineStyle != LineStyle.NoLine)
					{
						Pen pen = new Pen(box.LineColor, (float)lineWidth);
						if (box.LineStyle == LineStyle.DashLine)
						{
							pen.DashStyle = DashStyle.Dash;
						}
						else if (box.LineStyle == LineStyle.DotLine)
						{
							pen.DashStyle = DashStyle.Dot;
						}
						pen.Alignment = PenAlignment.Inset;
						g.DrawPath(pen, roundedRect);
					}
				}
				else
				{
					if (box.FillColor != Color.Empty && box.FillColor != Color.Transparent)
					{
						SolidBrush solidBrush = new SolidBrush(box.FillColor);
						g.FillRectangle(solidBrush, rectangle);
					}
					if (box.LineColor != Color.Empty && box.LineColor != Color.Transparent && box.LineStyle != LineStyle.NoLine)
					{
						Pen pen = new Pen(box.LineColor, (float)lineWidth);
						if (box.LineStyle == LineStyle.DashLine)
						{
							pen.DashStyle = DashStyle.Dash;
						}
						else if (box.LineStyle == LineStyle.DotLine)
						{
							pen.DashStyle = DashStyle.Dot;
						}
						int num3 = lineWidth / 2;
						Rectangle rectangle2 = Rectangle.Inflate(rectangle, -num3, -num3);
						if (box.TopClosed)
						{
							g.DrawLine(pen, rectangle2.Left + num3, rectangle2.Top, rectangle2.Right - num3, rectangle2.Top);
						}
						g.DrawLine(pen, rectangle2.Right, rectangle2.Top - num3, rectangle2.Right, rectangle2.Bottom + num3);
						if (box.BottomClosed)
						{
							g.DrawLine(pen, rectangle2.Right - num3, rectangle2.Bottom, rectangle2.Left + num3, rectangle2.Bottom);
						}
						g.DrawLine(pen, rectangle2.Left, rectangle2.Bottom + num3, rectangle2.Left, rectangle2.Top - num3);
					}
				}
				if (box.DropShadowWidth > 0)
				{
					SolidBrush solidBrush = new SolidBrush(box.LineColor);
					if (rectangle.Width >= box.BottomRight.X - box.TopLeft.X)
					{
						Rectangle rect = new Rectangle(box.BottomRight.X, rectangle.Y + box.DropShadowWidth, box.DropShadowWidth, rectangle.Height);
						g.FillRectangle(solidBrush, rect);
					}
					int width = num;
					if (rectangle.Width < box.BottomRight.X - box.TopLeft.X)
					{
						width = rectangle.Width - box.DropShadowWidth;
					}
					Rectangle rect2 = new Rectangle(rectangle.X + box.DropShadowWidth, box.BottomRight.Y, width, box.DropShadowWidth);
					g.FillRectangle(solidBrush, rect2);
					solidBrush.Dispose();
				}
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00009B9B File Offset: 0x00008B9B
		private void draw_Adornment(Adornment adornment, TwipRect contentRect, Graphics g)
		{
			this.adornmentRender.Render(adornment, contentRect, g);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00009BB0 File Offset: 0x00008BB0
		private void draw_SectionInstance(SectionInstance section, Graphics g, Rectangle clipRect)
		{
			Rectangle a = new Rectangle(section.OffsetInPage.X, section.OffsetInPage.Y, section.Size.Width, section.Size.Height);
			Rectangle rectangle = Rectangle.Intersect(a, clipRect);
			if (!rectangle.IsEmpty)
			{
				Rectangle clipRect2 = new Rectangle(0, 0, rectangle.Width, rectangle.Height);
				g.TranslateTransform((float)section.OffsetInPage.X, (float)section.OffsetInPage.Y);
				Point curSectionOffset = this.m_CurSectionOffset;
				this.m_CurSectionOffset.X = section.OffsetInPage.X;
				this.m_CurSectionOffset.Y = section.OffsetInPage.Y;
				ReportObjectInstances reportObjectInstances = section.ReportObjectInstances;
				int i = 0;
				int count = reportObjectInstances.Count;
				while (i < count)
				{
					ReportObjectInstance reportObjectInstance = reportObjectInstances[i];
					bool visible = reportObjectInstance.Visible;
					if (reportObjectInstance.ObjectFormat != null)
					{
						visible = reportObjectInstance.ObjectFormat.Visible;
					}
					if (visible)
					{
						this.draw_ReportObjectInstance(reportObjectInstance, g, clipRect2);
					}
					i++;
				}
				this.m_CurSectionOffset = curSectionOffset;
				g.TranslateTransform((float)(-(float)section.OffsetInPage.X), (float)(-(float)section.OffsetInPage.Y));
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00009D18 File Offset: 0x00008D18
		private void draw_ReportObjectInstance(ReportObjectInstance instance, Graphics g, Rectangle clipRect)
		{
			Rectangle a = new Rectangle(instance.Offset.X, instance.Offset.Y, instance.Size.Width, instance.Size.Height);
			if (!Rectangle.Intersect(a, clipRect).IsEmpty)
			{
				Region clip = g.Clip;
				g.IntersectClip(clipRect);
				if (instance.Adornment != null)
				{
					int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + instance.Offset.X;
					if (num < this.m_PageWidth)
					{
						int num2 = instance.Size.Width;
						int num3 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + instance.Offset.X + num2;
						if (num3 > this.m_PageWidth)
						{
							num2 = instance.Size.Width - (num3 - this.m_PageWidth);
							if (num2 <= 0)
							{
								return;
							}
						}
						TwipRect contentRect = new TwipRect(instance.Offset.X, instance.Offset.Y, instance.Offset.X + num2, instance.Offset.Y + instance.Size.Height);
						this.draw_Adornment(instance.Adornment, contentRect, g);
					}
				}
				switch (instance.Kind)
				{
				case ReportObjectInstanceKind.FieldObjectInstance:
					break;
				case ReportObjectInstanceKind.FieldInstanceInGridObject:
				case ReportObjectInstanceKind.NumericFieldInstanceInGridObject:
				case ReportObjectInstanceKind.TextInstanceInGridObject:
				case ReportObjectInstanceKind.TextFieldInstanceInGridObject:
				case ReportObjectInstanceKind.PlaceHolderObjectInstance:
					goto IL_261;
				case ReportObjectInstanceKind.NumericFieldObjectInstance:
					break;
				case ReportObjectInstanceKind.TextObjectInstance:
					goto IL_1E1;
				case ReportObjectInstanceKind.TextFieldObjectInstance:
					goto IL_1E1;
				case ReportObjectInstanceKind.SubreportObjectInstance:
					this.draw_SubreportObjectInstance((SubreportObjectInstance)instance, g);
					goto IL_263;
				case ReportObjectInstanceKind.OleObjectInstance:
					this.draw_ImageInstance((ImageObjectInstance)instance, g);
					goto IL_263;
				case ReportObjectInstanceKind.ChartObjectInstance:
					this.draw_ImageInstance((ImageObjectInstance)instance, g);
					goto IL_263;
				case ReportObjectInstanceKind.BlobFieldObjectInstance:
					this.draw_ImageInstance((ImageObjectInstance)instance, g);
					goto IL_263;
				case ReportObjectInstanceKind.MapObjectInstance:
					this.draw_ImageInstance((ImageObjectInstance)instance, g);
					goto IL_263;
				case ReportObjectInstanceKind.GridObjectInstance:
					this.draw_GridObjectInstance((GridObjectInstance)instance, g);
					goto IL_263;
				case ReportObjectInstanceKind.OlapGridObjectInstance:
					this.draw_OlapGridObjectInstance((OlapGridObjectInstance)instance, g);
					goto IL_263;
				default:
					goto IL_261;
				}
				this.draw_FieldObjectInstance((FieldObjectInstance)instance, g);
				goto IL_263;
				IL_1E1:
				this.draw_TextObjectInstance((TextObjectInstance)instance, g);
				IL_261:
				IL_263:
				g.Clip = clip;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00009F90 File Offset: 0x00008F90
		private void draw_SubreportObjectInstance(SubreportObjectInstance instance, Graphics g)
		{
			FontColor fontColor = instance.FontColor;
			Font font = this.GetFont(fontColor);
			SolidBrush brush = new SolidBrush(fontColor.ForeColor);
			if (instance.IsOnDemandSubreport)
			{
				string s = instance.SubreportName;
				if (instance.DisplayString != null && instance.DisplayString.Length > 0)
				{
					s = instance.DisplayString;
				}
				Rectangle rectangle = new Rectangle(instance.Offset.X - 1, instance.Offset.Y - 1, instance.Size.Width + 2, instance.Size.Height + 2);
				Region region = new Region(rectangle);
				Region clip = g.Clip;
				g.SetClip(region, CombineMode.Intersect);
				g.DrawString(s, font, brush, (float)instance.Offset.X, (float)instance.Offset.Y);
				g.SetClip(clip, CombineMode.Replace);
			}
			else
			{
				PageObject subreportPage = instance.SubreportPage;
				if (subreportPage != null)
				{
					Rectangle rect = new Rectangle(instance.Offset.X - 1, instance.Offset.Y - 1, instance.Size.Width + 2, instance.Size.Height + 2);
					Region region = new Region(rect);
					Region clip = g.Clip;
					g.SetClip(region, CombineMode.Intersect);
					g.TranslateTransform((float)instance.Offset.X, (float)instance.Offset.Y);
					this.m_CurPageOffset.X = this.m_CurPageOffset.X + instance.Offset.X;
					this.m_CurPageOffset.Y = this.m_CurPageOffset.Y + instance.Offset.Y;
					SectionInstances sectionInstances = subreportPage.SectionInstances;
					int i = 0;
					int num = sectionInstances.Count;
					while (i < num)
					{
						SectionInstance section = sectionInstances[i];
						this.draw_SectionBackground(section, g);
						i++;
					}
					Rectangle rectangle = new Rectangle(0, 0, instance.Size.Width, instance.Size.Height);
					i = 0;
					num = subreportPage.boxInstancesN;
					while (i < num)
					{
						BoxObjectInstance boxObjectInstance = subreportPage.getBoxObjectInstance(i);
						if (boxObjectInstance != null)
						{
							this.draw_BoxInstance(boxObjectInstance, g, rectangle);
						}
						i++;
					}
					i = 0;
					num = subreportPage.lineInstancesN;
					while (i < num)
					{
						LineObjectInstance lineObjectInstance = subreportPage.getLineObjectInstance(i);
						if (lineObjectInstance != null)
						{
							this.draw_LineInstance(lineObjectInstance, g, rectangle);
						}
						i++;
					}
					i = 0;
					num = sectionInstances.Count;
					while (i < num)
					{
						SectionInstance section = sectionInstances[i];
						this.draw_SectionInstance(section, g, rectangle);
						i++;
					}
					this.m_CurPageOffset.X = this.m_CurPageOffset.X - instance.Offset.X;
					this.m_CurPageOffset.Y = this.m_CurPageOffset.Y - instance.Offset.Y;
					g.TranslateTransform((float)(-(float)instance.Offset.X), (float)(-(float)instance.Offset.Y));
					g.SetClip(clip, CombineMode.Replace);
				}
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000A2DC File Offset: 0x000092DC
		private void draw_OlapGridObjectInstance(OlapGridObjectInstance instance, Graphics g)
		{
			g.TranslateTransform((float)instance.Offset.X, (float)instance.Offset.Y);
			GridObjectInstance gridObjectInstance = instance.GridObjectInstance;
			this.draw_GridObjectInstance(gridObjectInstance, g);
			OlapGridSectionHeadInstance olapSectionHead = instance.OlapSectionHead;
			this.draw_OlapSectionHeading(olapSectionHead, g);
			g.TranslateTransform((float)(-(float)instance.Offset.X), (float)(-(float)instance.Offset.Y));
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000A34C File Offset: 0x0000934C
		private void draw_OlapSectionHeading(OlapGridSectionHeadInstance headingInstance, Graphics g)
		{
			g.TranslateTransform((float)headingInstance.Offset.X, (float)headingInstance.Offset.Y);
			if (headingInstance.Adornment != null)
			{
				TwipRect contentRect = new TwipRect(headingInstance.Offset, headingInstance.Size);
				this.draw_Adornment(headingInstance.Adornment, contentRect, g);
			}
			this.draw_ReportObjectInstanceInGrid(headingInstance, g);
			g.TranslateTransform((float)(-(float)headingInstance.Offset.X), (float)(-(float)headingInstance.Offset.Y));
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000A3D8 File Offset: 0x000093D8
		private void draw_ReportObjectInstanceInGrid(ReportObjectInstance instance, Graphics g)
		{
			ReportObjectInstances reportObjectInstances;
			if (instance is OlapGridSectionHeadInstance)
			{
				reportObjectInstances = ((OlapGridSectionHeadInstance)instance).ReportObjectInstances;
			}
			else
			{
				if (!(instance is GridObjectInstance))
				{
					return;
				}
				reportObjectInstances = ((GridObjectInstance)instance).ReportObjectInstances;
			}
			int i = 0;
			while (i < reportObjectInstances.Count)
			{
				ReportObjectInstance reportObjectInstance = reportObjectInstances[i];
				if (reportObjectInstance.Adornment != null)
				{
					TwipRect contentRect = new TwipRect(reportObjectInstance.Offset, reportObjectInstance.Size);
					this.draw_Adornment(reportObjectInstance.Adornment, contentRect, g);
				}
				switch (reportObjectInstance.Kind)
				{
				case ReportObjectInstanceKind.FieldInstanceInGridObject:
					goto IL_BB;
				case ReportObjectInstanceKind.NumericFieldInstanceInGridObject:
					goto IL_BB;
				case ReportObjectInstanceKind.TextInstanceInGridObject:
					goto IL_CD;
				case ReportObjectInstanceKind.TextFieldInstanceInGridObject:
					goto IL_CD;
				}
				IL_DF:
				i++;
				continue;
				IL_BB:
				this.draw_FieldObjectInstance((FieldObjectInstance)reportObjectInstance, g);
				goto IL_DF;
				IL_CD:
				this.draw_TextObjectInstance((TextObjectInstance)reportObjectInstance, g);
				goto IL_DF;
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000A4DC File Offset: 0x000094DC
		private void draw_GridObjectInstance(GridObjectInstance instance, Graphics g)
		{
			g.TranslateTransform((float)instance.Offset.X, (float)instance.Offset.Y);
			int grandTotalRowPosition = this.getGrandTotalRowPosition(instance);
			bool grandTotalRowIsOnTop = grandTotalRowPosition == instance.NumberOfColumnGroups;
			int grandTotalRowHeight = this.getGrandTotalRowHeight(instance);
			GridRowColumnAreas rowColumnAreas = instance.RowColumnAreas;
			for (int i = 0; i < rowColumnAreas.Count; i++)
			{
				this.drawGridArea(rowColumnAreas[i], g, grandTotalRowHeight, grandTotalRowIsOnTop);
			}
			this.draw_ReportObjectInstanceInGrid(instance, g);
			LineObjectInstances gridLineInstances = instance.GridLineInstances;
			if (gridLineInstances != null)
			{
				for (int j = 0; j < gridLineInstances.Count; j++)
				{
					this.drawGridLine(gridLineInstances[j], g);
				}
			}
			g.TranslateTransform((float)(-(float)instance.Offset.X), (float)(-(float)instance.Offset.Y));
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000A5C8 File Offset: 0x000095C8
		private GridRowColumnArea getGrandTotalRowArea(GridObjectInstance instance)
		{
			GridRowColumnAreas rowColumnAreas = instance.RowColumnAreas;
			for (int i = 0; i < rowColumnAreas.Count; i++)
			{
				GridRowColumnArea gridRowColumnArea = rowColumnAreas[i];
				if (gridRowColumnArea.GrandTotal && gridRowColumnArea.IsForRow)
				{
					return gridRowColumnArea;
				}
			}
			return null;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000A624 File Offset: 0x00009624
		private int getGrandTotalRowHeight(GridObjectInstance instance)
		{
			GridRowColumnArea grandTotalRowArea = this.getGrandTotalRowArea(instance);
			int result;
			if (grandTotalRowArea != null)
			{
				result = grandTotalRowArea.Size.Height;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000A658 File Offset: 0x00009658
		private int getGrandTotalRowPosition(GridObjectInstance instance)
		{
			GridRowColumnArea grandTotalRowArea = this.getGrandTotalRowArea(instance);
			int result;
			if (grandTotalRowArea != null)
			{
				result = (int)grandTotalRowArea.RowOrColumnNumber;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000A684 File Offset: 0x00009684
		private void drawGridArea(GridRowColumnArea gridArea, Graphics g, int grandTotalRowHeight, bool grandTotalRowIsOnTop)
		{
			if (gridArea.BackColor != Color.Empty && gridArea.BackColor != Color.Transparent)
			{
				Size size = new Size(gridArea.Size.Width, gridArea.Size.Height);
				Point point = new Point(gridArea.Offset.X, gridArea.Offset.Y);
				if (!(gridArea is GridRowColumnLabel))
				{
					if (!gridArea.IsForRow && !gridArea.GrandTotal)
					{
						size.Height -= grandTotalRowHeight;
						if (grandTotalRowIsOnTop)
						{
							point.Y += grandTotalRowHeight;
						}
					}
				}
				int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + point.X;
				if (num < this.m_PageWidth)
				{
					int num2 = size.Width;
					int num3 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + point.X + num2;
					if (num3 > this.m_PageWidth)
					{
						num2 -= num3 - this.m_PageWidth;
						if (num2 <= 0)
						{
							return;
						}
					}
					Rectangle rect = new Rectangle(point.X, point.Y, num2, size.Height);
					Brush brush = new SolidBrush(gridArea.BackColor);
					g.FillRectangle(brush, rect);
					brush.Dispose();
				}
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000A824 File Offset: 0x00009824
		private void drawGridLine(LineObjectInstance gridLine, Graphics g)
		{
			LineStyle lineStyle = gridLine.LineStyle;
			Size size = new Size(gridLine.BottomRight.X - gridLine.TopLeft.X, gridLine.BottomRight.Y - gridLine.TopLeft.Y);
			Point point = new Point(gridLine.TopLeft.X, gridLine.TopLeft.Y);
			int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + point.X;
			if (num < this.m_PageWidth)
			{
				int num2 = size.Width;
				int num3 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + point.X + num2;
				if (num3 > this.m_PageWidth)
				{
					if (gridLine.BottomRight.X == gridLine.TopLeft.X)
					{
						return;
					}
					num2 -= num3 - this.m_PageWidth;
					if (num2 <= 0)
					{
						return;
					}
				}
				Rectangle rect = new Rectangle(point.X, point.Y, num2, size.Height);
				if (rect.Width != 0 || rect.Height != 0)
				{
					if (lineStyle == LineStyle.SingleLine && rect.Width > 0 && rect.Height > 0)
					{
						Brush brush = new SolidBrush(gridLine.LineColor);
						g.FillRectangle(brush, rect);
						brush.Dispose();
					}
					else
					{
						DashStyle style = DashStyle.Solid;
						if (lineStyle == LineStyle.DashLine || lineStyle == LineStyle.DotLine)
						{
							style = ((lineStyle == LineStyle.DashLine) ? DashStyle.Dash : DashStyle.Dot);
						}
						this.drawWithPen(gridLine.LineColor, style, point.X, point.Y, point.X + num2, point.Y + size.Height, g);
					}
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000AA30 File Offset: 0x00009A30
		private void drawWithPen(Color color, DashStyle style, int startX, int startY, int endX, int endY, Graphics g)
		{
			float width = (float)this.m_TwipsPerPixel;
			Pen pen = new Pen(color, width);
			pen.DashStyle = style;
			g.DrawLine(pen, startX, startY, endX, endY);
			pen.Dispose();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000AA70 File Offset: 0x00009A70
		private void draw_FieldObjectInstance(FieldObjectInstance fieldObject, Graphics g)
		{
			int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + fieldObject.Offset.X;
			if (num < this.m_PageWidth)
			{
				int num2 = fieldObject.Size.Width;
				int num3 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + fieldObject.Offset.X + num2;
				bool flag = false;
				if (num3 > this.m_PageWidth)
				{
					num2 = fieldObject.Size.Width - (num3 - this.m_PageWidth);
					if (num2 <= 0)
					{
						return;
					}
					flag = true;
				}
				int height = fieldObject.Size.Height;
				Rectangle clipRect = new Rectangle(fieldObject.Offset.X - 1, fieldObject.Offset.Y - 1, num2 + 2, height + 2);
				Region region = this.CreateNormalizedClippingRegion(clipRect, g);
				Region clip = g.Clip;
				g.SetClip(region, CombineMode.Intersect);
				TwipRect twipRect = new TwipRect(fieldObject.Offset.X, fieldObject.Offset.Y, fieldObject.Offset.X + num2, fieldObject.Offset.Y + height);
				ObjectFormat objectFormat = fieldObject.ObjectFormat;
				Alignment alignment = Alignment.DefaultAlign;
				short num4 = 0;
				if (objectFormat != null)
				{
					num4 = objectFormat.Rotation;
					alignment = fieldObject.ObjectFormat.HorizontalAlignment;
				}
				if (alignment == Alignment.DefaultAlign)
				{
					if (fieldObject.IsFieldNumeric)
					{
						alignment = Alignment.RightAlign;
					}
					else
					{
						alignment = Alignment.LeftAlign;
					}
				}
				else if (alignment == Alignment.Justified)
				{
					alignment = Alignment.LeftAlign;
				}
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				FieldFormat fieldFormat = fieldObject.FieldFormat;
				if (fieldFormat != null && fieldFormat.StringFieldFormat != null)
				{
					num5 = fieldFormat.StringFieldFormat.FirstLineIndent;
					num6 = fieldFormat.StringFieldFormat.LeftLineIndent;
					num7 = fieldFormat.StringFieldFormat.RightLineIndent;
				}
				int num8 = num6 + num5;
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				NumericFieldObjectInstance numericFieldObjectInstance = null;
				Font font = this.GetFont(fieldObject.FontColor);
				StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
				stringFormat.FormatFlags &= ~StringFormatFlags.FitBlackBox;
				stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
				stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
				if (font.GdiVerticalFont)
				{
					stringFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
				}
				if (fieldObject.IsFieldNumeric)
				{
					numericFieldObjectInstance = (NumericFieldObjectInstance)fieldObject;
					num9 = (int)g.MeasureString(numericFieldObjectInstance.PrefixReserve, font, this.m_layout, stringFormat).Width;
					num10 = (int)g.MeasureString(numericFieldObjectInstance.SuffixReserve, font, this.m_layout, stringFormat).Width;
					num11 = (int)g.MeasureString(numericFieldObjectInstance.FixedLeftReserve, font, this.m_layout, stringFormat).Width;
					num12 = (int)g.MeasureString(numericFieldObjectInstance.FixedRightReserve, font, this.m_layout, stringFormat).Width;
				}
				int num13 = (int)font.GetHeight(g);
				int num14 = twipRect.top;
				int num15 = 0;
				ArrayList textLines = fieldObject.TextLines;
				int count = textLines.Count;
				Brush brush = new SolidBrush(fieldObject.FontColor.ForeColor);
				int i = 0;
				while (i < count)
				{
					Rectangle rectangle = new Rectangle(twipRect.left, num14, twipRect.right - twipRect.left, twipRect.bottom - twipRect.top);
					int num16 = (num4 == 0) ? (twipRect.left + num8) : num8;
					int num17 = (num4 == 0) ? (twipRect.right - twipRect.left - num8 - num7) : (twipRect.bottom - twipRect.top);
					int num18 = 0;
					switch (alignment)
					{
					case Alignment.LeftAlign:
						if (i <= 0)
						{
							goto IL_40D;
						}
						break;
					case Alignment.HorizontalCenterAlign:
						goto IL_40D;
					case Alignment.RightAlign:
						goto IL_40D;
					}
					IL_4AA:
					int num20;
					int num21;
					if (i == 0)
					{
						num18 += num9 + num10;
						if (num11 > 0)
						{
							int num19 = 0;
							if (!fieldObject.LeftAlignFixedLeft)
							{
								num19 += num11 - (int)g.MeasureString(numericFieldObjectInstance.FixedLeft, font, this.m_layout, stringFormat).Width;
							}
							num20 = num16 + num19;
							num21 = num14;
							if (num4 == 90)
							{
								num20 = rectangle.X + num15;
								num21 = rectangle.Y + rectangle.Width - num16 - num19;
								if (font.GdiVerticalFont)
								{
									num20 += (int)font.GetHeight(g);
								}
							}
							if (num4 == 270)
							{
								num20 = rectangle.X + rectangle.Width - num15;
								num21 = rectangle.Y + num16 + num19;
								if (font.GdiVerticalFont)
								{
									num20 -= (int)font.GetHeight(g);
								}
							}
							if (num4 == 0)
							{
								if (font.GdiVerticalFont)
								{
									num21 += (int)font.GetHeight(g);
								}
							}
							if (font.GdiVerticalFont)
							{
								this.rotate(g, num20, num21, (int)(360 - num4 - 90));
							}
							else
							{
								this.rotate(g, num20, num21, (int)(360 - num4));
							}
							if (flag)
							{
								g.DrawString(numericFieldObjectInstance.FixedLeft, font, brush, new Rectangle(num20, num21, num2, height), stringFormat);
							}
							else
							{
								g.DrawString(numericFieldObjectInstance.FixedLeft, font, brush, (float)num20, (float)num21, stringFormat);
							}
							if (font.GdiVerticalFont)
							{
								this.rotate(g, num20, num21, (int)(num4 + 90));
							}
							else
							{
								this.rotate(g, num20, num21, (int)num4);
							}
							num16 += num11;
							num17 -= num11;
						}
						if (num12 > 0)
						{
							int num19 = num17 - num12;
							if (fieldObject.RightAlignFixedRight)
							{
								num19 += num12 - (int)g.MeasureString(numericFieldObjectInstance.FixedRight, font, this.m_layout, stringFormat).Width;
							}
							num20 = num16 + num19;
							num21 = num14;
							if (num4 == 90)
							{
								num20 = rectangle.X + num15;
								num21 = rectangle.Y + rectangle.Height - num16 - num19;
								if (font.GdiVerticalFont)
								{
									num20 += (int)font.GetHeight(g);
								}
							}
							if (num4 == 270)
							{
								num20 = rectangle.X + rectangle.Width - num15;
								num21 = rectangle.Y + num16 + num19;
								if (font.GdiVerticalFont)
								{
									num20 -= (int)font.GetHeight(g);
								}
							}
							if (num4 == 0)
							{
								if (font.GdiVerticalFont)
								{
									num21 += (int)font.GetHeight(g);
								}
							}
							if (font.GdiVerticalFont)
							{
								this.rotate(g, num20, num21, (int)(360 - num4 - 90));
							}
							else
							{
								this.rotate(g, num20, num21, (int)(360 - num4));
							}
							if (flag)
							{
								g.DrawString(numericFieldObjectInstance.FixedRight, font, brush, new Rectangle(num20, num21, num2, height), stringFormat);
							}
							else
							{
								g.DrawString(numericFieldObjectInstance.FixedRight, font, brush, (float)num20, (float)num21, stringFormat);
							}
							if (font.GdiVerticalFont)
							{
								this.rotate(g, num20, num21, (int)(num4 + 90));
							}
							else
							{
								this.rotate(g, num20, num21, (int)num4);
							}
							num17 -= num12;
						}
					}
					int num22 = num16;
					switch (alignment)
					{
					case Alignment.HorizontalCenterAlign:
						if (num17 - num18 > 0)
						{
							num22 += (num17 - num18) / 2;
						}
						break;
					case Alignment.RightAlign:
						num22 += num17 - num18;
						break;
					}
					if (i == 0 && num9 > 0)
					{
						int num23 = 0;
						if (alignment == Alignment.RightAlign)
						{
							num23 = num9 - (int)g.MeasureString(numericFieldObjectInstance.Prefix, font, this.m_layout, stringFormat).Width;
						}
						num20 = num22 + num23;
						num21 = num14;
						if (num4 == 90)
						{
							num20 = rectangle.X + num15;
							num21 = rectangle.Y + rectangle.Height - num23 - num22;
							if (font.GdiVerticalFont)
							{
								num20 += (int)font.GetHeight(g);
							}
						}
						if (num4 == 270)
						{
							num20 = rectangle.X + rectangle.Width - num15;
							num21 = rectangle.Y + num23 + num22;
							if (font.GdiVerticalFont)
							{
								num20 -= (int)font.GetHeight(g);
							}
						}
						if (num4 == 0)
						{
							if (font.GdiVerticalFont)
							{
								num21 += (int)font.GetHeight(g);
							}
						}
						if (font.GdiVerticalFont)
						{
							this.rotate(g, num20, num21, (int)(360 - num4 - 90));
						}
						else
						{
							this.rotate(g, num20, num21, (int)(360 - num4));
						}
						if (flag)
						{
							g.DrawString(numericFieldObjectInstance.Prefix, font, brush, new Rectangle(num20, num21, num2, height), stringFormat);
						}
						else
						{
							g.DrawString(numericFieldObjectInstance.Prefix, font, brush, (float)num20, (float)num21, stringFormat);
						}
						if (font.GdiVerticalFont)
						{
							this.rotate(g, num20, num21, (int)(num4 + 90));
						}
						else
						{
							this.rotate(g, num20, num21, (int)num4);
						}
						num22 += num9;
						num18 -= num9;
					}
					num20 = num22;
					num21 = num14;
					string s = (string)textLines[i];
					if (num4 == 90)
					{
						num20 = rectangle.X + num15;
						num21 = rectangle.Y + rectangle.Height - num22;
						if (font.GdiVerticalFont)
						{
							num20 += (int)font.GetHeight(g);
						}
					}
					if (num4 == 270)
					{
						num20 = rectangle.X + rectangle.Width - num15;
						num21 = rectangle.Y + num22;
						if (font.GdiVerticalFont)
						{
							num20 -= (int)font.GetHeight(g);
						}
					}
					if (num4 == 0)
					{
						if (font.GdiVerticalFont)
						{
							num21 += (int)font.GetHeight(g);
						}
					}
					if (font.GdiVerticalFont)
					{
						this.rotate(g, num20, num21, (int)(360 - num4 - 90));
					}
					else
					{
						this.rotate(g, num20, num21, (int)(360 - num4));
					}
					int num24 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + num20;
					if (num3 > this.m_PageWidth)
					{
						int width = this.m_PageWidth - num24;
						g.DrawString(s, font, brush, new Rectangle(num20, num21, width, height), stringFormat);
					}
					else
					{
						g.DrawString(s, font, brush, (float)num20, (float)num21, stringFormat);
					}
					if (font.GdiVerticalFont)
					{
						this.rotate(g, num20, num21, (int)(num4 + 90));
					}
					else
					{
						this.rotate(g, num20, num21, (int)num4);
					}
					if (i == 0 && num10 > 0)
					{
						num18 -= num10;
						num22 += num18;
						num20 = num22;
						num21 = num14;
						if (num4 == 90)
						{
							num20 = rectangle.X + num15;
							num21 = rectangle.Y + rectangle.Height - num22;
							if (font.GdiVerticalFont)
							{
								num20 += (int)font.GetHeight(g);
							}
						}
						if (num4 == 270)
						{
							num20 = rectangle.X + rectangle.Width - num15;
							num21 = rectangle.Y + num22;
							if (font.GdiVerticalFont)
							{
								num20 -= (int)font.GetHeight(g);
							}
						}
						if (num4 == 0)
						{
							if (font.GdiVerticalFont)
							{
								num21 += (int)font.GetHeight(g);
							}
						}
						if (font.GdiVerticalFont)
						{
							this.rotate(g, num20, num21, (int)(360 - num4 - 90));
						}
						else
						{
							this.rotate(g, num20, num21, (int)(360 - num4));
						}
						if (flag)
						{
							g.DrawString(numericFieldObjectInstance.Suffix, font, brush, new Rectangle(num20, num21, num2, height), stringFormat);
						}
						else
						{
							g.DrawString(numericFieldObjectInstance.Suffix, font, brush, (float)num20, (float)num21, stringFormat);
						}
						if (font.GdiVerticalFont)
						{
							this.rotate(g, num20, num21, (int)(num4 + 90));
						}
						else
						{
							this.rotate(g, num20, num21, (int)num4);
						}
					}
					num8 = num6;
					if (num4 == 0)
					{
						num14 += num13;
					}
					else
					{
						num15 += num13;
					}
					i++;
					continue;
					IL_40D:
					if (CultureInfo.CurrentCulture.LCID == 1041)
					{
						double num25 = 0.0;
						if (alignment == Alignment.RightAlign)
						{
							num25 = this.CalcTwipsPerPixel((double)g.DpiX);
						}
						num18 = (int)Math.Ceiling(num25 + (double)g.MeasureString((string)textLines[i], font, this.m_layout, stringFormat).Width);
					}
					else
					{
						num18 = (int)this.MeasureStringAccurate((string)textLines[i], font, this.m_layout, stringFormat, g);
					}
					goto IL_4AA;
				}
				brush.Dispose();
				g.SetClip(clip, CombineMode.Replace);
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000B94A File Offset: 0x0000A94A
		private void rotate(Graphics g, int x, int y, int angle)
		{
			g.TranslateTransform((float)x, (float)y);
			g.RotateTransform((float)angle);
			g.TranslateTransform((float)(-(float)x), (float)(-(float)y));
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000B970 File Offset: 0x0000A970
		private void drawStringWithRotation(Graphics g, int x, int y, int rotatingAngle, Font font, Brush brush, StringFormat stringFormat, string text)
		{
			g.TranslateTransform((float)x, (float)y);
			g.RotateTransform((float)(360 - rotatingAngle));
			g.TranslateTransform((float)(-(float)x), (float)(-(float)y));
			this.m_g.DrawString(text, font, brush, (float)x, (float)y, stringFormat);
			g.TranslateTransform((float)x, (float)y);
			g.RotateTransform((float)rotatingAngle);
			g.TranslateTransform((float)(-(float)x), (float)(-(float)y));
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000B9E0 File Offset: 0x0000A9E0
		private int calculateStringWidth(Graphics g, Font font, StringFormat stringFormat, string text)
		{
			if (g == null)
			{
			}
			int result;
			if (font.GdiVerticalFont)
			{
				result = (int)this.m_g.MeasureString(text, font, this.m_layout, stringFormat).Height;
			}
			else
			{
				result = (int)this.m_g.MeasureString(text, font, this.m_layout, stringFormat).Width;
			}
			return result;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000BA4C File Offset: 0x0000AA4C
		private int calculateStringWidthAccurate(Graphics g, Font font, StringFormat stringFormat, int rotation, string text)
		{
			if (g == null)
			{
			}
			int result;
			if (font.GdiVerticalFont)
			{
				int num = 0;
				stringFormat.FormatFlags &= ~StringFormatFlags.DirectionVertical;
				if (rotation == 90 || rotation == 270)
				{
					for (int i = 0; i < text.Length; i++)
					{
						string text2 = text.Substring(i, 1);
						num += (int)this.m_g.MeasureString(text2, font, this.m_layout, stringFormat).Height;
					}
				}
				stringFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
				result = num;
			}
			else
			{
				result = (int)this.m_g.MeasureString(text, font, this.m_layout, stringFormat).Width;
			}
			return result;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000BB28 File Offset: 0x0000AB28
		private Point calculateTabUnitStartingPosition(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, Rectangle clipRect, int lineOffset, int baseline, int rotation, Paragraph paragraph, bool justified, out int rtnDrawingOffset)
		{
			int num = 0;
			int count = tabUnit.ParagraphElements.Count;
			while (tabUnit.ParagraphElements[num] is TabElement && num < count)
			{
				num++;
			}
			int runCount = (int)tabUnit.RunCount;
			rtnDrawingOffset = 0;
			Point result;
			if (runCount <= 0)
			{
				result = new Point(0, 0);
			}
			else
			{
				bool flag = true;
				if (paragraph.RightToLeftReading)
				{
					flag = false;
				}
				int num2 = lineOffset;
				int num3;
				if (flag)
				{
					num3 = (int)tabUnit.VisualToLogical[0];
				}
				else
				{
					num3 = (int)tabUnit.VisualToLogical[runCount - 1];
				}
				TextElement textElement = (TextElement)tabUnit.ParagraphElements[num3 + num];
				this.GetFont(textElement.FontColor);
				switch (tabUnit.Alignment)
				{
				case Alignment.LeftAlign:
					num2 += tabUnit.Position;
					break;
				case Alignment.HorizontalCenterAlign:
					if (justified)
					{
						num2 += tabUnit.Position;
					}
					else
					{
						num2 += tabUnit.Position - this.getTabUnitNonWhiteWidth(tabUnit) / 2;
					}
					break;
				case Alignment.RightAlign:
					if (justified)
					{
						num2 = clipRect.Width - paragraph.RightIndent;
					}
					else
					{
						num2 += tabUnit.Position;
					}
					break;
				case Alignment.Decimal:
					if (justified)
					{
						num2 += tabUnit.Position;
					}
					else
					{
						num2 += tabUnit.Position - this.getLeadingWidth(tabUnit);
					}
					break;
				}
				rtnDrawingOffset = num2;
				int num4 = 0;
				int num5 = 0;
				if (rotation == 90)
				{
					num4 = clipRect.Left;
					num4 += baseline;
					num5 = clipRect.Bottom;
					if (flag)
					{
						num5 -= num2;
					}
					else
					{
						num5 += num2;
					}
				}
				if (rotation == 270)
				{
					num4 = clipRect.Left;
					num5 = clipRect.Top;
					num4 += clipRect.Width;
					num4 -= baseline;
					if (flag)
					{
						num5 += num2;
					}
					else
					{
						num5 -= num2;
					}
				}
				if (rotation == 0)
				{
					num5 = clipRect.Top;
					if (flag)
					{
						num4 = clipRect.Left;
						num4 += num2;
					}
					else
					{
						num4 = clipRect.Right;
						num4 -= num2;
					}
					num5 += baseline;
				}
				result = new Point(num4, num5);
			}
			return result;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000BDBC File Offset: 0x0000ADBC
		private void draw_TabUnitWithVerticalFont(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, Rectangle clipRect, int lineOffset, int baseline, int rotation, Paragraph paragraph, bool justified)
		{
			int drawingOffset = 0;
			Point point = this.calculateTabUnitStartingPosition(tabUnit, clipRect, lineOffset, baseline, rotation, paragraph, justified, out drawingOffset);
			int num = point.X;
			int num2 = point.Y;
			int num3 = 0;
			int count = tabUnit.ParagraphElements.Count;
			while (tabUnit.ParagraphElements[num3] is TabElement && num3 < count)
			{
				num3++;
			}
			int runCount = (int)tabUnit.RunCount;
			bool flag = true;
			if (paragraph.RightToLeftReading)
			{
				flag = false;
			}
			SolidBrush solidBrush = null;
			double num4 = 0.0;
			if (justified)
			{
				int stringWidth = this.calculateStringWidthForJustifiedTabUnit(tabUnit, paragraph);
				num4 = this.calculateWhiteSpaceAdjustorForVerticalFont(tabUnit, drawingOffset, clipRect, flag, rotation, stringWidth);
			}
			for (int i = 0; i < runCount; i++)
			{
				int num5;
				if (flag)
				{
					num5 = (int)tabUnit.VisualToLogical[i];
				}
				else
				{
					num5 = (int)tabUnit.VisualToLogical[runCount - i - 1];
				}
				TextElement textElement = (TextElement)tabUnit.ParagraphElements[num5 + num3];
				Font font = this.GetFont(textElement.FontColor);
				if (solidBrush == null || solidBrush.Color != textElement.FontColor.ForeColor)
				{
					if (solidBrush != null)
					{
						solidBrush.Dispose();
					}
					solidBrush = new SolidBrush(textElement.FontColor.ForeColor);
				}
				StringFormat tabDrawingLTRFormat = this.m_tabDrawingLTRFormat;
				tabDrawingLTRFormat.Alignment = (flag ? StringAlignment.Near : StringAlignment.Far);
				int num6 = rotation;
				if (font.GdiVerticalFont)
				{
					tabDrawingLTRFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
					num6 += 90;
				}
				else
				{
					tabDrawingLTRFormat.FormatFlags &= ~StringFormatFlags.DirectionVertical;
				}
				int num7 = this.caculateXAdjustment(rotation, font);
				int num8 = this.caculateYAdjustment(rotation, font);
				int characterSpacing = textElement.CharacterSpacing;
				int textWidth = 0;
				if (characterSpacing <= 0 && (!justified || num4 == 0.0))
				{
					this.drawStringWithRotation(this.m_g, num + num7, num2 + num8, num6, font, solidBrush, tabDrawingLTRFormat, textElement.Text);
					textWidth = this.calculateStringWidth(this.m_g, font, tabDrawingLTRFormat, textElement.Text);
				}
				else if (characterSpacing > 0)
				{
					textWidth = this.drawStringWithRotationAndCharSpacing(this.m_g, num + num7, num2 + num8, rotation, num6, font, solidBrush, tabDrawingLTRFormat, textElement.Text, characterSpacing, textElement.NeedsToJoinTheNext);
				}
				else if (justified && num4 != 0.0)
				{
					bool lastElement = i == runCount - 1;
					textWidth = this.drawJustifiedStringWithRotation(this.m_g, num + num7, num2 + num8, rotation, num6, font, solidBrush, tabDrawingLTRFormat, textElement.Text, num4, textElement.IsWhiteSpace, lastElement);
				}
				num = this.caculateNextX(num, rotation, flag, textWidth);
				num2 = this.caculateNextY(num2, rotation, flag, textWidth);
			}
			solidBrush.Dispose();
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000C0E4 File Offset: 0x0000B0E4
		private int drawJustifiedStringWithRotation(Graphics g, int x, int y, int rotation, int rotatingAngle, Font font, Brush brush, StringFormat stringFormat, string text, double whiteSpaceAdjustor, bool[] isWhiteSpace, bool lastElement)
		{
			int num = 0;
			double num2 = 0.0;
			if (lastElement)
			{
				text = this.removeTrailingSpace(text, isWhiteSpace);
			}
			int length = text.Length;
			int num3 = x;
			int num4 = y;
			for (int i = 0; i < length; i++)
			{
				if (i < isWhiteSpace.Length && isWhiteSpace[i])
				{
					string text2 = text.Substring(num, i - num + 1);
					this.drawStringWithRotation(g, num3, num4, rotatingAngle, font, brush, stringFormat, text2);
					int num5 = this.calculateStringWidth(g, font, stringFormat, text2);
					num3 = this.caculateNextXForJustifiedString(num3, rotation, whiteSpaceAdjustor, num5);
					num4 = this.caculateNextYForJustifiedString(num4, rotation, whiteSpaceAdjustor, num5);
					num2 += (double)num5 + whiteSpaceAdjustor;
					num = i + 1;
				}
			}
			if (num < length)
			{
				string text2 = text.Substring(num);
				this.drawStringWithRotation(g, num3, num4, rotatingAngle, font, brush, stringFormat, text2);
				num2 += (double)this.calculateStringWidth(g, font, stringFormat, text2);
			}
			return (int)num2;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000C204 File Offset: 0x0000B204
		private int calculateStringWidthForJustifiedTabUnit(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, Paragraph paragraph)
		{
			int num = 0;
			int count = tabUnit.ParagraphElements.Count;
			while (tabUnit.ParagraphElements[num] is TabElement && num < count)
			{
				num++;
			}
			int runCount = (int)tabUnit.RunCount;
			bool flag = true;
			if (paragraph.RightToLeftReading)
			{
				flag = false;
			}
			int num2 = 0;
			for (int i = 0; i < runCount; i++)
			{
				int num3;
				if (flag)
				{
					num3 = (int)tabUnit.VisualToLogical[i];
				}
				else
				{
					num3 = (int)tabUnit.VisualToLogical[runCount - i - 1];
				}
				TextElement textElement = (TextElement)tabUnit.ParagraphElements[num3 + num];
				Font font = this.GetFont(textElement.FontColor);
				StringFormat tabDrawingLTRFormat = this.m_tabDrawingLTRFormat;
				tabDrawingLTRFormat.Alignment = (flag ? StringAlignment.Near : StringAlignment.Far);
				if (font.GdiVerticalFont)
				{
					tabDrawingLTRFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
				}
				else
				{
					tabDrawingLTRFormat.FormatFlags &= ~StringFormatFlags.DirectionVertical;
				}
				bool lastElement = i == runCount - 1;
				num2 += this.calculateWidthOfJustifiedStringWithRotation(this.m_g, font, tabDrawingLTRFormat, textElement.Text, textElement.IsWhiteSpace, lastElement);
			}
			return num2;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000C354 File Offset: 0x0000B354
		private int calculateWidthOfJustifiedStringWithRotation(Graphics g, Font font, StringFormat stringFormat, string text, bool[] isWhiteSpace, bool lastElement)
		{
			int num = 0;
			double num2 = 0.0;
			if (lastElement)
			{
				text = this.removeTrailingSpace(text, isWhiteSpace);
			}
			int length = text.Length;
			for (int i = 0; i < length; i++)
			{
				if (i < isWhiteSpace.Length && isWhiteSpace[i])
				{
					string text2 = text.Substring(num, i - num + 1);
					int num3 = this.calculateStringWidth(g, font, stringFormat, text2);
					num2 += (double)num3;
					num = i + 1;
				}
			}
			if (num < length)
			{
				string text2 = text.Substring(num);
				num2 += (double)this.calculateStringWidth(g, font, stringFormat, text2);
			}
			return (int)num2;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000C410 File Offset: 0x0000B410
		private string removeTrailingSpace(string text, bool[] isWhiteSpace)
		{
			int num = 0;
			for (int i = isWhiteSpace.Length - 1; i >= 0; i--)
			{
				if (!isWhiteSpace[i])
				{
					num = i + 1;
					break;
				}
			}
			string result;
			if (num <= 0)
			{
				result = text;
			}
			else
			{
				string text2 = text.Substring(0, num);
				result = text2;
			}
			return result;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000C468 File Offset: 0x0000B468
		private int lastSubStringStartPosition(string text, bool[] isWhiteSpace)
		{
			if (text == null)
			{
			}
			int result = 0;
			bool flag = false;
			for (int i = isWhiteSpace.Length - 1; i >= 0; i--)
			{
				if (!isWhiteSpace[i])
				{
					flag = true;
				}
				if (isWhiteSpace[i] && flag)
				{
					result = i + 1;
					break;
				}
			}
			return result;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000C4D0 File Offset: 0x0000B4D0
		private int caculateNextXForJustifiedString(int curX, int rotation, double whiteSpaceAdjustor, int widthOfTextToDraw)
		{
			int result;
			if (rotation != 0)
			{
				result = curX;
			}
			else
			{
				int num = (int)((double)curX + whiteSpaceAdjustor + (double)widthOfTextToDraw);
				result = num;
			}
			return result;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000C4FC File Offset: 0x0000B4FC
		private int caculateNextYForJustifiedString(int curY, int rotation, double whiteSpaceAdjustor, int widthOfTextToDraw)
		{
			int result;
			if (rotation == 0)
			{
				result = curY;
			}
			else
			{
				int num = curY;
				if (rotation == 90)
				{
					num -= (int)(whiteSpaceAdjustor + (double)widthOfTextToDraw);
				}
				if (rotation == 270)
				{
					num += (int)(whiteSpaceAdjustor + (double)widthOfTextToDraw);
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000C554 File Offset: 0x0000B554
		private int drawStringWithRotationAndCharSpacing(Graphics g, int x, int y, int rotation, int rotatingAngle, Font font, Brush brush, StringFormat stringFormat, string text, int charSpacing, bool[] needsToJoinTheNextFlags)
		{
			string text2 = string.Empty;
			int length = text.Length;
			int num = x;
			int num2 = y;
			for (int i = 0; i < length; i++)
			{
				text2 += text[i];
				if (i >= needsToJoinTheNextFlags.Length || !needsToJoinTheNextFlags[i])
				{
					int num3 = this.calculateStringWidth(g, font, stringFormat, text2);
					int num4 = this.caculateXForCurChar(num, rotation, charSpacing, num3);
					int num5 = this.caculateYForCurChar(num2, rotation, charSpacing, num3);
					this.drawStringWithRotation(this.m_g, num4, num5, rotatingAngle, font, brush, stringFormat, text2);
					int num6 = (num3 > charSpacing) ? num3 : charSpacing;
					if (num < num4)
					{
						num += num6;
					}
					else if (num > num4)
					{
						num -= num6;
					}
					if (num2 < num5)
					{
						num2 += num6;
					}
					else if (num2 > num5)
					{
						num2 -= num6;
					}
					text2 = string.Empty;
				}
			}
			int num7 = (num - x < 0) ? (x - num) : (num - x);
			int num8 = (num2 - y < 0) ? (y - num2) : (num2 - y);
			return (num7 > num8) ? num7 : num8;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000C6B4 File Offset: 0x0000B6B4
		private int caculateXForCurChar(int curX, int rotation, int charSpacing, int widthOfTextToDraw)
		{
			int result;
			if (rotation != 0)
			{
				result = curX;
			}
			else if (charSpacing < widthOfTextToDraw)
			{
				result = curX;
			}
			else
			{
				int num = curX + (charSpacing / 2 - widthOfTextToDraw / 2);
				result = num;
			}
			return result;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000C6F0 File Offset: 0x0000B6F0
		private int caculateYForCurChar(int curY, int rotation, int charSpacing, int widthOfTextToDraw)
		{
			int result;
			if (rotation == 0)
			{
				result = curY;
			}
			else
			{
				int num = 0;
				if (charSpacing < widthOfTextToDraw)
				{
					result = curY;
				}
				else
				{
					if (rotation == 270)
					{
						num = curY + (charSpacing / 2 - widthOfTextToDraw / 2);
					}
					if (rotation == 90)
					{
						num = curY - (charSpacing / 2 - widthOfTextToDraw / 2);
					}
					result = num;
				}
			}
			return result;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000C75C File Offset: 0x0000B75C
		private int caculateNextX(int curX, int rotation, bool drawLeftToRight, int textWidth)
		{
			int result;
			if (rotation == 270)
			{
				result = curX;
			}
			else if (rotation == 90)
			{
				result = curX;
			}
			else
			{
				int num;
				if (drawLeftToRight)
				{
					num = curX + textWidth;
				}
				else
				{
					num = curX - textWidth;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000C7AC File Offset: 0x0000B7AC
		private int caculateNextY(int curY, int rotation, bool drawLeftToRight, int textWidth)
		{
			int num = curY;
			if (rotation == 270)
			{
				if (drawLeftToRight)
				{
					num += textWidth;
				}
				else
				{
					num -= textWidth;
				}
			}
			if (rotation == 90)
			{
				if (drawLeftToRight)
				{
					num -= textWidth;
				}
				else
				{
					num += textWidth;
				}
			}
			return num;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000C808 File Offset: 0x0000B808
		private int caculateXAdjustment(int rotation, Font font)
		{
			int num = 0;
			if (rotation == 270 && font.GdiVerticalFont)
			{
				num -= (int)font.GetHeight(this.m_g);
			}
			if (rotation == 90 && font.GdiVerticalFont)
			{
				num += (int)font.GetHeight(this.m_g);
			}
			if (rotation == 270)
			{
				num += (int)PageRender.getFontAscent(font);
			}
			if (rotation == 90)
			{
				num -= (int)PageRender.getFontAscent(font);
			}
			return num;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000C8A4 File Offset: 0x0000B8A4
		private int caculateYAdjustment(int rotation, Font font)
		{
			int num = 0;
			if (rotation == 0 && font.GdiVerticalFont)
			{
				num += (int)font.GetHeight(this.m_g);
			}
			if (rotation == 0)
			{
				num -= (int)PageRender.getFontAscent(font);
			}
			return num;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000C8F8 File Offset: 0x0000B8F8
		private void draw_TextElement(TextElement textElement, int yOffset, int xOffset, Graphics g, int textRotation, int alignOptions, Rectangle clipRect)
		{
			Font font = this.GetFont(textElement.FontColor);
			int num = 0;
			bool flag = (alignOptions & 1) != 0;
			if (flag)
			{
				yOffset -= (int)PageRender.getFontAscent(font);
			}
			int num2 = xOffset + num;
			int num3 = yOffset;
			if (textRotation == 90)
			{
				num2 = clipRect.X + (yOffset - clipRect.Y);
				num3 = clipRect.Y + clipRect.Height - (xOffset - clipRect.X) - num;
				if (font.GdiVerticalFont)
				{
					this.rotate(g, num2, num3, 360 - textRotation - 90);
				}
				else
				{
					this.rotate(g, num2, num3, 360 - textRotation);
				}
			}
			if (textRotation == 270)
			{
				num2 = clipRect.X + clipRect.Width - (yOffset - clipRect.Y);
				num3 = clipRect.Y + (xOffset - clipRect.X) + num;
				if (font.GdiVerticalFont)
				{
					this.rotate(g, num2, num3, 360 - textRotation - 90);
				}
				else
				{
					this.rotate(g, num2, num3, 360 - textRotation);
				}
			}
			StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
			stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
			stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			if (font.GdiVerticalFont)
			{
				stringFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
			}
			SolidBrush solidBrush = new SolidBrush(textElement.FontColor.ForeColor);
			if (textElement.CharacterSpacing == 0)
			{
				g.DrawString(textElement.Text, font, solidBrush, (float)num2, (float)num3, stringFormat);
			}
			else
			{
				this.drawTextWithCharacterSpacing(textElement.Text, font, solidBrush, (float)num2, (float)num3, stringFormat, textElement.CharacterSpacing, g);
			}
			solidBrush.Dispose();
			if (textRotation == 90 || textRotation == 270)
			{
				if (font.GdiVerticalFont)
				{
					this.rotate(g, num2, num3, textRotation + 90);
				}
				else
				{
					this.rotate(g, num2, num3, textRotation);
				}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000CB4C File Offset: 0x0000BB4C
		protected void drawTextWithCharacterSpacing(string text, Font font, Brush brush, float x, float y, StringFormat stringFormat, int characterSpacing, Graphics g)
		{
			float num = (float)characterSpacing / 2f;
			string text2 = string.Empty;
			int i = 0;
			int length = text.Length;
			while (i < length)
			{
				float num2 = x;
				text2 += text[i];
				x += num - g.MeasureString(text2, font, this.m_layout, stringFormat).Width / 2f;
				g.DrawString(text2, font, brush, x, y, stringFormat);
				x = num2 + (float)characterSpacing;
				i++;
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000CBDC File Offset: 0x0000BBDC
		protected int getTabWidth(Paragraph paragraph, ParagraphElements elements, ArrayList elementWidthList, int xOffset, PageRender.TabUnit nextTabUnit, int textRotation, Graphics g)
		{
			if (textRotation == 0)
			{
			}
			int num = 0;
			Alignment alignment = Alignment.LeftAlign;
			TabStops tabStops = paragraph.TabStops;
			int i = 0;
			int count = tabStops.Count;
			while (i < count)
			{
				TabStop tabStop = tabStops[i];
				int xoffset = tabStop.XOffset;
				if (xoffset > xOffset && (num == 0 || num > xoffset))
				{
					num = xoffset;
					alignment = tabStop.Alignment;
				}
				i++;
			}
			if (num == 0)
			{
				int num2 = 360;
				num = (xOffset + num2) / num2 * num2;
			}
			int num3 = num - xOffset;
			switch (alignment)
			{
			case Alignment.HorizontalCenterAlign:
				num3 -= nextTabUnit.TextWidth / 2;
				break;
			case Alignment.RightAlign:
				num3 -= nextTabUnit.TextWidth;
				break;
			case Alignment.Decimal:
				for (int j = nextTabUnit.StartElementN; j <= nextTabUnit.EndElementN; j++)
				{
					ParagraphElement paragraphElement = elements[j];
					if (paragraphElement.Kind == ParagraphElementKind.TextElement)
					{
						TextElement textElement = (TextElement)paragraphElement;
						string text = textElement.Text;
						int num4 = text.IndexOf('.');
						if (num4 >= 0)
						{
							if (textElement.CharacterSpacing == 0)
							{
								string text2 = textElement.Text.Substring(0, num4);
								Font font = this.GetFont(textElement.FontColor);
								SizeF sizeF = g.MeasureString(text2, font);
								TwipSize twipSize = new TwipSize((int)sizeF.Width, (int)sizeF.Height);
								num3 -= twipSize.Width;
							}
							else
							{
								num3 -= num4 * textElement.CharacterSpacing;
							}
							break;
						}
						num3 -= ((PageRender.ElementWidthUnit)elementWidthList[j]).ElementWidth;
					}
				}
				break;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			return num3;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000CDF0 File Offset: 0x0000BDF0
		private void getTextMetrics(TextElement textElement, ref int ascent, ref int descent, int textRotation)
		{
			this.getTextMetrics(textElement.FontColor, ref ascent, ref descent, textRotation);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000CE04 File Offset: 0x0000BE04
		private void getTextMetrics(FontColor fontColor, ref int ascent, ref int descent, int textRotation)
		{
			if (fontColor == null)
			{
			}
			if (ascent == 0)
			{
			}
			if (descent == 0)
			{
			}
			if (textRotation == 0)
			{
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000CE4C File Offset: 0x0000BE4C
		private int getTextElementCharSpacingWidth(TextElement textElement)
		{
			return this.getTextElementCharSpacingWidth(textElement, false, true);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000CE68 File Offset: 0x0000BE68
		private int getTextElementCharSpacingWidth(TextElement textElement, bool ignoreTrailingWhitespace, bool drawLeftToRight)
		{
			int num = 0;
			bool[] needsToJoinTheNext = textElement.NeedsToJoinTheNext;
			int i = 0;
			int num2 = needsToJoinTheNext.Length;
			while (i < num2)
			{
				if (!needsToJoinTheNext[i])
				{
					num++;
				}
				i++;
			}
			if (ignoreTrailingWhitespace)
			{
				bool[] isWhiteSpace = textElement.IsWhiteSpace;
				if (isWhiteSpace.Length > 0)
				{
					if (drawLeftToRight)
					{
						int num3 = isWhiteSpace.Length - 1;
						while (num3 >= 0 && isWhiteSpace[num3])
						{
							num3--;
							num--;
						}
					}
					else
					{
						int num3 = 0;
						while (num3 < isWhiteSpace.Length && isWhiteSpace[num3])
						{
							num3++;
							num--;
						}
					}
				}
			}
			return num * textElement.CharacterSpacing;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000CF38 File Offset: 0x0000BF38
		private TwipSize getTextExtent(TextElement textElement, int textRotation, Graphics g)
		{
			if (textRotation == 0)
			{
			}
			StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
			stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
			stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			TwipSize textExtent = this.getTextExtent(textElement.Text, textElement.FontColor, g, stringFormat);
			if (textElement.CharacterSpacing != 0)
			{
				textExtent.Width = this.getTextElementCharSpacingWidth(textElement);
			}
			return textExtent;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000CFBC File Offset: 0x0000BFBC
		private TwipSize getTextExtent(string text, FontColor fontColor, Graphics g, StringFormat stringFormat)
		{
			Font font = this.GetFont(fontColor);
			SizeF sizeF = g.MeasureString(text, font, this.m_layout, stringFormat);
			TwipSize result = new TwipSize((int)sizeF.Width, (int)sizeF.Height);
			return result;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000D000 File Offset: 0x0000C000
		private void draw_TextObjectInstance(TextObjectInstance instance, Graphics g)
		{
			try
			{
				if (instance.UsingTabUnits)
				{
					this.new_draw_TextObjectInstance(instance, g);
				}
				else
				{
					this.old_draw_TextObjectInstance(instance, g);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000D04C File Offset: 0x0000C04C
		private int getTabUnitNonWhiteWidth(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit)
		{
			int num = 0;
			int num2 = 0;
			ParagraphElements paragraphElements = tabUnit.ParagraphElements;
			int count = paragraphElements.Count;
			while (paragraphElements[num2] is TabElement && num2 < count)
			{
				num2++;
			}
			StringFormat stdStringFormat = this.m_stdStringFormat;
			int runCount = (int)tabUnit.RunCount;
			int i = num2;
			int num3 = num2 + runCount;
			while (i < num3)
			{
				TextElement textElement = (TextElement)tabUnit.ParagraphElements[i];
				if (i == num3 - 1)
				{
					stdStringFormat = this.m_stdStringFormat;
				}
				if (textElement.CharacterSpacing == 0)
				{
					num += this.getTextExtent(textElement.Text, textElement.FontColor, this.m_g, stdStringFormat).Width;
				}
				else
				{
					num += this.getTextElementCharSpacingWidth(textElement);
				}
				i++;
			}
			return num;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000D138 File Offset: 0x0000C138
		private int getLeadingWidth(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit)
		{
			int num = 0;
			int num2 = 0;
			ParagraphElements paragraphElements = tabUnit.ParagraphElements;
			int count = paragraphElements.Count;
			while (paragraphElements[num2] is TabElement && num2 < count)
			{
				num2++;
			}
			int alignRunIndex = (int)tabUnit.AlignRunIndex;
			int num3 = num2 + alignRunIndex;
			for (int i = num2; i < num3; i++)
			{
				TextElement textElement = (TextElement)tabUnit.ParagraphElements[i];
				if (textElement.CharacterSpacing == 0)
				{
					num += this.getTextExtent(textElement.Text, textElement.FontColor, this.m_g, this.m_stdStringFormat).Width;
				}
				else
				{
					num += this.getTextElementCharSpacingWidth(textElement);
				}
			}
			int alignCharIndex = tabUnit.AlignCharIndex;
			if (alignCharIndex > 0)
			{
				TextElement textElement = (TextElement)paragraphElements[num3];
				string text = textElement.Text.Substring(0, alignCharIndex);
				if (textElement.CharacterSpacing == 0)
				{
					num += this.getTextExtent(text, textElement.FontColor, this.m_g, this.m_stdStringFormat).Width;
				}
				else
				{
					num += text.Length * textElement.CharacterSpacing;
				}
			}
			return num;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000D288 File Offset: 0x0000C288
		private int calcLineHeight(TextLine line)
		{
			int num = 0;
			TabUnits tabUnits = line.TabUnits;
			int count = tabUnits.Count;
			for (int i = 0; i < count; i++)
			{
				ParagraphElements paragraphElements = tabUnits[i].ParagraphElements;
				int count2 = paragraphElements.Count;
				for (int j = 0; j < count2; j++)
				{
					if (!(paragraphElements[j] is TabElement))
					{
						int height = this.getTextExtent((TextElement)paragraphElements[j], 0, this.m_g).Height;
						if (height > num)
						{
							num = height;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000D348 File Offset: 0x0000C348
		private int calcLineWidth(TextLine line, Rectangle clipRect, bool RTLReading)
		{
			if (RTLReading)
			{
			}
			int result;
			if (line.TabUnits.Count == 0)
			{
				result = 0;
			}
			else
			{
				int num = 0;
				CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit = line.TabUnits[line.TabUnits.Count - 1];
				switch (tabUnit.Alignment)
				{
				case Alignment.LeftAlign:
					num = tabUnit.Position + this.getTabUnitNonWhiteWidth(tabUnit);
					break;
				case Alignment.HorizontalCenterAlign:
					num = tabUnit.Position + this.getTabUnitNonWhiteWidth(tabUnit) / 2;
					break;
				case Alignment.RightAlign:
					num = tabUnit.Position;
					break;
				case Alignment.Decimal:
					if (this.getLeadingWidth(tabUnit) >= this.getTabUnitNonWhiteWidth(tabUnit))
					{
						num = tabUnit.Position;
					}
					else
					{
						num = tabUnit.Position + this.getTabUnitNonWhiteWidth(tabUnit) - this.getLeadingWidth(tabUnit);
					}
					break;
				}
				result = num - clipRect.Left;
			}
			return result;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000D430 File Offset: 0x0000C430
		private void draw_Paragraph(Paragraph paragraph, Rectangle clipRect, int startLineN, int endLineN, int YStartOffset, int rotation)
		{
			if (startLineN >= 0)
			{
				TextLines textLines = paragraph.TextLines;
				int count = textLines.Count;
				int firstLineIndent = paragraph.FirstLineIndent;
				int leftIndent = paragraph.LeftIndent;
				int rightIndent = paragraph.RightIndent;
				Alignment alignment = paragraph.Alignment;
				if (paragraph.RightToLeftReading)
				{
					switch (alignment)
					{
					case Alignment.LeftAlign:
						alignment = Alignment.RightAlign;
						break;
					case Alignment.RightAlign:
						alignment = Alignment.LeftAlign;
						break;
					}
				}
				for (int i = startLineN; i < endLineN; i++)
				{
					TextLine textLine = textLines[i];
					int num = textLine.BaseLine;
					int num2 = this.calcLineWidth(textLine, clipRect, paragraph.RightToLeftReading);
					int num3 = 0;
					bool justifyLine = false;
					switch (alignment)
					{
					case Alignment.HorizontalCenterAlign:
						if (rotation == 90)
						{
							if (i == 0)
							{
								num3 = (clipRect.Height - (leftIndent + firstLineIndent + num2 - rightIndent) - clipRect.Left) / 2;
							}
							else
							{
								num3 = (clipRect.Height - (leftIndent + num2 - rightIndent) - clipRect.Left) / 2;
							}
						}
						else if (rotation == 270)
						{
							if (i == 0)
							{
								num3 = (clipRect.Height - (leftIndent + firstLineIndent + num2 - rightIndent) - clipRect.Left) / 2;
							}
							else
							{
								num3 = (clipRect.Height - (leftIndent + num2 - rightIndent) - clipRect.Left) / 2;
							}
						}
						else
						{
							if (i == 0)
							{
								num3 = (clipRect.Width - (leftIndent + firstLineIndent + num2 + rightIndent) - clipRect.Left) / 2;
							}
							else
							{
								num3 = (clipRect.Width - (leftIndent + num2 + rightIndent) - clipRect.Left) / 2;
							}
							num3 = ((num3 < 0) ? 0 : num3);
						}
						break;
					case Alignment.RightAlign:
						if (rotation == 90)
						{
							num3 = clipRect.Height - (num2 - rightIndent + leftIndent) - clipRect.Left;
						}
						else if (rotation == 270)
						{
							num3 = clipRect.Height - (num2 - rightIndent + leftIndent) - clipRect.Left;
						}
						else
						{
							num3 = clipRect.Width - (num2 + rightIndent) - clipRect.Left;
						}
						break;
					case Alignment.Justified:
						justifyLine = (i + 1 < count);
						break;
					}
					if (YStartOffset > 0)
					{
						num -= YStartOffset;
					}
					this.draw_TextLine(textLine, clipRect, num3, num, rotation, paragraph, justifyLine);
				}
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000D6E0 File Offset: 0x0000C6E0
		private void draw_TextLine(TextLine line, Rectangle clipRect, int lineOffset, int baseline, int rotation, Paragraph paragraph, bool justifyLine)
		{
			TabUnits tabUnits = line.TabUnits;
			int count = tabUnits.Count;
			for (int i = 0; i < count; i++)
			{
				CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit = tabUnits[i];
				this.draw_TabUnit(tabUnit, clipRect, lineOffset, baseline, rotation, paragraph, justifyLine && i + 1 == count);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000D738 File Offset: 0x0000C738
		private static double getFontAscent(Font font)
		{
			return (double)font.Size * ((double)font.FontFamily.GetCellAscent(font.Style) / (double)font.FontFamily.GetEmHeight(font.Style));
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000D778 File Offset: 0x0000C778
		private PageRender.CaseType getCaseType(int rotation, CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, Paragraph paragraph)
		{
			int num = 0;
			int count = tabUnit.ParagraphElements.Count;
			while (tabUnit.ParagraphElements[num] is TabElement && num < count)
			{
				num++;
			}
			int runCount = (int)tabUnit.RunCount;
			PageRender.CaseType result;
			if (runCount <= 0)
			{
				result = PageRender.CaseType.Normal;
			}
			else
			{
				bool flag = !paragraph.RightToLeftReading;
				bool flag2 = false;
				bool[] array = new bool[runCount];
				for (int i = 0; i < runCount; i++)
				{
					int num2;
					if (flag)
					{
						num2 = (int)tabUnit.VisualToLogical[i];
					}
					else
					{
						num2 = (int)tabUnit.VisualToLogical[runCount - i - 1];
					}
					TextElement textElement = (TextElement)tabUnit.ParagraphElements[num2 + num];
					Font font = this.GetFont(textElement.FontColor);
					if (font.GdiVerticalFont)
					{
						array[i] = true;
					}
					else
					{
						array[i] = false;
					}
					if (array[i] != array[0])
					{
						flag2 = true;
					}
				}
				if ((flag2 || array[0]) && rotation == 270)
				{
					result = PageRender.CaseType.AllRotatedOrMixed270;
				}
				else if ((flag2 || array[0]) && rotation == 90)
				{
					result = PageRender.CaseType.AllRotatedOrMixed90;
				}
				else if ((flag2 || array[0]) && rotation == 0)
				{
					result = PageRender.CaseType.AllRotatedOrMixed0;
				}
				else
				{
					result = PageRender.CaseType.Other;
				}
			}
			return result;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000D8F0 File Offset: 0x0000C8F0
		private void draw_TabUnit(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, Rectangle clipRect, int lineOffset, int baseline, int rotation, Paragraph paragraph, bool justified)
		{
			PageRender.CaseType caseType = this.getCaseType(rotation, tabUnit, paragraph);
			if (caseType == PageRender.CaseType.AllRotatedOrMixed90 || caseType == PageRender.CaseType.AllRotatedOrMixed270 || caseType == PageRender.CaseType.AllRotatedOrMixed0)
			{
				this.draw_TabUnitWithVerticalFont(tabUnit, clipRect, lineOffset, baseline, rotation, paragraph, justified);
			}
			else
			{
				this.draw_TabUnitNormal(tabUnit, clipRect, lineOffset, baseline, rotation, paragraph, justified);
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000D948 File Offset: 0x0000C948
		private bool isArabicText(string t)
		{
			return t.Length != 0 && t[0] >= '؀' && t[0] <= 'ۿ';
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000D990 File Offset: 0x0000C990
		private void draw_TabUnitNormal(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, Rectangle clipRect, int lineOffset, int baseline, int rotation, Paragraph paragraph, bool justified)
		{
			int num = 0;
			int count = tabUnit.ParagraphElements.Count;
			while (tabUnit.ParagraphElements[num] is TabElement && num < count)
			{
				num++;
			}
			int runCount = (int)tabUnit.RunCount;
			bool flag = true;
			int num2 = lineOffset;
			switch (tabUnit.Alignment)
			{
			case Alignment.LeftAlign:
				num2 += tabUnit.Position;
				break;
			case Alignment.HorizontalCenterAlign:
				if (justified)
				{
					num2 += tabUnit.Position;
				}
				else
				{
					num2 += tabUnit.Position - this.getTabUnitNonWhiteWidth(tabUnit) / 2;
				}
				break;
			case Alignment.RightAlign:
				flag = false;
				if (justified)
				{
					num2 = clipRect.Width - paragraph.RightIndent;
				}
				else
				{
					num2 += tabUnit.Position;
				}
				break;
			case Alignment.Decimal:
				if (justified)
				{
					num2 += tabUnit.Position;
				}
				else
				{
					num2 += tabUnit.Position - this.getLeadingWidth(tabUnit);
				}
				break;
			}
			float num3;
			if (!paragraph.RightToLeftReading)
			{
				num3 = (float)(clipRect.Left + num2);
			}
			else
			{
				flag = !flag;
				num3 = (float)(clipRect.Right - num2);
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			if (rotation != 0)
			{
				num5 = -clipRect.Width;
				if (flag)
				{
					num4 = -clipRect.Height;
				}
				else
				{
					num4 = -clipRect.Width;
					num6 = clipRect.Height - clipRect.Width;
				}
			}
			StringFormat tabDrawingLTRFormat = this.m_tabDrawingLTRFormat;
			tabDrawingLTRFormat.FormatFlags &= ~StringFormatFlags.DirectionVertical;
			tabDrawingLTRFormat.Alignment = (flag ? StringAlignment.Near : StringAlignment.Far);
			SolidBrush solidBrush = null;
			double whiteSpaceAdjustor = 0.0;
			if (justified)
			{
				whiteSpaceAdjustor = this.calculateWhiteSpaceAdjustor(tabUnit, num2, clipRect, flag, rotation, paragraph.RightIndent);
			}
			if (rotation > 0)
			{
				this.rotate(this.m_g, clipRect.X, clipRect.Y, 360 - rotation);
				if (rotation == 90)
				{
					this.m_g.TranslateTransform((float)num4, 0f);
				}
				else if (rotation == 270)
				{
					this.m_g.TranslateTransform((float)num6, (float)num5);
				}
			}
			for (int i = 0; i < runCount; i++)
			{
				int num7;
				if (flag)
				{
					num7 = (int)tabUnit.VisualToLogical[i];
				}
				else
				{
					num7 = (int)tabUnit.VisualToLogical[runCount - i - 1];
				}
				TextElement textElement = (TextElement)tabUnit.ParagraphElements[num7 + num];
				Font font = this.GetFont(textElement.FontColor);
				float y = (float)(clipRect.Top + baseline - (int)PageRender.getFontAscent(font));
				if (solidBrush == null || solidBrush.Color != textElement.FontColor.ForeColor)
				{
					if (solidBrush != null)
					{
						solidBrush.Dispose();
					}
					solidBrush = new SolidBrush(textElement.FontColor.ForeColor);
				}
				bool isLastElement = flag ? (i + 1 == runCount) : (i == 0);
				bool flag2 = false;
				if ((this.m_language == 1 || this.m_language == 41) && this.m_substitutionPreference == PageRender.digitSubstitutionPreference.Context && i >= num)
				{
					if (num7 == 0)
					{
						flag2 = paragraph.RightToLeftReading;
					}
					else
					{
						TextElement textElement2 = (TextElement)tabUnit.ParagraphElements[num7 - 1 + num];
						flag2 = (textElement2.RightToLeftReading && this.isArabicText(textElement2.Text));
					}
					if (flag2)
					{
						tabDrawingLTRFormat.SetDigitSubstitution(this.m_language, StringDigitSubstitute.Traditional);
					}
				}
				int num8 = this.drawTextRun(textElement, clipRect, font, solidBrush, num3, y, tabDrawingLTRFormat, justified, whiteSpaceAdjustor, flag, isLastElement);
				if (flag)
				{
					num3 += (float)num8;
				}
				else
				{
					num3 -= (float)num8;
				}
				if (flag2)
				{
					tabDrawingLTRFormat.SetDigitSubstitution(this.m_originalDigitSubstitutionLanguage, this.m_originalDigitSubstitution);
				}
			}
			if (rotation > 0)
			{
				if (rotation == 90)
				{
					this.m_g.TranslateTransform((float)(-(float)num4), 0f);
				}
				else if (rotation == 270)
				{
					this.m_g.TranslateTransform((float)(-(float)num6), (float)(-(float)num5));
				}
				this.rotate(this.m_g, clipRect.X, clipRect.Y, rotation);
			}
			solidBrush.Dispose();
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000DE60 File Offset: 0x0000CE60
		private float MeasureStringAccurate(string text, Font font, SizeF layoutArea, StringFormat format, Graphics g)
		{
			if (layoutArea.GetHashCode() == 0)
			{
			}
			float result = 0f;
			if (text.Length > 0)
			{
				StringFormat stringFormat = new StringFormat(format);
				RectangleF bounds = new RectangleF(0f, 0f, float.MaxValue, float.MaxValue);
				CharacterRange[] measurableCharacterRanges = new CharacterRange[]
				{
					new CharacterRange(0, text.Length)
				};
				stringFormat.SetMeasurableCharacterRanges(measurableCharacterRanges);
				Region[] array = g.MeasureCharacterRanges(text, font, bounds, stringFormat);
				bounds = array[0].GetBounds(g);
				result = bounds.Width;
			}
			return result;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000DF1C File Offset: 0x0000CF1C
		private int drawTextRun(TextElement text, Rectangle clipRect, Font font, Brush brush, float x, float y, StringFormat stringFormat, bool justified, double whiteSpaceAdjustor, bool drawLeftToRight, bool isLastElement)
		{
			if (clipRect.GetHashCode() == 0)
			{
			}
			int characterSpacing = text.CharacterSpacing;
			if (text.RightToLeftReading)
			{
				stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
			else
			{
				stringFormat.FormatFlags &= ~StringFormatFlags.DirectionRightToLeft;
			}
			int result;
			if (characterSpacing == 0 && (!justified || (justified && whiteSpaceAdjustor == 0.0)))
			{
				string text2;
				if (font.Underline)
				{
					text2 = PageRender.NormalizeUnderlinedText(text.Text);
				}
				else
				{
					text2 = text.Text;
				}
				float num = this.MeasureStringAccurate(text2, font, this.m_layout, stringFormat, this.m_g);
				if (text.RightToLeftReading)
				{
					if (drawLeftToRight)
					{
						x += num;
					}
					else
					{
						x -= num;
					}
				}
				this.m_g.DrawString(text2, font, brush, x, y, stringFormat);
				if (font.GdiVerticalFont)
				{
					stringFormat.FormatFlags &= ~StringFormatFlags.DirectionVertical;
					num = this.m_g.MeasureString(text2, font, this.m_layout, stringFormat).Width;
					stringFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
				}
				result = (int)num;
			}
			else
			{
				bool[] isWhiteSpace = text.IsWhiteSpace;
				if (characterSpacing != 0)
				{
					bool[] needsToJoinTheNext = text.NeedsToJoinTheNext;
					string text3 = text.Text;
					string text4 = string.Empty;
					int length = text3.Length;
					int num2 = 0;
					if (!drawLeftToRight)
					{
						int i;
						for (i = 0; i < length; i++)
						{
							if (!needsToJoinTheNext[i])
							{
								x -= (float)characterSpacing;
							}
						}
						string text5 = string.Empty;
						text5 += text3[0];
						i = 0;
						while (needsToJoinTheNext[i])
						{
							i++;
							text5 += text3[i];
						}
						x += this.m_g.MeasureString(text5, font, this.m_layout, stringFormat).Width;
					}
					for (int i = 0; i < length; i++)
					{
						text4 += text3[i];
						if (!needsToJoinTheNext[i])
						{
							this.m_g.DrawString(text4, font, brush, x, y, stringFormat);
							x += (float)characterSpacing;
							num2 += characterSpacing;
							if (justified && isWhiteSpace[i])
							{
								x += (float)whiteSpaceAdjustor;
							}
							text4 = string.Empty;
						}
					}
					result = num2;
				}
				else
				{
					int num3 = 0;
					double num4 = 0.0;
					string text6 = text.Text;
					int i = 0;
					int length = text6.Length;
					if (!drawLeftToRight)
					{
						stringFormat.Alignment = StringAlignment.Near;
						x -= this.m_g.MeasureString(text6, font, this.m_layout, stringFormat).Width;
						i = 0;
						length = text6.Length;
						while (i < length)
						{
							if (isWhiteSpace[i])
							{
								x -= (float)whiteSpaceAdjustor;
							}
							i++;
						}
						i = 0;
						if (isLastElement)
						{
							for (i = 0; i < length; i++)
							{
								if (!isWhiteSpace[i])
								{
									break;
								}
								x += (float)whiteSpaceAdjustor;
							}
						}
					}
					while (i < length)
					{
						if (isWhiteSpace[i])
						{
							string text7 = text6.Substring(num3, i - num3 + 1);
							this.m_g.DrawString(text7, font, brush, x, y, stringFormat);
							double num5 = (double)this.m_g.MeasureString(text7, font, this.m_layout, stringFormat).Width + whiteSpaceAdjustor;
							x += (float)num5;
							num4 += num5;
							num3 = i + 1;
						}
						i++;
					}
					if (num3 < length)
					{
						string text7 = text6.Substring(num3);
						this.m_g.DrawString(text7, font, brush, x, y, stringFormat);
						num4 += (double)this.m_g.MeasureString(text7, font, this.m_layout, stringFormat).Width;
					}
					result = (int)num4;
				}
			}
			return result;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000E3A0 File Offset: 0x0000D3A0
		private static string NormalizeUnderlinedText(string text)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length + 2);
			stringBuilder.Append('﻿');
			stringBuilder.Append(text);
			stringBuilder.Append('﻿');
			return stringBuilder.ToString();
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000E3E8 File Offset: 0x0000D3E8
		private double calculateWhiteSpaceAdjustor(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, int drawingOffset, Rectangle clipRect, bool drawLeftToRight, int rotation, int farIndent)
		{
			int num = 0;
			double num2 = 0.0;
			int i = 0;
			int count = tabUnit.ParagraphElements.Count;
			while (i < count)
			{
				ParagraphElement paragraphElement = tabUnit.ParagraphElements[i];
				if (!(paragraphElement is TabElement))
				{
					TextElement textElement = (TextElement)paragraphElement;
					bool[] isWhiteSpace = textElement.IsWhiteSpace;
					for (int j = 0; j < isWhiteSpace.Length; j++)
					{
						if (isWhiteSpace[j])
						{
							num++;
						}
					}
					bool flag = false;
					if (drawLeftToRight && i + 1 == count)
					{
						int num3 = isWhiteSpace.Length - 1;
						while (num3 >= 0 && isWhiteSpace[num3])
						{
							num3--;
							num--;
						}
						flag = true;
					}
					else if (!drawLeftToRight && i == 0)
					{
						int num3 = 0;
						while (num3 < isWhiteSpace.Length && isWhiteSpace[num3])
						{
							num3++;
							num--;
						}
						flag = true;
					}
					if (textElement.CharacterSpacing == 0)
					{
						StringFormat stringFormat = this.m_tabDrawingLTRFormat;
						if (flag)
						{
							stringFormat = this.m_justifyCalculationFormat;
							if (drawLeftToRight)
							{
								stringFormat.FormatFlags &= ~StringFormatFlags.DirectionRightToLeft;
							}
							else
							{
								stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
							}
						}
						Font font = this.GetFont(textElement.FontColor);
						num2 += (double)this.m_g.MeasureString(textElement.Text, font, this.m_layout, stringFormat).Width;
					}
					else
					{
						num2 += (double)this.getTextElementCharSpacingWidth(textElement, flag, drawLeftToRight);
					}
				}
				i++;
			}
			double result;
			if (num == 0)
			{
				result = 0.0;
			}
			else
			{
				double num4;
				if (rotation == 0)
				{
					num4 = ((double)(clipRect.Width - drawingOffset) - num2 - (double)farIndent) / (double)num;
				}
				else
				{
					num4 = ((double)(clipRect.Height - drawingOffset) - num2 - (double)farIndent) / (double)num;
				}
				result = num4;
			}
			return result;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000E62C File Offset: 0x0000D62C
		private double calculateWhiteSpaceAdjustorForVerticalFont(CrystalDecisions.CrystalReports.ViewerObjectModel.TabUnit tabUnit, int drawingOffset, Rectangle clipRect, bool drawLeftToRight, int rotation, int stringWidth)
		{
			int num = 0;
			int count = tabUnit.ParagraphElements.Count;
			int num2 = 0;
			for (int i = 0; i < count; i++)
			{
				ParagraphElement paragraphElement = tabUnit.ParagraphElements[i];
				if (!(paragraphElement is TabElement))
				{
					TextElement textElement = (TextElement)paragraphElement;
					bool[] isWhiteSpace = textElement.IsWhiteSpace;
					if (i < count - 1)
					{
						for (int j = 0; j < isWhiteSpace.Length; j++)
						{
							if (isWhiteSpace[j])
							{
								num++;
							}
						}
					}
					else
					{
						bool flag = false;
						for (int j = isWhiteSpace.Length - 1; j >= 0; j--)
						{
							if (isWhiteSpace[j] && flag)
							{
								num++;
							}
							if (!isWhiteSpace[j])
							{
								flag = true;
							}
						}
						StringFormat tabDrawingLTRFormat = this.m_tabDrawingLTRFormat;
						tabDrawingLTRFormat.Alignment = (drawLeftToRight ? StringAlignment.Near : StringAlignment.Far);
						Font font = this.GetFont(textElement.FontColor);
						string text = " ";
						num2 = (int)(0.5 * (double)this.calculateStringWidth(this.m_g, font, tabDrawingLTRFormat, text));
					}
				}
			}
			double result;
			if (num == 0)
			{
				result = 0.0;
			}
			else
			{
				if (num < 2)
				{
					num2 = 0;
				}
				double num3;
				if (rotation == 0)
				{
					num3 = (double)((clipRect.Width - drawingOffset - stringWidth - num2) / num);
				}
				else
				{
					num3 = (double)((clipRect.Height - drawingOffset - stringWidth - num2) / num);
				}
				result = num3;
			}
			return result;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000E7E8 File Offset: 0x0000D7E8
		private int findFirstParagraph(ref int startLineN, Paragraphs paragraphs)
		{
			int num = 0;
			int i = startLineN;
			while (i > 0)
			{
				int count = paragraphs[num].TextLines.Count;
				if (i - count <= 0)
				{
					break;
				}
				num++;
				i -= count;
				startLineN -= count;
			}
			return num;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000E844 File Offset: 0x0000D844
		private double CalcTwipsPerPixel(double pixelsPerInch)
		{
			return 1440.0 / pixelsPerInch;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000E864 File Offset: 0x0000D864
		private Region CreateNormalizedClippingRegion(Rectangle clipRect, Graphics g)
		{
			double num = this.CalcTwipsPerPixel((double)g.DpiX);
			double num2 = this.CalcTwipsPerPixel((double)g.DpiY);
			int num3 = (int)(Math.Floor((double)clipRect.X / num) * num);
			int num4 = (int)(Math.Floor((double)clipRect.Y / num2) * num2);
			int num5 = (int)(Math.Ceiling((double)clipRect.Right / num) * num);
			int num6 = (int)(Math.Ceiling((double)clipRect.Bottom / num) * num);
			Rectangle rect = new Rectangle(num3, num4, num5 - num3, num6 - num4);
			return new Region(rect);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000E8FC File Offset: 0x0000D8FC
		private void new_draw_TextObjectInstance(TextObjectInstance instance, Graphics g)
		{
			int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + instance.Offset.X;
			if (num < this.m_PageWidth)
			{
				int num2 = instance.Size.Width;
				int num3 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + instance.Offset.X + num2;
				if (num3 > this.m_PageWidth)
				{
					num2 = instance.Size.Width - (num3 - this.m_PageWidth);
					if (num2 <= 0)
					{
						return;
					}
				}
				this.m_g = g;
				Rectangle clipRect = new Rectangle(instance.Offset.X - 1, instance.Offset.Y - 1, num2 + 2, instance.Size.Height + 2);
				Region region = this.CreateNormalizedClippingRegion(clipRect, this.m_g);
				Region clip = this.m_g.Clip;
				this.m_g.SetClip(region, CombineMode.Intersect);
				int ystartOffset = instance.YStartOffset;
				int rotation = (int)instance.ObjectFormat.Rotation;
				int num4 = (int)(instance.StartLineN - 1);
				int num5 = (int)(instance.EndLineN - instance.StartLineN + 1);
				int num6 = 0;
				Paragraphs paragraphs = instance.Paragraphs;
				int num7 = this.findFirstParagraph(ref num4, paragraphs);
				int count = paragraphs.Count;
				while (num7 < count && (num5 == 0 || num6 <= num5))
				{
					Paragraph paragraph = paragraphs[num7];
					int num8 = paragraph.TextLines.Count;
					if (num5 != 0 && num6 + num8 - num4 > num5)
					{
						num8 = num5 - num6 + num4;
					}
					this.draw_Paragraph(paragraph, clipRect, num4, num8, ystartOffset, rotation);
					num6 += num8 - num4;
					num4 = 0;
					num7++;
				}
				this.m_g.SetClip(clip, CombineMode.Replace);
				this.m_g = null;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000EB04 File Offset: 0x0000DB04
		private void old_draw_TextObjectInstance(TextObjectInstance instance, Graphics g)
		{
			int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + instance.Offset.X;
			if (num < this.m_PageWidth)
			{
				int num2 = instance.Size.Width;
				int num3 = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + instance.Offset.X + num2;
				if (num3 > this.m_PageWidth)
				{
					num2 = instance.Size.Width - (num3 - this.m_PageWidth);
					if (num2 <= 0)
					{
						return;
					}
				}
				int height = instance.Size.Height;
				Rectangle clipRect = new Rectangle(instance.Offset.X - 1, instance.Offset.Y - 1, num2 + 2, height + 2);
				int rotation = (int)instance.ObjectFormat.Rotation;
				int num4 = clipRect.Y;
				int num5 = 0;
				int alignOptions = 9;
				Paragraphs paragraphs = instance.Paragraphs;
				int i = 0;
				int count = paragraphs.Count;
				while (i < count)
				{
					Paragraph paragraph = paragraphs[i];
					Alignment alignment = paragraph.Alignment;
					if (alignment == Alignment.DefaultAlign || alignment == Alignment.Justified)
					{
						alignment = Alignment.LeftAlign;
					}
					int firstLineIndent = paragraph.FirstLineIndent;
					int leftIndent = paragraph.LeftIndent;
					int rightIndent = paragraph.RightIndent;
					int num6 = firstLineIndent + leftIndent;
					TextLines textLines = paragraph.TextLines;
					int j = 0;
					int count2 = textLines.Count;
					while (j < count2)
					{
						num5++;
						if (num5 >= (int)instance.StartLineN && num5 <= (int)instance.EndLineN)
						{
							this.m_TabUnits.Clear();
							int startElementN = 0;
							TextLine textLine = textLines[j];
							ParagraphElements paragraphElements = textLine.ParagraphElements;
							if (paragraphElements.Count != 0)
							{
								int num7 = 0;
								int num8 = 0;
								int num9 = 0;
								ArrayList arrayList = new ArrayList();
								for (int k = 0; k < paragraphElements.Count; k++)
								{
									ParagraphElement paragraphElement = paragraphElements[k];
									PageRender.ElementWidthUnit value = new PageRender.ElementWidthUnit(-1);
									arrayList.Add(value);
									if (paragraphElement.Kind == ParagraphElementKind.TextElement)
									{
										int num10 = 0;
										int num11 = 0;
										TextElement textElement = (TextElement)paragraphElement;
										if (num8 < num10)
										{
											num8 = num10;
										}
										if (num9 < num11)
										{
											num9 = num11;
										}
										int characterSpacing = textElement.CharacterSpacing;
										int num12;
										if (characterSpacing == 0)
										{
											num12 = this.getTextExtent(textElement, rotation, g).Width;
										}
										else
										{
											num12 = textElement.Text.Length * characterSpacing;
										}
										((PageRender.ElementWidthUnit)arrayList[k]).ElementWidth = num12;
										num7 += num12;
									}
									else if (paragraphElement.Kind == ParagraphElementKind.TabElement)
									{
										PageRender.TabUnit tabUnit = new PageRender.TabUnit();
										tabUnit.TextWidth = num7;
										tabUnit.StartElementN = startElementN;
										tabUnit.EndElementN = k - 1;
										startElementN = k + 1;
										num7 = 0;
										this.m_TabUnits.Add(tabUnit);
									}
								}
								ParagraphElement paragraphElement2 = paragraphElements[paragraphElements.Count - 1];
								if (paragraphElement2.Kind != ParagraphElementKind.TabElement)
								{
									PageRender.TabUnit tabUnit = new PageRender.TabUnit();
									tabUnit.TextWidth = num7;
									tabUnit.StartElementN = startElementN;
									tabUnit.EndElementN = paragraphElements.Count - 1;
									this.m_TabUnits.Add(tabUnit);
								}
								int num13 = clipRect.X;
								int num14 = num6;
								PageRender.TabUnit tabUnit2 = null;
								for (int l = 0; l < this.m_TabUnits.Count; l++)
								{
									PageRender.TabUnit tabUnit = (PageRender.TabUnit)this.m_TabUnits[l];
									if (tabUnit2 != null)
									{
										int tabWidth = this.getTabWidth(paragraph, paragraphElements, arrayList, num14, tabUnit, rotation, g);
										tabUnit2.TabWidth = tabWidth;
										num14 += tabWidth;
									}
									num14 += tabUnit.TextWidth;
									tabUnit2 = tabUnit;
								}
								int num15 = clipRect.Width;
								if (rotation == 90 || rotation == 270)
								{
									num15 = clipRect.Height;
								}
								int num16 = num15 - (num14 + rightIndent);
								switch (alignment)
								{
								case Alignment.HorizontalCenterAlign:
									if (num16 > 0)
									{
										num13 += (num15 - (num14 + rightIndent)) / 2;
									}
									break;
								case Alignment.RightAlign:
									if (num16 > 0)
									{
										num13 += num15 - (num14 + rightIndent);
									}
									break;
								}
								int num17 = num6;
								int num18 = textLine.BaseLine;
								if (instance.YStartOffset > 0)
								{
									num18 -= instance.YStartOffset;
								}
								if (num18 > 0)
								{
									num4 = clipRect.Y + num18;
								}
								else
								{
									alignOptions = 10;
								}
								int num19 = 0;
								int count3 = this.m_TabUnits.Count;
								PageRender.TabUnit tabUnit3 = null;
								if (count3 > 0)
								{
									tabUnit3 = (PageRender.TabUnit)this.m_TabUnits[num19];
								}
								for (int m = 0; m < paragraphElements.Count; m++)
								{
									ParagraphElement paragraphElement = paragraphElements[m];
									if (paragraphElement.Kind == ParagraphElementKind.TextElement)
									{
										TextElement textElement = (TextElement)paragraphElement;
										int num12 = ((PageRender.ElementWidthUnit)arrayList[m]).ElementWidth;
										if (num17 >= clipRect.Width)
										{
											break;
										}
										this.draw_TextElement(textElement, num4, num13 + num17, g, rotation, alignOptions, clipRect);
										num17 += ((PageRender.ElementWidthUnit)arrayList[m]).ElementWidth;
									}
									else if (paragraphElement.Kind == ParagraphElementKind.TabElement)
									{
										num17 += tabUnit3.TabWidth;
										num19++;
										if (num19 < count3)
										{
											tabUnit3 = (PageRender.TabUnit)this.m_TabUnits[num19];
										}
										else
										{
											tabUnit3 = null;
										}
									}
								}
								num6 = leftIndent;
								if (num18 == 0)
								{
									num4 += num8 + num9;
								}
							}
						}
						j++;
					}
					i++;
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000F17C File Offset: 0x0000E17C
		public static FontStyle GetFontStyle(FontColor fontColor)
		{
			FontStyle fontStyle = FontStyle.Regular;
			if (fontColor.Italic)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (fontColor.Underlined)
			{
				fontStyle |= FontStyle.Underline;
			}
			if (fontColor.StrikeOut)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if (fontColor.Weight >= 700)
			{
				fontStyle |= FontStyle.Bold;
			}
			return fontStyle;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000F1DC File Offset: 0x0000E1DC
		public Font GetFont(FontColor f)
		{
			Font result = null;
			try
			{
				try
				{
					string text = f.FaceName;
					if (text.StartsWith("@"))
					{
						text = text.Substring(1);
					}
					FontStyle fontStyle = PageRender.GetFontStyle(f);
					FontFamily fontFamily = new FontFamily(text);
					if (!fontFamily.IsStyleAvailable(fontStyle))
					{
						fontStyle = (fontFamily.IsStyleAvailable(FontStyle.Italic) ? (fontStyle | FontStyle.Italic) : (fontStyle & ~FontStyle.Italic));
					}
					if (!fontFamily.IsStyleAvailable(fontStyle))
					{
						fontStyle = (fontFamily.IsStyleAvailable(FontStyle.Bold) ? (fontStyle | FontStyle.Bold) : (fontStyle & ~FontStyle.Bold));
					}
					result = new Font(fontFamily, (float)f.FontSize, fontStyle, GraphicsUnit.World, f.CharSet, f.RotatedFont);
				}
				catch (Exception innerException)
				{
					throw new PageRender.PageRenderInternalException(innerException);
				}
				catch
				{
					throw new PageRender.PageRenderInternalException(new CrystalReportsException("Non-CLS Exception"));
				}
			}
			catch (PageRender.PageRenderInternalException ex)
			{
				Exception innerException = ex.InnerException;
				ExceptionEventArgs exceptionEventArgs = new ExceptionEventArgs(innerException);
				if (this.ExceptionEvent != null)
				{
					this.ExceptionEvent(this, exceptionEventArgs);
				}
				if (exceptionEventArgs.Handled)
				{
					return null;
				}
				if (exceptionEventArgs.UserData != null)
				{
					if (exceptionEventArgs.UserData is Font)
					{
						return (Font)exceptionEventArgs.UserData;
					}
					if (exceptionEventArgs.UserData is string)
					{
						MessageBox.Show((string)exceptionEventArgs.UserData, this.m_ExceptionWindowTitle, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return null;
					}
				}
				FontFamily fontFamily2 = null;
				InstalledFontCollection installedFontCollection = new InstalledFontCollection();
				if (f.CharSet == 128)
				{
					string text;
					if ((f.PitchAndFamily & 32) != 0)
					{
						if ((f.PitchAndFamily & 1) != 0)
						{
							text = "MS Gothic";
						}
						else
						{
							text = "MS PGothic";
						}
					}
					else if ((f.PitchAndFamily & 1) != 0)
					{
						text = "MS Mincho";
					}
					else
					{
						text = "MS PMincho";
					}
					foreach (FontFamily fontFamily3 in installedFontCollection.Families)
					{
						if (fontFamily3.GetName(1033) == text)
						{
							fontFamily2 = fontFamily3;
							break;
						}
					}
				}
				if (fontFamily2 == null)
				{
					if ((f.PitchAndFamily & 1) != 0)
					{
						fontFamily2 = FontFamily.GenericMonospace;
					}
					else if ((f.PitchAndFamily & 32) != 0)
					{
						fontFamily2 = FontFamily.GenericSansSerif;
					}
					else
					{
						fontFamily2 = FontFamily.GenericSerif;
					}
				}
				result = new Font(fontFamily2, (float)f.FontSize, PageRender.GetFontStyle(f), GraphicsUnit.World, f.CharSet, f.RotatedFont);
			}
			return result;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000F508 File Offset: 0x0000E508
		public bool draw_ImageInstance(ImageObjectInstance imageInst, Graphics g)
		{
			int num = this.m_CurPageOffset.X + this.m_CurSectionOffset.X + imageInst.Offset.X;
			bool result;
			if (num >= this.m_PageWidth)
			{
				result = false;
			}
			else
			{
				int width = imageInst.Size.Width;
				int height = imageInst.Size.Height;
				int num2 = num + width;
				if (num2 > this.m_PageWidth)
				{
					int num3 = imageInst.Size.Width - (num2 - this.m_PageWidth);
					if (num3 <= 0)
					{
						return false;
					}
				}
				Rectangle rect = new Rectangle(imageInst.Offset.X - 1, imageInst.Offset.Y - 1, width + 2, height + 2);
				Region region = new Region(rect);
				Region clip = g.Clip;
				g.IntersectClip(region);
				Image image = imageInst.PictureData as Image;
				if (imageInst.bitmap != null)
				{
					image = imageInst.bitmap;
				}
				if (image != null)
				{
					g.DrawImage(image, imageInst.Offset.X, imageInst.Offset.Y, width, height);
				}
				else
				{
					Pen pen = new Pen(Color.Black, 2f * (float)this.m_TwipsPerPixel);
					g.DrawRectangle(pen, imageInst.Offset.X, imageInst.Offset.Y, width, height);
				}
				g.Clip = clip;
				result = true;
			}
			return result;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000F68C File Offset: 0x0000E68C
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000F6A4 File Offset: 0x0000E6A4
		public string ExceptionWindowTitle
		{
			get
			{
				return this.m_ExceptionWindowTitle;
			}
			set
			{
				this.m_ExceptionWindowTitle = value;
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000311 RID: 785 RVA: 0x0000F6AE File Offset: 0x0000E6AE
		// (remove) Token: 0x06000312 RID: 786 RVA: 0x0000F6C7 File Offset: 0x0000E6C7
		public event ExceptionEventHandler ExceptionEvent;

		// Token: 0x04000BCB RID: 3019
		private const int TwipsPerInch = 1440;

		// Token: 0x04000BCC RID: 3020
		private const int m_FontRotationAdjustment = 90;

		// Token: 0x04000BCD RID: 3021
		private const int LANG_ARABIC = 1;

		// Token: 0x04000BCE RID: 3022
		private const int LANG_FARSI = 41;

		// Token: 0x04000BCF RID: 3023
		private AdornmentRender adornmentRender = new AdornmentRender();

		// Token: 0x04000BD0 RID: 3024
		private int m_TwipsPerPixel = 2;

		// Token: 0x04000BD1 RID: 3025
		private int m_PageWidth = 0;

		// Token: 0x04000BD2 RID: 3026
		private int m_PageHeight = 0;

		// Token: 0x04000BD3 RID: 3027
		private Point m_CurPageOffset;

		// Token: 0x04000BD4 RID: 3028
		private Point m_CurSectionOffset;

		// Token: 0x04000BD5 RID: 3029
		private StringFormat m_stdStringFormat = null;

		// Token: 0x04000BD6 RID: 3030
		private StringFormat m_tabDrawingLTRFormat = null;

		// Token: 0x04000BD7 RID: 3031
		private StringFormat m_justifyCalculationFormat = null;

		// Token: 0x04000BD8 RID: 3032
		private SizeF m_layout;

		// Token: 0x04000BD9 RID: 3033
		private Graphics m_g = null;

		// Token: 0x04000BDA RID: 3034
		private string m_ExceptionWindowTitle = string.Empty;

		// Token: 0x04000BDB RID: 3035
		private int m_language = CultureInfo.CurrentCulture.LCID & 1023;

		// Token: 0x04000BDC RID: 3036
		private PageRender.digitSubstitutionPreference m_substitutionPreference = PageRender.digitSubstitutionPreference.Context;

		// Token: 0x04000BDD RID: 3037
		private StringDigitSubstitute m_originalDigitSubstitution = StringFormat.GenericTypographic.DigitSubstitutionMethod;

		// Token: 0x04000BDE RID: 3038
		private int m_originalDigitSubstitutionLanguage = StringFormat.GenericTypographic.DigitSubstitutionLanguage;

		// Token: 0x04000BDF RID: 3039
		protected ArrayList m_TabUnits = new ArrayList();

		// Token: 0x020000E1 RID: 225
		private enum digitSubstitutionPreference
		{
			// Token: 0x04000BE2 RID: 3042
			Context,
			// Token: 0x04000BE3 RID: 3043
			None,
			// Token: 0x04000BE4 RID: 3044
			Traditional
		}

		// Token: 0x020000E2 RID: 226
		protected class TabUnit
		{
			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000313 RID: 787 RVA: 0x0000F6E0 File Offset: 0x0000E6E0
			// (set) Token: 0x06000314 RID: 788 RVA: 0x0000F6F8 File Offset: 0x0000E6F8
			public int TextWidth
			{
				get
				{
					return this.m_TextWidth;
				}
				set
				{
					this.m_TextWidth = value;
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000315 RID: 789 RVA: 0x0000F704 File Offset: 0x0000E704
			// (set) Token: 0x06000316 RID: 790 RVA: 0x0000F71C File Offset: 0x0000E71C
			public int TabWidth
			{
				get
				{
					return this.m_TabWidth;
				}
				set
				{
					this.m_TabWidth = value;
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000317 RID: 791 RVA: 0x0000F728 File Offset: 0x0000E728
			// (set) Token: 0x06000318 RID: 792 RVA: 0x0000F740 File Offset: 0x0000E740
			public int StartElementN
			{
				get
				{
					return this.m_StartElementN;
				}
				set
				{
					this.m_StartElementN = value;
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000319 RID: 793 RVA: 0x0000F74C File Offset: 0x0000E74C
			// (set) Token: 0x0600031A RID: 794 RVA: 0x0000F764 File Offset: 0x0000E764
			public int EndElementN
			{
				get
				{
					return this.m_EndElementN;
				}
				set
				{
					this.m_EndElementN = value;
				}
			}

			// Token: 0x04000BE5 RID: 3045
			protected int m_TextWidth = 0;

			// Token: 0x04000BE6 RID: 3046
			protected int m_TabWidth = 0;

			// Token: 0x04000BE7 RID: 3047
			protected int m_StartElementN = 0;

			// Token: 0x04000BE8 RID: 3048
			protected int m_EndElementN = 0;
		}

		// Token: 0x020000E3 RID: 227
		protected class ElementWidthUnit
		{
			// Token: 0x0600031C RID: 796 RVA: 0x0000F793 File Offset: 0x0000E793
			public ElementWidthUnit(int width)
			{
				this.m_elementWidth = width;
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x0600031D RID: 797 RVA: 0x0000F7AC File Offset: 0x0000E7AC
			// (set) Token: 0x0600031E RID: 798 RVA: 0x0000F7C4 File Offset: 0x0000E7C4
			public int ElementWidth
			{
				get
				{
					return this.m_elementWidth;
				}
				set
				{
					this.m_elementWidth = value;
				}
			}

			// Token: 0x04000BE9 RID: 3049
			protected int m_elementWidth = 0;
		}

		// Token: 0x020000E4 RID: 228
		private enum AlignmentOptions
		{
			// Token: 0x04000BEB RID: 3051
			BaseLine = 1,
			// Token: 0x04000BEC RID: 3052
			Top,
			// Token: 0x04000BED RID: 3053
			Bottom = 4,
			// Token: 0x04000BEE RID: 3054
			Left = 8,
			// Token: 0x04000BEF RID: 3055
			Right = 16,
			// Token: 0x04000BF0 RID: 3056
			Center = 32
		}

		// Token: 0x020000E5 RID: 229
		private enum CaseType
		{
			// Token: 0x04000BF2 RID: 3058
			Normal,
			// Token: 0x04000BF3 RID: 3059
			AllRotatedOrMixed90,
			// Token: 0x04000BF4 RID: 3060
			AllRotatedOrMixed270,
			// Token: 0x04000BF5 RID: 3061
			AllRotatedOrMixed0,
			// Token: 0x04000BF6 RID: 3062
			Other
		}

		// Token: 0x020000E6 RID: 230
		private class PageRenderInternalException : Exception
		{
			// Token: 0x0600031F RID: 799 RVA: 0x0000F7CE File Offset: 0x0000E7CE
			public PageRenderInternalException(Exception innerException) : base("PageRenderInternalException", innerException)
			{
			}
		}
	}
}
