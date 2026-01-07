using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200009F RID: 159
	internal partial class JNSP : Form
	{
		// Token: 0x060011BE RID: 4542 RVA: 0x00069EF0 File Offset: 0x000680F0
		public JNSP()
		{
			this.a();
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00069F20 File Offset: 0x00068120
		private void a()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSP));
			this.a = new ComboBox();
			this.a = new Label();
			this.b = new Label();
			this.a = new TextBox();
			this.c = new Label();
			this.b = new TextBox();
			this.d = new Label();
			this.b = new ComboBox();
			this.c = new ComboBox();
			this.e = new Label();
			this.f = new Label();
			this.d = new ComboBox();
			this.a = new Button();
			this.b = new Button();
			this.g = new Label();
			this.e = new ComboBox();
			base.SuspendLayout();
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(104, 86);
			this.a.Name = global::a.a("ᓌᓋᓘᒬᓘᓖᓖᓊᓗᓍᒽᓢᓙᓎ");
			this.a.Size = new Size(180, 21);
			this.a.TabIndex = 2;
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 90);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(81, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒉᒽᓢᓙᓎᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(8, 53);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(29, 13);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒽᓎᓡᓝᒣ");
			this.a.Location = new Point(48, 49);
			this.a.Name = global::a.a("ᓝᓡᓝᒽᓎᓡᓝ");
			this.a.Size = new Size(236, 21);
			this.a.TabIndex = 1;
			this.c.AutoSize = true;
			this.c.Location = new Point(8, 16);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.c.Size = new Size(25, 13);
			this.c.TabIndex = 4;
			this.c.Text = global::a.a("ᒴᓎᓢᒣ");
			this.b.Location = new Point(48, 12);
			this.b.Name = global::a.a("ᓝᓡᓝᒴᓎᓢ");
			this.b.Size = new Size(236, 21);
			this.b.TabIndex = 0;
			this.d.AutoSize = true;
			this.d.Location = new Point(8, 127);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.d.Size = new Size(52, 13);
			this.d.TabIndex = 6;
			this.d.Text = global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒣ");
			this.b.DropDownStyle = ComboBoxStyle.DropDownList;
			this.b.FormattingEnabled = true;
			this.b.Location = new Point(76, 123);
			this.b.Name = global::a.a("ᓌᓋᓘᒬᓊᓝᓎᓐᓘᓛᓢ");
			this.b.Size = new Size(208, 21);
			this.b.TabIndex = 3;
			this.c.DrawMode = DrawMode.OwnerDrawFixed;
			this.c.DropDownStyle = ComboBoxStyle.DropDownList;
			this.c.FormattingEnabled = true;
			this.c.Location = new Point(112, 192);
			this.c.Name = global::a.a("ᓌᓋᓘᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎ");
			this.c.Size = new Size(172, 22);
			this.c.TabIndex = 5;
			this.c.DrawItem += this.a;
			this.e.AutoSize = true;
			this.e.Location = new Point(8, 196);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒠ");
			this.e.Size = new Size(89, 13);
			this.e.TabIndex = 11;
			this.e.Text = global::a.a("ᒼᓖᓊᓕᓕᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒣ");
			this.f.AutoSize = true;
			this.f.Location = new Point(8, 232);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒡ");
			this.f.Size = new Size(92, 13);
			this.f.TabIndex = 11;
			this.f.Text = global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒣ");
			this.d.DrawMode = DrawMode.OwnerDrawFixed;
			this.d.DropDownStyle = ComboBoxStyle.DropDownList;
			this.d.FormattingEnabled = true;
			this.d.Location = new Point(112, 228);
			this.d.Name = global::a.a("ᓌᓋᓘᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ");
			this.d.Size = new Size(172, 22);
			this.d.TabIndex = 6;
			this.d.DrawItem += this.b;
			this.a.DialogResult = DialogResult.Cancel;
			this.a.Location = new Point(204, 260);
			this.a.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.a.Size = new Size(76, 24);
			this.a.TabIndex = 8;
			this.a.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.DialogResult = DialogResult.OK;
			this.b.Location = new Point(120, 260);
			this.b.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.b.Size = new Size(76, 24);
			this.b.TabIndex = 7;
			this.b.Text = global::a.a("ᒸᒴ");
			this.b.Click += this.a;
			this.g.AutoSize = true;
			this.g.Location = new Point(8, 160);
			this.g.Name = global::a.a("ᓕᓋᓕᒼᓑᓘᓛᓝᓌᓞᓝ");
			this.g.Size = new Size(48, 13);
			this.g.TabIndex = 11;
			this.g.Text = global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝᒣ");
			this.e.DropDownStyle = ComboBoxStyle.DropDownList;
			this.e.FormattingEnabled = true;
			this.e.Location = new Point(76, 156);
			this.e.Name = global::a.a("ᓌᓋᓘᒼᓑᓘᓛᓝᓌᓞᓝ");
			this.e.Size = new Size(208, 21);
			this.e.TabIndex = 4;
			base.AcceptButton = this.b;
			base.CancelButton = this.a;
			base.ClientSize = new Size(294, 292);
			base.Controls.Add(this.a);
			base.Controls.Add(this.e);
			base.Controls.Add(this.d);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.f);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.d);
			base.Controls.Add(this.b);
			base.Controls.Add(this.g);
			base.Controls.Add(this.e);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Icon = (Icon)componentResourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒷᓎᓠᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒯᓘᓛᓖ");
			this.Text = global::a.a("ᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍ");
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0006A864 File Offset: 0x00068A64
		private string a(int A_1)
		{
			string text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + A_1;
			foreach (object obj in this.a.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(uicommand.Key, text, true) == 0)
				{
					return this.a(A_1 + 1);
				}
			}
			return text;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0006A8F4 File Offset: 0x00068AF4
		internal UICommand a(UICommandManager A_1, ImageList A_2, ImageList A_3)
		{
			this.a = A_1;
			this.a = A_2;
			this.b = A_3;
			base.ShowDialog();
			if (base.DialogResult == DialogResult.OK)
			{
				UICommand uicommand = new UICommand(this.b.Text);
				uicommand.Text = this.a.Text;
				uicommand.CommandType = (CommandType)this.a.SelectedItem;
				ON on = (ON)this.c.SelectedItem;
				uicommand.ImageIndex = (int)on.Object;
				on = (ON)this.d.SelectedItem;
				uicommand.LargeImageIndex = (int)on.Object;
				uicommand.Shortcut = (Shortcut)this.e.SelectedItem;
				if (this.b.SelectedItem != null)
				{
					uicommand.CategoryName = ((UICommandCategory)((ON)this.b.SelectedItem).Object).CategoryName;
				}
				return uicommand;
			}
			return null;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0006A9F0 File Offset: 0x00068BF0
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.a.Items.Add(CommandType.ColorPickerCommand);
			this.a.Items.Add(CommandType.ComboBoxCommand);
			this.a.Items.Add(CommandType.Command);
			this.a.Items.Add(CommandType.ControlContainer);
			this.a.Items.Add(CommandType.ControlPopup);
			this.a.Items.Add(CommandType.FontPickerCommand);
			this.a.Items.Add(CommandType.Label);
			this.a.Items.Add(CommandType.MdiList);
			this.a.Items.Add(CommandType.Separator);
			this.a.Items.Add(CommandType.TextBoxCommand);
			this.a.Items.Add(CommandType.ToggleButton);
			this.a.SelectedIndex = 2;
			Array values = Enum.GetValues(typeof(Shortcut));
			foreach (object item in values)
			{
				this.e.Items.Add(item);
			}
			this.e.SelectedItem = Shortcut.None;
			this.c();
			this.b();
			if (this.a != null)
			{
				this.b.Text = this.a(0);
				foreach (object obj in this.a.Categories)
				{
					UICommandCategory uicommandCategory = (UICommandCategory)obj;
					this.b.Items.Add(new ON(uicommandCategory, uicommandCategory.CategoryName));
				}
				this.b.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
				this.b.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			}
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x0006AC40 File Offset: 0x00068E40
		private void b()
		{
			this.d.Items.Add(new ON(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.b != null)
			{
				for (int i = 0; i < this.b.Images.Count; i++)
				{
					this.d.Items.Add(new ON(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
				}
			}
			this.d.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.d.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.d.SelectedIndex = 0;
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0006AD08 File Offset: 0x00068F08
		private void c()
		{
			this.c.Items.Add(new ON(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					this.c.Items.Add(new ON(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
				}
			}
			this.c.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.c.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.c.SelectedIndex = 0;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0006ADD0 File Offset: 0x00068FD0
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			Rectangle bounds = A_2.Bounds;
			Rectangle rectangle = new Rectangle(bounds.Left + 1, bounds.Top + 1, 18, bounds.Height - 2);
			Brush brush = new SolidBrush(A_2.BackColor);
			A_2.Graphics.FillRectangle(brush, A_2.Bounds);
			A_2.Graphics.FillRectangle(Brushes.White, rectangle);
			brush.Dispose();
			rectangle = JNSBD.a(A_2.Graphics, SystemPens.WindowFrame, rectangle);
			string text = global::a.a("");
			ON on = (ON)((ComboBox)A_1).Items[A_2.Index];
			int num = (int)on.Object;
			if (num < 0)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				if (this.a != null)
				{
					A_2.Graphics.DrawImage(this.a.Images[num], rectangle, 0, 0, this.a.ImageSize.Width, this.a.ImageSize.Height, GraphicsUnit.Pixel);
				}
				text = global::a.a("ᒲᓖᓊᓐᓎᓄ") + num + global::a.a("ᓆ");
			}
			if (text.Length > 0)
			{
				rectangle = new Rectangle(rectangle.Right + 1, bounds.Top, bounds.Width - rectangle.Width - 2, bounds.Height);
				StringFormat stringFormat = new StringFormat(StringFormatFlags.NoWrap);
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Center;
				Brush brush2 = new SolidBrush(A_2.ForeColor);
				A_2.Graphics.DrawString(text, A_2.Font, brush2, rectangle, stringFormat);
				brush2.Dispose();
			}
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0006AF94 File Offset: 0x00069194
		private void b(object A_1, DrawItemEventArgs A_2)
		{
			Rectangle bounds = A_2.Bounds;
			Rectangle rectangle = new Rectangle(bounds.Left + 1, bounds.Top + 1, 18, bounds.Height - 2);
			Brush brush = new SolidBrush(A_2.BackColor);
			A_2.Graphics.FillRectangle(brush, A_2.Bounds);
			A_2.Graphics.FillRectangle(Brushes.White, rectangle);
			brush.Dispose();
			rectangle = JNSBD.a(A_2.Graphics, SystemPens.WindowFrame, rectangle);
			string text = global::a.a("");
			ON on = (ON)((ComboBox)A_1).Items[A_2.Index];
			int num = (int)on.Object;
			if (num < 0)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				if (this.b != null)
				{
					A_2.Graphics.DrawImage(this.b.Images[num], rectangle, 0, 0, this.b.ImageSize.Width, this.b.ImageSize.Height, GraphicsUnit.Pixel);
				}
				text = global::a.a("ᒲᓖᓊᓐᓎᓄ") + num + global::a.a("ᓆ");
			}
			if (text.Length > 0)
			{
				rectangle = new Rectangle(rectangle.Right + 1, bounds.Top, bounds.Width - rectangle.Width - 2, bounds.Height);
				StringFormat stringFormat = new StringFormat(StringFormatFlags.NoWrap);
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Center;
				Brush brush2 = new SolidBrush(A_2.ForeColor);
				A_2.Graphics.DrawString(text, A_2.Font, brush2, rectangle, stringFormat);
				brush2.Dispose();
			}
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0006B158 File Offset: 0x00069358
		private void a(object A_1, EventArgs A_2)
		{
			string text = this.b.Text;
			if (text.Length <= 0)
			{
				MessageBox.Show(this, global::a.a("ᓂᓘᓞᒉᓖᓞᓜᓝᒉᓜᓙᓎᓌᓒᓏᓢᒉᓊᒉᓔᓎᓢᒉᓏᓘᓛᒉᓝᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍ"), global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᒴᓎᓢ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				this.b.Focus();
				base.DialogResult = DialogResult.None;
				return;
			}
			if (!this.a.b(null, text))
			{
				string text2 = string.Format(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒉᓒᓗᒉᓝᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒗ"), text);
				MessageBox.Show(this, text2, global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᒴᓎᓢ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				this.b.Focus();
				base.DialogResult = DialogResult.None;
				return;
			}
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x040006D8 RID: 1752
		private ImageList a;

		// Token: 0x040006D9 RID: 1753
		private ImageList b;

		// Token: 0x040006DA RID: 1754
		private UICommandManager a;

		// Token: 0x040006DB RID: 1755
		private ComboBox a;

		// Token: 0x040006DC RID: 1756
		private Label a;

		// Token: 0x040006DD RID: 1757
		private Label b;

		// Token: 0x040006DE RID: 1758
		private Label c;

		// Token: 0x040006DF RID: 1759
		private Label d;

		// Token: 0x040006E0 RID: 1760
		private ComboBox b;

		// Token: 0x040006E1 RID: 1761
		private TextBox a;

		// Token: 0x040006E2 RID: 1762
		private TextBox b;

		// Token: 0x040006E3 RID: 1763
		private ComboBox c;

		// Token: 0x040006E4 RID: 1764
		private Label e;

		// Token: 0x040006E5 RID: 1765
		private Label f;

		// Token: 0x040006E6 RID: 1766
		private ComboBox d;

		// Token: 0x040006E7 RID: 1767
		private Button a;

		// Token: 0x040006E8 RID: 1768
		private Button b;

		// Token: 0x040006E9 RID: 1769
		private Label g;

		// Token: 0x040006EA RID: 1770
		private ComboBox e;
	}
}
