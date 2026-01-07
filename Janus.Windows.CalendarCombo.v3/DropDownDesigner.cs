using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000033 RID: 51
	public partial class DropDownDesigner : Form
	{
		// Token: 0x06000399 RID: 921 RVA: 0x000135C4 File Offset: 0x000117C4
		public DropDownDesigner()
		{
			this.a();
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600039A RID: 922 RVA: 0x000135D2 File Offset: 0x000117D2
		// (set) Token: 0x0600039B RID: 923 RVA: 0x000135DC File Offset: 0x000117DC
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
					this.a.Visible = true;
					base.Controls.Add(this.a);
					this.a.ComputeDroppedControlSize(1, 1);
					this.a.PropertySort = PropertySort.Alphabetical;
					this.a.SelectedObject = this.a;
				}
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00013674 File Offset: 0x00011874
		private void a()
		{
			this.a = new PropertyGrid();
			this.a = new Button();
			this.a = new CheckBox();
			base.SuspendLayout();
			this.a.LineColor = SystemColors.ScrollBar;
			this.a.Location = new Point(300, 8);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.Size = new Size(264, 284);
			this.a.TabIndex = 0;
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
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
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

		// Token: 0x0600039E RID: 926 RVA: 0x000138C0 File Offset: 0x00011AC0
		private void a(object A_1, EventArgs A_2)
		{
			if (base.Controls.Contains(this.a))
			{
				this.a.a(this.a);
				base.Controls.Remove(this.a);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000138F7 File Offset: 0x00011AF7
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00013900 File Offset: 0x00011B00
		private void c(object A_1, EventArgs A_2)
		{
			if (!JNSL.a(false))
			{
				this.a.Enabled = false;
			}
			else if (this.a.l())
			{
				this.a.Checked = this.a.l();
			}
			this.a = this.a.l();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00013957 File Offset: 0x00011B57
		private void d(object A_1, EventArgs A_2)
		{
			this.a.a(this.a.Checked);
		}

		// Token: 0x0400019F RID: 415
		private PropertyGrid a;

		// Token: 0x040001A0 RID: 416
		private CheckBox a;

		// Token: 0x040001A1 RID: 417
		private Button a;

		// Token: 0x040001A2 RID: 418
		private Calendar a;

		// Token: 0x040001A3 RID: 419
		private bool a;
	}
}
