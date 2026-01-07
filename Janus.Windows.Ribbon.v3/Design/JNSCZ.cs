using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000044 RID: 68
	internal class JNSCZ : Glyph
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00038719 File Offset: 0x00036919
		public JNSCZ(BehaviorService behaviorSvc, JNSAE owner, Rectangle bounds, ArrowDirection arrowDirection) : base(new JNSDA())
		{
			this.a = behaviorSvc;
			this.a = bounds;
			this.a = owner;
			this.a = arrowDirection;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00038744 File Offset: 0x00036944
		public override Rectangle Bounds
		{
			get
			{
				Point point = this.a.ControlToAdornerWindow(this.a.Control);
				return new Rectangle(point.X + this.a.X, point.Y + this.a.Y, this.a.Width, this.a.Height);
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x000387A9 File Offset: 0x000369A9
		public override Cursor GetHitTest(Point p)
		{
			return null;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x000387AC File Offset: 0x000369AC
		public override void Paint(PaintEventArgs pe)
		{
			if (this.a.Width > 0 && this.a.Height > 0)
			{
				Pen pen = new Pen(Color.Red);
				Rectangle bounds = this.Bounds;
				ArrowDirection arrowDirection = this.a;
				switch (arrowDirection)
				{
				case ArrowDirection.Left:
					for (int i = 1; i < 5; i++)
					{
						pe.Graphics.DrawLine(pen, bounds.X + bounds.Width - i, bounds.Y + 3, bounds.X + bounds.Width - i, bounds.Y + 6);
					}
					pe.Graphics.DrawLine(pen, bounds.X + bounds.Width - 5, bounds.Y, bounds.X + bounds.Width - 5, bounds.Y + 9);
					pe.Graphics.DrawLine(pen, bounds.X + bounds.Width - 6, bounds.Y + 1, bounds.X + bounds.Width - 6, bounds.Y + 8);
					pe.Graphics.DrawLine(pen, bounds.X + bounds.Width - 7, bounds.Y + 2, bounds.X + bounds.Width - 7, bounds.Y + 7);
					pe.Graphics.DrawLine(pen, bounds.X + bounds.Width - 8, bounds.Y + 3, bounds.X + bounds.Width - 8, bounds.Y + 6);
					pe.Graphics.DrawLine(pen, bounds.X + bounds.Width - 9, bounds.Y + 4, bounds.X + bounds.Width - 9, bounds.Y + 5);
					break;
				case ArrowDirection.Up:
					for (int i = 1; i < 5; i++)
					{
						pe.Graphics.DrawLine(pen, bounds.X + 3, bounds.Y + bounds.Height - i, bounds.X + 6, bounds.Y + bounds.Height - i);
					}
					pe.Graphics.DrawLine(pen, bounds.X, bounds.Y + bounds.Height - 5, bounds.X + 9, bounds.Y + bounds.Height - 5);
					pe.Graphics.DrawLine(pen, bounds.X + 1, bounds.Y + bounds.Height - 6, bounds.X + 8, bounds.Y + bounds.Height - 6);
					pe.Graphics.DrawLine(pen, bounds.X + 2, bounds.Y + bounds.Height - 7, bounds.X + 7, bounds.Y + bounds.Height - 7);
					pe.Graphics.DrawLine(pen, bounds.X + 3, bounds.Y + bounds.Height - 8, bounds.X + 6, bounds.Y + bounds.Height - 8);
					pe.Graphics.DrawLine(pen, bounds.X + 4, bounds.Y + bounds.Height - 9, bounds.X + 5, bounds.Y + bounds.Height - 9);
					break;
				default:
					switch (arrowDirection)
					{
					case ArrowDirection.Right:
						for (int i = 1; i < 5; i++)
						{
							pe.Graphics.DrawLine(pen, bounds.X + i, bounds.Y + 3, bounds.X + i, bounds.Y + 6);
						}
						pe.Graphics.DrawLine(pen, bounds.X + 4, bounds.Y, bounds.X + 4, bounds.Y + 9);
						pe.Graphics.DrawLine(pen, bounds.X + 5, bounds.Y + 1, bounds.X + 5, bounds.Y + 8);
						pe.Graphics.DrawLine(pen, bounds.X + 6, bounds.Y + 2, bounds.X + 6, bounds.Y + 7);
						pe.Graphics.DrawLine(pen, bounds.X + 7, bounds.Y + 3, bounds.X + 7, bounds.Y + 6);
						pe.Graphics.DrawLine(pen, bounds.X + 8, bounds.Y + 4, bounds.X + 8, bounds.Y + 5);
						break;
					case ArrowDirection.Down:
						for (int i = 0; i < 4; i++)
						{
							pe.Graphics.DrawLine(pen, bounds.X + 3, bounds.Top + i, bounds.X + 6, bounds.Top + i);
						}
						pe.Graphics.DrawLine(pen, bounds.X, bounds.Y + 4, bounds.X + 9, bounds.Top + 4);
						pe.Graphics.DrawLine(pen, bounds.X + 1, bounds.Y + 5, bounds.X + 8, bounds.Top + 5);
						pe.Graphics.DrawLine(pen, bounds.X + 2, bounds.Y + 6, bounds.X + 7, bounds.Top + 6);
						pe.Graphics.DrawLine(pen, bounds.X + 3, bounds.Y + 7, bounds.X + 6, bounds.Top + 7);
						pe.Graphics.DrawLine(pen, bounds.X + 4, bounds.Y + 8, bounds.X + 5, bounds.Top + 8);
						break;
					}
					break;
				}
				pen.Dispose();
			}
		}

		// Token: 0x040004D9 RID: 1241
		private BehaviorService a;

		// Token: 0x040004DA RID: 1242
		private Rectangle a;

		// Token: 0x040004DB RID: 1243
		private JNSAE a;

		// Token: 0x040004DC RID: 1244
		private ArrowDirection a;
	}
}
