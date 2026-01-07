using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000089 RID: 137
	internal partial class JNSBZ : Form
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x00064C60 File Offset: 0x00062E60
		internal JNSBZ(UIPanelManager panelManager, DropTargetType windowType, bool allowTab)
		{
			base.TransparencyKey = Color.Magenta;
			this.BackColor = Color.Magenta;
			this.d();
			this.a = allowTab;
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.a = panelManager;
			this.a = windowType;
			switch (this.a)
			{
			case DropTargetType.All:
				if (allowTab)
				{
					this.a = JNSBD.a(JNSAC.m());
					return;
				}
				this.a = JNSBD.a(JNSAC.q());
				return;
			case DropTargetType.Left:
				this.a = JNSBD.a(JNSAC.o());
				return;
			case DropTargetType.Top:
				this.a = JNSBD.a(JNSAC.n());
				return;
			case DropTargetType.Right:
				this.a = JNSBD.a(JNSAC.p());
				return;
			case DropTargetType.Bottom:
				this.a = JNSBD.a(JNSAC.n());
				return;
			case DropTargetType.Preview:
				base.TopMost = false;
				base.Opacity = 0.39;
				return;
			default:
				return;
			}
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00064D69 File Offset: 0x00062F69
		internal JNSBZ(UIPanelManager panelManager, DropTargetType windowType) : this(panelManager, windowType, true)
		{
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00064D74 File Offset: 0x00062F74
		public bool a()
		{
			return this.a;
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00064D7C File Offset: 0x00062F7C
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a)
				{
					this.a = JNSBD.a(JNSAC.m());
				}
				else
				{
					this.a = JNSBD.a(JNSAC.q());
				}
				base.Invalidate();
			}
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x00064DC9 File Offset: 0x00062FC9
		public GraphicsPath b()
		{
			return this.a;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00064DD1 File Offset: 0x00062FD1
		public void a(GraphicsPath A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00064DDC File Offset: 0x00062FDC
		internal PanelDropInfo a(UIPanelBase A_1, Point A_2)
		{
			Point pt = base.PointToClient(A_2);
			Rectangle rectangle = new Rectangle(base.Width / 3, 0, base.Width / 3, base.Height / 3);
			if (rectangle.Contains(pt))
			{
				return this.a.b(A_1, PanelDockStyle.Top);
			}
			Rectangle rectangle2 = new Rectangle(0, base.Height / 3, base.Width / 3, base.Height / 3);
			if (rectangle2.Contains(pt))
			{
				return this.a.b(A_1, PanelDockStyle.Left);
			}
			Rectangle rectangle3 = new Rectangle(base.Width / 3, base.ClientRectangle.Bottom - base.Height / 3, base.Width / 3, base.Height / 3);
			if (rectangle3.Contains(pt))
			{
				return this.a.b(A_1, PanelDockStyle.Bottom);
			}
			Rectangle rectangle4 = new Rectangle(base.ClientRectangle.Right - base.Width / 3, base.Height / 3, base.Width / 3, base.Height / 3);
			if (rectangle4.Contains(pt))
			{
				return this.a.b(A_1, PanelDockStyle.Right);
			}
			Rectangle rectangle5 = new Rectangle(base.Width / 3, base.Height / 3, base.Width / 3, base.Height / 3);
			if (!this.a || !rectangle5.Contains(pt))
			{
				return null;
			}
			if (this.a.E() != null)
			{
				UIPanelBase uipanelBase = this.a.E();
				PanelDropInfo panelDropInfo = uipanelBase.af();
				if (this.a.E().ParentGroup != null)
				{
					UIPanelGroup parentGroup = this.a.E().ParentGroup;
					if (parentGroup.Panels.Contains(panelDropInfo.a))
					{
						parentGroup.a.ProcessChildDropInfo(panelDropInfo);
					}
				}
				return panelDropInfo;
			}
			Rectangle rectangle6 = this.a.C();
			rectangle6.Location = this.a.ContainerControl.PointToScreen(rectangle6.Location);
			return new PanelDropInfo
			{
				a = false,
				a = PanelDockStyle.Fill,
				a = rectangle6
			};
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00064FFC File Offset: 0x000631FC
		internal PanelDropInfo b(UIPanelBase A_1, Point A_2)
		{
			if (base.Bounds.Contains(A_2))
			{
				switch (this.a)
				{
				case DropTargetType.All:
					return this.a(A_1, A_2);
				case DropTargetType.Left:
					return this.a.a(A_1, PanelDockStyle.Left);
				case DropTargetType.Top:
					return this.a.a(A_1, PanelDockStyle.Top);
				case DropTargetType.Right:
					return this.a.a(A_1, PanelDockStyle.Right);
				case DropTargetType.Bottom:
					return this.a.a(A_1, PanelDockStyle.Bottom);
				}
			}
			return null;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0006507F File Offset: 0x0006327F
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 33)
			{
				m.Result = (IntPtr)3;
			}
			base.WndProc(ref m);
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0006509E File Offset: 0x0006329E
		protected override void OnPaintBackground(PaintEventArgs pevent)
		{
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x000650A0 File Offset: 0x000632A0
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.FillRectangle(Brushes.Magenta, base.ClientRectangle);
			switch (this.a)
			{
			case DropTargetType.All:
			case DropTargetType.Left:
			case DropTargetType.Top:
			case DropTargetType.Right:
			case DropTargetType.Bottom:
				e.Graphics.DrawImageUnscaled(this.a, 0, 0);
				return;
			case DropTargetType.Preview:
			{
				Brush brush = new SolidBrush(SystemColors.Highlight);
				if (this.a == null)
				{
					e.Graphics.FillRectangle(brush, base.ClientRectangle);
				}
				else
				{
					e.Graphics.FillPath(brush, this.a);
				}
				brush.Dispose();
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0006513C File Offset: 0x0006333C
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Parent = IntPtr.Zero;
				createParams.Style = int.MinValue;
				if (Environment.OSVersion.Platform != PlatformID.Win32NT)
				{
					createParams.ExStyle += 134217728;
				}
				else if (Environment.OSVersion.Version.Major > 4)
				{
					createParams.ExStyle += 134217728;
				}
				return createParams;
			}
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000651AC File Offset: 0x000633AC
		internal void c()
		{
			JNSBI.a(base.Handle, 4);
			if (!base.Visible)
			{
				JNSBI.a(base.Handle, 1);
			}
			if (!base.Visible)
			{
				base.Show();
			}
			base.Update();
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x00065204 File Offset: 0x00063404
		private void d()
		{
			base.SuspendLayout();
			base.ClientSize = new Size(173, 128);
			base.ControlBox = false;
			base.FormBorderStyle = FormBorderStyle.None;
			base.Name = global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᓀᓒᓗᓍᓘᓠ");
			base.StartPosition = FormStartPosition.Manual;
			base.ShowInTaskbar = false;
			this.Text = global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᓀᓒᓗᓍᓘᓠ");
			base.TopMost = true;
			base.ResumeLayout(false);
		}

		// Token: 0x04000642 RID: 1602
		private UIPanelManager a;

		// Token: 0x04000643 RID: 1603
		private DropTargetType a;

		// Token: 0x04000644 RID: 1604
		private Image a;

		// Token: 0x04000645 RID: 1605
		private bool a;

		// Token: 0x04000646 RID: 1606
		private GraphicsPath a;
	}
}
