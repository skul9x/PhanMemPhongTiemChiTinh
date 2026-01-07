using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000059 RID: 89
	internal partial class JNSDW : Form
	{
		// Token: 0x06000E96 RID: 3734 RVA: 0x000606D2 File Offset: 0x0005E8D2
		public JNSDW()
		{
			this.a();
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x000606EC File Offset: 0x0005E8EC
		private void a()
		{
			ResourceManager resourceManager = new ResourceManager(typeof(JNSDW));
			this.b = new Button();
			this.a = new ListBox();
			this.a = new Button();
			this.a = new PropertyGrid();
			this.b = new RadioButton();
			this.a = new RadioButton();
			this.a = new Label();
			base.SuspendLayout();
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(339, 245);
			this.b.Name = global::a.a("ᓌᓖᓍᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 5;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.a.IntegralHeight = false;
			this.a.Location = new Point(9, 37);
			this.a.Name = global::a.a("ᓏᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒵᓒᓜᓝ");
			this.a.Size = new Size(409, 195);
			this.a.TabIndex = 2;
			this.a.Visible = false;
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(255, 245);
			this.a.Name = global::a.a("ᓌᓖᓍᒸᓔ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.CommandsVisibleIfAvailable = true;
			this.a.HelpVisible = false;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(9, 37);
			this.a.Name = global::a.a("ᓏᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(409, 195);
			this.a.TabIndex = 3;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ToolbarVisible = false;
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			this.b.Location = new Point(175, 11);
			this.b.Name = global::a.a("ᓛᓊᓍᓒᓘᒫᓞᓝᓝᓘᓗᒛ");
			this.b.Size = new Size(152, 20);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒾᓜᓎᒉᒮᓡᓒᓜᓝᓒᓗᓐᒉᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.b.CheckedChanged += this.a;
			this.a.Checked = true;
			this.a.Location = new Point(16, 8);
			this.a.Name = global::a.a("ᓞᓜᓎᒸᓠᓗᒼᓝᓢᓕᓎ");
			this.a.Size = new Size(152, 24);
			this.a.TabIndex = 0;
			this.a.TabStop = true;
			this.a.Text = global::a.a("ᒬᓛᓎᓊᓝᓎᒉᒷᓎᓠᒉᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.a.CheckedChanged += this.b;
			this.a.BackColor = SystemColors.Window;
			this.a.Location = new Point(63, 53);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(290, 31);
			this.a.TabIndex = 6;
			this.a.Text = global::a.a("ᒽᓑᓎᓛᓎᒉᓊᓛᓎᒉᓗᓘᒉᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓜᒉᓍᓎᓏᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			this.a.Visible = false;
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(424, 274);
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.b,
				this.a,
				this.b,
				this.a,
				this.a,
				this.a
			});
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Icon = (Icon)resourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒉᒬᓑᓘᓘᓜᓎᓛ");
			base.ResumeLayout(false);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00060BC2 File Offset: 0x0005EDC2
		internal GridEXFormatStyleCollection b()
		{
			return this.a;
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00060BCC File Offset: 0x0005EDCC
		internal void a(GridEXFormatStyleCollection A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a.Items.Clear();
				for (int i = 0; i < this.a.Count; i++)
				{
					GridEXFormatStyle gridEXFormatStyle = this.a[i];
					this.a.Items.Add(string.Concat(new object[]
					{
						global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓄ"),
						i,
						global::a.a("ᓆᒉᒖᒉ"),
						gridEXFormatStyle.Key
					}));
				}
			}
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00060C68 File Offset: 0x0005EE68
		internal GridEXFormatStyle c()
		{
			if (this.a.Checked)
			{
				return this.a;
			}
			if (this.a != null && this.a.SelectedIndex != -1)
			{
				return this.a[this.a.SelectedIndex];
			}
			return null;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00060CB8 File Offset: 0x0005EEB8
		internal void a(GridEXFormatStyle A_1)
		{
			if (A_1 == null)
			{
				this.a = new GridEXFormatStyle();
				this.a.SelectedObject = this.a;
				this.a.Checked = true;
				return;
			}
			this.a = A_1;
			if (this.a.a())
			{
				this.b.Checked = true;
				if (this.a != null)
				{
					for (int i = 0; i < this.a.Count; i++)
					{
						if (this.a[i] == this.a)
						{
							this.a.SelectedIndex = i;
							return;
						}
					}
					return;
				}
			}
			else
			{
				this.a.Checked = true;
				this.a.SelectedObject = this.a;
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00060D70 File Offset: 0x0005EF70
		private void a(object A_1, EventArgs A_2)
		{
			if (this.b.Checked)
			{
				this.a.Visible = false;
				this.a.Visible = true;
				if (this.a.Items.Count == 0)
				{
					this.a.Visible = true;
					this.a.BringToFront();
					return;
				}
				this.a.Visible = false;
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00060DD8 File Offset: 0x0005EFD8
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a.Checked)
			{
				this.a.Visible = false;
				if (this.a.a())
				{
					this.a = new GridEXFormatStyle();
				}
				this.a.SelectedObject = this.a;
				this.a.Visible = true;
				this.a.Visible = false;
			}
		}

		// Token: 0x040004D9 RID: 1241
		private RadioButton a;

		// Token: 0x040004DA RID: 1242
		private RadioButton b;

		// Token: 0x040004DB RID: 1243
		private ListBox a;

		// Token: 0x040004DC RID: 1244
		private PropertyGrid a;

		// Token: 0x040004DD RID: 1245
		private Button a;

		// Token: 0x040004DE RID: 1246
		private Label a;

		// Token: 0x040004DF RID: 1247
		private Button b;

		// Token: 0x040004E0 RID: 1248
		private GridEXFormatStyleCollection a;

		// Token: 0x040004E1 RID: 1249
		private GridEXFormatStyle a;
	}
}
