using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Crownwood.Magic.Controls
{
	// Token: 0x0200001B RID: 27
	[ToolboxItem(false)]
	public class BorderForControl : UserControl
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00004D21 File Offset: 0x00003D21
		public BorderForControl()
		{
			this.InternalConstruct(null, this._borderWidth);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004D3D File Offset: 0x00003D3D
		public BorderForControl(Control control)
		{
			this.InternalConstruct(control, this._borderWidth);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004D59 File Offset: 0x00003D59
		public BorderForControl(Control control, int borderWidth)
		{
			this.InternalConstruct(control, borderWidth);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004D70 File Offset: 0x00003D70
		protected void InternalConstruct(Control control, int borderWidth)
		{
			this._borderWidth = borderWidth;
			if (control != null)
			{
				control.Dock = DockStyle.None;
				base.Controls.Add(control);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004D90 File Offset: 0x00003D90
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00004DA7 File Offset: 0x00003DA7
		public int BorderWidth
		{
			get
			{
				return this._borderWidth;
			}
			set
			{
				this._borderWidth = value;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004DB0 File Offset: 0x00003DB0
		protected override void OnResize(EventArgs e)
		{
			this.ResizeOnlyTheChild();
			base.OnResize(e);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004DBF File Offset: 0x00003DBF
		protected override void OnLayout(LayoutEventArgs e)
		{
			this.ResizeOnlyTheChild();
			base.OnLayout(e);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004DD0 File Offset: 0x00003DD0
		protected void ResizeOnlyTheChild()
		{
			if (base.Controls.Count >= 1)
			{
				Size size = base.Size;
				Control control = base.Controls[0];
				control.Location = new Point(this._borderWidth, this._borderWidth);
				control.Size = new Size(size.Width - this._borderWidth * 2, size.Height - this._borderWidth * 2);
			}
		}

		// Token: 0x04000023 RID: 35
		protected int _borderWidth = 2;
	}
}
