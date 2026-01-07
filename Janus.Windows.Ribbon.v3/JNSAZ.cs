using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000074 RID: 116
	internal partial class JNSAZ : JNSAM
	{
		// Token: 0x06000AD6 RID: 2774 RVA: 0x0004A824 File Offset: 0x00048A24
		public JNSAZ(Ribbon ribbon) : base(ribbon, null, null, null)
		{
			this.a = ribbon;
			this.a = this.a.a;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0004A848 File Offset: 0x00048A48
		public override void ComputeMenuBounds(Graphics g)
		{
			int num = this.a.SmallImageSize.Height;
			if (this.a.Font.Height + 1 > num)
			{
				num = this.Font.Height + 1;
			}
			num += 6;
			int num2 = this.Font.Height + 1;
			int height = num * this.a.ItemRows + 1 + num2 + 4 + 7;
			Size size = new Size(this.a.ClientRectangle.Width, height);
			Point location = base.a(size);
			base.Bounds = new Rectangle(location, size);
			this.ComputeLayout(g, null);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0004A8F0 File Offset: 0x00048AF0
		public override void ComputeLayout(Graphics g, JNSF textRenderer)
		{
			this.a.a(g, base.ClientRectangle);
			this.a = false;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0004A90B File Offset: 0x00048B0B
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.a.b(e);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0004A91A File Offset: 0x00048B1A
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.a.a(e);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0004A929 File Offset: 0x00048B29
		protected override void OnMouseMove(MouseEventArgs e)
		{
			this.a.c(e);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0004A938 File Offset: 0x00048B38
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a)
			{
				JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
				this.ComputeLayout(e.Graphics, textRenderer);
			}
			this.a.b(e.Graphics, e.ClipRectangle);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0004A985 File Offset: 0x00048B85
		protected override void OnMouseLeave(EventArgs e)
		{
			this.a.g();
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0004A994 File Offset: 0x00048B94
		internal override IList<JNSCY> GetKeyTips(Graphics g, JNSF textRenderer)
		{
			if (base.i() != null)
			{
				return base.i().GetKeyTips(g, textRenderer);
			}
			IList<JNSCY> list = new List<JNSCY>();
			foreach (JNSAF jnsaf in this.a.a)
			{
				jnsaf.AddKeyTips(g, textRenderer, this.Font, list, true);
			}
			return list;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0004AA0C File Offset: 0x00048C0C
		public override void DropCommand(DropDownCommand cmd)
		{
			if (cmd.j() is DropDownCommand && cmd.j() != base.d())
			{
				this.DropCommand(cmd.j() as DropDownCommand);
				if (base.i() != null)
				{
					base.i().DropCommand(cmd);
				}
				return;
			}
			foreach (JNSCE jnsce in this.a.a)
			{
				foreach (JNSD jnsd in jnsce.a)
				{
					if (jnsd.a() == cmd)
					{
						if (jnsd is JNSJ)
						{
							((JNSJ)jnsd).DropDown(true);
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0004AAEC File Offset: 0x00048CEC
		protected override void OnWMMouseDown(JNSAU.k msg)
		{
			Point position = Cursor.Position;
			Point pt = this.a.PointToClient(position);
			JNSAY jnsay = this.a.a.a(pt.X, pt.Y);
			if (jnsay != null && jnsay.a() != null && this.a.SelectedTab != jnsay.a())
			{
				base.x();
			}
			if (this.a.ClientRectangle.Contains(pt))
			{
				if (this.a.a == null || !this.a.a.a().Contains(pt))
				{
					return;
				}
				base.OnWMMouseDown(msg);
			}
			base.OnWMMouseDown(msg);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0004ABA0 File Offset: 0x00048DA0
		protected override void OnWMMouseUp(JNSAU.k msg)
		{
			Point position = Cursor.Position;
			Point point = this.a.PointToClient(position);
			JNSAY jnsay = this.a.a.a(point.X, point.Y);
			if (jnsay != null && jnsay.a() != null)
			{
				return;
			}
			base.OnWMMouseUp(msg);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0004ABF4 File Offset: 0x00048DF4
		protected override ContainerControlCommand GetParentCommand(Control childControl, ref bool exitLoop)
		{
			ArrayList arrayList = new ArrayList();
			if (this.a != null)
			{
				foreach (JNSCE value in this.a.a)
				{
					arrayList.Add(value);
				}
			}
			return base.a(childControl, ref exitLoop, arrayList);
		}

		// Token: 0x040005F5 RID: 1525
		private new JNSCM a;
	}
}
