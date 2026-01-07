using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000091 RID: 145
	internal class JNSU : Control
	{
		// Token: 0x06000AFE RID: 2814 RVA: 0x00043988 File Offset: 0x00041B88
		public JNSU(TimeLine timeLine, TimeLineItem item, bool useDefaultMenu)
		{
			this.b();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.a = item;
			this.a = timeLine;
			this.a.Bounds = base.ClientRectangle;
			this.a.Text = item.Text;
			if (!useDefaultMenu)
			{
				this.a.ContextMenu = new ContextMenu();
			}
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00043A14 File Offset: 0x00041C14
		private void a()
		{
			this.a = new TimeLineFormatStyle(this.a.ItemsFormatStyle, this.a.D(), this.a.B(), this.a.C());
			if (this.a.FormatStyle != null)
			{
				this.a = this.a.a(this.a.FormatStyle);
			}
			this.a = this.a.a(this.a.SelectedFormatStyle);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00043AA0 File Offset: 0x00041CA0
		protected override void OnPaint(PaintEventArgs e)
		{
			Pen pen = this.a.R();
			if (this.a)
			{
				e.Graphics.DrawLine(pen, base.ClientRectangle.Left, base.ClientRectangle.Top, base.ClientRectangle.Left, base.ClientRectangle.Bottom);
			}
			if (this.b)
			{
				e.Graphics.DrawLine(pen, base.ClientRectangle.Right - 1, base.ClientRectangle.Top, base.ClientRectangle.Right - 1, base.ClientRectangle.Bottom);
			}
			e.Graphics.DrawLine(pen, base.ClientRectangle.Left, base.ClientRectangle.Top, base.ClientRectangle.Right, base.ClientRectangle.Top);
			e.Graphics.DrawLine(pen, base.ClientRectangle.Left, base.ClientRectangle.Bottom - 1, base.ClientRectangle.Right, base.ClientRectangle.Bottom - 1);
			pen.Dispose();
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00043BF8 File Offset: 0x00041DF8
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-1, -1);
			this.a.Bounds = clientRectangle;
			this.a.SelectionStart = this.a.Text.Length;
			this.a.ScrollToCaret();
			JNSAP.a(this.a);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00043C59 File Offset: 0x00041E59
		protected override void Dispose(bool disposing)
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00043C92 File Offset: 0x00041E92
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Return)
			{
				this.a.ae();
				return true;
			}
			if (keyData == Keys.Escape)
			{
				this.a.ad();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00043CC0 File Offset: 0x00041EC0
		private void b()
		{
			this.a = new TextBox();
			base.SuspendLayout();
			this.a.AutoSize = false;
			this.a.BorderStyle = BorderStyle.None;
			this.a.Location = new Point(17, 17);
			this.a.Name = global::a.a("ᓝᓎᓡᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(0, 0);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("");
			this.a.WordWrap = false;
			base.Controls.AddRange(new Control[]
			{
				this.a
			});
			base.ResumeLayout(false);
		}

		// Token: 0x0400050D RID: 1293
		internal TextBox a;

		// Token: 0x0400050E RID: 1294
		private Container a;

		// Token: 0x0400050F RID: 1295
		private TimeLineFormatStyle a;

		// Token: 0x04000510 RID: 1296
		public bool a = true;

		// Token: 0x04000511 RID: 1297
		public bool b = true;

		// Token: 0x04000512 RID: 1298
		private TimeLineItem a;

		// Token: 0x04000513 RID: 1299
		private TimeLine a;
	}
}
