using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000032 RID: 50
	internal class JNSAQ : Glyph
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x00029640 File Offset: 0x00027840
		public JNSAQ(BehaviorService behaviorSvc, RibbonDesigner designer, Ribbon ribbon, RibbonTab tab, bool handleMouseEvents) : base(new JNSCJ(tab, designer))
		{
			this.a = behaviorSvc;
			this.a = ribbon;
			this.a = tab;
			this.a = designer;
			this.a = ribbon.a(tab);
			this.a = handleMouseEvents;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0002968E File Offset: 0x0002788E
		internal RibbonTab a()
		{
			return this.a;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00029698 File Offset: 0x00027898
		public override Rectangle Bounds
		{
			get
			{
				Point point = this.a.ControlToAdornerWindow(this.a);
				return new Rectangle(point.X + this.a.X, point.Y + this.a.Y, this.a.Width, this.a.Height);
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000296F8 File Offset: 0x000278F8
		internal void a()
		{
			this.a = this.a.a(this.a);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00029714 File Offset: 0x00027914
		public override void Paint(PaintEventArgs pe)
		{
			Pen pen = new Pen(Color.Black);
			Rectangle bounds = this.Bounds;
			bounds.Inflate(-3, -2);
			bounds.Width--;
			bounds.Height++;
			pen.DashStyle = DashStyle.Dot;
			pe.Graphics.DrawRectangle(pen, bounds);
			pen.Dispose();
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00029778 File Offset: 0x00027978
		public override Cursor GetHitTest(Point p)
		{
			if (this.a && this.Bounds.Contains(p))
			{
				return Cursors.Default;
			}
			return null;
		}

		// Token: 0x04000441 RID: 1089
		private Ribbon a;

		// Token: 0x04000442 RID: 1090
		private BehaviorService a;

		// Token: 0x04000443 RID: 1091
		private RibbonTab a;

		// Token: 0x04000444 RID: 1092
		private RibbonDesigner a;

		// Token: 0x04000445 RID: 1093
		private Rectangle a;

		// Token: 0x04000446 RID: 1094
		private bool a;
	}
}
