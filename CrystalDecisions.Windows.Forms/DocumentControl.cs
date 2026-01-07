using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200000C RID: 12
	public class DocumentControl : TabPage
	{
		// Token: 0x0600011C RID: 284 RVA: 0x000074E0 File Offset: 0x000064E0
		public DocumentControl(ReportDocumentBase rptDoc)
		{
			this.AutoScroll = true;
			base.SetAutoScrollMargin(DocumentControl.backGroundEdge, DocumentControl.backGroundEdge);
			this.rptDoc = rptDoc;
			this.InitDocumentControl();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00007548 File Offset: 0x00006548
		protected override void Dispose(bool disposeManaged)
		{
			for (int i = 0; i < base.Controls.Count; i++)
			{
				if (base.Controls[i] != null && base.Controls[i] is DocumentControl)
				{
					((PageControl)base.Controls[i]).Click -= this.FireClick;
					((PageControl)base.Controls[i]).DoubleClick -= this.FireDoubleClick;
				}
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000075F4 File Offset: 0x000065F4
		public Rectangle GetUpdatedClipRect()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Point autoScrollPosition = base.AutoScrollPosition;
			Rectangle empty = Rectangle.Empty;
			empty.X = autoScrollPosition.X * -1;
			empty.Y = autoScrollPosition.Y * -1;
			empty.Width = clientRectangle.Width + 20;
			empty.Height = clientRectangle.Height + 20;
			if (empty.X <= 20)
			{
				empty.Width += empty.X;
				empty.X = 0;
			}
			else
			{
				empty.X -= 20;
				empty.Width += 20;
			}
			if (empty.Y <= 20)
			{
				empty.Height += empty.Y;
				empty.Y = 0;
			}
			else
			{
				empty.Y -= 20;
				empty.Height += 20;
			}
			return empty;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00007714 File Offset: 0x00006714
		private void InitDocumentControl()
		{
			PageControl pageControl = new PageControl(base.ClientRectangle);
			pageControl.Viewer = this.Viewer;
			base.Controls.Add(pageControl);
			this.BackColor = Color.DarkGray;
			base.BorderStyle = BorderStyle.FixedSingle;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000775C File Offset: 0x0000675C
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00007774 File Offset: 0x00006774
		public bool ShowBackgroundEdge
		{
			get
			{
				return this.showBackgroundEdge;
			}
			set
			{
				this.showBackgroundEdge = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007780 File Offset: 0x00006780
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00007798 File Offset: 0x00006798
		public ReportDocumentBase Document
		{
			get
			{
				return this.rptDoc;
			}
			set
			{
				if (this.rptDoc != value)
				{
					this.rptDoc = value;
				}
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000077BC File Offset: 0x000067BC
		public virtual bool ShowFirstPage()
		{
			bool result;
			try
			{
				result = this.ShowNthPage(1);
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000077EC File Offset: 0x000067EC
		public virtual bool ShowNextPage()
		{
			int activePageNumber = this.GetActivePageNumber();
			if (activePageNumber > 0)
			{
				try
				{
					return this.ShowNthPage(activePageNumber + 1);
				}
				catch
				{
					throw;
				}
			}
			return false;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007834 File Offset: 0x00006834
		public virtual bool ShowPreviousPage()
		{
			int activePageNumber = this.GetActivePageNumber();
			if (activePageNumber > 1)
			{
				try
				{
					return this.ShowNthPage(activePageNumber - 1);
				}
				catch
				{
					throw;
				}
			}
			return false;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000787C File Offset: 0x0000687C
		public virtual bool ShowLastPage()
		{
			if (this.rptDoc != null)
			{
				PageObject lastPage = this.rptDoc.GetLastPage();
				if (lastPage != null)
				{
					this.ReplacePage(this.CreatePageControl(lastPage));
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000078C8 File Offset: 0x000068C8
		public virtual int GetLastPageNumber()
		{
			if (this.rptDoc != null)
			{
				PageObject lastPage = this.rptDoc.GetLastPage();
				if (lastPage != null)
				{
					return lastPage.PageNumber;
				}
			}
			return 0;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007908 File Offset: 0x00006908
		public virtual bool ShowNthPage(int PageNumber)
		{
			if (this.rptDoc != null)
			{
				PageObject pageObject = null;
				try
				{
					pageObject = this.rptDoc.GetPage(PageNumber);
				}
				catch
				{
					throw;
				}
				if (pageObject != null)
				{
					this.ReplacePage(this.CreatePageControl(pageObject));
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007970 File Offset: 0x00006970
		internal void DisplayEmptyPageControl()
		{
			if (base.Controls.Count == 1 && base.Controls[0] is PageControl)
			{
				PageControl pageControl = (PageControl)base.Controls[0];
				PageObject pageObject = pageControl.PageObject;
				if (pageObject != null)
				{
					pageObject.CleanUpContent();
				}
				base.Invalidate();
				base.PerformLayout();
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000079E4 File Offset: 0x000069E4
		protected virtual PageControl CreatePageControl(PageObject page)
		{
			PageControl pageControl = new PageControl(base.ClientRectangle);
			pageControl.Viewer = this.Viewer;
			pageControl.Init(page);
			pageControl.Click += this.FireClick;
			pageControl.DoubleClick += this.FireDoubleClick;
			return pageControl;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00007A40 File Offset: 0x00006A40
		protected virtual void ReplacePage(PageControl page)
		{
			if (page != null)
			{
				if (base.Controls.Count == 1 && base.Controls[0] is PageControl)
				{
					float zoomingScale = ((PageControl)base.Controls[0]).ZoomingScale;
					((PageControl)base.Controls[0]).Click -= this.FireClick;
					((PageControl)base.Controls[0]).DoubleClick -= this.FireDoubleClick;
					base.Controls.Remove(base.Controls[0]);
					base.Controls.Add(page);
					if (this.pageControlOffset.IsEmpty)
					{
						if (this.showBackgroundEdge)
						{
							this.pageControlOffset = new Point(DocumentControl.backGroundEdge, DocumentControl.backGroundEdge);
						}
						else
						{
							this.pageControlOffset = new Point(0, 0);
						}
					}
					page.Location = this.pageControlOffset;
					page.ZoomingScale = zoomingScale;
					base.Invalidate();
					base.PerformLayout();
				}
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007B74 File Offset: 0x00006B74
		protected int GetActivePageNumber()
		{
			PageControl pageControl = this.GetPageControl();
			if (pageControl != null)
			{
				PageObject pageObject = pageControl.PageObject;
				if (pageObject != null)
				{
					return pageObject.PageNumber;
				}
			}
			return -1;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00007BB0 File Offset: 0x00006BB0
		public int GetCurrentPageNumber()
		{
			return this.GetActivePageNumber();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007BC8 File Offset: 0x00006BC8
		public PageControl GetPageControl()
		{
			PageControl result;
			if (base.Controls.Count != 1)
			{
				result = null;
			}
			else
			{
				IEnumerator enumerator = base.Controls.GetEnumerator();
				if (!enumerator.MoveNext())
				{
					result = null;
				}
				else
				{
					result = (PageControl)enumerator.Current;
				}
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007C18 File Offset: 0x00006C18
		public bool FindGroupInCurrentPage(TotallerNodeID nodeID)
		{
			PageControl pageControl = this.GetPageControl();
			if (pageControl != null)
			{
				if (pageControl.HighLightGroup(nodeID))
				{
					Rectangle highLightSectionRect = pageControl.GetHighLightSectionRect();
					this.ScrollView(highLightSectionRect);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007C60 File Offset: 0x00006C60
		public bool FindGroupInReport(TotallerNodeID nodeID)
		{
			int num = this.rptDoc.FindGroup(nodeID);
			if (num > 0)
			{
				bool flag = true;
				try
				{
					flag = this.ShowNthPage(num);
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
					return false;
				}
				catch
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
					}
					return false;
				}
				if (flag)
				{
					return this.FindGroupInCurrentPage(nodeID);
				}
			}
			return false;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007D20 File Offset: 0x00006D20
		public bool FindTextInCurrentPage(string text)
		{
			PageControl pageControl = this.GetPageControl();
			if (pageControl != null)
			{
				if (pageControl.HighLightText(text))
				{
					Rectangle highLightTextRect = pageControl.GetHighLightTextRect();
					this.ScrollView(highLightTextRect);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007D68 File Offset: 0x00006D68
		public bool FindTextInReport(string text)
		{
			int num = this.rptDoc.FindText(text);
			if (num > 0)
			{
				bool flag = true;
				try
				{
					flag = this.ShowNthPage(num);
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
					return false;
				}
				catch
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
					}
					return false;
				}
				if (flag)
				{
					return this.FindTextInCurrentPage(text);
				}
			}
			return false;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00007E28 File Offset: 0x00006E28
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00007E40 File Offset: 0x00006E40
		public int ZoomLevel
		{
			get
			{
				return this.zoomLevel;
			}
			set
			{
				this.zoomLevel = value;
				this.setPageControlZoomScale();
				this.adjustPageControlOffset();
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007E58 File Offset: 0x00006E58
		private void setPageControlZoomScale()
		{
			Size size = base.Size;
			if (this.showBackgroundEdge)
			{
				size.Width -= 2 * DocumentControl.backGroundEdge;
				size.Height -= 2 * DocumentControl.backGroundEdge;
			}
			PageControl pageControl = this.GetPageControl();
			if (pageControl != null)
			{
				Size originalSize = pageControl.OriginalSize;
				if (!(originalSize == Size.Empty) && (originalSize.Width != 0 || originalSize.Height != 0))
				{
					int num = this.zoomLevel;
					if (this.zoomLevel == 1 || this.zoomLevel == 2)
					{
						if (this.zoomLevel == 1)
						{
							float num2 = (float)size.Height / (float)originalSize.Height;
							float num3 = (float)size.Width / (float)originalSize.Width;
							bool flag = num3 >= num2;
							float num4 = (num3 >= num2) ? num3 : num2;
							num = (int)(num4 * 100f);
							if (flag)
							{
								if (size.Height < originalSize.Height * num / 100)
								{
									size.Width -= SystemInformation.VerticalScrollBarWidth;
									num = (int)((float)size.Width / (float)originalSize.Width * 100f);
								}
							}
							else if (size.Width < originalSize.Width * num / 100)
							{
								size.Height -= SystemInformation.HorizontalScrollBarHeight;
								num = (int)((float)size.Height / (float)originalSize.Height * 100f);
							}
						}
						else if (this.zoomLevel == 2)
						{
							float num2 = (float)size.Height / (float)originalSize.Height;
							float num3 = (float)size.Width / (float)originalSize.Width;
							float num4 = (num3 <= num2) ? num3 : num2;
							num = (int)(num4 * 100f);
						}
					}
					if (num >= 5)
					{
						float zoomingScale = (float)num / 100f;
						pageControl.ZoomingScale = zoomingScale;
					}
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000080AC File Offset: 0x000070AC
		private void adjustPageControlOffset()
		{
			Size size = base.Size;
			if (this.showBackgroundEdge)
			{
				size.Width -= 2 * DocumentControl.backGroundEdge;
				size.Height -= 2 * DocumentControl.backGroundEdge;
			}
			PageControl pageControl = this.GetPageControl();
			if (pageControl != null)
			{
				Size originalSize = pageControl.OriginalSize;
				if (!(originalSize == Size.Empty) && (originalSize.Width != 0 || originalSize.Height != 0))
				{
					float zoomingScale = pageControl.ZoomingScale;
					originalSize.Width = (int)((float)originalSize.Width * zoomingScale);
					originalSize.Height = (int)((float)originalSize.Height * zoomingScale);
					Size size2 = new Size(0, 0);
					if (this.showBackgroundEdge)
					{
						size2.Width = DocumentControl.backGroundEdge;
						size2.Height = DocumentControl.backGroundEdge;
					}
					if (size.Width < originalSize.Width)
					{
						size.Height -= SystemInformation.HorizontalScrollBarHeight;
					}
					if (size.Height < originalSize.Height)
					{
						size.Width -= SystemInformation.VerticalScrollBarWidth;
					}
					this.pageControlOffset = new Point(size2.Width, size2.Height);
					Point location = pageControl.Location;
					if (size.Width > originalSize.Width)
					{
						location.X = size2.Width + (size.Width - originalSize.Width) / 2;
						this.pageControlOffset.X = size2.Width + (size.Width - originalSize.Width) / 2;
						location.X += base.AutoScrollPosition.X;
					}
					else
					{
						if (location.X > size2.Width)
						{
							location.X = size2.Width;
						}
						if (this.pageControlOffset.X > size2.Width)
						{
							this.pageControlOffset.X = size2.Width;
						}
					}
					if (size.Height > originalSize.Height)
					{
						location.Y = size2.Height + (size.Height - originalSize.Height) / 2;
						this.pageControlOffset.Y = size2.Height + (size.Height - originalSize.Height) / 2;
						location.Y += base.AutoScrollPosition.Y;
					}
					else
					{
						if (location.Y > size2.Height)
						{
							location.Y = size2.Height;
						}
						if (this.pageControlOffset.Y > size2.Height)
						{
							this.pageControlOffset.Y = size2.Height;
						}
					}
					pageControl.Location = location;
					base.Invalidate();
					base.PerformLayout();
				}
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000083FC File Offset: 0x000073FC
		protected override void OnResize(EventArgs e)
		{
			if (base.Controls.Count > 0)
			{
				this.setPageControlZoomScale();
				this.adjustPageControlOffset();
			}
			base.OnResize(e);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008438 File Offset: 0x00007438
		internal void ScrollView(Rectangle selectedRect)
		{
			if (this.AutoScroll)
			{
				this.GetPageControl();
				if (selectedRect != Rectangle.Empty)
				{
					Rectangle clientRectangle = base.ClientRectangle;
					int x = 0;
					int y = 0;
					int num = 0;
					if (this.showBackgroundEdge)
					{
						num = DocumentControl.backGroundEdge;
					}
					selectedRect.Offset(num, num);
					if (base.VScroll)
					{
						if (selectedRect.Height >= clientRectangle.Height)
						{
							y = selectedRect.Top;
						}
						else if (base.AutoScrollPosition.Y < selectedRect.Top && selectedRect.Bottom > clientRectangle.Bottom + base.AutoScrollPosition.Y)
						{
							y = selectedRect.Bottom - clientRectangle.Bottom;
						}
						else if (selectedRect.Top < clientRectangle.Top + base.AutoScrollPosition.Y)
						{
							y = selectedRect.Top;
						}
						else
						{
							y = base.AutoScrollPosition.Y;
						}
					}
					if (base.HScroll)
					{
						if (selectedRect.Width >= clientRectangle.Width)
						{
							x = selectedRect.Left;
						}
						else if (base.AutoScrollPosition.X < selectedRect.Left && selectedRect.Right > clientRectangle.Right + base.AutoScrollPosition.X)
						{
							x = selectedRect.Right - clientRectangle.Right;
						}
						else if (selectedRect.Left < clientRectangle.Left + base.AutoScrollPosition.X)
						{
							x = selectedRect.Left;
						}
						else
						{
							x = base.AutoScrollPosition.X;
						}
					}
					base.AutoScrollPosition = new Point(x, y);
				}
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008651 File Offset: 0x00007651
		private void FireClick(object sender, EventArgs e)
		{
			this.OnClick(e);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000865C File Offset: 0x0000765C
		private void FireDoubleClick(object sender, EventArgs e)
		{
			this.OnDoubleClick(e);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00008668 File Offset: 0x00007668
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00008680 File Offset: 0x00007680
		internal CrystalReportViewer Viewer
		{
			get
			{
				return this.viewer;
			}
			set
			{
				this.viewer = value;
			}
		}

		// Token: 0x04000048 RID: 72
		private const int horizontalClipMargin = 20;

		// Token: 0x04000049 RID: 73
		private const int verticalClipMargin = 20;

		// Token: 0x0400004A RID: 74
		private static int backGroundEdge = 10;

		// Token: 0x0400004B RID: 75
		private bool showBackgroundEdge = true;

		// Token: 0x0400004C RID: 76
		private ReportDocumentBase rptDoc = null;

		// Token: 0x0400004D RID: 77
		private int zoomLevel = 100;

		// Token: 0x0400004E RID: 78
		private Point pageControlOffset = Point.Empty;

		// Token: 0x0400004F RID: 79
		private CrystalReportViewer viewer = null;
	}
}
