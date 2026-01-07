using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x0200003B RID: 59
	internal class JNSAR : Glyph
	{
		// Token: 0x060007AD RID: 1965 RVA: 0x000367D4 File Offset: 0x000349D4
		public JNSAR(BehaviorService behaviorSvc, RibbonDesigner designer, JNSAE owner, CommandBase command) : base(new JNSDK(command, owner, designer, behaviorSvc))
		{
			this.a = behaviorSvc;
			this.a = owner;
			this.a = command;
			this.a = designer;
			this.a = owner.GetCommandBounds(command);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00036811 File Offset: 0x00034A11
		public JNSAR(BehaviorService behaviorSvc, StatusBarDesigner designer, JNSAE owner, CommandBase command) : base(new JNSDK(command, owner, designer, behaviorSvc))
		{
			this.a = behaviorSvc;
			this.a = owner;
			this.a = command;
			this.a = designer;
			this.a = owner.GetCommandBounds(command);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0003684E File Offset: 0x00034A4E
		internal CommandBase a()
		{
			return this.a;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00036858 File Offset: 0x00034A58
		public override Rectangle Bounds
		{
			get
			{
				Point point = this.a.ControlToAdornerWindow(this.a.Control);
				return new Rectangle(point.X + this.a.X, point.Y + this.a.Y, this.a.Width, this.a.Height);
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000368BD File Offset: 0x00034ABD
		internal void a()
		{
			this.a = this.a.GetCommandBounds(this.a);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000368D8 File Offset: 0x00034AD8
		public override void Paint(PaintEventArgs pe)
		{
			if (this.a.Width > 0 && this.a.Height > 0)
			{
				JNSDG colorScheme = this.a.ColorScheme;
				JNSBL.b(pe.Graphics, this.Bounds, colorScheme, true);
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00036920 File Offset: 0x00034B20
		public override Cursor GetHitTest(Point p)
		{
			if (this.Bounds.Contains(p))
			{
				if (this.a != null)
				{
					if (!this.a.a())
					{
						return Cursors.SizeAll;
					}
				}
				else if (this.a != null && !this.a.a())
				{
					return Cursors.SizeAll;
				}
			}
			return null;
		}

		// Token: 0x040004B7 RID: 1207
		private JNSAE a;

		// Token: 0x040004B8 RID: 1208
		private BehaviorService a;

		// Token: 0x040004B9 RID: 1209
		private CommandBase a;

		// Token: 0x040004BA RID: 1210
		private RibbonDesigner a;

		// Token: 0x040004BB RID: 1211
		private StatusBarDesigner a;

		// Token: 0x040004BC RID: 1212
		private Rectangle a;
	}
}
