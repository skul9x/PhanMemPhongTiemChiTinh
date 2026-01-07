using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000054 RID: 84
	[ToolboxItem(false)]
	public class UIPanelInnerContainer : ContainerControl
	{
		// Token: 0x06000EF5 RID: 3829 RVA: 0x00054DBE File Offset: 0x00052FBE
		public UIPanelInnerContainer()
		{
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.a(this);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00054DF6 File Offset: 0x00052FF6
		protected override void Select(bool directed, bool forward)
		{
			if (!base.SelectNextControl(null, forward, true, true, true))
			{
				base.Select(directed, forward);
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00054E0D File Offset: 0x0005300D
		internal void a(bool A_1)
		{
			base.SetStyle(ControlStyles.Selectable, A_1);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00054E1C File Offset: 0x0005301C
		protected override void Dispose(bool disposing)
		{
			foreach (object obj in base.Controls)
			{
				Control a_ = (Control)obj;
				this.b(a_);
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00054E7C File Offset: 0x0005307C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.a.Activate();
			base.OnMouseDown(e);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00054E90 File Offset: 0x00053090
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00054EA0 File Offset: 0x000530A0
		private void a(Control A_1)
		{
			A_1.GotFocus += this.a;
			A_1.LostFocus += this.b;
			A_1.ControlAdded += this.a;
			A_1.ControlRemoved += this.b;
			foreach (object obj in A_1.Controls)
			{
				Control a_ = (Control)obj;
				this.a(a_);
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00054F44 File Offset: 0x00053144
		private void b(Control A_1)
		{
			foreach (object obj in A_1.Controls)
			{
				Control a_ = (Control)obj;
				this.b(a_);
			}
			A_1.GotFocus -= this.a;
			A_1.LostFocus -= this.b;
			A_1.ControlAdded -= this.a;
			A_1.ControlRemoved -= this.b;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00054FE8 File Offset: 0x000531E8
		private void a(object A_1, ControlEventArgs A_2)
		{
			this.a(A_2.Control);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00054FF6 File Offset: 0x000531F6
		private void b(object A_1, ControlEventArgs A_2)
		{
			this.b(A_2.Control);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00055004 File Offset: 0x00053204
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.c(true);
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0005501A File Offset: 0x0005321A
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.c(base.ContainsFocus);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00055035 File Offset: 0x00053235
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x0005503D File Offset: 0x0005323D
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00055046 File Offset: 0x00053246
		internal UIPanel a()
		{
			return this.a;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0005504E File Offset: 0x0005324E
		internal void a(UIPanel A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00055058 File Offset: 0x00053258
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (this.a != null)
			{
				switch (this.a.b())
				{
				case PanelInnerAreaStyle.ContainerPanel:
				case PanelInnerAreaStyle.Window:
				case PanelInnerAreaStyle.AppWorkspace:
					this.a(e.Graphics, this.a.b());
					break;
				default:
				{
					UIFormatStyle uiformatStyle = this.a.c();
					JNSBD.a(e.Graphics, uiformatStyle, base.ClientRectangle, base.ClientRectangle);
					uiformatStyle.b();
					break;
				}
				}
			}
			if (this.a != null && this.a.PanelManager == null && base.DesignMode)
			{
				e.Graphics.DrawString(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᒹᓊᓗᓎᓕᒉᒾᓜᓎᒗᑳᑳᒪᒉᒹᓊᓗᓎᓕᒉᓖᓞᓜᓝᒉᓋᓎᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓝᓘᒉᓊᒉᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒗ"), this.Font, SystemBrushes.ControlText, base.ClientRectangle);
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00055124 File Offset: 0x00053324
		private void a(Graphics A_1, PanelInnerAreaStyle A_2)
		{
			if (this.a.PanelManager != null)
			{
				JNSAH jnsah = this.a.PanelManager.j();
				jnsah.DrawInnerAreaBackground(A_1, base.ClientRectangle, A_2);
			}
		}

		// Token: 0x0400054F RID: 1359
		private UIPanel a;
	}
}
