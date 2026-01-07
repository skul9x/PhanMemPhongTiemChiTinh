using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000063 RID: 99
	public class RedockerContent : Redocker
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0001A694 File Offset: 0x00019694
		public RedockerContent(Control callingControl, Content c, Point offset)
		{
			this.InternalConstruct(callingControl, RedockerContent.Source.RawContent, c, null, null, c.DockingManager, offset);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001A6AE File Offset: 0x000196AE
		public RedockerContent(Control callingControl, Content c, WindowContent wc, Point offset)
		{
			this.InternalConstruct(callingControl, RedockerContent.Source.ContentInsideWindow, c, wc, null, c.DockingManager, offset);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001A6C9 File Offset: 0x000196C9
		public RedockerContent(Control callingControl, WindowContent wc, Point offset)
		{
			this.InternalConstruct(callingControl, RedockerContent.Source.WindowContent, null, wc, null, wc.DockingManager, offset);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001A6E3 File Offset: 0x000196E3
		public RedockerContent(FloatingForm ff, Point offset)
		{
			this.InternalConstruct(ff, RedockerContent.Source.FloatingForm, null, null, ff, ff.DockingManager, offset);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001A700 File Offset: 0x00019700
		protected void InternalConstruct(Control callingControl, RedockerContent.Source source, Content c, WindowContent wc, FloatingForm ff, DockingManager dm, Point offset)
		{
			this._callingControl = callingControl;
			this._source = source;
			this._content = c;
			this._windowContent = wc;
			this._dockingManager = dm;
			this._container = this._dockingManager.Container;
			this._floatingForm = ff;
			this._hotZones = null;
			this._currentHotZone = null;
			this._insideRect = default(Rectangle);
			this._outsideRect = default(Rectangle);
			this._offset = offset;
			this.EnterTrackingMode();
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001A77F File Offset: 0x0001977F
		public override void EnterTrackingMode()
		{
			if (!this._tracking)
			{
				base.EnterTrackingMode();
				if (this._dockingManager == null)
				{
					throw new ArgumentNullException("DockingManager");
				}
				this.GenerateHotZones();
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001A7A8 File Offset: 0x000197A8
		public override bool ExitTrackingMode(MouseEventArgs e)
		{
			if (this._tracking)
			{
				base.ExitTrackingMode(e);
				if (this._currentHotZone != null)
				{
					Point screenPos = this._callingControl.PointToScreen(new Point(e.X, e.Y));
					return this._currentHotZone.ApplyChange(screenPos, this);
				}
			}
			return false;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001A800 File Offset: 0x00019800
		public override void QuitTrackingMode(MouseEventArgs e)
		{
			if (this._tracking)
			{
				if (this._callingControl.Handle != IntPtr.Zero && this._currentHotZone != null)
				{
					this._currentHotZone.RemoveIndicator(new Point(0, 0));
				}
				base.QuitTrackingMode(e);
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001A850 File Offset: 0x00019850
		public override void OnMouseMove(MouseEventArgs e)
		{
			if (this._callingControl.Handle != IntPtr.Zero)
			{
				Point point = this._callingControl.PointToScreen(new Point(e.X, e.Y));
				HotZone hotZone = this._hotZones.Contains(point);
				if (hotZone != this._currentHotZone)
				{
					if (this._currentHotZone != null)
					{
						this._currentHotZone.RemoveIndicator(point);
					}
					this._currentHotZone = hotZone;
					if (this._currentHotZone != null)
					{
						this._currentHotZone.DrawIndicator(point);
					}
				}
				else if (this._currentHotZone != null)
				{
					this._currentHotZone.UpdateForMousePosition(point, this);
				}
			}
			base.OnMouseMove(e);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001A8F4 File Offset: 0x000198F4
		public override bool OnMouseUp(MouseEventArgs e)
		{
			if (this._callingControl.Handle != IntPtr.Zero && this._currentHotZone != null)
			{
				this._currentHotZone.RemoveIndicator(this._callingControl.PointToScreen(new Point(e.X, e.Y)));
			}
			return base.OnMouseUp(e);
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001A954 File Offset: 0x00019954
		public RedockerContent.Source DockingSource
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001A96C File Offset: 0x0001996C
		public Content Content
		{
			get
			{
				return this._content;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001A984 File Offset: 0x00019984
		public WindowContent WindowContent
		{
			get
			{
				return this._windowContent;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001A99C File Offset: 0x0001999C
		public DockingManager DockingManager
		{
			get
			{
				return this._dockingManager;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001A9B4 File Offset: 0x000199B4
		public FloatingForm FloatingForm
		{
			get
			{
				return this._floatingForm;
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001A9CC File Offset: 0x000199CC
		protected void GenerateHotZones()
		{
			Rectangle formClient = this._container.RectangleToScreen(this._container.ClientRectangle);
			this._hotZones = new HotZoneCollection();
			int outerIndex = this.FindOuterIndex();
			ArrayList topList = new ArrayList();
			ArrayList leftList = new ArrayList();
			ArrayList rightList = new ArrayList();
			ArrayList bottomList = new ArrayList();
			ArrayList fillList = new ArrayList();
			this.PreProcessControlsCollection(topList, leftList, rightList, bottomList, fillList, outerIndex);
			int vector;
			int vector2;
			this.VectorDependsOnSourceAndState(out vector, out vector2);
			this.GenerateHotZonesForTop(topList, formClient, vector2, outerIndex);
			this.GenerateHotZonesForLeft(leftList, formClient, vector, outerIndex);
			this.GenerateHotZonesForRight(rightList, formClient, vector, outerIndex);
			this.GenerateHotZonesForBottom(bottomList, formClient, vector2, outerIndex);
			this.GenerateHotZonesForFill(fillList, outerIndex);
			this.GenerateHotZonesForFloating(this.SizeDependsOnSource());
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001AA80 File Offset: 0x00019A80
		protected void PreProcessControlsCollection(ArrayList topList, ArrayList leftList, ArrayList rightList, ArrayList bottomList, ArrayList fillList, int outerIndex)
		{
			this._insideRect = this._container.ClientRectangle;
			this._outsideRect = this._insideRect;
			foreach (object obj in this._container.Controls)
			{
				Control control = (Control)obj;
				bool flag = control is AutoHidePanel;
				int num = this._container.Controls.IndexOf(control);
				bool flag2 = num >= outerIndex;
				if (control.Visible)
				{
					if (control.Dock == DockStyle.Top)
					{
						topList.Insert(0, control);
						if (this._insideRect.Y < control.Bottom)
						{
							this._insideRect.Height = this._insideRect.Height - (control.Bottom - this._insideRect.Y);
							this._insideRect.Y = control.Bottom;
						}
						if ((flag2 || flag) && this._outsideRect.Y < control.Bottom)
						{
							this._outsideRect.Height = this._outsideRect.Height - (control.Bottom - this._outsideRect.Y);
							this._outsideRect.Y = control.Bottom;
						}
					}
					if (control.Dock == DockStyle.Left)
					{
						leftList.Insert(0, control);
						if (this._insideRect.X < control.Right)
						{
							this._insideRect.Width = this._insideRect.Width - (control.Right - this._insideRect.X);
							this._insideRect.X = control.Right;
						}
						if ((flag2 || flag) && this._outsideRect.X < control.Right)
						{
							this._outsideRect.Width = this._outsideRect.Width - (control.Right - this._outsideRect.X);
							this._outsideRect.X = control.Right;
						}
					}
					if (control.Dock == DockStyle.Bottom)
					{
						bottomList.Insert(0, control);
						if (this._insideRect.Bottom > control.Top)
						{
							this._insideRect.Height = this._insideRect.Height - (this._insideRect.Bottom - control.Top);
						}
						if ((flag2 || flag) && this._outsideRect.Bottom > control.Top)
						{
							this._outsideRect.Height = this._outsideRect.Height - (this._outsideRect.Bottom - control.Top);
						}
					}
					if (control.Dock == DockStyle.Right)
					{
						rightList.Insert(0, control);
						if (this._insideRect.Right > control.Left)
						{
							this._insideRect.Width = this._insideRect.Width - (this._insideRect.Right - control.Left);
						}
						if ((flag2 || flag) && this._outsideRect.Right > control.Left)
						{
							this._outsideRect.Width = this._outsideRect.Width - (this._outsideRect.Right - control.Left);
						}
					}
					if (control.Dock == DockStyle.Fill)
					{
						fillList.Insert(0, control);
					}
				}
			}
			this._insideRect = this._container.RectangleToScreen(this._insideRect);
			this._outsideRect = this._container.RectangleToScreen(this._outsideRect);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001ADDC File Offset: 0x00019DDC
		protected int FindOuterIndex()
		{
			int result = this._container.Controls.Count;
			Control outerControl = this._dockingManager.OuterControl;
			if (outerControl != null)
			{
				result = this._container.Controls.IndexOf(outerControl);
			}
			return result;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001AE20 File Offset: 0x00019E20
		protected void GenerateHotZonesForLeft(ArrayList leftList, Rectangle formClient, int vector, int outerIndex)
		{
			foreach (object obj in leftList)
			{
				Control control = (Control)obj;
				bool flag = control is AutoHidePanel;
				int num = this._container.Controls.IndexOf(control);
				if (!flag && num < outerIndex)
				{
					Rectangle hotArea = control.RectangleToScreen(control.ClientRectangle);
					hotArea.Width = RedockerContent._hotVectorBeforeControl;
					Rectangle newSize = new Rectangle(hotArea.X, hotArea.Y, vector, hotArea.Height);
					hotArea.X += RedockerContent._hotVectorFromEdge;
					this._hotZones.Add(new HotZoneReposition(hotArea, newSize, State.DockLeft, num));
					IHotZoneSource hotZoneSource = control as IHotZoneSource;
					if (hotZoneSource != null)
					{
						hotZoneSource.AddHotZones(this, this._hotZones);
					}
				}
			}
			Rectangle outsideRect = this._outsideRect;
			outsideRect.Width = RedockerContent._hotVectorFromEdge;
			Rectangle newSize2 = new Rectangle(outsideRect.X, outsideRect.Y, vector, outsideRect.Height);
			this._hotZones.Add(new HotZoneReposition(outsideRect, newSize2, State.DockLeft, false));
			if (!this._dockingManager.InsideFill)
			{
				Rectangle hotArea2 = new Rectangle(this._insideRect.X, this._insideRect.Y, RedockerContent._hotVectorBeforeControl, this._insideRect.Height);
				Rectangle newSize3 = new Rectangle(hotArea2.X, hotArea2.Y, vector, hotArea2.Height);
				this._hotZones.Add(new HotZoneReposition(hotArea2, newSize3, State.DockLeft, true));
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001AFDC File Offset: 0x00019FDC
		protected void GenerateHotZonesForRight(ArrayList rightList, Rectangle formClient, int vector, int outerIndex)
		{
			foreach (object obj in rightList)
			{
				Control control = (Control)obj;
				bool flag = control is AutoHidePanel;
				int num = this._container.Controls.IndexOf(control);
				if (!flag && num < outerIndex)
				{
					Rectangle hotArea = control.RectangleToScreen(control.ClientRectangle);
					hotArea.X = hotArea.Right - RedockerContent._hotVectorBeforeControl;
					hotArea.Width = RedockerContent._hotVectorBeforeControl;
					Rectangle newSize = new Rectangle(hotArea.Right - vector, hotArea.Y, vector, hotArea.Height);
					hotArea.X -= RedockerContent._hotVectorFromEdge;
					this._hotZones.Add(new HotZoneReposition(hotArea, newSize, State.DockRight, num));
					IHotZoneSource hotZoneSource = control as IHotZoneSource;
					if (hotZoneSource != null)
					{
						hotZoneSource.AddHotZones(this, this._hotZones);
					}
				}
			}
			Rectangle outsideRect = this._outsideRect;
			outsideRect.X = outsideRect.Right - RedockerContent._hotVectorFromEdge;
			outsideRect.Width = RedockerContent._hotVectorFromEdge;
			Rectangle newSize2 = new Rectangle(outsideRect.Right - vector, outsideRect.Y, vector, outsideRect.Height);
			this._hotZones.Add(new HotZoneReposition(outsideRect, newSize2, State.DockRight, false));
			if (!this._dockingManager.InsideFill)
			{
				Rectangle hotArea2 = new Rectangle(this._insideRect.Right - RedockerContent._hotVectorBeforeControl, this._insideRect.Y, RedockerContent._hotVectorBeforeControl, this._insideRect.Height);
				Rectangle newSize3 = new Rectangle(hotArea2.Right - vector, hotArea2.Y, vector, hotArea2.Height);
				this._hotZones.Add(new HotZoneReposition(hotArea2, newSize3, State.DockRight, true));
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001B1D0 File Offset: 0x0001A1D0
		protected void GenerateHotZonesForTop(ArrayList topList, Rectangle formClient, int vector, int outerIndex)
		{
			foreach (object obj in topList)
			{
				Control control = (Control)obj;
				bool flag = control is AutoHidePanel;
				int num = this._container.Controls.IndexOf(control);
				if (!flag && num < outerIndex)
				{
					Rectangle hotArea = control.RectangleToScreen(control.ClientRectangle);
					hotArea.Height = RedockerContent._hotVectorBeforeControl;
					Rectangle newSize = new Rectangle(hotArea.X, hotArea.Y, hotArea.Width, vector);
					hotArea.Y += RedockerContent._hotVectorFromEdge;
					this._hotZones.Add(new HotZoneReposition(hotArea, newSize, State.DockTop, num));
					IHotZoneSource hotZoneSource = control as IHotZoneSource;
					if (hotZoneSource != null)
					{
						hotZoneSource.AddHotZones(this, this._hotZones);
					}
				}
			}
			Rectangle outsideRect = this._outsideRect;
			outsideRect.Height = RedockerContent._hotVectorFromEdge;
			Rectangle newSize2 = new Rectangle(outsideRect.X, outsideRect.Y, outsideRect.Width, vector);
			this._hotZones.Add(new HotZoneReposition(outsideRect, newSize2, State.DockTop, false));
			if (!this._dockingManager.InsideFill)
			{
				Rectangle hotArea2 = new Rectangle(this._insideRect.X, this._insideRect.Y, this._insideRect.Width, RedockerContent._hotVectorBeforeControl);
				Rectangle newSize3 = new Rectangle(hotArea2.X, hotArea2.Y, hotArea2.Width, vector);
				this._hotZones.Add(new HotZoneReposition(hotArea2, newSize3, State.DockTop, true));
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001B38C File Offset: 0x0001A38C
		protected void GenerateHotZonesForBottom(ArrayList bottomList, Rectangle formClient, int vector, int outerIndex)
		{
			foreach (object obj in bottomList)
			{
				Control control = (Control)obj;
				bool flag = control is AutoHidePanel;
				int num = this._container.Controls.IndexOf(control);
				if (!flag && num < outerIndex)
				{
					Rectangle hotArea = control.RectangleToScreen(control.ClientRectangle);
					hotArea.Y = hotArea.Bottom - RedockerContent._hotVectorBeforeControl;
					hotArea.Height = RedockerContent._hotVectorBeforeControl;
					Rectangle newSize = new Rectangle(hotArea.X, hotArea.Bottom - vector, hotArea.Width, vector);
					hotArea.Y -= RedockerContent._hotVectorFromEdge;
					this._hotZones.Add(new HotZoneReposition(hotArea, newSize, State.DockBottom, num));
					IHotZoneSource hotZoneSource = control as IHotZoneSource;
					if (hotZoneSource != null)
					{
						hotZoneSource.AddHotZones(this, this._hotZones);
					}
				}
			}
			Rectangle outsideRect = this._outsideRect;
			outsideRect.Y = outsideRect.Bottom - RedockerContent._hotVectorFromEdge;
			outsideRect.Height = RedockerContent._hotVectorFromEdge;
			Rectangle newSize2 = new Rectangle(outsideRect.X, outsideRect.Bottom - vector, outsideRect.Width, vector);
			this._hotZones.Add(new HotZoneReposition(outsideRect, newSize2, State.DockBottom, false));
			if (!this._dockingManager.InsideFill)
			{
				Rectangle hotArea2 = new Rectangle(this._insideRect.X, this._insideRect.Bottom - RedockerContent._hotVectorBeforeControl, this._insideRect.Width, RedockerContent._hotVectorBeforeControl);
				Rectangle newSize3 = new Rectangle(hotArea2.X, hotArea2.Bottom - vector, hotArea2.Width, vector);
				this._hotZones.Add(new HotZoneReposition(hotArea2, newSize3, State.DockBottom, true));
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001B580 File Offset: 0x0001A580
		protected void GenerateHotZonesForFill(ArrayList fillList, int outerIndex)
		{
			foreach (object obj in fillList)
			{
				Control control = (Control)obj;
				bool flag = control is AutoHidePanel;
				int num = this._container.Controls.IndexOf(control);
				if (num < outerIndex)
				{
					IHotZoneSource hotZoneSource = control as IHotZoneSource;
					if (hotZoneSource != null)
					{
						hotZoneSource.AddHotZones(this, this._hotZones);
					}
				}
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001B618 File Offset: 0x0001A618
		protected void GenerateHotZonesForFloating(Size sourceSize)
		{
			ContainerControl container = this._dockingManager.Container;
			if (container != null)
			{
				Form form = container.FindForm();
				if (form != null)
				{
					foreach (Form form2 in form.OwnedForms)
					{
						if (form2 != this._floatingForm)
						{
							IHotZoneSource hotZoneSource = form2 as IHotZoneSource;
							if (hotZoneSource != null)
							{
								hotZoneSource.AddHotZones(this, this._hotZones);
							}
						}
					}
				}
			}
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			Rectangle newSize = new Rectangle(0, 0, sourceSize.Width, sourceSize.Height);
			this._hotZones.Add(new HotZoneFloating(virtualScreen, newSize, this._offset, this));
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001B6BC File Offset: 0x0001A6BC
		protected void VectorDependsOnSourceAndState(out int vectorH, out int vectorV)
		{
			Size size = this.SizeDependsOnSource();
			switch (this._source)
			{
			case RedockerContent.Source.ContentInsideWindow:
			case RedockerContent.Source.WindowContent:
				switch (this._windowContent.State)
				{
				case State.DockTop:
				case State.DockBottom:
					vectorH = size.Height;
					vectorV = vectorH;
					return;
				case State.DockLeft:
				case State.DockRight:
					vectorH = size.Width;
					vectorV = vectorH;
					return;
				}
				break;
			case RedockerContent.Source.FloatingForm:
				if (size.Width > size.Height)
				{
					size.Width = size.Height;
				}
				if (size.Height > size.Width)
				{
					size.Height = size.Width;
				}
				if (size.Width > this._container.Width / 2)
				{
					size.Width = this._container.Width / 2;
				}
				if (size.Height > this._container.Height / 2)
				{
					size.Height = this._container.Height / 2;
				}
				break;
			}
			vectorV = size.Height;
			vectorH = size.Width;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001B7DC File Offset: 0x0001A7DC
		protected Size SizeDependsOnSource()
		{
			switch (this._source)
			{
			case RedockerContent.Source.WindowContent:
				return this._windowContent.Size;
			case RedockerContent.Source.FloatingForm:
				return this._floatingForm.Size;
			}
			return this._content.DisplaySize;
		}

		// Token: 0x0400021D RID: 541
		protected static int _hotVectorFromEdge = 2;

		// Token: 0x0400021E RID: 542
		protected static int _hotVectorBeforeControl = 5;

		// Token: 0x0400021F RID: 543
		protected ContainerControl _container;

		// Token: 0x04000220 RID: 544
		protected RedockerContent.Source _source;

		// Token: 0x04000221 RID: 545
		protected Content _content;

		// Token: 0x04000222 RID: 546
		protected HotZone _currentHotZone;

		// Token: 0x04000223 RID: 547
		protected Control _callingControl;

		// Token: 0x04000224 RID: 548
		protected FloatingForm _floatingForm;

		// Token: 0x04000225 RID: 549
		protected HotZoneCollection _hotZones;

		// Token: 0x04000226 RID: 550
		protected WindowContent _windowContent;

		// Token: 0x04000227 RID: 551
		protected DockingManager _dockingManager;

		// Token: 0x04000228 RID: 552
		protected Rectangle _insideRect;

		// Token: 0x04000229 RID: 553
		protected Rectangle _outsideRect;

		// Token: 0x0400022A RID: 554
		protected Point _offset;

		// Token: 0x02000064 RID: 100
		public enum Source
		{
			// Token: 0x0400022C RID: 556
			RawContent,
			// Token: 0x0400022D RID: 557
			ContentInsideWindow,
			// Token: 0x0400022E RID: 558
			WindowContent,
			// Token: 0x0400022F RID: 559
			FloatingForm
		}
	}
}
