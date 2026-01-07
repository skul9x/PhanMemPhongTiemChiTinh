using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;
using Microsoft.Win32;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200006E RID: 110
	[ToolboxItem(false)]
	public class TabStub : UserControl
	{
		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060005D4 RID: 1492 RVA: 0x0001C939 File Offset: 0x0001B939
		// (remove) Token: 0x060005D5 RID: 1493 RVA: 0x0001C952 File Offset: 0x0001B952
		public event TabStub.TabStubIndexHandler PageClicked;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060005D6 RID: 1494 RVA: 0x0001C96B File Offset: 0x0001B96B
		// (remove) Token: 0x060005D7 RID: 1495 RVA: 0x0001C984 File Offset: 0x0001B984
		public event TabStub.TabStubIndexHandler PageOver;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060005D8 RID: 1496 RVA: 0x0001C99D File Offset: 0x0001B99D
		// (remove) Token: 0x060005D9 RID: 1497 RVA: 0x0001C9B6 File Offset: 0x0001B9B6
		public event TabStub.TabStubHandler PagesLeave;

		// Token: 0x060005DA RID: 1498 RVA: 0x0001C9D0 File Offset: 0x0001B9D0
		public TabStub(VisualStyle style)
		{
			this._wct = null;
			this._style = style;
			this._hoverOver = -1;
			this._hoverItem = -1;
			this._selectedIndex = -1;
			this._defaultFont = true;
			this._defaultColor = true;
			this._edge = Edge.None;
			this._drawTabs = new ArrayList();
			this._tabPages = new TabPageCollection();
			base.Font = SystemInformation.MenuFont;
			this._tabPages.Cleared += this.OnClearedPages;
			this._tabPages.Inserted += this.OnInsertedPage;
			this._tabPages.Removing += this.OnRemovingPage;
			this._tabPages.Removed += this.OnRemovedPage;
			SystemEvents.UserPreferenceChanged += this.OnPreferenceChanged;
			this.DefineBackColor(SystemColors.Control);
			this._hoverTimer = new Timer();
			this._hoverTimer.Interval = TabStub._hoverInterval;
			this._hoverTimer.Tick += this.OnTimerExpire;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001CAE6 File Offset: 0x0001BAE6
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				SystemEvents.UserPreferenceChanged -= this.OnPreferenceChanged;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001CB04 File Offset: 0x0001BB04
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0001CB1B File Offset: 0x0001BB1B
		public TabPageCollection TabPages
		{
			get
			{
				return this._tabPages;
			}
			set
			{
				this._tabPages.Clear();
				this._tabPages = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001CB30 File Offset: 0x0001BB30
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0001CB47 File Offset: 0x0001BB47
		public Edge Edging
		{
			get
			{
				return this._edge;
			}
			set
			{
				if (value != this._edge)
				{
					this._edge = value;
					this.ResizeControl();
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0001CB6C File Offset: 0x0001BB6C
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0001CB83 File Offset: 0x0001BB83
		public int SelectedIndex
		{
			get
			{
				return this._selectedIndex;
			}
			set
			{
				if (value != this._selectedIndex)
				{
					this._selectedIndex = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001CBA4 File Offset: 0x0001BBA4
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0001CBBB File Offset: 0x0001BBBB
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				if (value != null && value != base.Font)
				{
					this._defaultFont = (value == SystemInformation.MenuFont);
					base.Font = value;
					this.ResizeControl();
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001CBF0 File Offset: 0x0001BBF0
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x0001CC07 File Offset: 0x0001BC07
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				if (this.BackColor != value)
				{
					this._defaultColor = (value == SystemColors.Control);
					this.DefineBackColor(value);
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001CC38 File Offset: 0x0001BC38
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0001CC4F File Offset: 0x0001BC4F
		public WindowContentTabbed WindowContentTabbed
		{
			get
			{
				return this._wct;
			}
			set
			{
				this._wct = value;
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001CC58 File Offset: 0x0001BC58
		public virtual void OnPageClicked(int pageIndex)
		{
			if (this.PageClicked != null)
			{
				this.PageClicked(this, pageIndex);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001CC6F File Offset: 0x0001BC6F
		public virtual void OnPageOver(int pageIndex)
		{
			if (this.PageOver != null)
			{
				this.PageOver(this, pageIndex);
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001CC86 File Offset: 0x0001BC86
		public virtual void OnPagesLeave()
		{
			if (this.PagesLeave != null)
			{
				this.PagesLeave(this);
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001CC9C File Offset: 0x0001BC9C
		public void PropogateNameValue(PropogateName name, object value)
		{
			if (name != PropogateName.BackColor)
			{
				if (name != PropogateName.InactiveTextColor)
				{
					if (name == PropogateName.CaptionFont)
					{
						this.Font = (Font)value;
					}
				}
				else
				{
					this.ForeColor = (Color)value;
					base.Invalidate();
				}
			}
			else
			{
				this.BackColor = (Color)value;
				base.Invalidate();
			}
			this._wct.PropogateNameValue(name, value);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001CD06 File Offset: 0x0001BD06
		protected void DefineBackColor(Color backColor)
		{
			base.BackColor = backColor;
			this._backIDE = ColorHelper.TabBackgroundFromBaseColor(backColor);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001CD1B File Offset: 0x0001BD1B
		protected void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (this._defaultFont)
			{
				base.Font = SystemInformation.MenuFont;
				this.ResizeControl();
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001CD42 File Offset: 0x0001BD42
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			if (this._defaultColor)
			{
				this.BackColor = SystemColors.Control;
				base.Invalidate();
			}
			base.OnSystemColorsChanged(e);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001CD64 File Offset: 0x0001BD64
		protected void OnClearedPages()
		{
			this.CancelHoverItem();
			this._selectedIndex = -1;
			this.ResizeControl();
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001CD85 File Offset: 0x0001BD85
		protected void OnInsertedPage(int index, object value)
		{
			if (this._selectedIndex == -1)
			{
				this._selectedIndex = index;
			}
			this.ResizeControl();
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001CDAC File Offset: 0x0001BDAC
		protected void OnRemovingPage(int index, object value)
		{
			if (this._hoverOver == index || this._hoverItem == index)
			{
				this.CancelHoverItem();
			}
			if (this._tabPages.Count == 1)
			{
				this._selectedIndex = -1;
			}
			else if (index < this._selectedIndex)
			{
				this._selectedIndex--;
			}
			else if (this._selectedIndex == this._tabPages.Count - 1)
			{
				this._selectedIndex--;
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001CE24 File Offset: 0x0001BE24
		protected void OnRemovedPage(int index, object value)
		{
			this.ResizeControl();
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001CE38 File Offset: 0x0001BE38
		protected void CancelHoverItem()
		{
			if (this._hoverOver != -1)
			{
				this._hoverTimer.Stop();
				this._hoverOver = -1;
			}
			if (this._hoverItem != -1)
			{
				this._hoverItem = -1;
				this.OnPagesLeave();
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001CE6C File Offset: 0x0001BE6C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			Point pt = new Point(e.X, e.Y);
			int i = 0;
			int count = this._drawTabs.Count;
			while (i < count)
			{
				TabStub.DrawTab drawTab = this._drawTabs[i] as TabStub.DrawTab;
				if (drawTab.DrawRect.Contains(pt))
				{
					if (this._hoverItem != drawTab.Index && this._hoverOver != drawTab.Index)
					{
						this._hoverTimer.Start();
						this._hoverOver = drawTab.Index;
					}
					break;
				}
				i++;
			}
			if (i == count && (this._hoverOver != -1 || this._hoverItem != -1))
			{
				this.CancelHoverItem();
			}
			base.OnMouseMove(e);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001CF20 File Offset: 0x0001BF20
		protected override void OnMouseLeave(EventArgs e)
		{
			this.CancelHoverItem();
			base.OnMouseLeave(e);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001CF30 File Offset: 0x0001BF30
		protected void OnTimerExpire(object sender, EventArgs e)
		{
			this._hoverTimer.Stop();
			if (this._hoverItem != this._hoverOver)
			{
				this._hoverItem = this._hoverOver;
				this._hoverOver = -1;
				if (this._selectedIndex != this._hoverItem)
				{
					this._selectedIndex = this._hoverItem;
					this.Recalculate();
					base.Invalidate();
				}
				this.OnPageOver(this._selectedIndex);
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001CF9C File Offset: 0x0001BF9C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Point pt = new Point(e.X, e.Y);
				int count = this._drawTabs.Count;
				for (int i = 0; i < count; i++)
				{
					TabStub.DrawTab drawTab = this._drawTabs[i] as TabStub.DrawTab;
					if (drawTab.DrawRect.Contains(pt))
					{
						this._hoverTimer.Stop();
						this._hoverItem = this._selectedIndex;
						this._hoverOver = this._hoverItem;
						if (this._selectedIndex != drawTab.Index)
						{
							this._selectedIndex = drawTab.Index;
							this.Recalculate();
							base.Invalidate();
						}
						this.OnPageClicked(this._selectedIndex);
						break;
					}
				}
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001D064 File Offset: 0x0001C064
		public static int TabStubVector(Font font)
		{
			int num = TabStub._imageVector + TabStub._imageGaps;
			int num2 = font.Height + TabStub._imageGaps;
			if (num < num2)
			{
				num = num2;
			}
			return num + TabStub._sideGap;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001D09C File Offset: 0x0001C09C
		protected void ResizeControl()
		{
			int num = 0;
			using (Graphics graphics = base.CreateGraphics())
			{
				foreach (object obj in this._tabPages)
				{
					Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj;
					SizeF sizeF = graphics.MeasureString(tabPage.Title, this.Font);
					if ((int)sizeF.Width > num)
					{
						num = (int)sizeF.Width;
					}
				}
			}
			int num2 = this._tabPages.Count * (TabStub._imageVector + TabStub._imageGaps) + num + TabStub._imageGap;
			int num3 = TabStub.TabStubVector(this.Font);
			switch (this._edge)
			{
			case Edge.Left:
			case Edge.Right:
				base.Size = new Size(num3, num2 + TabStub._beginGap + TabStub._endGap);
				return;
			}
			base.Size = new Size(num2 + TabStub._beginGap + TabStub._endGap, num3);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001D1E4 File Offset: 0x0001C1E4
		protected void Recalculate()
		{
			this._drawTabs = new ArrayList();
			int num = TabStub._imageVector + TabStub._imageGaps;
			int num2 = TabStub._beginGap;
			int num3;
			switch (this._edge)
			{
			case Edge.Left:
			case Edge.Right:
				num3 = base.Height - TabStub._endGap;
				goto IL_60;
			}
			num3 = base.Width - TabStub._endGap;
			IL_60:
			int count = this._tabPages.Count;
			int num4 = 0;
			while (num4 < count && num4 != this._selectedIndex)
			{
				Rectangle drawRect;
				switch (this._edge)
				{
				case Edge.Top:
				case Edge.None:
					goto IL_EB;
				case Edge.Left:
					drawRect = new Rectangle(0, num2, base.Width - TabStub._sideGap - 1, num);
					break;
				case Edge.Bottom:
					drawRect = new Rectangle(num2, TabStub._sideGap, num, base.Height - TabStub._sideGap);
					break;
				case Edge.Right:
					drawRect = new Rectangle(TabStub._sideGap, num2, base.Width - TabStub._sideGap, num);
					break;
				default:
					goto IL_EB;
				}
				IL_105:
				num2 += num;
				this._drawTabs.Add(new TabStub.DrawTab(this._tabPages[num4], drawRect, num4));
				num4++;
				continue;
				IL_EB:
				drawRect = new Rectangle(num2, 0, num, base.Height - TabStub._sideGap - 1);
				goto IL_105;
			}
			int num5 = count - 1;
			while (num5 >= 0 && num5 != this._selectedIndex)
			{
				Rectangle drawRect2;
				switch (this._edge)
				{
				case Edge.Top:
				case Edge.None:
					goto IL_1CA;
				case Edge.Left:
					drawRect2 = new Rectangle(0, num3 - num, base.Width - TabStub._sideGap - 1, num);
					break;
				case Edge.Bottom:
					drawRect2 = new Rectangle(num3 - num, TabStub._sideGap, num, base.Height - TabStub._sideGap);
					break;
				case Edge.Right:
					drawRect2 = new Rectangle(TabStub._sideGap, num3 - num, base.Width - TabStub._sideGap, num);
					break;
				default:
					goto IL_1CA;
				}
				IL_1E6:
				num3 -= num;
				this._drawTabs.Add(new TabStub.DrawTab(this._tabPages[num5], drawRect2, num5));
				num5--;
				continue;
				IL_1CA:
				drawRect2 = new Rectangle(num3 - num, 0, num, base.Height - TabStub._sideGap - 1);
				goto IL_1E6;
			}
			if (this._selectedIndex != -1)
			{
				Rectangle drawRect3;
				switch (this._edge)
				{
				case Edge.Left:
					drawRect3 = new Rectangle(0, num2, base.Width - TabStub._sideGap - 1, num3 - num2);
					goto IL_2C9;
				case Edge.Bottom:
					drawRect3 = new Rectangle(num2, TabStub._sideGap, num3 - num2, base.Height - TabStub._sideGap);
					goto IL_2C9;
				case Edge.Right:
					drawRect3 = new Rectangle(TabStub._sideGap, num2, base.Width - TabStub._sideGap, num3 - num2);
					goto IL_2C9;
				}
				drawRect3 = new Rectangle(num2, 0, num3 - num2, base.Height - TabStub._sideGap - 1);
				IL_2C9:
				this._drawTabs.Add(new TabStub.DrawTab(this._tabPages[this._selectedIndex], drawRect3, this._selectedIndex));
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001D4E4 File Offset: 0x0001C4E4
		protected void AdjustRectForEdge(ref Rectangle rect)
		{
			switch (this._edge)
			{
			case Edge.Left:
				rect.X--;
				rect.Width++;
				return;
			case Edge.Bottom:
				rect.Height++;
				return;
			case Edge.Right:
				rect.Width++;
				return;
			}
			rect.Y--;
			rect.Height++;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001D570 File Offset: 0x0001C570
		protected void DrawOutline(Graphics g, bool pre)
		{
			Rectangle rect = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
			switch (this._edge)
			{
			case Edge.Left:
				rect.Y += TabStub._beginGap;
				rect.Height -= TabStub._beginGap + TabStub._endGap - 1;
				rect.Width -= TabStub._sideGap;
				goto IL_179;
			case Edge.Bottom:
				rect.Y += TabStub._sideGap;
				rect.Height -= TabStub._sideGap;
				rect.X += TabStub._beginGap;
				rect.Width -= TabStub._beginGap + TabStub._endGap - 1;
				goto IL_179;
			case Edge.Right:
				rect.Y += TabStub._beginGap;
				rect.Height -= TabStub._beginGap + TabStub._endGap - 1;
				rect.X += TabStub._sideGap;
				rect.Width -= TabStub._sideGap;
				goto IL_179;
			}
			rect.Height -= TabStub._sideGap;
			rect.X += TabStub._beginGap;
			rect.Width -= TabStub._beginGap + TabStub._endGap - 1;
			IL_179:
			this.AdjustRectForEdge(ref rect);
			if (pre)
			{
				if (this._style == VisualStyle.IDE)
				{
					using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
					{
						g.FillRectangle(solidBrush, rect);
					}
				}
			}
			else if (this._style == VisualStyle.Plain)
			{
				using (Pen pen = new Pen(ControlPaint.LightLight(this.BackColor)))
				{
					using (Pen pen2 = new Pen(ControlPaint.Dark(this.BackColor)))
					{
						g.DrawLine(pen, rect.Left, rect.Top, rect.Right, rect.Top);
						g.DrawLine(pen, rect.Left, rect.Top, rect.Left, rect.Bottom);
						g.DrawLine(pen2, rect.Right, rect.Top, rect.Right, rect.Bottom);
						g.DrawLine(pen2, rect.Right, rect.Bottom, rect.Left, rect.Bottom);
					}
				}
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001D84C File Offset: 0x0001C84C
		protected void DrawOutlineForCell(Graphics g, Pen pen, Rectangle rect)
		{
			if (this._style == VisualStyle.IDE)
			{
				g.DrawRectangle(pen, rect);
			}
			else
			{
				switch (this._edge)
				{
				case Edge.Top:
				case Edge.Bottom:
					g.DrawLine(pen, rect.Right, rect.Top + 1, rect.Right, rect.Bottom);
					break;
				case Edge.Left:
				case Edge.Right:
					g.DrawLine(pen, rect.Left + 1, rect.Bottom, rect.Right, rect.Bottom);
					break;
				}
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001D8D8 File Offset: 0x0001C8D8
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001D8DC File Offset: 0x0001C8DC
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this._style == VisualStyle.IDE)
			{
				using (SolidBrush solidBrush = new SolidBrush(this._backIDE))
				{
					e.Graphics.FillRectangle(solidBrush, base.ClientRectangle);
				}
			}
			else
			{
				using (SolidBrush solidBrush2 = new SolidBrush(this.BackColor))
				{
					e.Graphics.FillRectangle(solidBrush2, base.ClientRectangle);
				}
			}
			this.DrawOutline(e.Graphics, true);
			using (Pen pen = new Pen(ControlPaint.LightLight(this.ForeColor)))
			{
				foreach (object obj in this._drawTabs)
				{
					TabStub.DrawTab drawTab = (TabStub.DrawTab)obj;
					Rectangle drawRect = drawTab.DrawRect;
					this.AdjustRectForEdge(ref drawRect);
					this.DrawOutlineForCell(e.Graphics, pen, drawRect);
					Crownwood.Magic.Controls.TabPage tabPage = drawTab.TabPage;
					int num;
					int num2;
					switch (this._edge)
					{
					case Edge.Top:
					case Edge.Bottom:
					case Edge.None:
						goto IL_111;
					case Edge.Left:
					case Edge.Right:
						num = drawRect.Left + (drawRect.Width - TabStub._imageVector) / 2;
						num2 = drawRect.Top + TabStub._imageGap;
						break;
					default:
						goto IL_111;
					}
					IL_13B:
					if (tabPage.ImageIndex != -1 && tabPage.ImageList != null)
					{
						e.Graphics.DrawImage(tabPage.ImageList.Images[tabPage.ImageIndex], new Rectangle(num, num2, TabStub._imageVector, TabStub._imageVector));
					}
					if (this._selectedIndex != -1 && tabPage == this._tabPages[this._selectedIndex])
					{
						StringFormat stringFormat = new StringFormat();
						stringFormat.FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Center;
						Rectangle r;
						switch (this._edge)
						{
						case Edge.Top:
						case Edge.Bottom:
						case Edge.None:
							goto IL_239;
						case Edge.Left:
						case Edge.Right:
							r = new Rectangle(drawRect.Left, num2 + TabStub._imageVector + TabStub._imageGap, drawRect.Width, drawRect.Height - TabStub._imageVector - TabStub._imageGap * 2);
							stringFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
							break;
						default:
							goto IL_239;
						}
						IL_273:
						Color color = this.ForeColor;
						if (this._style == VisualStyle.IDE)
						{
							color = ControlPaint.Light(color);
						}
						using (SolidBrush solidBrush3 = new SolidBrush(color))
						{
							e.Graphics.DrawString(tabPage.Title, this.Font, solidBrush3, r, stringFormat);
						}
						continue;
						IL_239:
						r = new Rectangle(num + TabStub._imageVector + TabStub._imageGap, drawRect.Top, drawRect.Width - TabStub._imageVector - TabStub._imageGap * 2, drawRect.Height);
						goto IL_273;
					}
					continue;
					IL_111:
					num = drawRect.Left + TabStub._imageGap;
					num2 = drawRect.Top + (drawRect.Height - TabStub._imageVector) / 2;
					goto IL_13B;
				}
			}
			this.DrawOutline(e.Graphics, false);
			base.OnPaint(e);
		}

		// Token: 0x0400024A RID: 586
		protected static int _imageGap = 3;

		// Token: 0x0400024B RID: 587
		protected static int _imageGaps = 6;

		// Token: 0x0400024C RID: 588
		protected static int _imageVector = 16;

		// Token: 0x0400024D RID: 589
		protected static int _beginGap = 2;

		// Token: 0x0400024E RID: 590
		protected static int _endGap = 8;

		// Token: 0x0400024F RID: 591
		protected static int _sideGap = 2;

		// Token: 0x04000250 RID: 592
		protected static int _hoverInterval = 500;

		// Token: 0x04000251 RID: 593
		protected Edge _edge;

		// Token: 0x04000252 RID: 594
		protected int _hoverOver;

		// Token: 0x04000253 RID: 595
		protected int _hoverItem;

		// Token: 0x04000254 RID: 596
		protected int _selectedIndex;

		// Token: 0x04000255 RID: 597
		protected bool _defaultFont;

		// Token: 0x04000256 RID: 598
		protected bool _defaultColor;

		// Token: 0x04000257 RID: 599
		protected Color _backIDE;

		// Token: 0x04000258 RID: 600
		protected Timer _hoverTimer;

		// Token: 0x04000259 RID: 601
		protected TabPageCollection _tabPages;

		// Token: 0x0400025A RID: 602
		protected WindowContentTabbed _wct;

		// Token: 0x0400025B RID: 603
		protected ArrayList _drawTabs;

		// Token: 0x0400025C RID: 604
		protected VisualStyle _style;

		// Token: 0x0200006F RID: 111
		private class DrawTab
		{
			// Token: 0x06000601 RID: 1537 RVA: 0x0001DCA1 File Offset: 0x0001CCA1
			public DrawTab(Crownwood.Magic.Controls.TabPage tabPage, Rectangle drawRect, int index)
			{
				this._index = index;
				this._tabPage = tabPage;
				this._drawRect = drawRect;
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06000602 RID: 1538 RVA: 0x0001DCC0 File Offset: 0x0001CCC0
			public Crownwood.Magic.Controls.TabPage TabPage
			{
				get
				{
					return this._tabPage;
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000603 RID: 1539 RVA: 0x0001DCD8 File Offset: 0x0001CCD8
			public Rectangle DrawRect
			{
				get
				{
					return this._drawRect;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001DCF0 File Offset: 0x0001CCF0
			public int Index
			{
				get
				{
					return this._index;
				}
			}

			// Token: 0x04000260 RID: 608
			protected int _index;

			// Token: 0x04000261 RID: 609
			protected Rectangle _drawRect;

			// Token: 0x04000262 RID: 610
			protected Crownwood.Magic.Controls.TabPage _tabPage;
		}

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x06000606 RID: 1542
		public delegate void TabStubIndexHandler(TabStub sender, int pageIndex);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x0600060A RID: 1546
		public delegate void TabStubHandler(TabStub sender);
	}
}
