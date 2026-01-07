using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000098 RID: 152
	public partial class RecurrenceForm : Form
	{
		// Token: 0x06000D5E RID: 3422 RVA: 0x00062623 File Offset: 0x00060823
		public RecurrenceForm()
		{
			this.a();
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00062650 File Offset: 0x00060850
		private void a()
		{
			this.f = new GroupBox();
			this.a = new DateTimePicker();
			this.a = new Label();
			this.b = new Label();
			this.b = new DateTimePicker();
			this.d = new DateTimePicker();
			this.c = new DateTimePicker();
			this.c = new GroupBox();
			this.b = new GroupBox();
			this.a = new CheckBox();
			this.c = new TextBox();
			this.b = new CheckBox();
			this.c = new CheckBox();
			this.d = new CheckBox();
			this.e = new CheckBox();
			this.g = new CheckBox();
			this.f = new CheckBox();
			this.d = new Label();
			this.e = new Label();
			this.f = new RadioButton();
			this.a = new RadioButton();
			this.h = new RadioButton();
			this.k = new RadioButton();
			this.e = new GroupBox();
			this.f = new TextBox();
			this.f = new Label();
			this.a = new ComboBox();
			this.b = new ComboBox();
			this.d = new TextBox();
			this.g = new Label();
			this.e = new TextBox();
			this.i = new RadioButton();
			this.j = new RadioButton();
			this.h = new Label();
			this.i = new Label();
			this.g = new GroupBox();
			this.c = new ComboBox();
			this.g = new TextBox();
			this.k = new Label();
			this.l = new RadioButton();
			this.d = new ComboBox();
			this.m = new RadioButton();
			this.e = new ComboBox();
			this.f = new ComboBox();
			this.a = new GroupBox();
			this.b = new TextBox();
			this.b = new RadioButton();
			this.g = new RadioButton();
			this.l = new Label();
			this.n = new RadioButton();
			this.b = new Button();
			this.a = new Button();
			this.d = new GroupBox();
			this.a = new TextBox();
			this.c = new RadioButton();
			this.c = new Label();
			this.d = new RadioButton();
			this.e = new RadioButton();
			this.j = new Label();
			this.c = new Button();
			this.f.SuspendLayout();
			this.c.SuspendLayout();
			this.b.SuspendLayout();
			this.e.SuspendLayout();
			this.g.SuspendLayout();
			this.a.SuspendLayout();
			this.d.SuspendLayout();
			base.SuspendLayout();
			this.f.Controls.Add(this.a);
			this.f.Controls.Add(this.a);
			this.f.Controls.Add(this.b);
			this.f.Controls.Add(this.b);
			this.f.FlatStyle = FlatStyle.System;
			this.f.Location = new Point(8, 8);
			this.f.Name = global::a.a("ᓐᓛᓋᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓒᓖᓎ");
			this.f.Size = new Size(472, 48);
			this.f.TabIndex = 0;
			this.f.TabStop = false;
			this.f.Text = global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒉᒽᓒᓖᓎᒣ");
			this.a.CustomFormat = global::a.a("ᓑᓑᒣᓖᓖᒉᓝᓝ");
			this.a.Format = DateTimePickerFormat.Custom;
			this.a.Location = new Point(45, 20);
			this.a.Name = global::a.a("ᓍᓝᓙᒼᓝᓊᓛᓝᒽᓒᓖᓎ");
			this.a.ShowUpDown = true;
			this.a.Size = new Size(100, 21);
			this.a.TabIndex = 3;
			this.a.Value = new DateTime(2004, 2, 15, 0, 0, 0, 0);
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 24);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(31, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒼᓝᓊᓛᓝᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(166, 24);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(25, 13);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒮᓗᓍᒣ");
			this.b.CustomFormat = global::a.a("ᓑᓑᒣᓖᓖᒉᓝᓝ");
			this.b.Format = DateTimePickerFormat.Custom;
			this.b.Location = new Point(198, 20);
			this.b.Name = global::a.a("ᓍᓝᓙᒮᓗᓍᒽᓒᓖᓎ");
			this.b.ShowUpDown = true;
			this.b.Size = new Size(100, 21);
			this.b.TabIndex = 1;
			this.b.Value = new DateTime(2004, 2, 15, 0, 0, 0, 0);
			this.d.Enabled = false;
			this.d.Format = DateTimePickerFormat.Short;
			this.d.Location = new Point(292, 78);
			this.d.Name = global::a.a("ᓍᓝᓙᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓗᓍᒭᓊᓝᓎ");
			this.d.Size = new Size(172, 21);
			this.d.TabIndex = 0;
			this.d.Value = new DateTime(2004, 2, 15, 0, 0, 0, 0);
			this.c.Format = DateTimePickerFormat.Short;
			this.c.Location = new Point(44, 20);
			this.c.Name = global::a.a("ᓍᓝᓙᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒼᓝᓊᓛᓝ");
			this.c.Size = new Size(156, 21);
			this.c.TabIndex = 3;
			this.c.Value = new DateTime(2004, 2, 15, 0, 0, 0, 0);
			this.c.ValueChanged += this.i;
			this.c.Controls.Add(this.b);
			this.c.Controls.Add(this.f);
			this.c.Controls.Add(this.a);
			this.c.Controls.Add(this.h);
			this.c.Controls.Add(this.k);
			this.c.Controls.Add(this.e);
			this.c.Controls.Add(this.g);
			this.c.Controls.Add(this.a);
			this.c.FlatStyle = FlatStyle.System;
			this.c.Location = new Point(8, 64);
			this.c.Name = global::a.a("ᓐᓛᓋᒹᓊᓝᓝᓎᓛᓗ");
			this.c.Size = new Size(472, 120);
			this.c.TabIndex = 1;
			this.c.TabStop = false;
			this.c.Text = global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒉᒹᓊᓝᓝᓎᓛᓗ");
			this.b.Controls.Add(this.a);
			this.b.Controls.Add(this.c);
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.c);
			this.b.Controls.Add(this.d);
			this.b.Controls.Add(this.e);
			this.b.Controls.Add(this.g);
			this.b.Controls.Add(this.f);
			this.b.Controls.Add(this.d);
			this.b.Controls.Add(this.e);
			this.b.FlatStyle = FlatStyle.System;
			this.b.Location = new Point(100, 12);
			this.b.Name = global::a.a("ᓐᓛᓋᓀᓎᓎᓔᓕᓢᒹᓊᓝᓝᓎᓛᓗ");
			this.b.Size = new Size(364, 100);
			this.b.TabIndex = 5;
			this.b.TabStop = false;
			this.a.FlatStyle = FlatStyle.System;
			this.a.Location = new Point(96, 48);
			this.a.Name = global::a.a("ᓌᓑᓔᒶᓘᓗᓍᓊᓢ");
			this.a.Size = new Size(64, 16);
			this.a.TabIndex = 3;
			this.a.Text = global::a.a("ᒶᓘᓗᓍᓊᓢ");
			this.c.Location = new Point(84, 16);
			this.c.Name = global::a.a("ᓝᓡᓝᓀᓎᓎᓔᓕᓢᒲᓗᓝᓎᓛᓟᓊᓕ");
			this.c.Size = new Size(32, 21);
			this.c.TabIndex = 2;
			this.c.Text = global::a.a("ᒚ");
			this.c.TextAlign = HorizontalAlignment.Right;
			this.b.FlatStyle = FlatStyle.System;
			this.b.Location = new Point(184, 48);
			this.b.Name = global::a.a("ᓌᓑᓔᒽᓞᓎᓜᓍᓊᓢ");
			this.b.Size = new Size(64, 16);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒽᓞᓎᓜᓍᓊᓢ");
			this.c.FlatStyle = FlatStyle.System;
			this.c.Location = new Point(272, 48);
			this.c.Name = global::a.a("ᓌᓑᓔᓀᓎᓍᓗᓎᓜᓍᓊᓢ");
			this.c.Size = new Size(80, 16);
			this.c.TabIndex = 3;
			this.c.Text = global::a.a("ᓀᓎᓍᓗᓎᓜᓍᓊᓢ");
			this.d.FlatStyle = FlatStyle.System;
			this.d.Location = new Point(8, 48);
			this.d.Name = global::a.a("ᓌᓑᓔᒼᓞᓗᓍᓊᓢ");
			this.d.Size = new Size(64, 16);
			this.d.TabIndex = 3;
			this.d.Text = global::a.a("ᒼᓞᓗᓍᓊᓢ");
			this.e.FlatStyle = FlatStyle.System;
			this.e.Location = new Point(8, 72);
			this.e.Name = global::a.a("ᓌᓑᓔᒽᓑᓞᓛᓜᓍᓊᓢ");
			this.e.Size = new Size(72, 16);
			this.e.TabIndex = 3;
			this.e.Text = global::a.a("ᒽᓑᓞᓛᓜᓍᓊᓢ");
			this.g.FlatStyle = FlatStyle.System;
			this.g.Location = new Point(184, 72);
			this.g.Name = global::a.a("ᓌᓑᓔᒼᓊᓝᓞᓛᓍᓊᓢ");
			this.g.Size = new Size(68, 16);
			this.g.TabIndex = 3;
			this.g.Text = global::a.a("ᒼᓊᓝᓞᓛᓍᓊᓢ");
			this.f.FlatStyle = FlatStyle.System;
			this.f.Location = new Point(96, 72);
			this.f.Name = global::a.a("ᓌᓑᓔᒯᓛᓒᓍᓊᓢ");
			this.f.Size = new Size(56, 16);
			this.f.TabIndex = 3;
			this.f.Text = global::a.a("ᒯᓛᓒᓍᓊᓢ");
			this.d.AutoSize = true;
			this.d.Location = new Point(8, 20);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.d.Size = new Size(66, 13);
			this.d.TabIndex = 4;
			this.d.Text = global::a.a("ᒻᓎᓌᓞᓛᓛᒉᓎᓟᓎᓛᓢ");
			this.e.AutoSize = true;
			this.e.Location = new Point(124, 20);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒢ");
			this.e.Size = new Size(60, 13);
			this.e.TabIndex = 4;
			this.e.Text = global::a.a("ᓠᓎᓎᓔᒑᓜᒒᒉᓘᓗᒣ");
			this.f.Checked = true;
			this.f.FlatStyle = FlatStyle.System;
			this.f.Location = new Point(8, 43);
			this.f.Name = global::a.a("ᓛᓍᓋᓀᓎᓎᓔᓕᓢ");
			this.f.Size = new Size(64, 16);
			this.f.TabIndex = 3;
			this.f.Text = global::a.a("ᓀᓎᓎᓔᓕᓢ");
			this.f.CheckedChanged += this.d;
			this.a.FlatStyle = FlatStyle.System;
			this.a.Location = new Point(8, 20);
			this.a.Name = global::a.a("ᓛᓍᓋᒭᓊᓒᓕᓢ");
			this.a.Size = new Size(64, 16);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒭᓊᓒᓕᓢ");
			this.a.CheckedChanged += this.c;
			this.h.FlatStyle = FlatStyle.System;
			this.h.Location = new Point(8, 66);
			this.h.Name = global::a.a("ᓛᓍᓋᒶᓘᓗᓝᓑᓕᓢ");
			this.h.Size = new Size(64, 16);
			this.h.TabIndex = 5;
			this.h.Text = global::a.a("ᒶᓘᓗᓝᓑᓕᓢ");
			this.h.CheckedChanged += this.e;
			this.k.FlatStyle = FlatStyle.System;
			this.k.Location = new Point(8, 89);
			this.k.Name = global::a.a("ᓛᓍᓋᓂᓎᓊᓛᓕᓢ");
			this.k.Size = new Size(64, 16);
			this.k.TabIndex = 5;
			this.k.Text = global::a.a("ᓂᓎᓊᓛᓕᓢ");
			this.k.CheckedChanged += this.f;
			this.e.Controls.Add(this.f);
			this.e.Controls.Add(this.f);
			this.e.Controls.Add(this.a);
			this.e.Controls.Add(this.b);
			this.e.Controls.Add(this.d);
			this.e.Controls.Add(this.g);
			this.e.Controls.Add(this.e);
			this.e.Controls.Add(this.i);
			this.e.Controls.Add(this.j);
			this.e.Controls.Add(this.h);
			this.e.Controls.Add(this.i);
			this.e.FlatStyle = FlatStyle.System;
			this.e.Location = new Point(100, 12);
			this.e.Name = global::a.a("ᓐᓛᓋᒶᓘᓗᓝᓑᓕᓢᒹᓊᓝᓝᓎᓛᓗ");
			this.e.Size = new Size(364, 100);
			this.e.TabIndex = 6;
			this.e.TabStop = false;
			this.e.Visible = false;
			this.f.Location = new Point(268, 50);
			this.f.Name = global::a.a("ᓝᓡᓝᒶᓘᓗᓝᓑᒷᓝᓑᒲᓗᓝᓎᓛᓟᓊᓕ");
			this.f.Size = new Size(32, 21);
			this.f.TabIndex = 2;
			this.f.Text = global::a.a("ᒚ");
			this.f.TextAlign = HorizontalAlignment.Right;
			this.f.AutoSize = true;
			this.f.FlatStyle = FlatStyle.System;
			this.f.Location = new Point(224, 54);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒟ");
			this.f.Size = new Size(44, 13);
			this.f.TabIndex = 6;
			this.f.Text = global::a.a("ᓘᓏᒉᓎᓟᓎᓛᓢ");
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(124, 50);
			this.a.Name = global::a.a("ᓌᓋᓘᒶᓘᓗᓝᓑᓕᓢᒭᓊᓢᓀᓎᓎᓔ");
			this.a.Size = new Size(96, 21);
			this.a.TabIndex = 5;
			this.b.DropDownStyle = ComboBoxStyle.DropDownList;
			this.b.FormattingEnabled = true;
			this.b.Location = new Point(48, 50);
			this.b.Name = global::a.a("ᓌᓋᓘᒶᓘᓗᓝᓑᓕᓢᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎ");
			this.b.Size = new Size(72, 21);
			this.b.TabIndex = 5;
			this.d.Location = new Point(144, 18);
			this.d.Name = global::a.a("ᓝᓡᓝᒶᓘᓗᓝᓑᓕᓢᒲᓗᓝᓎᓛᓟᓊᓕ");
			this.d.Size = new Size(32, 21);
			this.d.TabIndex = 2;
			this.d.Text = global::a.a("ᒚ");
			this.d.TextAlign = HorizontalAlignment.Right;
			this.g.AutoSize = true;
			this.g.FlatStyle = FlatStyle.System;
			this.g.Location = new Point(96, 22);
			this.g.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.g.Size = new Size(44, 13);
			this.g.TabIndex = 4;
			this.g.Text = global::a.a("ᓘᓏᒉᓎᓟᓎᓛᓢ");
			this.e.Location = new Point(56, 18);
			this.e.Name = global::a.a("ᓝᓡᓝᒭᓊᓢᒸᓏᒶᓘᓗᓝᓑ");
			this.e.Size = new Size(32, 21);
			this.e.TabIndex = 2;
			this.e.Text = global::a.a("ᒚ");
			this.e.TextAlign = HorizontalAlignment.Right;
			this.i.Checked = true;
			this.i.FlatStyle = FlatStyle.System;
			this.i.Location = new Point(8, 20);
			this.i.Name = global::a.a("ᓛᓍᓋᒭᓊᓢᒸᓏᒶᓘᓗᓝᓑ");
			this.i.Size = new Size(48, 16);
			this.i.TabIndex = 1;
			this.i.Text = global::a.a("ᒭᓊᓢ");
			this.j.FlatStyle = FlatStyle.System;
			this.j.Location = new Point(8, 52);
			this.j.Name = global::a.a("ᓛᓍᓋᒶᓘᓗᓝᓑᒷᓝᓑ");
			this.j.Size = new Size(44, 16);
			this.j.TabIndex = 1;
			this.j.Text = global::a.a("ᒽᓑᓎ");
			this.h.AutoSize = true;
			this.h.FlatStyle = FlatStyle.System;
			this.h.Location = new Point(304, 54);
			this.h.Name = global::a.a("ᓕᓊᓋᓎᓕᒠ");
			this.h.Size = new Size(46, 13);
			this.h.TabIndex = 6;
			this.h.Text = global::a.a("ᓖᓘᓗᓝᓑᒑᓜᒒ");
			this.i.AutoSize = true;
			this.i.FlatStyle = FlatStyle.System;
			this.i.Location = new Point(180, 22);
			this.i.Name = global::a.a("ᓕᓊᓋᓎᓕᒡ");
			this.i.Size = new Size(46, 13);
			this.i.TabIndex = 6;
			this.i.Text = global::a.a("ᓖᓘᓗᓝᓑᒑᓜᒒ");
			this.g.Controls.Add(this.c);
			this.g.Controls.Add(this.g);
			this.g.Controls.Add(this.k);
			this.g.Controls.Add(this.l);
			this.g.Controls.Add(this.d);
			this.g.Controls.Add(this.m);
			this.g.Controls.Add(this.e);
			this.g.Controls.Add(this.f);
			this.g.FlatStyle = FlatStyle.System;
			this.g.Location = new Point(100, 12);
			this.g.Name = global::a.a("ᓐᓛᓋᓂᓎᓊᓛᓕᓢᒹᓊᓝᓝᓎᓛᓗ");
			this.g.Size = new Size(364, 100);
			this.g.TabIndex = 5;
			this.g.TabStop = false;
			this.g.Visible = false;
			this.c.DropDownStyle = ComboBoxStyle.DropDownList;
			this.c.FormattingEnabled = true;
			this.c.Location = new Point(54, 50);
			this.c.Name = global::a.a("ᓌᓋᓘᓂᓎᓊᓛᓕᓢᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎ");
			this.c.Size = new Size(76, 21);
			this.c.TabIndex = 5;
			this.g.Location = new Point(176, 18);
			this.g.Name = global::a.a("ᓝᓡᓝᓂᓎᓊᓛᓕᓢᒭᓊᓢᒸᓏᒶᓘᓗᓝᓑ");
			this.g.Size = new Size(32, 21);
			this.g.TabIndex = 2;
			this.g.Text = global::a.a("ᒚ");
			this.g.TextAlign = HorizontalAlignment.Right;
			this.k.AutoSize = true;
			this.k.FlatStyle = FlatStyle.System;
			this.k.Location = new Point(234, 54);
			this.k.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒝ");
			this.k.Size = new Size(13, 13);
			this.k.TabIndex = 6;
			this.k.Text = global::a.a("ᓘᓏ");
			this.l.Checked = true;
			this.l.FlatStyle = FlatStyle.System;
			this.l.Location = new Point(8, 20);
			this.l.Name = global::a.a("ᓛᓍᓋᒶᓘᓗᓝᓑᒸᓏᓂᓎᓊᓛ");
			this.l.Size = new Size(48, 16);
			this.l.TabIndex = 1;
			this.l.Text = global::a.a("ᒮᓟᓎᓛᓢ");
			this.d.DropDownStyle = ComboBoxStyle.DropDownList;
			this.d.FormattingEnabled = true;
			this.d.Location = new Point(132, 50);
			this.d.Name = global::a.a("ᓌᓋᓘᓂᓎᓊᓛᓕᓢᒭᓊᓢᒸᓏᓀᓎᓎᓔ");
			this.d.Size = new Size(100, 21);
			this.d.TabIndex = 5;
			this.m.FlatStyle = FlatStyle.System;
			this.m.Location = new Point(8, 52);
			this.m.Name = global::a.a("ᓛᓍᓋᓂᓎᓊᓛᒷᓝᓑ");
			this.m.Size = new Size(44, 16);
			this.m.TabIndex = 1;
			this.m.Text = global::a.a("ᒽᓑᓎ");
			this.e.DropDownStyle = ComboBoxStyle.DropDownList;
			this.e.FormattingEnabled = true;
			this.e.Location = new Point(64, 18);
			this.e.Name = global::a.a("ᓌᓋᓘᒶᓘᓗᓝᓑᒸᓏᓂᓎᓊᓛ");
			this.e.Size = new Size(104, 21);
			this.e.TabIndex = 5;
			this.f.DropDownStyle = ComboBoxStyle.DropDownList;
			this.f.FormattingEnabled = true;
			this.f.Location = new Point(250, 50);
			this.f.Name = global::a.a("ᓌᓋᓘᒶᓘᓗᓝᓑᒸᓏᓂᓎᓊᓛᒷᓝᓑ");
			this.f.Size = new Size(104, 21);
			this.f.TabIndex = 5;
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.g);
			this.a.Controls.Add(this.l);
			this.a.Controls.Add(this.n);
			this.a.FlatStyle = FlatStyle.System;
			this.a.Location = new Point(100, 12);
			this.a.Name = global::a.a("ᓐᓛᓋᒭᓊᓒᓕᓢᒹᓊᓝᓝᓎᓛᓗ");
			this.a.Size = new Size(364, 100);
			this.a.TabIndex = 4;
			this.a.TabStop = false;
			this.a.Visible = false;
			this.b.Location = new Point(64, 18);
			this.b.Name = global::a.a("ᓝᓡᓝᒭᓊᓒᓕᓢᒲᓗᓝᓎᓛᓟᓊᓕ");
			this.b.Size = new Size(32, 21);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒚ");
			this.b.TextAlign = HorizontalAlignment.Right;
			this.b.Checked = true;
			this.b.FlatStyle = FlatStyle.System;
			this.b.Location = new Point(8, 20);
			this.b.Name = global::a.a("ᓛᓍᓋᒭᓊᓒᓕᓢᒲᓗᓝᓎᓛᓟᓊᓕ");
			this.b.Size = new Size(48, 16);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒮᓟᓎᓛᓢ");
			this.g.FlatStyle = FlatStyle.System;
			this.g.Location = new Point(8, 46);
			this.g.Name = global::a.a("ᓛᓍᓋᓀᓎᓎᓔᒭᓊᓢ");
			this.g.Size = new Size(100, 16);
			this.g.TabIndex = 1;
			this.g.Text = global::a.a("ᒮᓟᓎᓛᓢᒉᓠᓎᓎᓔᓍᓊᓢ");
			this.l.AutoSize = true;
			this.l.Location = new Point(104, 22);
			this.l.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒚ");
			this.l.Size = new Size(34, 13);
			this.l.TabIndex = 4;
			this.l.Text = global::a.a("ᓍᓊᓢᒑᓜᒒ");
			this.n.FlatStyle = FlatStyle.System;
			this.n.Location = new Point(8, 72);
			this.n.Name = global::a.a("ᓛᓍᓋᓀᓎᓎᓔᓎᓗᓍᒭᓊᓢ");
			this.n.Size = new Size(124, 16);
			this.n.TabIndex = 1;
			this.n.Text = global::a.a("ᒮᓟᓎᓛᓢᒉᓠᓎᓎᓔᓎᓗᓍᒉᓍᓊᓢ");
			this.b.DialogResult = DialogResult.OK;
			this.b.FlatStyle = FlatStyle.System;
			this.b.Location = new Point(93, 308);
			this.b.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.b.Size = new Size(86, 24);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒸᒴ");
			this.b.Click += this.a;
			this.a.DialogResult = DialogResult.Cancel;
			this.a.FlatStyle = FlatStyle.System;
			this.a.Location = new Point(186, 308);
			this.a.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.a.Size = new Size(86, 24);
			this.a.TabIndex = 3;
			this.a.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.a.Click += this.b;
			this.d.Controls.Add(this.a);
			this.d.Controls.Add(this.c);
			this.d.Controls.Add(this.c);
			this.d.Controls.Add(this.c);
			this.d.Controls.Add(this.d);
			this.d.Controls.Add(this.e);
			this.d.Controls.Add(this.d);
			this.d.Controls.Add(this.j);
			this.d.FlatStyle = FlatStyle.System;
			this.d.Location = new Point(8, 192);
			this.d.Name = global::a.a("ᓐᓛᓋᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒻᓊᓗᓐᓎ");
			this.d.Size = new Size(472, 108);
			this.d.TabIndex = 4;
			this.d.TabStop = false;
			this.d.Text = global::a.a("ᒻᓊᓗᓐᓎᒉᓘᓏᒉᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎ");
			this.a.Location = new Point(292, 49);
			this.a.Name = global::a.a("ᓝᓡᓝᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎᓜ");
			this.a.Size = new Size(32, 21);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒚᒙ");
			this.a.TextAlign = HorizontalAlignment.Right;
			this.c.Checked = true;
			this.c.FlatStyle = FlatStyle.System;
			this.c.Location = new Point(208, 22);
			this.c.Name = global::a.a("ᓛᓍᓋᒷᓘᒮᓗᓍᒭᓊᓝᓎ");
			this.c.Size = new Size(88, 16);
			this.c.TabIndex = 2;
			this.c.Text = global::a.a("ᒷᓘᒉᓎᓗᓍᒉᓍᓊᓝᓎ");
			this.c.AutoSize = true;
			this.c.FlatStyle = FlatStyle.System;
			this.c.Location = new Point(8, 24);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.c.Size = new Size(31, 13);
			this.c.TabIndex = 1;
			this.c.Text = global::a.a("ᒼᓝᓊᓛᓝᒣ");
			this.d.FlatStyle = FlatStyle.System;
			this.d.Location = new Point(208, 51);
			this.d.Name = global::a.a("ᓛᓍᓋᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎᓜ");
			this.d.Size = new Size(72, 16);
			this.d.TabIndex = 2;
			this.d.Text = global::a.a("ᒮᓗᓍᒉᓊᓏᓝᓎᓛᒣ");
			this.e.FlatStyle = FlatStyle.System;
			this.e.Location = new Point(208, 80);
			this.e.Name = global::a.a("ᓛᓍᓋᒹᓊᓝᓝᓎᓛᓗᒮᓗᓍᒭᓊᓝᓎ");
			this.e.Size = new Size(72, 16);
			this.e.TabIndex = 2;
			this.e.Text = global::a.a("ᒮᓗᓍᒉᓍᓊᓝᓎᒣ");
			this.e.CheckedChanged += this.h;
			this.j.AutoSize = true;
			this.j.Location = new Point(332, 53);
			this.j.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒙ");
			this.j.Size = new Size(61, 13);
			this.j.TabIndex = 4;
			this.j.Text = global::a.a("ᓘᓌᓌᓞᓛᓛᓎᓗᓌᓎᓜ");
			this.c.DialogResult = DialogResult.OK;
			this.c.FlatStyle = FlatStyle.System;
			this.c.Location = new Point(279, 308);
			this.c.Name = global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎ");
			this.c.Size = new Size(116, 24);
			this.c.TabIndex = 5;
			this.c.Text = global::a.a("ᒻᓎᓖᓘᓟᓎᒉᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎ");
			this.c.Click += this.g;
			base.ClientSize = new Size(488, 342);
			base.Controls.Add(this.c);
			base.Controls.Add(this.d);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.c);
			base.Controls.Add(this.f);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒯᓘᓛᓖ");
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒉᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎ");
			this.f.ResumeLayout(false);
			this.f.PerformLayout();
			this.c.ResumeLayout(false);
			this.b.ResumeLayout(false);
			this.b.PerformLayout();
			this.e.ResumeLayout(false);
			this.e.PerformLayout();
			this.g.ResumeLayout(false);
			this.g.PerformLayout();
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.d.ResumeLayout(false);
			this.d.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00064A55 File Offset: 0x00062C55
		internal WorkingHourRecurrencePattern b()
		{
			return this.a;
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00064A5D File Offset: 0x00062C5D
		internal void a(WorkingHourRecurrencePattern A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00064A66 File Offset: 0x00062C66
		internal void b(WorkingHourRecurrencePattern A_1)
		{
			this.e();
			if (A_1 != null)
			{
				this.a = A_1;
				this.c(A_1);
			}
			else
			{
				this.a = new WorkingHourRecurrencePattern();
			}
			this.c(A_1);
			base.ShowDialog();
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00064A9C File Offset: 0x00062C9C
		private ScheduleDayOfWeek c()
		{
			ScheduleDayOfWeek scheduleDayOfWeek = (ScheduleDayOfWeek)0;
			if (this.a.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Monday;
			}
			if (this.b.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Tuesday;
			}
			if (this.c.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Wednesday;
			}
			if (this.e.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Thursday;
			}
			if (this.f.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Friday;
			}
			if (this.g.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Saturday;
			}
			if (this.d.Checked)
			{
				scheduleDayOfWeek |= ScheduleDayOfWeek.Sunday;
			}
			return scheduleDayOfWeek;
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00064B28 File Offset: 0x00062D28
		private void d()
		{
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Monday) != (ScheduleDayOfWeek)0)
			{
				this.a.Checked = true;
			}
			else
			{
				this.a.Checked = false;
			}
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Tuesday) != (ScheduleDayOfWeek)0)
			{
				this.b.Checked = true;
			}
			else
			{
				this.b.Checked = false;
			}
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Wednesday) != (ScheduleDayOfWeek)0)
			{
				this.c.Checked = true;
			}
			else
			{
				this.c.Checked = false;
			}
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Thursday) != (ScheduleDayOfWeek)0)
			{
				this.e.Checked = true;
			}
			else
			{
				this.e.Checked = false;
			}
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Friday) != (ScheduleDayOfWeek)0)
			{
				this.f.Checked = true;
			}
			else
			{
				this.f.Checked = false;
			}
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Saturday) != (ScheduleDayOfWeek)0)
			{
				this.g.Checked = true;
			}
			else
			{
				this.g.Checked = false;
			}
			if ((this.a.DayOfWeek & ScheduleDayOfWeek.Sunday) != (ScheduleDayOfWeek)0)
			{
				this.d.Checked = true;
				return;
			}
			this.d.Checked = false;
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00064C58 File Offset: 0x00062E58
		private void c(WorkingHourRecurrencePattern A_1)
		{
			if (A_1 != null)
			{
				this.c.Enabled = true;
				if (A_1.PatternEndDate != DateTime.MaxValue)
				{
					this.d.Value = A_1.PatternEndDate;
				}
				this.c.Value = A_1.PatternStartDate;
				this.a.Value = this.c.Value.Date.Add(A_1.StartTime);
				this.b.Value = this.c.Value.Date.Add(A_1.EndTime);
				this.a.Text = A_1.Occurrences.ToString();
				switch (A_1.RecurrenceType)
				{
				case RecurrenceType.Daily:
					this.a.Checked = true;
					break;
				case RecurrenceType.Weekly:
					this.f.Checked = true;
					this.d();
					this.c.Text = A_1.Interval.ToString();
					break;
				case RecurrenceType.Monthly:
					this.h.Checked = true;
					break;
				case RecurrenceType.MontNth:
					this.h.Checked = true;
					this.j.Checked = true;
					break;
				case RecurrenceType.Yearly:
					this.k.Checked = true;
					break;
				case RecurrenceType.YearNth:
					this.k.Checked = true;
					this.m.Checked = true;
					break;
				}
				if (A_1.RecurrenceEndMode == RecurrenceEndMode.EndDate)
				{
					this.e.Checked = true;
					return;
				}
				if (A_1.RecurrenceEndMode == RecurrenceEndMode.Occurrences)
				{
					this.d.Checked = true;
					return;
				}
			}
			else
			{
				this.c.Enabled = false;
				this.a.Value = DateTime.Today;
				this.b.Value = DateTime.Today;
				this.c.Value = DateTime.Today;
				this.d.Value = this.c.Value.AddDays(63.0);
				this.a.SetDefaultValuesForDate(DateTime.Today);
				this.d();
				this.f.Checked = true;
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00064E8C File Offset: 0x0006308C
		private void e()
		{
			ScheduleDayOfWeek scheduleDayOfWeek = ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday | ScheduleDayOfWeek.Saturday;
			ScheduleDayOfWeek scheduleDayOfWeek2 = ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;
			ScheduleDayOfWeek scheduleDayOfWeek3 = ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Saturday;
			ON item = new ON(scheduleDayOfWeek, global::a.a("ᒭᓊᓢ"));
			ON item2 = new ON(scheduleDayOfWeek2, global::a.a("ᓀᓎᓎᓔᒉᓍᓊᓢ"));
			ON item3 = new ON(scheduleDayOfWeek3, global::a.a("ᓀᓎᓎᓔᓎᓗᓍᒉᓍᓊᓢ"));
			ON item4 = new ON(ScheduleDayOfWeek.Sunday, global::a.a("ᒼᓞᓗᓍᓊᓢ"));
			ON item5 = new ON(ScheduleDayOfWeek.Monday, global::a.a("ᒶᓘᓗᓍᓊᓢ"));
			ON item6 = new ON(ScheduleDayOfWeek.Tuesday, global::a.a("ᒽᓞᓎᓜᓍᓊᓢ"));
			ON item7 = new ON(ScheduleDayOfWeek.Wednesday, global::a.a("ᓀᓎᓍᓗᓎᓜᓍᓊᓢ"));
			ON item8 = new ON(ScheduleDayOfWeek.Thursday, global::a.a("ᒽᓑᓞᓛᓜᓍᓊᓢ"));
			ON item9 = new ON(ScheduleDayOfWeek.Friday, global::a.a("ᒯᓛᓒᓍᓊᓢ"));
			ON item10 = new ON(ScheduleDayOfWeek.Saturday, global::a.a("ᒼᓊᓝᓞᓛᓍᓊᓢ"));
			this.a.Items.Add(item);
			this.a.Items.Add(item2);
			this.a.Items.Add(item3);
			this.a.Items.Add(item4);
			this.a.Items.Add(item5);
			this.a.Items.Add(item6);
			this.a.Items.Add(item7);
			this.a.Items.Add(item8);
			this.a.Items.Add(item9);
			this.a.Items.Add(item10);
			this.a.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.a.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.d.Items.Add(item);
			this.d.Items.Add(item2);
			this.d.Items.Add(item3);
			this.d.Items.Add(item4);
			this.d.Items.Add(item5);
			this.d.Items.Add(item6);
			this.d.Items.Add(item7);
			this.d.Items.Add(item8);
			this.d.Items.Add(item9);
			this.d.Items.Add(item10);
			this.d.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.d.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.b.Items.Add(OccurrenceInMonth.First);
			this.b.Items.Add(OccurrenceInMonth.Second);
			this.b.Items.Add(OccurrenceInMonth.Third);
			this.b.Items.Add(OccurrenceInMonth.Fourth);
			this.b.Items.Add(OccurrenceInMonth.Last);
			this.b.SelectedIndex = 0;
			this.b.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.c.Items.Add(OccurrenceInMonth.First);
			this.c.Items.Add(OccurrenceInMonth.Second);
			this.c.Items.Add(OccurrenceInMonth.Third);
			this.c.Items.Add(OccurrenceInMonth.Fourth);
			this.c.Items.Add(OccurrenceInMonth.Last);
			this.c.SelectedIndex = 0;
			this.c.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.e.Items.Add(new ON(1, global::a.a("ᒳᓊᓗᓞᓊᓛᓢ")));
			this.e.Items.Add(new ON(2, global::a.a("ᒯᓎᓋᓛᓞᓊᓛᓢ")));
			this.e.Items.Add(new ON(3, global::a.a("ᒶᓊᓛᓌᓑ")));
			this.e.Items.Add(new ON(4, global::a.a("ᒪᓙᓛᓒᓕ")));
			this.e.Items.Add(new ON(5, global::a.a("ᒶᓊᓢ")));
			this.e.Items.Add(new ON(6, global::a.a("ᒳᓞᓗᓎ")));
			this.e.Items.Add(new ON(7, global::a.a("ᒳᓞᓕᓢ")));
			this.e.Items.Add(new ON(8, global::a.a("ᒪᓞᓐᓞᓜᓝ")));
			this.e.Items.Add(new ON(9, global::a.a("ᒼᓎᓙᓝᓎᓖᓋᓎᓛ")));
			this.e.Items.Add(new ON(10, global::a.a("ᒸᓌᓝᓘᓋᓎᓛ")));
			this.e.Items.Add(new ON(11, global::a.a("ᒷᓘᓟᓎᓖᓋᓎᓛ")));
			this.e.Items.Add(new ON(12, global::a.a("ᒭᓎᓌᓎᓖᓋᓎᓛ")));
			this.e.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.e.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.f.Items.Add(new ON(1, global::a.a("ᒳᓊᓗᓞᓊᓛᓢ")));
			this.f.Items.Add(new ON(2, global::a.a("ᒯᓎᓋᓛᓞᓊᓛᓢ")));
			this.f.Items.Add(new ON(3, global::a.a("ᒶᓊᓛᓌᓑ")));
			this.f.Items.Add(new ON(4, global::a.a("ᒪᓙᓛᓒᓕ")));
			this.f.Items.Add(new ON(5, global::a.a("ᒶᓊᓢ")));
			this.f.Items.Add(new ON(6, global::a.a("ᒳᓞᓗᓎ")));
			this.f.Items.Add(new ON(7, global::a.a("ᒳᓞᓕᓢ")));
			this.f.Items.Add(new ON(8, global::a.a("ᒪᓞᓐᓞᓜᓝ")));
			this.f.Items.Add(new ON(9, global::a.a("ᒼᓎᓙᓝᓎᓖᓋᓎᓛ")));
			this.f.Items.Add(new ON(10, global::a.a("ᒸᓌᓝᓘᓋᓎᓛ")));
			this.f.Items.Add(new ON(11, global::a.a("ᒷᓘᓟᓎᓖᓋᓎᓛ")));
			this.f.Items.Add(new ON(12, global::a.a("ᒭᓎᓌᓎᓖᓋᓎᓛ")));
			this.f.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.f.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0006566C File Offset: 0x0006386C
		private bool f()
		{
			this.a.BeginEdit();
			try
			{
				this.a.StartTime = this.a.Value.TimeOfDay;
				TimeSpan timeOfDay = this.b.Value.TimeOfDay;
				this.a.EndTime = timeOfDay;
				this.a.PatternStartDate = this.c.Value;
				if (this.d.Enabled)
				{
					this.a.PatternEndDate = this.d.Value;
				}
				if (this.a.Checked)
				{
					this.a.RecurrenceType = RecurrenceType.Daily;
					this.a.Interval = int.Parse(this.b.Text);
					if (this.g.Checked)
					{
						this.a.DailyRecurrenceMode = DailyRecurrenceMode.WeekDays;
					}
					else if (this.n.Checked)
					{
						this.a.DailyRecurrenceMode = DailyRecurrenceMode.WeekendDays;
					}
				}
				else if (this.f.Checked)
				{
					this.a.RecurrenceType = RecurrenceType.Weekly;
					this.a.Interval = int.Parse(this.c.Text);
					this.a.DayOfWeek = this.c();
				}
				else if (this.h.Checked)
				{
					if (this.j.Checked)
					{
						this.a.RecurrenceType = RecurrenceType.MontNth;
						this.a.OccurrenceInMonth = (OccurrenceInMonth)this.b.SelectedItem;
						this.a.DayOfWeek = (ScheduleDayOfWeek)((ON)this.a.SelectedItem).Object;
						this.a.Interval = int.Parse(this.f.Text);
					}
					else
					{
						this.a.RecurrenceType = RecurrenceType.Monthly;
						this.a.DayOfMonth = int.Parse(this.e.Text);
						this.a.Interval = int.Parse(this.d.Text);
					}
				}
				else if (this.k.Checked)
				{
					if (this.m.Checked)
					{
						this.a.RecurrenceType = RecurrenceType.YearNth;
						this.a.MonthOfYear = (int)((ON)this.f.SelectedItem).Object;
						this.a.OccurrenceInMonth = (OccurrenceInMonth)this.c.SelectedItem;
						this.a.DayOfWeek = (ScheduleDayOfWeek)((ON)this.d.SelectedItem).Object;
					}
					else
					{
						this.a.RecurrenceType = RecurrenceType.Yearly;
						this.a.MonthOfYear = (int)((ON)this.e.SelectedItem).Object;
						this.a.DayOfMonth = int.Parse(this.g.Text);
					}
				}
				if (this.c.Checked)
				{
					this.a.RecurrenceEndMode = RecurrenceEndMode.NoEndDate;
				}
				else if (this.d.Checked)
				{
					this.a.RecurrenceEndMode = RecurrenceEndMode.Occurrences;
					this.a.Occurrences = int.Parse(this.a.Text);
				}
				else
				{
					this.a.RecurrenceEndMode = RecurrenceEndMode.EndDate;
					this.a.PatternEndDate = this.d.Value;
				}
			}
			catch
			{
				MessageBox.Show(this, global::a.a("ᒽᓑᓎᒉᓛᓎᓌᓞᓛᓛᓎᓗᓌᓎᒉᓙᓊᓝᓝᓎᓛᓗᒉᓒᓜᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍ"), global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return false;
			}
			this.a.EndEdit();
			return true;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00065A28 File Offset: 0x00063C28
		private void a(object A_1, EventArgs A_2)
		{
			try
			{
				if (this.f())
				{
					base.Close();
				}
			}
			catch
			{
				MessageBox.Show(global::a.a("ᒽᓑᓎᒉᓛᓎᓌᓞᓛᓛᓎᓗᓌᓎᒉᓙᓊᓝᓝᓎᓛᓗᒉᓒᓜᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍ"), global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎ"));
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00065A74 File Offset: 0x00063C74
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00065A7C File Offset: 0x00063C7C
		private void a(ComboBox A_1, object A_2)
		{
			foreach (object obj in A_1.Items)
			{
				ON on = (ON)obj;
				if (on.Object.Equals(A_2))
				{
					A_1.SelectedItem = on;
					break;
				}
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00065AE8 File Offset: 0x00063CE8
		private void c(object A_1, EventArgs A_2)
		{
			this.a.Visible = this.a.Checked;
			if (this.a.Checked)
			{
				this.b.Text = this.a.Interval.ToString();
				switch (this.a.DailyRecurrenceMode)
				{
				case DailyRecurrenceMode.UseInterval:
					this.b.Checked = true;
					return;
				case DailyRecurrenceMode.WeekDays:
					this.g.Checked = true;
					return;
				case DailyRecurrenceMode.WeekendDays:
					this.n.Checked = true;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00065B7C File Offset: 0x00063D7C
		private void d(object A_1, EventArgs A_2)
		{
			this.b.Visible = this.f.Checked;
			if (this.a != null && this.f.Checked)
			{
				this.a.SetDefaultValuesForDate(this.c.Value);
				this.c.Text = this.a.Interval.ToString();
				this.d();
			}
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00065BF0 File Offset: 0x00063DF0
		private void e(object A_1, EventArgs A_2)
		{
			this.e.Visible = this.h.Checked;
			if (this.h.Checked)
			{
				this.a.SetDefaultValuesForDate(this.c.Value);
				this.e.Text = this.a.DayOfMonth.ToString();
				this.a(this.a, this.a.DayOfWeek);
				this.b.SelectedItem = this.a.OccurrenceInMonth;
				this.d.Text = this.a.Interval.ToString();
				this.f.Text = this.a.Interval.ToString();
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00065CCC File Offset: 0x00063ECC
		private void f(object A_1, EventArgs A_2)
		{
			this.g.Visible = this.k.Checked;
			if (this.k.Checked)
			{
				this.a.SetDefaultValuesForDate(this.c.Value);
				this.g.Text = this.a.DayOfMonth.ToString();
				this.a(this.d, this.a.DayOfWeek);
				this.a(this.e, this.a.MonthOfYear);
				this.a(this.f, this.a.MonthOfYear);
				this.c.SelectedItem = this.a.OccurrenceInMonth;
			}
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00065DA2 File Offset: 0x00063FA2
		private void g(object A_1, EventArgs A_2)
		{
			this.a(null);
			base.Close();
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00065DB1 File Offset: 0x00063FB1
		private void h(object A_1, EventArgs A_2)
		{
			if (this.e.Checked)
			{
				this.d.Enabled = true;
				return;
			}
			this.d.Enabled = false;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00065DDC File Offset: 0x00063FDC
		private void i(object A_1, EventArgs A_2)
		{
			int num = 10;
			try
			{
				num = int.Parse(this.a.Text);
			}
			catch
			{
				num = 10;
			}
			this.d.Value = this.c.Value.AddDays((double)(7 * num));
		}

		// Token: 0x04000621 RID: 1569
		private DateTimePicker a;

		// Token: 0x04000622 RID: 1570
		private Label a;

		// Token: 0x04000623 RID: 1571
		private Label b;

		// Token: 0x04000624 RID: 1572
		private DateTimePicker b;

		// Token: 0x04000625 RID: 1573
		private RadioButton a;

		// Token: 0x04000626 RID: 1574
		private RadioButton b;

		// Token: 0x04000627 RID: 1575
		private Button a;

		// Token: 0x04000628 RID: 1576
		private Button b;

		// Token: 0x04000629 RID: 1577
		private DateTimePicker c;

		// Token: 0x0400062A RID: 1578
		private Label c;

		// Token: 0x0400062B RID: 1579
		private RadioButton c;

		// Token: 0x0400062C RID: 1580
		private RadioButton d;

		// Token: 0x0400062D RID: 1581
		private DateTimePicker d;

		// Token: 0x0400062E RID: 1582
		private TextBox a;

		// Token: 0x0400062F RID: 1583
		private RadioButton e;

		// Token: 0x04000630 RID: 1584
		private RadioButton f;

		// Token: 0x04000631 RID: 1585
		private GroupBox a;

		// Token: 0x04000632 RID: 1586
		private CheckBox a;

		// Token: 0x04000633 RID: 1587
		private CheckBox b;

		// Token: 0x04000634 RID: 1588
		private CheckBox c;

		// Token: 0x04000635 RID: 1589
		private CheckBox d;

		// Token: 0x04000636 RID: 1590
		private CheckBox e;

		// Token: 0x04000637 RID: 1591
		private CheckBox f;

		// Token: 0x04000638 RID: 1592
		private GroupBox b;

		// Token: 0x04000639 RID: 1593
		private GroupBox c;

		// Token: 0x0400063A RID: 1594
		private TextBox b;

		// Token: 0x0400063B RID: 1595
		private GroupBox d;

		// Token: 0x0400063C RID: 1596
		private CheckBox g;

		// Token: 0x0400063D RID: 1597
		private RadioButton g;

		// Token: 0x0400063E RID: 1598
		private Label d;

		// Token: 0x0400063F RID: 1599
		private TextBox c;

		// Token: 0x04000640 RID: 1600
		private Label e;

		// Token: 0x04000641 RID: 1601
		private RadioButton h;

		// Token: 0x04000642 RID: 1602
		private GroupBox e;

		// Token: 0x04000643 RID: 1603
		private Label f;

		// Token: 0x04000644 RID: 1604
		private ComboBox a;

		// Token: 0x04000645 RID: 1605
		private TextBox d;

		// Token: 0x04000646 RID: 1606
		private Label g;

		// Token: 0x04000647 RID: 1607
		private TextBox e;

		// Token: 0x04000648 RID: 1608
		private RadioButton i;

		// Token: 0x04000649 RID: 1609
		private RadioButton j;

		// Token: 0x0400064A RID: 1610
		private Label h;

		// Token: 0x0400064B RID: 1611
		private Label i;

		// Token: 0x0400064C RID: 1612
		private TextBox f;

		// Token: 0x0400064D RID: 1613
		private GroupBox f;

		// Token: 0x0400064E RID: 1614
		private ComboBox b;

		// Token: 0x0400064F RID: 1615
		private RadioButton k;

		// Token: 0x04000650 RID: 1616
		private Label j;

		// Token: 0x04000651 RID: 1617
		private ComboBox c;

		// Token: 0x04000652 RID: 1618
		private TextBox g;

		// Token: 0x04000653 RID: 1619
		private Label k;

		// Token: 0x04000654 RID: 1620
		private RadioButton l;

		// Token: 0x04000655 RID: 1621
		private ComboBox d;

		// Token: 0x04000656 RID: 1622
		private ComboBox e;

		// Token: 0x04000657 RID: 1623
		private ComboBox f;

		// Token: 0x04000658 RID: 1624
		private Label l;

		// Token: 0x04000659 RID: 1625
		private GroupBox g;

		// Token: 0x0400065A RID: 1626
		private RadioButton m;

		// Token: 0x0400065B RID: 1627
		private Button c;

		// Token: 0x0400065C RID: 1628
		private RadioButton n;

		// Token: 0x0400065E RID: 1630
		private WorkingHourRecurrencePattern a;
	}
}
