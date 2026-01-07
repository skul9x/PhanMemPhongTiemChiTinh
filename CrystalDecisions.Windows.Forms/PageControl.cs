using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000020 RID: 32
	[ToolboxItem(false)]
	public class PageControl : UserControl
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00008DA0 File Offset: 0x00007DA0
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00008DB8 File Offset: 0x00007DB8
		internal CrystalReportViewer Viewer
		{
			get
			{
				return this.crViewer;
			}
			set
			{
				this.crViewer = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00008DC4 File Offset: 0x00007DC4
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00008DDC File Offset: 0x00007DDC
		public PageObject PageObject
		{
			get
			{
				return this.page;
			}
			set
			{
				if (this.page == null)
				{
					this.page = value;
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00008E04 File Offset: 0x00007E04
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00008E1C File Offset: 0x00007E1C
		public float ZoomingScale
		{
			get
			{
				return this.zoomingScale;
			}
			set
			{
				if (this.zoomingScale != value)
				{
					this.zoomingScale = value;
				}
				this.UpdateControlSize();
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00008E48 File Offset: 0x00007E48
		public PageControl(Rectangle clipRect)
		{
			this.m_ClipRect = clipRect;
			this.AutoScroll = false;
			this.Dock = DockStyle.None;
			this.drillDownCursor = new Cursor(base.GetType(), "DrillDownCursor.bmp");
			if (this.tooltip != null)
			{
				this.tooltip.AutoPopDelay = 2500;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00008F84 File Offset: 0x00007F84
		private int TwipsPerPixel
		{
			get
			{
				int num = (int)this.twipsPerPixel;
				float num2 = this.twipsPerPixel - (float)num;
				int result;
				if ((double)num2 < 0.5)
				{
					result = num;
				}
				else
				{
					result = num + 1;
				}
				return result;
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00008FC4 File Offset: 0x00007FC4
		public void Init(PageObject page)
		{
			this.page = page;
			base.Size = new Size(1, 1);
			this.BackColor = Color.White;
			this.pageRender = new PageRender();
			this.pageRender.ExceptionWindowTitle = CRViewerSys.GetString("IDS_MSG_TITLE");
			if (this.Viewer != null)
			{
				this.pageRender.ExceptionEvent += this.Viewer.ExceptionEventAdapter;
			}
			this.pageLeftMargin = page.Margins.leftMargin;
			this.pageTopMargin = page.Margins.topMargin;
			this.pageRightMargin = page.Margins.rightMargin;
			this.pageBottomMargin = page.Margins.bottomMargin;
			int num = this.pageLeftMargin + this.pageRightMargin;
			int num2 = this.pageTopMargin + this.pageBottomMargin;
			this.pageSize = new Size(page.Size.Width, page.Size.Height);
			this.pageSize.Width = this.pageSize.Width + (num + PageControl.shadowWidth);
			this.pageSize.Height = this.pageSize.Height + (num2 + PageControl.shadowWidth);
			this.originalControlSize = new Size(this.pageSize.Width / this.TwipsPerPixel, this.pageSize.Height / this.TwipsPerPixel);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00009138 File Offset: 0x00008138
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new PageControl.PageControlAccessibleObject(this);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00009150 File Offset: 0x00008150
		private bool UpdateControlSize()
		{
			bool result;
			if ((int)base.Handle == 0)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				using (Graphics graphics = base.CreateGraphics())
				{
					if (graphics == null)
					{
						return false;
					}
					GraphicsUnit pageUnit = graphics.PageUnit;
					float pageScale = graphics.PageScale;
					graphics.PageUnit = GraphicsUnit.Inch;
					graphics.PageScale = (float)(0.0006944444444444445 * (double)this.zoomingScale);
					PointF[] array = new PointF[1];
					array[0].X = 1440f;
					array[0].Y = 1440f;
					graphics.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, array);
					this.twipsPerPixel = 1440f / array[0].X;
					PointF[] array2 = new PointF[1];
					array2[0].X = (float)this.pageSize.Width;
					array2[0].Y = (float)this.pageSize.Height;
					graphics.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, array2);
					float x = array2[0].X;
					float y = array2[0].Y;
					Size size = new Size((int)x, (int)y);
					if (size.Width != base.Size.Width || size.Height != base.Size.Height)
					{
						base.Size = size;
						flag = true;
						base.Invalidate();
						base.PerformLayout();
					}
					graphics.PageUnit = pageUnit;
					graphics.PageScale = pageScale;
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009330 File Offset: 0x00008330
		public Size OriginalSize
		{
			get
			{
				return this.originalControlSize;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00009348 File Offset: 0x00008348
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00009360 File Offset: 0x00008360
		public virtual bool Completed
		{
			get
			{
				return this.completed;
			}
			set
			{
				this.completed = value;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000936C File Offset: 0x0000836C
		[DummyPermission(SecurityAction.Demand)]
		protected override bool IsInputKey(Keys keyData)
		{
			try
			{
				if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right)
				{
					Point autoScrollPosition = ((TabPage)base.Parent).AutoScrollPosition;
					Point autoScrollPosition2 = new Point(-1 * autoScrollPosition.X, -1 * autoScrollPosition.Y);
					switch (keyData)
					{
					case Keys.Left:
						autoScrollPosition2.X -= 120;
						break;
					case Keys.Up:
						autoScrollPosition2.Y -= 120;
						break;
					case Keys.Right:
						autoScrollPosition2.X += 120;
						break;
					case Keys.Down:
						autoScrollPosition2.Y += 120;
						break;
					}
					((TabPage)base.Parent).AutoScrollPosition = autoScrollPosition2;
				}
				else if (keyData == Keys.Prior || keyData == Keys.Next || keyData == Keys.Home || keyData == Keys.End)
				{
					TabControl tabControl = (TabControl)base.Parent.Parent;
					PageView pageView = (PageView)tabControl.Parent;
					switch (keyData)
					{
					case Keys.Prior:
						pageView.ShowPreviousPage();
						break;
					case Keys.Next:
						pageView.ShowNextPage();
						break;
					case Keys.End:
						pageView.ShowLastPage();
						break;
					case Keys.Home:
						pageView.ShowFirstPage();
						break;
					}
					tabControl.SelectedTab.Controls[0].Focus();
				}
				else
				{
					if (keyData == Keys.Tab)
					{
						return this.TabNext();
					}
					if (keyData == (Keys.LButton | Keys.Back | Keys.Shift))
					{
						return this.TabPrev();
					}
					if ((keyData & ~Keys.Shift) == (Keys.LButton | Keys.Back | Keys.Control))
					{
						this.ProcessDialogKey(keyData & ~Keys.Control);
						return true;
					}
					if (keyData == Keys.Return)
					{
						SectionInstance section = this.GetSection(this.sectionTabIndex);
						ReportObjectInstance reportObject = this.GetReportObject(this.sectionTabIndex, this.objectTabIndex);
						TwipPoint position = new TwipPoint(reportObject.Offset.X + section.OffsetInPage.X, reportObject.Offset.Y + section.OffsetInPage.Y);
						if (reportObject != null)
						{
							if (reportObject is SubreportObjectInstance)
							{
								this.DrillDownSubReport(section, reportObject, position);
							}
							else if (reportObject.HyperLink != null && reportObject.HyperLink.Length > 0)
							{
								this.RunHyperlink(reportObject.HyperLink);
							}
							else
							{
								this.DrillDownSection(section);
							}
						}
					}
				}
			}
			catch
			{
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00009660 File Offset: 0x00008660
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.page != null)
			{
				Control parent = base.Parent;
				if (parent is DocumentControl)
				{
					DocumentControl documentControl = (DocumentControl)parent;
					this.m_ClipRect = documentControl.GetUpdatedClipRect();
					Graphics graphics = e.Graphics;
					if (!this.m_ClipRect.IsEmpty)
					{
						Region region = new Region(this.m_ClipRect);
						Region clip = graphics.Clip;
						graphics.SetClip(region, CombineMode.Intersect);
						GraphicsUnit pageUnit = graphics.PageUnit;
						float pageScale = graphics.PageScale;
						graphics.PageUnit = GraphicsUnit.Inch;
						graphics.PageScale = (float)(0.0006944444444444445 * (double)this.zoomingScale);
						PointF[] array = new PointF[1];
						array[0].X = 1440f;
						array[0].Y = 1440f;
						graphics.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, array);
						this.twipsPerPixel = 1440f / array[0].X;
						if (parent is DocumentControl && ((DocumentControl)parent).ShowBackgroundEdge)
						{
							float width = this.twipsPerPixel;
							Pen pen = new Pen(Color.Black, width);
							pen.DashStyle = DashStyle.Solid;
							graphics.DrawRectangle(pen, 0, 0, this.pageSize.Width - PageControl.shadowWidth, this.pageSize.Height - PageControl.shadowWidth);
							pen.Dispose();
						}
						Rectangle rect = new Rectangle(0, this.pageSize.Height - PageControl.shadowWidth + this.TwipsPerPixel, this.pageSize.Width, PageControl.shadowWidth);
						Rectangle rect2 = new Rectangle(this.pageSize.Width - PageControl.shadowWidth + this.TwipsPerPixel, 0, PageControl.shadowWidth, this.pageSize.Height);
						Brush brush = new SolidBrush(Color.Black);
						graphics.FillRectangle(brush, rect);
						graphics.FillRectangle(brush, rect2);
						brush.Dispose();
						rect = new Rectangle(0, this.pageSize.Height - PageControl.shadowWidth + this.TwipsPerPixel, PageControl.shadowWidth, PageControl.shadowWidth);
						rect2 = new Rectangle(this.pageSize.Width - PageControl.shadowWidth + this.TwipsPerPixel, 0, PageControl.shadowWidth, PageControl.shadowWidth);
						brush = new SolidBrush(parent.BackColor);
						graphics.FillRectangle(brush, rect);
						graphics.FillRectangle(brush, rect2);
						brush.Dispose();
						if (this.pageRender != null)
						{
							this.pageRender.TwipsPerPixel = this.TwipsPerPixel;
							this.pageRender.Render(this.page, graphics);
							if (this.highLightedSectionRect != Rectangle.Empty)
							{
								this.drawHighLightSectionRect(graphics);
								this.sectionRectHighLighted = true;
							}
							if (this.highLightedTextRect != Rectangle.Empty)
							{
								this.drawHighLightTextRect(graphics);
								this.textRectHighLighted = true;
							}
							if (this.Focused && this.focusRect != Rectangle.Empty)
							{
								this.drawFocusRect(graphics);
							}
						}
						graphics.PageUnit = pageUnit;
						graphics.PageScale = pageScale;
						graphics.SetClip(clip, CombineMode.Replace);
					}
				}
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000099CC File Offset: 0x000089CC
		private void drawHighLightSectionRect(Graphics g)
		{
			g.TranslateTransform((float)this.pageLeftMargin, (float)this.pageTopMargin);
			Pen pen = new Pen(this.highLightColor);
			g.DrawRectangle(pen, this.highLightedSectionRect);
			pen.Dispose();
			g.TranslateTransform((float)(-(float)this.pageLeftMargin), (float)(-(float)this.pageTopMargin));
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00009A28 File Offset: 0x00008A28
		public Rectangle GetHighLightSectionRect()
		{
			Rectangle result;
			if (this.highLightedSectionRect != Rectangle.Empty)
			{
				int x = (int)((float)(this.highLightedSectionRect.X + this.pageLeftMargin) / this.twipsPerPixel);
				int y = (int)((float)(this.highLightedSectionRect.Y + this.pageTopMargin) / this.twipsPerPixel);
				int width = (int)((float)this.highLightedSectionRect.Width / this.twipsPerPixel);
				int height = (int)((float)this.highLightedSectionRect.Height / this.twipsPerPixel);
				Rectangle rectangle = new Rectangle(x, y, width, height);
				result = rectangle;
			}
			else
			{
				result = Rectangle.Empty;
			}
			return result;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00009AD0 File Offset: 0x00008AD0
		public Rectangle GetHighLightTextRect()
		{
			Rectangle result;
			if (this.highLightedTextRect != Rectangle.Empty)
			{
				int x = (int)((float)(this.highLightedTextRect.X + this.pageLeftMargin) / this.twipsPerPixel);
				int y = (int)((float)(this.highLightedTextRect.Y + this.pageTopMargin) / this.twipsPerPixel);
				int width = (int)((float)this.highLightedTextRect.Width / this.twipsPerPixel);
				int height = (int)((float)this.highLightedTextRect.Height / this.twipsPerPixel);
				Rectangle rectangle = new Rectangle(x, y, width, height);
				result = rectangle;
			}
			else
			{
				result = Rectangle.Empty;
			}
			return result;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00009B78 File Offset: 0x00008B78
		public bool HighLightGroup(TotallerNodeID nodeID)
		{
			SectionInstances sectionInstances = this.page.SectionInstances;
			for (int i = 0; i < sectionInstances.Count; i++)
			{
				SectionInstance sectionInstance = sectionInstances[i];
				if (sectionInstance.findGroupSection(nodeID) != null)
				{
					this.highLightedSectionRect = new Rectangle(sectionInstance.OffsetInPage.X, sectionInstance.OffsetInPage.Y, sectionInstance.Size.Width, sectionInstance.Size.Height);
					if (!this.highLightedSectionRect.IsEmpty && this.textRectHighLighted)
					{
						this.eraseHighLightedTextRect();
					}
					base.Invalidate();
					base.PerformLayout();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00009C40 File Offset: 0x00008C40
		public bool HighLightText(string text)
		{
			if (text != this.currentSearchText)
			{
				this.currentSearchText = text;
				this.skipInstances = 0;
			}
			this.textBackColor = Color.White;
			Rectangle rectangle = this.findStringLocation(text, this.skipInstances, ref this.textBackColor);
			bool result;
			if (rectangle.IsEmpty)
			{
				this.skipInstances = 0;
				result = false;
			}
			else
			{
				this.skipInstances++;
				this.highLightedTextRect = rectangle;
				if (this.sectionRectHighLighted)
				{
					this.eraseHighLightedSectionRect();
				}
				base.Invalidate();
				result = true;
			}
			return result;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00009CE0 File Offset: 0x00008CE0
		private void drawHighLightTextRect(Graphics g)
		{
			g.TranslateTransform((float)this.pageLeftMargin, (float)this.pageTopMargin);
			Color white = this.highLightColor;
			if (this.textBackColor.ToArgb() == white.ToArgb())
			{
				white = Color.White;
			}
			Pen pen = new Pen(white);
			g.DrawRectangle(pen, this.highLightedTextRect);
			pen.Dispose();
			g.TranslateTransform((float)(-(float)this.pageLeftMargin), (float)(-(float)this.pageTopMargin));
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00009D60 File Offset: 0x00008D60
		private void drawFocusRect(Graphics g)
		{
			g.TranslateTransform((float)this.pageLeftMargin, (float)this.pageTopMargin);
			ControlPaint.DrawFocusRectangle(g, this.focusRect);
			g.TranslateTransform((float)(-(float)this.pageLeftMargin), (float)(-(float)this.pageTopMargin));
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00009D9C File Offset: 0x00008D9C
		private void eraseHighLightedSectionRect()
		{
			if (this.highLightedSectionRect != Rectangle.Empty)
			{
				this.InvalidateHightLightRect(this.highLightedSectionRect);
				base.PerformLayout();
				this.highLightedSectionRect = Rectangle.Empty;
				this.sectionRectHighLighted = false;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00009DEC File Offset: 0x00008DEC
		private void eraseHighLightedTextRect()
		{
			if (this.highLightedTextRect != Rectangle.Empty)
			{
				this.InvalidateHightLightRect(this.highLightedTextRect);
				base.PerformLayout();
				this.highLightedTextRect = Rectangle.Empty;
				this.textRectHighLighted = false;
				this.currentSearchText = string.Empty;
				this.skipInstances = 0;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00009E4C File Offset: 0x00008E4C
		private void eraseFocusRect()
		{
			if (this.focusRect != Rectangle.Empty)
			{
				this.InvalidateHightLightRect(this.focusRect);
				base.PerformLayout();
				this.focusRect = Rectangle.Empty;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00009E94 File Offset: 0x00008E94
		private void InvalidateHightLightRect(Rectangle rect)
		{
			Rectangle rc = new Rectangle((int)((float)(rect.X + this.pageLeftMargin) / this.twipsPerPixel), (int)((float)(rect.Y + this.pageTopMargin) / this.twipsPerPixel), (int)((float)rect.Width / this.twipsPerPixel + 4f), (int)((float)rect.Height / this.twipsPerPixel + 4f));
			base.Invalidate(rc);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00009F0C File Offset: 0x00008F0C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 7)
			{
				TabPage tabPage = (TabPage)base.Parent;
				Point point = Point.Empty;
				try
				{
					if (tabPage != null)
					{
						point = tabPage.AutoScrollPosition;
					}
					base.WndProc(ref m);
				}
				finally
				{
					if (tabPage != null)
					{
						tabPage.AutoScrollPosition = new Point(-point.X, -point.Y);
					}
				}
			}
			else
			{
				base.WndProc(ref m);
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00009FA0 File Offset: 0x00008FA0
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				if (this.page != null)
				{
					TwipPoint position = new TwipPoint((int)(this.twipsPerPixel * (float)e.X - (float)this.pageLeftMargin), (int)(this.twipsPerPixel * (float)e.Y - (float)this.pageTopMargin));
					int sectionIndex;
					int objectIndex;
					ReportObjectHitTest.GetSectionAndObjectFromPoint(position, this.page, out sectionIndex, out objectIndex);
					this.TabTo(sectionIndex, objectIndex);
				}
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000A02C File Offset: 0x0000902C
		private void DrillDownSubReport(SectionInstance section, ReportObjectInstance reportObject, TwipPoint position)
		{
			PageView pageView = (PageView)base.Parent.Parent.Parent;
			SubreportContext subreportContext = new SubreportContext();
			SubreportObjectInstance subreportObjectInstance = (SubreportObjectInstance)reportObject;
			int hashCode = subreportObjectInstance.GetHashCode();
			if (!string.Equals(subreportObjectInstance.TabText, string.Empty))
			{
				subreportContext.SubreportName = subreportObjectInstance.TabText;
			}
			else
			{
				subreportContext.SubreportName = subreportObjectInstance.SubreportName;
			}
			subreportContext.SubreportIndex = subreportObjectInstance.OnDemandSubreportIndex;
			subreportContext.HashCode = hashCode;
			TwipPoint topLeft = new TwipPoint(section.OffsetInPage.X + subreportObjectInstance.Offset.X, section.OffsetInPage.Y + subreportObjectInstance.Offset.Y);
			subreportContext.Rect = new TwipRect(topLeft, subreportObjectInstance.Size);
			subreportContext.Position = new Point(position.X, position.Y);
			this.Cursor = Cursors.WaitCursor;
			pageView.DrillDownOnSubreport(subreportContext);
			this.Cursor = Cursors.Arrow;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000A130 File Offset: 0x00009130
		protected override void OnClick(EventArgs e)
		{
			Point cursorPosInClient = this.getCursorPosInClient();
			if (this.page != null)
			{
				TwipPoint position = new TwipPoint((int)(this.twipsPerPixel * (float)cursorPosInClient.X - (float)this.pageLeftMargin), (int)(this.twipsPerPixel * (float)cursorPosInClient.Y - (float)this.pageTopMargin));
				SectionInstance section;
				ReportObjectInstance objectFromPoint;
				ReportObjectHitTest.GetSectionAndObjectFromPoint(position, this.page, out section, out objectFromPoint);
				if (objectFromPoint != null)
				{
					if (objectFromPoint is SubreportObjectInstance)
					{
						this.DrillDownSubReport(section, objectFromPoint, position);
					}
					else
					{
						objectFromPoint = ReportObjectHitTest.GetObjectFromPoint(position, this.page);
						if (objectFromPoint.HyperLink != null && objectFromPoint.HyperLink.Length > 0)
						{
							this.RunHyperlink(objectFromPoint.HyperLink);
						}
					}
				}
			}
			base.OnClick(e);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000A210 File Offset: 0x00009210
		[DummyPermission(SecurityAction.Demand)]
		private void RunHyperlink(string hyperLink)
		{
			hyperLink = hyperLink.Trim();
			try
			{
				bool flag;
				try
				{
					Process.Start(hyperLink);
					flag = true;
				}
				catch
				{
					if (File.Exists(hyperLink))
					{
						throw;
					}
					flag = false;
				}
				if (!flag)
				{
					if (hyperLink.Substring(0, "file:///".Length).ToLower() == "file:///")
					{
						hyperLink = hyperLink.Substring("file:///".Length);
					}
					Regex regex = new Regex("^((\\\"[^\"]+\\\")|[^ ])+", RegexOptions.IgnoreCase | RegexOptions.Singleline);
					Match match = regex.Match(hyperLink);
					string value = match.Value;
					string arguments = hyperLink.Substring(value.Length).Trim();
					Process.Start(value, arguments);
				}
			}
			catch (Exception e)
			{
				Control control = this;
				while (control != null && !(control is CrystalReportViewer))
				{
					control = control.Parent;
				}
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(control, e);
				}
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000A338 File Offset: 0x00009338
		protected override void OnGotFocus(EventArgs e)
		{
			this.InvalidateHightLightRect(this.focusRect);
			base.OnGotFocus(e);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000A350 File Offset: 0x00009350
		protected override void OnLostFocus(EventArgs e)
		{
			this.InvalidateHightLightRect(this.focusRect);
			base.OnLostFocus(e);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000A368 File Offset: 0x00009368
		private void DrillDownSection(SectionInstance section)
		{
			if (section != null && section.canDrillDown())
			{
				TotallerNodeID totallerNodeID = section.TotallerNodeID;
				if (totallerNodeID != null)
				{
					PageView pageView = (PageView)base.Parent.Parent.Parent;
					this.Cursor = Cursors.WaitCursor;
					pageView.DrillDownOnGroup(totallerNodeID);
					this.Cursor = Cursors.Arrow;
				}
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000A3D4 File Offset: 0x000093D4
		protected override void OnDoubleClick(EventArgs e)
		{
			Point cursorPosInClient = this.getCursorPosInClient();
			if (this.sectionRectHighLighted)
			{
				this.eraseHighLightedSectionRect();
			}
			if (this.textRectHighLighted)
			{
				this.eraseHighLightedTextRect();
			}
			if (this.page != null)
			{
				TwipPoint position = new TwipPoint((int)(this.twipsPerPixel * (float)cursorPosInClient.X - (float)this.pageLeftMargin), (int)(this.twipsPerPixel * (float)cursorPosInClient.Y - (float)this.pageTopMargin));
				SectionInstance section;
				ReportObjectInstance reportObjectInstance;
				ReportObjectHitTest.GetSectionAndObjectFromPoint(position, this.page, out section, out reportObjectInstance);
				if (reportObjectInstance != null)
				{
					if ((reportObjectInstance is ChartObjectInstance && ((ChartObjectInstance)reportObjectInstance).GraphType == ChartDataType.GroupChart) || (reportObjectInstance is MapObjectInstance && ((MapObjectInstance)reportObjectInstance).GraphType == ChartDataType.GroupChart))
					{
						PageView pageView = (PageView)base.Parent.Parent.Parent;
						DrillDownRequestContext drillDownRequestContext = new DrillDownRequestContext();
						cursorPosInClient.X = position.X;
						cursorPosInClient.Y = position.Y;
						drillDownRequestContext.XOffset = cursorPosInClient.X;
						drillDownRequestContext.YOffset = cursorPosInClient.Y;
						this.Cursor = Cursors.WaitCursor;
						pageView.DrillDownOnGraph(drillDownRequestContext);
						this.Cursor = Cursors.Arrow;
						base.OnDoubleClick(e);
						return;
					}
					if (reportObjectInstance is SubreportObjectInstance || (reportObjectInstance.HyperLink != null && reportObjectInstance.HyperLink.Length > 0))
					{
						return;
					}
				}
				this.DrillDownSection(section);
			}
			base.OnDoubleClick(e);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000A584 File Offset: 0x00009584
		protected override void OnMouseMove(MouseEventArgs e)
		{
			Point cursorPosInClient = this.getCursorPosInClient();
			PageView pageView = null;
			if (base.Parent != null && base.Parent.Parent != null)
			{
				pageView = (PageView)base.Parent.Parent.Parent;
			}
			if (pageView != null && pageView.RunningCursor)
			{
				this.Cursor = Cursors.WaitCursor;
			}
			else
			{
				this.Cursor = Cursors.Arrow;
				if (this.page != null)
				{
					TwipPoint position = new TwipPoint((int)(this.twipsPerPixel * (float)cursorPosInClient.X - (float)this.pageLeftMargin), (int)(this.twipsPerPixel * (float)cursorPosInClient.Y - (float)this.pageTopMargin));
					ReportObjectInstance objectFromPoint = ReportObjectHitTest.GetObjectFromPoint(position, this.page);
					SectionInstance sectionFromPoint = ReportObjectHitTest.GetSectionFromPoint(position, this.page);
					if (objectFromPoint != null)
					{
						if (this.tooltip != null)
						{
							if (pageView != null && pageView.EnableToolTips && objectFromPoint.ToolTip != null && objectFromPoint.ToolTip.Length != 0)
							{
								if (this.currentTooltip.CompareTo(objectFromPoint.ToolTip) != 0)
								{
									this.currentTooltip = objectFromPoint.ToolTip;
									this.tooltip.SetToolTip(this, objectFromPoint.ToolTip);
								}
							}
							else
							{
								string empty = string.Empty;
								if (this.currentTooltip.CompareTo(empty) != 0)
								{
									this.currentTooltip = empty;
									this.tooltip.SetToolTip(this, null);
								}
							}
						}
						if (objectFromPoint.HyperLink != null && objectFromPoint.HyperLink.Length > 0)
						{
							this.Cursor = Cursors.Hand;
							return;
						}
						if (objectFromPoint is SubreportObjectInstance)
						{
							this.Cursor = Cursors.Hand;
							return;
						}
						if (objectFromPoint is ChartObjectInstance)
						{
							if (((ChartObjectInstance)objectFromPoint).GraphType == ChartDataType.GroupChart)
							{
								this.Cursor = this.drillDownCursor;
							}
							return;
						}
						if (objectFromPoint is MapObjectInstance)
						{
							if (((MapObjectInstance)objectFromPoint).GraphType == ChartDataType.GroupChart)
							{
								this.Cursor = this.drillDownCursor;
							}
							return;
						}
						if (objectFromPoint is FieldObjectInstance || objectFromPoint is TextFieldObjectInstance)
						{
							if (sectionFromPoint.Kind == AreaSectionKind.Detail)
							{
								this.Cursor = Cursors.Arrow;
								return;
							}
							bool flag = sectionFromPoint.Kind == AreaSectionKind.GroupHeader || sectionFromPoint.Kind == AreaSectionKind.GroupFooter;
							bool flag2 = objectFromPoint.canDrillDown();
							bool flag3 = sectionFromPoint.canDrillDown();
							string fieldName = string.Empty;
							if (flag3)
							{
								TotallerNodeID totallerNodeID = sectionFromPoint.TotallerNodeID;
								if (totallerNodeID != null)
								{
									fieldName = totallerNodeID.GroupName;
								}
							}
							bool flag4 = false;
							if (pageView != null)
							{
								flag4 = pageView.TabExist(fieldName);
							}
							if (flag && flag2 && flag3 && !flag4)
							{
								this.Cursor = this.drillDownCursor;
								return;
							}
						}
					}
					else if (this.tooltip != null)
					{
						this.tooltip.SetToolTip(this, null);
						this.currentTooltip = string.Empty;
					}
					this.Cursor = Cursors.Arrow;
				}
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000A91C File Offset: 0x0000991C
		private Point getCursorPosInClient()
		{
			return base.PointToClient(Cursor.Position);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000A93C File Offset: 0x0000993C
		private bool findStringLocationInReportObjectInstance(ReportObjectInstance instance, string searchString, SectionInstance currentSection, int baseOffsetX, int baseOffsetY, int clipX, int clipY, ref int nInstancesToSkip, ref Color sectionBackColor, ref Rectangle objectRect)
		{
			if (instance is OlapGridObjectInstance)
			{
				OlapGridObjectInstance olapGridObjectInstance = (OlapGridObjectInstance)instance;
				int x = olapGridObjectInstance.Offset.X;
				int y = olapGridObjectInstance.Offset.Y;
				OlapGridSectionHeadInstance olapSectionHead = olapGridObjectInstance.OlapSectionHead;
				ReportObjectInstances reportObjectInstances = olapSectionHead.ReportObjectInstances;
				for (int i = 0; i < reportObjectInstances.Count; i++)
				{
					ReportObjectInstance instance2 = reportObjectInstances[i];
					if (this.findStringLocationInReportObjectInstance(instance2, searchString, currentSection, baseOffsetX + x + olapSectionHead.Offset.X, baseOffsetY + y + olapSectionHead.Offset.Y, clipX, clipY, ref nInstancesToSkip, ref sectionBackColor, ref objectRect))
					{
						return true;
					}
				}
				if (this.findStringLocationInReportObjectInstance(olapGridObjectInstance.GridObjectInstance, searchString, currentSection, baseOffsetX + x, baseOffsetY + y, clipX, clipY, ref nInstancesToSkip, ref sectionBackColor, ref objectRect))
				{
					return true;
				}
			}
			else if (instance is GridObjectInstance)
			{
				GridObjectInstance gridObjectInstance = (GridObjectInstance)instance;
				ReportObjectInstances reportObjectInstances2 = gridObjectInstance.ReportObjectInstances;
				for (int i = 0; i < reportObjectInstances2.Count; i++)
				{
					ReportObjectInstance instance2 = reportObjectInstances2[i];
					if (this.findStringLocationInReportObjectInstance(instance2, searchString, currentSection, baseOffsetX + gridObjectInstance.Offset.X, baseOffsetY + gridObjectInstance.Offset.Y, clipX, clipY, ref nInstancesToSkip, ref sectionBackColor, ref objectRect))
					{
						return true;
					}
				}
			}
			else if (instance is SubreportObjectInstance || instance is FieldObjectInstance || instance is TextObjectInstance)
			{
				string text = null;
				if (instance is SubreportObjectInstance)
				{
					SubreportObjectInstance subreportObjectInstance = (SubreportObjectInstance)instance;
					if (!subreportObjectInstance.IsOnDemandSubreport)
					{
						PageObject subreportPage = subreportObjectInstance.SubreportPage;
						if (this.findStringLocationInPage(subreportPage, searchString, baseOffsetX + instance.Offset.X, baseOffsetY + instance.Offset.Y, Math.Min(clipX, baseOffsetX + instance.Offset.X + instance.Size.Width), Math.Min(clipY, baseOffsetY + instance.Offset.Y + instance.Size.Height), ref nInstancesToSkip, ref sectionBackColor, ref objectRect))
						{
							return true;
						}
					}
					else if (subreportObjectInstance.DisplayString != null)
					{
						text = subreportObjectInstance.DisplayString.ToLower().Replace('\u00a0', ' ');
					}
				}
				else
				{
					text = instance.getObjectText().ToLower().Replace('\u00a0', ' ');
				}
				if (text != null)
				{
					Point point = new Point(baseOffsetX + instance.Offset.X, baseOffsetY + instance.Offset.Y);
					if (point.X >= clipX || point.Y >= clipY)
					{
						return false;
					}
					int startIndex = 0;
					for (int j = text.IndexOf(searchString.ToLower(), startIndex); j >= 0; j = text.IndexOf(searchString.ToLower(), startIndex))
					{
						if (nInstancesToSkip <= 0)
						{
							objectRect = new Rectangle(point.X, point.Y, instance.Size.Width, instance.Size.Height);
							sectionBackColor = currentSection.BackColor;
							return true;
						}
						startIndex = j + searchString.Length;
						nInstancesToSkip--;
					}
				}
			}
			return false;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000ACFC File Offset: 0x00009CFC
		private bool findStringLocationInPage(PageObject page, string searchString, int baseOffsetX, int baseOffsetY, int clipX, int clipY, ref int nInstancesToSkip, ref Color sectionBackColor, ref Rectangle objectRect)
		{
			bool result;
			if (page == null)
			{
				result = false;
			}
			else
			{
				SectionInstances sectionInstances = page.SectionInstances;
				for (int i = 0; i < sectionInstances.Count; i++)
				{
					SectionInstance sectionInstance = sectionInstances[i];
					ReportObjectInstances reportObjectInstances = sectionInstance.ReportObjectInstances;
					for (int j = 0; j < reportObjectInstances.Count; j++)
					{
						if (this.findStringLocationInReportObjectInstance(sectionInstance.ReportObjectInstances[j], searchString, sectionInstance, baseOffsetX + sectionInstance.OffsetInPage.X, baseOffsetY + sectionInstance.OffsetInPage.Y, clipX, clipY, ref nInstancesToSkip, ref sectionBackColor, ref objectRect))
						{
							return true;
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000ADC0 File Offset: 0x00009DC0
		private Rectangle findStringLocation(string searchString, int nInstancesToIgnore, ref Color sectionBackColor)
		{
			int num = nInstancesToIgnore;
			Rectangle empty = Rectangle.Empty;
			this.findStringLocationInPage(this.page, searchString, 0, 0, int.MaxValue, int.MaxValue, ref num, ref sectionBackColor, ref empty);
			return empty;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000ADFC File Offset: 0x00009DFC
		private SectionInstance GetSection(int sectionIndex)
		{
			SectionInstance result;
			if (sectionIndex < 0 || this.page == null || sectionIndex >= this.page.SectionInstances.Count)
			{
				result = null;
			}
			else
			{
				result = this.page.SectionInstances[sectionIndex];
			}
			return result;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000AE4C File Offset: 0x00009E4C
		private ReportObjectInstance GetReportObject(int sectionIndex, int objectIndex)
		{
			SectionInstance section = this.GetSection(sectionIndex);
			ReportObjectInstance result;
			if (objectIndex < 0 || section == null || objectIndex >= section.ReportObjectInstances.Count)
			{
				result = null;
			}
			else
			{
				result = section.ReportObjectInstances[objectIndex];
			}
			return result;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000AE92 File Offset: 0x00009E92
		private void TabTo(int sectionIndex, int objectIndex)
		{
			this.TabTo(sectionIndex, objectIndex, false);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000AEA0 File Offset: 0x00009EA0
		private void TabTo(int sectionIndex, int objectIndex, bool scroll)
		{
			this.eraseFocusRect();
			SectionInstance section = this.GetSection(sectionIndex);
			ReportObjectInstance reportObject = this.GetReportObject(sectionIndex, objectIndex);
			if (section == null)
			{
				this.sectionTabIndex = -1;
				this.objectTabIndex = -1;
				this.focusRect = new Rectangle(0, 0, this.page.Size.Width, this.page.Size.Height);
			}
			else if (reportObject == null)
			{
				this.sectionTabIndex = sectionIndex;
				this.objectTabIndex = -1;
				this.focusRect = new Rectangle(section.OffsetInPage.X, section.OffsetInPage.Y, section.Size.Width, section.Size.Height);
			}
			else
			{
				this.sectionTabIndex = sectionIndex;
				this.objectTabIndex = objectIndex;
				Point point = new Point(section.OffsetInPage.X + reportObject.Offset.X, section.OffsetInPage.Y + reportObject.Offset.Y);
				this.focusRect = new Rectangle(point.X, point.Y, reportObject.Size.Width, reportObject.Size.Height);
			}
			this.InvalidateHightLightRect(this.focusRect);
			PageControl.PageControlAccessibleObject pageControlAccessibleObject = base.AccessibilityObject as PageControl.PageControlAccessibleObject;
			if (pageControlAccessibleObject != null)
			{
				pageControlAccessibleObject.NotifyClients(AccessibleEvents.Focus, this.sectionTabIndex, objectIndex);
			}
			DocumentControl documentControl = base.Parent as DocumentControl;
			if (scroll && documentControl != null)
			{
				Rectangle selectedRect = new Rectangle((int)((float)(this.focusRect.X + this.pageLeftMargin) * this.zoomingScale / (float)this.TwipsPerPixel - 5f), (int)((float)(this.focusRect.Y + this.pageTopMargin) * this.zoomingScale / (float)this.TwipsPerPixel - 5f), (int)((float)this.focusRect.Width * this.zoomingScale / (float)this.TwipsPerPixel + 10f), (int)((float)this.focusRect.Height * this.zoomingScale / (float)this.TwipsPerPixel) + 10);
				documentControl.ScrollView(selectedRect);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000B0E0 File Offset: 0x0000A0E0
		private bool TabNext()
		{
			bool result;
			if (this.page == null)
			{
				result = false;
			}
			else
			{
				SectionInstances sectionInstances = this.page.SectionInstances;
				int num = this.sectionTabIndex;
				int num2 = this.objectTabIndex;
				if (num < 0)
				{
					num++;
				}
				else
				{
					num2++;
				}
				if (sectionInstances.Count == 0)
				{
					this.TabTo(-1, -1);
					result = false;
				}
				else
				{
					SectionInstance sectionInstance = sectionInstances[num];
					if (num2 >= sectionInstance.ReportObjectInstances.Count)
					{
						num++;
						num2 = -1;
					}
					if (num >= sectionInstances.Count)
					{
						this.TabTo(-1, -1);
						result = false;
					}
					else
					{
						this.TabTo(num, num2, true);
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000B1B0 File Offset: 0x0000A1B0
		private bool TabPrev()
		{
			bool result;
			if (this.page == null)
			{
				result = false;
			}
			else
			{
				SectionInstances sectionInstances = this.page.SectionInstances;
				int num = this.sectionTabIndex;
				int num2 = this.objectTabIndex;
				if (num2 >= 0)
				{
					num2--;
				}
				else
				{
					if (num < 0)
					{
						num = sectionInstances.Count - 1;
					}
					else if (num2 < 0)
					{
						num--;
					}
					if (num < 0)
					{
						this.TabTo(-1, -1);
						return false;
					}
					SectionInstance sectionInstance = sectionInstances[num];
					num2 = sectionInstance.ReportObjectInstances.Count - 1;
				}
				this.TabTo(num, num2, true);
				result = true;
			}
			return result;
		}

		// Token: 0x0400006E RID: 110
		private const int TwipsPerInch = 1440;

		// Token: 0x0400006F RID: 111
		private const char charNormalSpace = ' ';

		// Token: 0x04000070 RID: 112
		private const char charNonBreakingSpace = '\u00a0';

		// Token: 0x04000071 RID: 113
		private const int highlightedSectionAndTextRectAdjustment = 4;

		// Token: 0x04000072 RID: 114
		private const int WM_SETFOCUS = 7;

		// Token: 0x04000073 RID: 115
		private static int shadowWidth = 80;

		// Token: 0x04000074 RID: 116
		private float zoomingScale = 1f;

		// Token: 0x04000075 RID: 117
		private Size pageSize;

		// Token: 0x04000076 RID: 118
		private PageRender pageRender = null;

		// Token: 0x04000077 RID: 119
		private PageObject page = null;

		// Token: 0x04000078 RID: 120
		private float twipsPerPixel = 15f;

		// Token: 0x04000079 RID: 121
		private int pageLeftMargin = 0;

		// Token: 0x0400007A RID: 122
		private int pageRightMargin = 0;

		// Token: 0x0400007B RID: 123
		private int pageTopMargin = 0;

		// Token: 0x0400007C RID: 124
		private int pageBottomMargin = 0;

		// Token: 0x0400007D RID: 125
		private Size originalControlSize;

		// Token: 0x0400007E RID: 126
		private Rectangle highLightedSectionRect = Rectangle.Empty;

		// Token: 0x0400007F RID: 127
		private bool sectionRectHighLighted = false;

		// Token: 0x04000080 RID: 128
		private Color highLightColor = Color.Red;

		// Token: 0x04000081 RID: 129
		private int skipInstances = 0;

		// Token: 0x04000082 RID: 130
		private string currentSearchText = string.Empty;

		// Token: 0x04000083 RID: 131
		private Color textBackColor = Color.White;

		// Token: 0x04000084 RID: 132
		private Rectangle highLightedTextRect = Rectangle.Empty;

		// Token: 0x04000085 RID: 133
		private bool textRectHighLighted = false;

		// Token: 0x04000086 RID: 134
		private Rectangle focusRect = Rectangle.Empty;

		// Token: 0x04000087 RID: 135
		private Cursor drillDownCursor = null;

		// Token: 0x04000088 RID: 136
		private ToolTip tooltip = new ToolTip();

		// Token: 0x04000089 RID: 137
		private string currentTooltip = string.Empty;

		// Token: 0x0400008A RID: 138
		private Rectangle m_ClipRect = Rectangle.Empty;

		// Token: 0x0400008B RID: 139
		private int sectionTabIndex = -1;

		// Token: 0x0400008C RID: 140
		private int objectTabIndex = -1;

		// Token: 0x0400008D RID: 141
		private CrystalReportViewer crViewer = null;

		// Token: 0x0400008E RID: 142
		private bool completed = false;

		// Token: 0x02000021 RID: 33
		private class ReportItemAccessibleObject : AccessibleObject
		{
			// Token: 0x060001CC RID: 460 RVA: 0x0000B27A File Offset: 0x0000A27A
			public ReportItemAccessibleObject(PageControl.PageControlAccessibleObject parent)
			{
				this.parent = parent;
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x060001CD RID: 461 RVA: 0x0000B28C File Offset: 0x0000A28C
			public override AccessibleObject Parent
			{
				get
				{
					return this.parent;
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001CE RID: 462 RVA: 0x0000B2A4 File Offset: 0x0000A2A4
			public PageControl.PageControlAccessibleObject PageControlAccessibleObject
			{
				get
				{
					return this.parent;
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B2BC File Offset: 0x0000A2BC
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Focusable;
					AccessibleStates result;
					if (this.PageControlAccessibleObject.GetFocused() == this)
					{
						result = (accessibleStates | AccessibleStates.Focused);
					}
					else
					{
						result = accessibleStates;
					}
					return result;
				}
			}

			// Token: 0x0400008F RID: 143
			private PageControl.PageControlAccessibleObject parent;
		}

		// Token: 0x02000022 RID: 34
		private class SectionAccessibleObject : PageControl.ReportItemAccessibleObject
		{
			// Token: 0x060001D0 RID: 464 RVA: 0x0000B2F0 File Offset: 0x0000A2F0
			public SectionAccessibleObject(PageControl.PageControlAccessibleObject parent, SectionInstance section) : base(parent)
			{
				this.section = section;
				this.name = section.SectionName;
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000B310 File Offset: 0x0000A310
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.StaticText;
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000B324 File Offset: 0x0000A324
			// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000B33C File Offset: 0x0000A33C
			public override string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					this.name = value;
				}
			}

			// Token: 0x04000090 RID: 144
			private SectionInstance section;

			// Token: 0x04000091 RID: 145
			private string name;
		}

		// Token: 0x02000023 RID: 35
		private class ReportObjectAccessibleObject : PageControl.ReportItemAccessibleObject
		{
			// Token: 0x060001D4 RID: 468 RVA: 0x0000B346 File Offset: 0x0000A346
			public ReportObjectAccessibleObject(PageControl.PageControlAccessibleObject parent, ReportObjectInstance reportObject) : base(parent)
			{
				this.reportObject = reportObject;
				this.Setup();
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x0000B360 File Offset: 0x0000A360
			private void Setup()
			{
				if (this.reportObject.HyperLink != null && this.reportObject.HyperLink.Length > 0)
				{
					this.description = this.reportObject.HyperLink;
					this.role = AccessibleRole.Link;
				}
				else if (this.reportObject is ChartObjectInstance || this.reportObject is MapObjectInstance)
				{
					this.role = AccessibleRole.Chart;
				}
				else if (this.reportObject is GridObjectInstance || this.reportObject is OlapGridObjectInstance)
				{
					this.role = AccessibleRole.Table;
				}
				else
				{
					this.role = AccessibleRole.StaticText;
				}
				this.name = this.reportObject.ObjectName;
				this.value = this.reportObject.getObjectText();
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000B440 File Offset: 0x0000A440
			public override AccessibleRole Role
			{
				get
				{
					return this.role;
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000B458 File Offset: 0x0000A458
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000B470 File Offset: 0x0000A470
			public override string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					this.name = value;
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000B47C File Offset: 0x0000A47C
			// (set) Token: 0x060001DA RID: 474 RVA: 0x0000B494 File Offset: 0x0000A494
			public override string Value
			{
				get
				{
					return this.value;
				}
				set
				{
					this.value = value;
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x060001DB RID: 475 RVA: 0x0000B4A0 File Offset: 0x0000A4A0
			public override string Description
			{
				get
				{
					return this.description;
				}
			}

			// Token: 0x04000092 RID: 146
			private ReportObjectInstance reportObject;

			// Token: 0x04000093 RID: 147
			private string name;

			// Token: 0x04000094 RID: 148
			private string value;

			// Token: 0x04000095 RID: 149
			private string description;

			// Token: 0x04000096 RID: 150
			private AccessibleRole role;
		}

		// Token: 0x02000024 RID: 36
		private class PageControlAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x060001DC RID: 476 RVA: 0x0000B4B8 File Offset: 0x0000A4B8
			public PageControlAccessibleObject(PageControl control) : base(control)
			{
				this.pageControl = control;
				this.page = this.pageControl.page;
				this.name = null;
				this.UpdateChildObjects();
			}

			// Token: 0x060001DD RID: 477 RVA: 0x0000B4EC File Offset: 0x0000A4EC
			private void UpdateChildObjects()
			{
				if (this.page == null)
				{
					this.childCount = 0;
				}
				else
				{
					this.childAccessibleObjects = new ArrayList();
					int num = 0;
					SectionInstances sectionInstances = this.page.SectionInstances;
					this.reportObjectAccessibleObjects = new PageControl.ReportObjectAccessibleObject[sectionInstances.Count][];
					this.sectionAccessibleObjects = new PageControl.SectionAccessibleObject[sectionInstances.Count];
					for (int i = 0; i < sectionInstances.Count; i++)
					{
						SectionInstance sectionInstance = sectionInstances[i];
						PageControl.SectionAccessibleObject sectionAccessibleObject = new PageControl.SectionAccessibleObject(this, sectionInstance);
						this.sectionAccessibleObjects[i] = sectionAccessibleObject;
						this.childAccessibleObjects.Add(sectionAccessibleObject);
						this.reportObjectAccessibleObjects[i] = new PageControl.ReportObjectAccessibleObject[sectionInstance.ReportObjectInstances.Count];
						for (int j = 0; j < sectionInstance.ReportObjectInstances.Count; j++)
						{
							ReportObjectInstance reportObject = sectionInstance.ReportObjectInstances[j];
							PageControl.ReportObjectAccessibleObject reportObjectAccessibleObject = new PageControl.ReportObjectAccessibleObject(this, reportObject);
							this.reportObjectAccessibleObjects[i][j] = reportObjectAccessibleObject;
							this.childAccessibleObjects.Add(reportObjectAccessibleObject);
						}
						num += 1 + sectionInstance.ReportObjectInstances.Count;
					}
					this.childCount = num;
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x060001DE RID: 478 RVA: 0x0000B624 File Offset: 0x0000A624
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.StaticText;
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B638 File Offset: 0x0000A638
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.ReadOnly | AccessibleStates.Focusable;
					AccessibleStates result;
					if (this.pageControl.Focused)
					{
						result = (accessibleStates | AccessibleStates.Focused);
					}
					else
					{
						result = accessibleStates;
					}
					return result;
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000B66C File Offset: 0x0000A66C
			// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000B684 File Offset: 0x0000A684
			public override string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					this.name = value;
				}
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x0000B690 File Offset: 0x0000A690
			public override int GetChildCount()
			{
				return this.childCount;
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x0000B6A8 File Offset: 0x0000A6A8
			public override AccessibleObject GetChild(int index)
			{
				return (PageControl.ReportItemAccessibleObject)this.childAccessibleObjects[index];
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0000B6CC File Offset: 0x0000A6CC
			private AccessibleObject GetChild(int sectionIndex, int objectIndex)
			{
				AccessibleObject result;
				if (sectionIndex < 0)
				{
					result = this;
				}
				else if (objectIndex < 0)
				{
					result = this.sectionAccessibleObjects[sectionIndex];
				}
				else
				{
					result = this.reportObjectAccessibleObjects[sectionIndex][objectIndex];
				}
				return result;
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x0000B710 File Offset: 0x0000A710
			public override AccessibleObject GetFocused()
			{
				AccessibleObject result;
				if (this.pageControl.Focused)
				{
					result = this.GetChild(this.pageControl.sectionTabIndex, this.pageControl.objectTabIndex);
				}
				else
				{
					result = null;
				}
				return result;
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x0000B754 File Offset: 0x0000A754
			public new void NotifyClients(AccessibleEvents accEvent, int sectionIndex, int objectIndex)
			{
				if (sectionIndex < 0)
				{
					base.NotifyClients(accEvent);
				}
				else if (objectIndex < 0)
				{
					for (int i = 0; i < this.childAccessibleObjects.Count; i++)
					{
						if (this.sectionAccessibleObjects[sectionIndex] == this.childAccessibleObjects[i])
						{
							base.NotifyClients(accEvent, i);
							break;
						}
					}
				}
				else
				{
					for (int i = 0; i < this.childAccessibleObjects.Count; i++)
					{
						if (this.reportObjectAccessibleObjects[sectionIndex][objectIndex] == this.childAccessibleObjects[i])
						{
							base.NotifyClients(accEvent, i);
							break;
						}
					}
				}
			}

			// Token: 0x04000097 RID: 151
			private PageControl pageControl;

			// Token: 0x04000098 RID: 152
			private PageObject page;

			// Token: 0x04000099 RID: 153
			private string name;

			// Token: 0x0400009A RID: 154
			private int childCount;

			// Token: 0x0400009B RID: 155
			private ArrayList childAccessibleObjects;

			// Token: 0x0400009C RID: 156
			private PageControl.ReportObjectAccessibleObject[][] reportObjectAccessibleObjects;

			// Token: 0x0400009D RID: 157
			private PageControl.SectionAccessibleObject[] sectionAccessibleObjects;
		}
	}
}
