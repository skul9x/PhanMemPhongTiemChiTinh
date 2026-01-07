using System;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000109 RID: 265
	internal partial class JNSBU : Form
	{
		// Token: 0x06001821 RID: 6177 RVA: 0x00095890 File Offset: 0x00093A90
		private void a()
		{
			this.a = new Panel();
			this.c = new ComboBox();
			this.e = new Label();
			this.a = new Label();
			this.d = new Label();
			this.a = new RadioButton();
			this.b = new ComboBox();
			this.b = new RadioButton();
			this.a = new TextBox();
			this.c = new RadioButton();
			this.c = new Label();
			this.a = new CheckBox();
			this.b = new Label();
			this.a = new ComboBox();
			this.a = new Button();
			this.b = new Button();
			this.c = new Button();
			this.d = new Button();
			this.b = new Panel();
			this.b = new CheckBox();
			this.f = new Label();
			this.b = new TextBox();
			this.g = new Label();
			this.d = new ComboBox();
			this.h = new Label();
			this.e = new ComboBox();
			this.i = new Label();
			this.a.SuspendLayout();
			this.b.SuspendLayout();
			base.SuspendLayout();
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.d);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Location = new Point(12, 12);
			this.a.Name = global::a.a("ᓙᓗᓕᒼᓝᓎᓙᒙ");
			this.a.Size = new Size(420, 145);
			this.a.TabIndex = 0;
			this.a.Visible = false;
			this.c.FormattingEnabled = true;
			this.c.ItemHeight = 13;
			this.c.Location = new Point(226, 112);
			this.c.Name = global::a.a("ᓌᓋᓘᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.c.Size = new Size(185, 21);
			this.c.TabIndex = 17;
			this.c.SelectedIndexChanged += this.o;
			this.c.TextChanged += this.o;
			this.e.Location = new Point(160, 92);
			this.e.Name = global::a.a("ᓕᓋᓕᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.e.Size = new Size(171, 17);
			this.e.TabIndex = 16;
			this.e.Text = global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.a.Location = new Point(14, 10);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(368, 24);
			this.a.TabIndex = 8;
			this.a.Text = global::a.a("ᒬᓑᓘᓘᓜᓎᒉᓠᓑᓊᓝᒉᓔᓒᓗᓍᒉᓘᓏᒉᓌᓘᓕᓞᓖᓗᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓊᓍᓍᒗ");
			this.d.Location = new Point(145, 68);
			this.d.Name = global::a.a("ᓕᓋᓕᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.d.Size = new Size(80, 16);
			this.d.TabIndex = 14;
			this.d.Text = global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.a.AutoSize = true;
			this.a.Location = new Point(29, 83);
			this.a.Name = global::a.a("ᓘᓙᓝᒼᓎᓕᓎᓌᓝᓘᓛ");
			this.a.Size = new Size(64, 17);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᓘᓛ");
			this.a.UseVisualStyleBackColor = true;
			this.a.CheckedChanged += this.b;
			this.b.FormattingEnabled = true;
			this.b.ItemHeight = 13;
			this.b.Location = new Point(226, 65);
			this.b.Name = global::a.a("ᓌᓋᓘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.b.Size = new Size(185, 21);
			this.b.TabIndex = 15;
			this.b.SelectedIndexChanged += this.e;
			this.b.TextChanged += this.f;
			this.b.AutoSize = true;
			this.b.Location = new Point(29, 60);
			this.b.Name = global::a.a("ᓘᓙᓝᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜ");
			this.b.Size = new Size(96, 17);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒉᒿᓊᓕᓞᓎᓜ");
			this.b.UseVisualStyleBackColor = true;
			this.b.CheckedChanged += this.b;
			this.a.Location = new Point(226, 66);
			this.a.Name = global::a.a("ᓝᓡᓝᒴᓎᓢ");
			this.a.Size = new Size(185, 20);
			this.a.TabIndex = 13;
			this.a.Visible = false;
			this.a.TextChanged += this.p;
			this.c.AutoSize = true;
			this.c.Checked = true;
			this.c.Location = new Point(29, 37);
			this.c.Name = global::a.a("ᓘᓙᓝᒼᓒᓗᓐᓕᓎᒿᓊᓕᓞᓎ");
			this.c.Size = new Size(84, 17);
			this.c.TabIndex = 0;
			this.c.TabStop = true;
			this.c.Text = global::a.a("ᒼᓒᓗᓐᓕᓎᒉᒿᓊᓕᓞᓎ");
			this.c.UseVisualStyleBackColor = true;
			this.c.CheckedChanged += this.b;
			this.c.Location = new Point(145, 70);
			this.c.Name = global::a.a("ᓕᓋᓕᒴᓎᓢ");
			this.c.Size = new Size(40, 16);
			this.c.TabIndex = 12;
			this.c.Text = global::a.a("ᒴᓎᓢᒣ");
			this.c.Visible = false;
			this.a.AutoSize = true;
			this.a.Checked = true;
			this.a.CheckState = CheckState.Checked;
			this.a.Location = new Point(148, 92);
			this.a.Name = global::a.a("ᓌᓑᓔᒾᓜᓎᒱᓎᓊᓍᓎᓛᒼᓎᓕᓎᓌᓝᓘᓛ");
			this.a.Size = new Size(119, 17);
			this.a.TabIndex = 9;
			this.a.Text = global::a.a("ᒾᓜᓎᒱᓎᓊᓍᓎᓛᒼᓎᓕᓎᓌᓝᓘᓛ");
			this.a.UseVisualStyleBackColor = true;
			this.a.CheckedChanged += this.c;
			this.b.Location = new Point(145, 40);
			this.b.Name = global::a.a("ᓕᓋᓕᒫᓘᓞᓗᓍᒶᓘᓍᓎ");
			this.b.Size = new Size(80, 16);
			this.b.TabIndex = 10;
			this.b.Text = global::a.a("ᒫᓘᓞᓗᓍᒶᓘᓍᓎᒣ");
			this.b.Visible = false;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.ItemHeight = 13;
			this.a.Location = new Point(226, 39);
			this.a.Name = global::a.a("ᓌᓋᓘᒫᓘᓞᓗᓍᒶᓘᓍᓎ");
			this.a.Size = new Size(185, 21);
			this.a.TabIndex = 11;
			this.a.Visible = false;
			this.a.SelectedIndexChanged += this.d;
			this.a.Enabled = false;
			this.a.Location = new Point(94, 163);
			this.a.Name = global::a.a("ᓋᓝᓗᒹᓛᓎᓟᓒᓘᓞᓜ");
			this.a.Size = new Size(80, 26);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒥᒉᒹᓛᓎᓟᓒᓘᓞᓜ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.g;
			this.b.Location = new Point(180, 163);
			this.b.Name = global::a.a("ᓋᓝᓗᒷᓎᓡᓝ");
			this.b.Size = new Size(80, 26);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒷᓎᓡᓝᒉᒧ");
			this.b.UseVisualStyleBackColor = true;
			this.b.Click += this.h;
			this.c.Location = new Point(266, 163);
			this.c.Name = global::a.a("ᓋᓝᓗᒯᓒᓗᓒᓜᓑ");
			this.c.Size = new Size(80, 26);
			this.c.TabIndex = 3;
			this.c.Text = global::a.a("ᒯᓒᓗᓒᓜᓑ");
			this.c.UseVisualStyleBackColor = true;
			this.c.Click += this.i;
			this.d.Location = new Point(352, 163);
			this.d.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.d.Size = new Size(80, 26);
			this.d.TabIndex = 4;
			this.d.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.d.UseVisualStyleBackColor = true;
			this.d.Click += this.j;
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.f);
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.g);
			this.b.Controls.Add(this.d);
			this.b.Controls.Add(this.h);
			this.b.Controls.Add(this.e);
			this.b.Controls.Add(this.i);
			this.b.Location = new Point(12, 12);
			this.b.Name = global::a.a("ᓙᓗᓕᒼᓝᓎᓙᒚ");
			this.b.Size = new Size(420, 145);
			this.b.TabIndex = 5;
			this.b.Visible = false;
			this.b.CheckAlign = ContentAlignment.MiddleRight;
			this.b.Checked = true;
			this.b.CheckState = CheckState.Checked;
			this.b.Location = new Point(243, 115);
			this.b.Name = global::a.a("ᓌᓑᓎᓌᓔᒫᓘᓡᒚ");
			this.b.Size = new Size(72, 16);
			this.b.TabIndex = 15;
			this.b.Text = global::a.a("ᒿᓒᓜᓒᓋᓕᓎ");
			this.b.CheckedChanged += this.n;
			this.f.Location = new Point(14, 12);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.f.Size = new Size(328, 16);
			this.f.TabIndex = 14;
			this.f.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒣ");
			this.b.Location = new Point(131, 34);
			this.b.Name = global::a.a("ᓝᓡᓝᒬᓊᓙᓝᓒᓘᓗ");
			this.b.Size = new Size(272, 20);
			this.b.TabIndex = 9;
			this.b.TextChanged += this.k;
			this.g.Location = new Point(43, 36);
			this.g.Name = global::a.a("ᓕᓋᓕᒬᓊᓙᓝᓒᓘᓗ");
			this.g.Size = new Size(48, 16);
			this.g.TabIndex = 8;
			this.g.Text = global::a.a("ᒏᒬᓊᓙᓝᓒᓘᓗᒣ");
			this.d.DropDownStyle = ComboBoxStyle.DropDownList;
			this.d.FormattingEnabled = true;
			this.d.ItemHeight = 13;
			this.d.Location = new Point(131, 58);
			this.d.Name = global::a.a("ᓌᓋᓘᒬᓘᓕᓞᓖᓗᒽᓢᓙᓎ");
			this.d.Size = new Size(184, 21);
			this.d.TabIndex = 11;
			this.d.SelectedIndexChanged += this.l;
			this.h.Location = new Point(43, 60);
			this.h.Name = global::a.a("ᓕᓋᓕᒬᓘᓕᓞᓖᓗᒽᓢᓙᓎ");
			this.h.Size = new Size(80, 16);
			this.h.TabIndex = 10;
			this.h.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒏᒽᓢᓙᓎᒣ");
			this.e.DropDownStyle = ComboBoxStyle.DropDownList;
			this.e.FormattingEnabled = true;
			this.e.ItemHeight = 13;
			this.e.Location = new Point(131, 82);
			this.e.Name = global::a.a("ᓌᓋᓘᒮᓍᓒᓝᒽᓢᓙᓎ");
			this.e.Size = new Size(184, 21);
			this.e.TabIndex = 13;
			this.e.SelectedIndexChanged += this.m;
			this.i.Location = new Point(43, 84);
			this.i.Name = global::a.a("ᓕᓋᓕᒮᓍᓒᓝᒽᓢᓙᓎ");
			this.i.Size = new Size(80, 16);
			this.i.TabIndex = 12;
			this.i.Text = global::a.a("ᒏᒮᓍᓒᓝᒽᓢᓙᓎᒣ");
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(438, 198);
			base.ControlBox = false;
			base.Controls.Add(this.d);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Name = global::a.a("ᒪᓍᓍᒬᓘᓕᓞᓖᓗᓀᓒᓣᓊᓛᓍᒮᓡ");
			this.Text = global::a.a("ᒪᓍᓍᒉᒬᓘᓕᓞᓖᓗ");
			base.Load += this.a;
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.b.ResumeLayout(false);
			this.b.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000969D0 File Offset: 0x00094BD0
		internal JNSBU()
		{
			this.a();
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000969E5 File Offset: 0x00094BE5
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x000969E8 File Offset: 0x00094BE8
		internal GridEXColumn a(GridEXTable A_1, string A_2, Form A_3)
		{
			base.StartPosition = FormStartPosition.CenterParent;
			this.a = new GridEXColumn();
			this.a.Key = A_2;
			this.a.a(A_1.Columns);
			this.a.Text = A_2;
			this.a(A_1);
			this.a = A_1;
			JNSBU.a(this.a, typeof(ColumnBoundMode), ColumnBoundMode.Bound);
			this.b();
			this.b(0);
			JNSBU.a(this.a, typeof(ColumnBoundMode), this.a.BoundMode);
			JNSBU.a(this.e, typeof(EditType), this.a.EditType);
			JNSBU.a(this.d, typeof(ColumnType), this.a.ColumnType);
			if (A_1.GridEX is GridEXDropDown)
			{
				this.i.Visible = false;
				this.e.Visible = false;
				this.a.Visible = false;
			}
			this.b(0);
			if (base.ShowDialog(A_3) == DialogResult.OK)
			{
				if (this.a.ActAsSelector)
				{
					this.a.Width = 20;
				}
				this.a.Visible = this.b.Checked;
				return this.a;
			}
			return null;
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x00096B50 File Offset: 0x00094D50
		private static void a(ComboBox A_0, Type A_1, object A_2)
		{
			A_0.Items.Clear();
			Array values = Enum.GetValues(A_1);
			foreach (object item in values)
			{
				A_0.Items.Add(item);
			}
			A_0.SelectedItem = A_2;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00096BC0 File Offset: 0x00094DC0
		private void b(object A_1, EventArgs A_2)
		{
			this.b();
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x00096BC8 File Offset: 0x00094DC8
		private void b()
		{
			this.a(this.a);
			this.a.ActAsSelector = this.a.Checked;
			this.a.MultipleValues = this.b.Checked;
			this.a.BoundMode = (ColumnBoundMode)this.a.SelectedItem;
			this.a.Visible = this.a.ActAsSelector;
			this.b.Visible = !this.a.ActAsSelector;
			this.a.Visible = !this.a.ActAsSelector;
			this.c.Visible = (this.a.BoundMode != ColumnBoundMode.Bound && !this.a.ActAsSelector);
			this.a.Visible = (this.a.BoundMode != ColumnBoundMode.Bound && !this.a.ActAsSelector);
			this.d.Visible = (this.a.BoundMode == ColumnBoundMode.Bound && !this.a.ActAsSelector);
			this.b.Visible = (this.a.BoundMode == ColumnBoundMode.Bound && !this.a.ActAsSelector);
			this.e.Visible = this.a.MultipleValues;
			this.c.Visible = this.a.MultipleValues;
			this.e();
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x00096D46 File Offset: 0x00094F46
		private int c()
		{
			if (this.a.ActAsSelector)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x00096D58 File Offset: 0x00094F58
		private Panel a(int A_1)
		{
			switch (A_1)
			{
			case 0:
				return this.a;
			case 1:
				return this.b;
			default:
				return null;
			}
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x00096D86 File Offset: 0x00094F86
		private int d()
		{
			return this.a;
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x00096D90 File Offset: 0x00094F90
		private void b(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 > this.c())
			{
				A_1 = this.c();
			}
			if (this.a != A_1)
			{
				if (this.a(this.a) != null)
				{
					this.a(this.a).Visible = false;
				}
				this.a = A_1;
				if (this.a == 1)
				{
					this.b.Text = this.a.Caption;
					this.e.SelectedItem = this.a.EditType;
					this.d.SelectedItem = this.a.ColumnType;
				}
				if (this.a(this.a) != null)
				{
					this.a(this.a).Visible = true;
				}
				this.e();
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x00096E63 File Offset: 0x00095063
		private void e()
		{
			this.a.Enabled = (this.a > 0);
			this.b.Enabled = (this.a < this.c());
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x00096E94 File Offset: 0x00095094
		private void a(GridEXTable A_1)
		{
			if (this.a == null || this.a.MultipleValues != this.a)
			{
				this.a = this.a.MultipleValues;
				this.b.Items.Clear();
				this.b.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
				PropertyDescriptor[] array = A_1.a(!this.a.MultipleValues, this.a.MultipleValues);
				if (array != null)
				{
					foreach (PropertyDescriptor item in array)
					{
						this.b.Items.Add(item);
					}
				}
			}
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x00096F3B File Offset: 0x0009513B
		private void c(object A_1, EventArgs A_2)
		{
			this.a.UseHeaderSelector = this.a.Checked;
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x00096F53 File Offset: 0x00095153
		private void d(object A_1, EventArgs A_2)
		{
			this.a.BoundMode = (ColumnBoundMode)this.a.SelectedItem;
			this.b();
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x00096F76 File Offset: 0x00095176
		private void e(object A_1, EventArgs A_2)
		{
			this.f(A_1, A_2);
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x00096F80 File Offset: 0x00095180
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a.BoundMode == ColumnBoundMode.Bound)
			{
				this.a.DataMember = this.b.Text;
				this.a.Key = this.a.DataMember;
				int num = this.b.FindStringExact(this.b.Text);
				if (num != -1)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)this.b.Items[num];
					if (propertyDescriptor.PropertyType == typeof(byte[]))
					{
						this.a.ColumnType = ColumnType.BoundImage;
						this.a.EditType = EditType.NoEdit;
						this.a.FormatString = global::a.a("");
					}
					else if (propertyDescriptor.PropertyType == typeof(DateTime))
					{
						this.a.ColumnType = ColumnType.Text;
						this.a.FormatString = global::a.a("ᓍ");
						this.a.EditType = EditType.CalendarCombo;
					}
					else if (propertyDescriptor.PropertyType == typeof(bool))
					{
						this.a.ColumnType = ColumnType.CheckBox;
						this.a.EditType = EditType.CheckBox;
						this.a.FormatString = global::a.a("");
					}
					else
					{
						this.a.ColumnType = ColumnType.Text;
						this.a.EditType = EditType.TextBox;
						this.a.FormatString = global::a.a("");
					}
					if (this.a.MultipleValues)
					{
						this.a(propertyDescriptor);
					}
					this.a.Caption = Regex.Replace(propertyDescriptor.DisplayName, global::a.a("ᒑᓅᓙᓤᒵᓕᓦᒒᒑᓅᓙᓤᒵᓞᓦᒒᓥᓈᒔ"), global::a.a("ᒍᒚᒉᒍᒛ"));
					return;
				}
				this.a.Caption = this.a.DataMember;
			}
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x00097148 File Offset: 0x00095348
		private void a(PropertyDescriptor A_1)
		{
			this.c.Items.Clear();
			GridEXTable gridEXTable = new GridEXTable();
			gridEXTable.DataMember = A_1.Name;
			this.a.ChildTables.Add(gridEXTable);
			gridEXTable.l();
			this.a.ChildTables.Remove(gridEXTable);
			this.c.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			foreach (object obj in gridEXTable.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				this.c.Items.Add(gridEXColumn.DataMember);
			}
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x00097210 File Offset: 0x00095410
		private void g(object A_1, EventArgs A_2)
		{
			if (this.d() > 0)
			{
				this.b(this.d() - 1);
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x00097229 File Offset: 0x00095429
		private void h(object A_1, EventArgs A_2)
		{
			if (this.d() < this.c())
			{
				this.b(this.d() + 1);
			}
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00097247 File Offset: 0x00095447
		private void i(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x00097250 File Offset: 0x00095450
		private void j(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00097259 File Offset: 0x00095459
		private void k(object A_1, EventArgs A_2)
		{
			this.a.Caption = this.b.Text;
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x00097271 File Offset: 0x00095471
		private void l(object A_1, EventArgs A_2)
		{
			this.a.ColumnType = (ColumnType)this.d.SelectedItem;
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0009728E File Offset: 0x0009548E
		private void m(object A_1, EventArgs A_2)
		{
			this.a.EditType = (EditType)this.e.SelectedItem;
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x000972AB File Offset: 0x000954AB
		private void n(object A_1, EventArgs A_2)
		{
			this.a.Visible = this.b.Visible;
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x000972C3 File Offset: 0x000954C3
		private void o(object A_1, EventArgs A_2)
		{
			this.a.MultipleValueDataMember = this.c.Text;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x000972DB File Offset: 0x000954DB
		private void p(object A_1, EventArgs A_2)
		{
			this.a.Key = this.a.Text;
		}

		// Token: 0x0400094C RID: 2380
		private Panel a;

		// Token: 0x0400094D RID: 2381
		private RadioButton a;

		// Token: 0x0400094E RID: 2382
		private RadioButton b;

		// Token: 0x0400094F RID: 2383
		private RadioButton c;

		// Token: 0x04000950 RID: 2384
		private Label a;

		// Token: 0x04000951 RID: 2385
		private Button a;

		// Token: 0x04000952 RID: 2386
		private Button b;

		// Token: 0x04000953 RID: 2387
		private Button c;

		// Token: 0x04000954 RID: 2388
		private Button d;

		// Token: 0x04000955 RID: 2389
		private CheckBox a;

		// Token: 0x04000956 RID: 2390
		private Panel b;

		// Token: 0x04000957 RID: 2391
		private Label b;

		// Token: 0x04000958 RID: 2392
		private ComboBox a;

		// Token: 0x04000959 RID: 2393
		private TextBox a;

		// Token: 0x0400095A RID: 2394
		private Label c;

		// Token: 0x0400095B RID: 2395
		private Label d;

		// Token: 0x0400095C RID: 2396
		private ComboBox b;

		// Token: 0x0400095D RID: 2397
		private ComboBox c;

		// Token: 0x0400095E RID: 2398
		private Label e;

		// Token: 0x0400095F RID: 2399
		private CheckBox b;

		// Token: 0x04000960 RID: 2400
		private Label f;

		// Token: 0x04000961 RID: 2401
		private TextBox b;

		// Token: 0x04000962 RID: 2402
		private Label g;

		// Token: 0x04000963 RID: 2403
		private ComboBox d;

		// Token: 0x04000964 RID: 2404
		private Label h;

		// Token: 0x04000965 RID: 2405
		private ComboBox e;

		// Token: 0x04000966 RID: 2406
		private Label i;

		// Token: 0x04000967 RID: 2407
		private GridEXColumn a;

		// Token: 0x04000968 RID: 2408
		private GridEXTable a;

		// Token: 0x04000969 RID: 2409
		private bool a;

		// Token: 0x0400096A RID: 2410
		private int a = -1;
	}
}
