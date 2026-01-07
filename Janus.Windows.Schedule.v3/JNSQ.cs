using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000087 RID: 135
	internal class JNSQ : Control
	{
		// Token: 0x06000C6D RID: 3181 RVA: 0x0005E124 File Offset: 0x0005C324
		internal JNSQ(Schedule schedule, ScheduleAppointment app, bool useDefaultMenu)
		{
			this.a();
			this.a = schedule;
			this.a.Font = this.a.a(null);
			if (!useDefaultMenu)
			{
				this.a.ContextMenu = new ContextMenu();
			}
			this.a = app;
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0005E175 File Offset: 0x0005C375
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

		// Token: 0x06000C6F RID: 3183 RVA: 0x0005E1B0 File Offset: 0x0005C3B0
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Return)
			{
				this.a.D();
				return true;
			}
			if ((keyData == Keys.Tab || keyData == (Keys.LButton | Keys.Back | Keys.Shift)) && this.a.AcceptsTab)
			{
				if (this.a.b(keyData))
				{
					return true;
				}
				this.a.D();
			}
			if (keyData == Keys.Escape)
			{
				this.a.b(this.a);
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0005E224 File Offset: 0x0005C424
		private void a()
		{
			this.a = new Container();
			base.Bounds = Rectangle.Empty;
			this.a = new TextBox();
			base.Controls.Add(this.a);
			this.a.AutoSize = false;
			this.a.BorderStyle = BorderStyle.None;
			this.a.Location = new Point(0, 0);
			this.a.Multiline = true;
			this.a.Name = global::a.a("ᓝᓎᓡᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(0, 0);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("");
			this.a.KeyDown += this.a;
			this.a.KeyPress += this.a;
			this.a.KeyUp += this.b;
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0005E328 File Offset: 0x0005C528
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.a.Bounds = base.ClientRectangle;
			this.a.SelectionStart = this.a.Text.Length;
			this.a.ScrollToCaret();
			JNSW.a(this.a);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0005E37E File Offset: 0x0005C57E
		private void a(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyDown(A_2);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0005E387 File Offset: 0x0005C587
		private void a(object A_1, KeyPressEventArgs A_2)
		{
			this.OnKeyPress(A_2);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0005E390 File Offset: 0x0005C590
		private void b(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyUp(A_2);
		}

		// Token: 0x040005E6 RID: 1510
		private Container a;

		// Token: 0x040005E7 RID: 1511
		public TextBox a;

		// Token: 0x040005E8 RID: 1512
		public Schedule a;

		// Token: 0x040005E9 RID: 1513
		public ScheduleAppointment a;
	}
}
