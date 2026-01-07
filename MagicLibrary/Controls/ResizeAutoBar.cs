using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Controls
{
	// Token: 0x0200001F RID: 31
	[ToolboxItem(false)]
	public class ResizeAutoBar : ResizeBar
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00005C46 File Offset: 0x00004C46
		public ResizeAutoBar(Direction direction, IResizeSource resizeSource) : base(direction, resizeSource)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00005C50 File Offset: 0x00004C50
		protected override void OnPaint(PaintEventArgs e)
		{
			Color backColor = this.BackColor;
			switch (this.Dock)
			{
			case DockStyle.Top:
				using (Pen pen = new Pen(ControlPaint.LightLight(backColor)))
				{
					e.Graphics.DrawLine(pen, 0, 1, base.Width, 1);
				}
				break;
			case DockStyle.Bottom:
				using (Pen pen2 = new Pen(ControlPaint.Dark(backColor)))
				{
					using (Pen pen3 = new Pen(ControlPaint.DarkDark(backColor)))
					{
						e.Graphics.DrawLine(pen2, 0, base.Height - 2, base.Width, base.Height - 2);
						e.Graphics.DrawLine(pen3, 0, base.Height - 1, base.Width, base.Height - 1);
					}
				}
				break;
			case DockStyle.Left:
				using (Pen pen4 = new Pen(ControlPaint.LightLight(backColor)))
				{
					e.Graphics.DrawLine(pen4, 1, 0, 1, base.Height);
				}
				break;
			case DockStyle.Right:
				using (Pen pen5 = new Pen(ControlPaint.Dark(backColor)))
				{
					using (Pen pen6 = new Pen(ControlPaint.DarkDark(backColor)))
					{
						e.Graphics.DrawLine(pen5, base.Width - 2, 0, base.Width - 2, base.Height);
						e.Graphics.DrawLine(pen6, base.Width - 1, 0, base.Width - 1, base.Height);
					}
				}
				break;
			}
		}
	}
}
