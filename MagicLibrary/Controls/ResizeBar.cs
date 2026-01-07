using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Common;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Controls
{
	// Token: 0x0200001E RID: 30
	[ToolboxItem(false)]
	public class ResizeBar : Control
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00005474 File Offset: 0x00004474
		public ResizeBar(Direction direction, IResizeSource resizeSource)
		{
			this._direction = direction;
			this._resizing = false;
			this._resizeSource = resizeSource;
			this.BackColor = this._resizeSource.ResizeBarColor;
			this.ForeColor = SystemColors.ControlText;
			this.UpdateStyle(this._resizeSource.Style);
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000054CC File Offset: 0x000044CC
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000054E3 File Offset: 0x000044E3
		public VisualStyle Style
		{
			get
			{
				return this._style;
			}
			set
			{
				if (this._style != value)
				{
					this.UpdateStyle(value);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000054F8 File Offset: 0x000044F8
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000550F File Offset: 0x0000450F
		public Direction Direction
		{
			get
			{
				return this._direction;
			}
			set
			{
				if (this._direction != value)
				{
					this._direction = value;
					this.UpdateStyle(this._style);
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005530 File Offset: 0x00004530
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00005568 File Offset: 0x00004568
		public int Length
		{
			get
			{
				int num = this._resizeSource.ResizeBarVector;
				if (num == -1)
				{
					if (this._style == VisualStyle.IDE)
					{
						num = ResizeBar._ideLength;
					}
					else
					{
						num = ResizeBar._plainLength;
					}
				}
				return num;
			}
			set
			{
				if (value != this.Length)
				{
					this.UpdateStyle(this._resizeSource.Style);
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005584 File Offset: 0x00004584
		public virtual void PropogateNameValue(PropogateName name, object value)
		{
			if (name == PropogateName.ResizeBarVector)
			{
				this.Length = (int)value;
			}
			if (name == PropogateName.ResizeBarColor)
			{
				this.BackColor = (Color)value;
				base.Invalidate();
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000055B4 File Offset: 0x000045B4
		protected void UpdateStyle(VisualStyle newStyle)
		{
			this._style = newStyle;
			int length = this.Length;
			if (this._direction == Direction.Vertical)
			{
				base.Height = length;
			}
			else
			{
				base.Width = length;
			}
			base.Invalidate();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000055F0 File Offset: 0x000045F0
		protected bool StartResizeOperation(MouseEventArgs e)
		{
			bool result;
			if (this._resizeSource != null && this._resizeSource.CanResize(this) && this._resizeSource.StartResizeOperation(this, ref this._boundary))
			{
				this._pointStart = base.PointToScreen(new Point(e.X, e.Y));
				this._pointCurrent = this._pointStart;
				this.DrawResizeIndicator(this._pointCurrent);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00005668 File Offset: 0x00004668
		protected void EndResizeOperation(MouseEventArgs e)
		{
			if (this._resizeSource != null)
			{
				this.DrawResizeIndicator(this._pointCurrent);
				Point point = base.PointToScreen(new Point(e.X, e.Y));
				this.ApplyBoundaryToPoint(ref point);
				Point point2 = new Point(point.X - this._pointStart.X, point.Y - this._pointStart.Y);
				if (this._direction == Direction.Horizontal)
				{
					this._resizeSource.EndResizeOperation(this, point2.X);
				}
				else
				{
					this._resizeSource.EndResizeOperation(this, point2.Y);
				}
			}
			this._resizing = false;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005714 File Offset: 0x00004714
		protected void UpdateResizePosition(MouseEventArgs e)
		{
			Point point = base.PointToScreen(new Point(e.X, e.Y));
			this.ApplyBoundaryToPoint(ref point);
			if (point != this._pointCurrent)
			{
				this.DrawResizeIndicator(this._pointCurrent);
				this._pointCurrent = point;
				this.DrawResizeIndicator(this._pointCurrent);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005770 File Offset: 0x00004770
		protected void ApplyBoundaryToPoint(ref Point newCurrent)
		{
			Point point = new Point(newCurrent.X - this._pointStart.X, newCurrent.Y - this._pointStart.Y);
			Rectangle rectangle = base.RectangleToScreen(base.ClientRectangle);
			if (this._direction == Direction.Horizontal)
			{
				rectangle.Offset(point.X, 0);
				if (rectangle.X < this._boundary.X)
				{
					newCurrent.X += this._boundary.X - rectangle.X;
				}
				if (rectangle.Right > this._boundary.Right)
				{
					newCurrent.X -= rectangle.Right - this._boundary.Right;
				}
			}
			else
			{
				rectangle.Offset(0, point.Y);
				if (rectangle.Y < this._boundary.Y)
				{
					newCurrent.Y += this._boundary.Y - rectangle.Y;
				}
				if (rectangle.Bottom > this._boundary.Bottom)
				{
					newCurrent.Y -= rectangle.Bottom - this._boundary.Bottom;
				}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000058B0 File Offset: 0x000048B0
		protected void DrawResizeIndicator(Point screenPosition)
		{
			Point point = new Point(screenPosition.X - this._pointStart.X, screenPosition.Y - this._pointStart.Y);
			Rectangle newRect = base.RectangleToScreen(base.ClientRectangle);
			if (this._direction == Direction.Horizontal)
			{
				newRect.Offset(point.X, 0);
			}
			else
			{
				newRect.Offset(0, point.Y);
			}
			DrawHelper.DrawDragRectangle(newRect, 0);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005927 File Offset: 0x00004927
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this._resizing = this.StartResizeOperation(e);
			base.OnMouseDown(e);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000593D File Offset: 0x0000493D
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this._resizing)
			{
				this.EndResizeOperation(e);
			}
			base.OnMouseUp(e);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005958 File Offset: 0x00004958
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this._resizeSource != null && this._resizeSource.CanResize(this))
			{
				if (this._direction == Direction.Vertical)
				{
					this.Cursor = Cursors.SizeNS;
				}
				else
				{
					this.Cursor = Cursors.SizeWE;
				}
			}
			else
			{
				this.Cursor = Cursors.Arrow;
			}
			if (this._resizing)
			{
				this.UpdateResizePosition(e);
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000059C0 File Offset: 0x000049C0
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this._style == VisualStyle.Plain)
			{
				Size clientSize = base.ClientSize;
				Point[] array = new Point[2];
				Point[] array2 = new Point[2];
				Point[] array3 = new Point[2];
				if (this._direction == Direction.Vertical)
				{
					array2[0].Y = (array2[1].Y = clientSize.Height - 2);
					array3[0].Y = (array3[1].Y = clientSize.Height - 1);
					array[1].X = (array2[1].X = (array3[1].X = clientSize.Width));
				}
				else
				{
					array2[0].X = (array2[1].X = clientSize.Width - 2);
					array3[0].X = (array3[1].X = clientSize.Width - 1);
					array[1].Y = (array2[1].Y = (array3[1].Y = clientSize.Height));
				}
				using (Pen pen = new Pen(ControlPaint.LightLight(this._resizeSource.BackgroundColor)))
				{
					using (Pen pen2 = new Pen(ControlPaint.Dark(this._resizeSource.BackgroundColor)))
					{
						using (Pen pen3 = new Pen(ControlPaint.DarkDark(this._resizeSource.BackgroundColor)))
						{
							e.Graphics.DrawLine(pen, array[0], array[1]);
							e.Graphics.DrawLine(pen2, array2[0], array2[1]);
							e.Graphics.DrawLine(pen3, array3[0], array3[1]);
						}
					}
				}
			}
			base.OnPaint(e);
		}

		// Token: 0x0400002D RID: 45
		protected static int _ideLength = 4;

		// Token: 0x0400002E RID: 46
		protected static int _plainLength = 6;

		// Token: 0x0400002F RID: 47
		protected VisualStyle _style;

		// Token: 0x04000030 RID: 48
		protected Direction _direction;

		// Token: 0x04000031 RID: 49
		protected bool _resizing;

		// Token: 0x04000032 RID: 50
		protected Point _pointStart;

		// Token: 0x04000033 RID: 51
		protected Point _pointCurrent;

		// Token: 0x04000034 RID: 52
		protected Rectangle _boundary;

		// Token: 0x04000035 RID: 53
		protected IResizeSource _resizeSource;
	}
}
