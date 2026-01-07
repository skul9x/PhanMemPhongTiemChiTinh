using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000D0 RID: 208
	public partial class DropDownDesigner : Form
	{
		// Token: 0x06000C4B RID: 3147 RVA: 0x00049AB8 File Offset: 0x00047CB8
		public DropDownDesigner()
		{
			this.a();
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00049AC6 File Offset: 0x00047CC6
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x00049AD0 File Offset: 0x00047CD0
		public Calendar Calendar
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				if (this.a != null)
				{
					this.a.Location = new Point(15, 35);
					base.Controls.Add(this.a);
					this.a.PropertySort = PropertySort.Alphabetical;
					this.a.SelectedObject = this.a;
				}
			}
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00049B50 File Offset: 0x00047D50
		private void a()
		{
			this.a = new PropertyGrid();
			this.a = new Button();
			this.a = new CheckBox();
			base.SuspendLayout();
			this.a.CommandsVisibleIfAvailable = true;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.ScrollBar;
			this.a.Location = new Point(300, 8);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.Size = new Size(264, 284);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			this.a.Location = new Point(480, 308);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(80, 20);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.b;
			this.a.Location = new Point(16, 8);
			this.a.Name = global::a.a("ᓌᓑᓎᓌᓔᒫᓘᓡᒚ");
			this.a.Size = new Size(188, 20);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒉᒭᓛᓘᓙᒭᓘᓠᓗᒉᓠᓒᓝᓑᒉᒽᓑᓎᓖᓎᓜ");
			this.a.CheckedChanged += this.d;
			base.ClientSize = new Size(574, 336);
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.Text = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Load += this.c;
			base.Closed += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00049DE4 File Offset: 0x00047FE4
		private void a(object A_1, EventArgs A_2)
		{
			if (base.Controls.Contains(this.a))
			{
				this.a.a(this.a);
				base.Controls.Remove(this.a);
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00049E1B File Offset: 0x0004801B
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00049E24 File Offset: 0x00048024
		private void c(object A_1, EventArgs A_2)
		{
			if (!JNSX.a(false))
			{
				this.a.Enabled = false;
			}
			else if (this.a.j())
			{
				this.a.Checked = this.a.j();
			}
			this.a = this.a.j();
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00049E7B File Offset: 0x0004807B
		private void d(object A_1, EventArgs A_2)
		{
			this.a.a(this.a.Checked);
		}

		// Token: 0x040005D0 RID: 1488
		private PropertyGrid a;

		// Token: 0x040005D1 RID: 1489
		private CheckBox a;

		// Token: 0x040005D2 RID: 1490
		private Button a;

		// Token: 0x040005D3 RID: 1491
		private Calendar a;

		// Token: 0x040005D4 RID: 1492
		private bool a;
	}
}
