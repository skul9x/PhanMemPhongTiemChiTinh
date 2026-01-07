using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000088 RID: 136
	public partial class RecurrenceForm : Form
	{
		// Token: 0x06000A36 RID: 2614 RVA: 0x0003B014 File Offset: 0x00039214
		public RecurrenceForm()
		{
			this.a();
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0003B044 File Offset: 0x00039244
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

		// Token: 0x06000A39 RID: 2617 RVA: 0x0003D449 File Offset: 0x0003B649
		internal WorkingHourRecurrencePattern b()
		{
			return this.a;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0003D451 File Offset: 0x0003B651
		internal void a(WorkingHourRecurrencePattern A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0003D45A File Offset: 0x0003B65A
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

		// Token: 0x06000A3C RID: 2620 RVA: 0x0003D490 File Offset: 0x0003B690
		private DayOfWeek c()
		{
			DayOfWeek dayOfWeek = (DayOfWeek)0;
			if (this.a.Checked)
			{
				dayOfWeek |= DayOfWeek.Monday;
			}
			if (this.b.Checked)
			{
				dayOfWeek |= DayOfWeek.Tuesday;
			}
			if (this.c.Checked)
			{
				dayOfWeek |= DayOfWeek.Wednesday;
			}
			if (this.e.Checked)
			{
				dayOfWeek |= DayOfWeek.Thursday;
			}
			if (this.f.Checked)
			{
				dayOfWeek |= DayOfWeek.Friday;
			}
			if (this.g.Checked)
			{
				dayOfWeek |= DayOfWeek.Saturday;
			}
			if (this.d.Checked)
			{
				dayOfWeek |= DayOfWeek.Sunday;
			}
			return dayOfWeek;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0003D51C File Offset: 0x0003B71C
		private void d()
		{
			if ((this.a.DayOfWeek & DayOfWeek.Monday) != (DayOfWeek)0)
			{
				this.a.Checked = true;
			}
			else
			{
				this.a.Checked = false;
			}
			if ((this.a.DayOfWeek & DayOfWeek.Tuesday) != (DayOfWeek)0)
			{
				this.b.Checked = true;
			}
			else
			{
				this.b.Checked = false;
			}
			if ((this.a.DayOfWeek & DayOfWeek.Wednesday) != (DayOfWeek)0)
			{
				this.c.Checked = true;
			}
			else
			{
				this.c.Checked = false;
			}
			if ((this.a.DayOfWeek & DayOfWeek.Thursday) != (DayOfWeek)0)
			{
				this.e.Checked = true;
			}
			else
			{
				this.e.Checked = false;
			}
			if ((this.a.DayOfWeek & DayOfWeek.Friday) != (DayOfWeek)0)
			{
				this.f.Checked = true;
			}
			else
			{
				this.f.Checked = false;
			}
			if ((this.a.DayOfWeek & DayOfWeek.Saturday) != (DayOfWeek)0)
			{
				this.g.Checked = true;
			}
			else
			{
				this.g.Checked = false;
			}
			if ((this.a.DayOfWeek & DayOfWeek.Sunday) != (DayOfWeek)0)
			{
				this.d.Checked = true;
				return;
			}
			this.d.Checked = false;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0003D64C File Offset: 0x0003B84C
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

		// Token: 0x06000A3F RID: 2623 RVA: 0x0003D880 File Offset: 0x0003BA80
		private void e()
		{
			DayOfWeek dayOfWeek = DayOfWeek.Sunday | DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday | DayOfWeek.Saturday;
			DayOfWeek dayOfWeek2 = DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday;
			DayOfWeek dayOfWeek3 = DayOfWeek.Sunday | DayOfWeek.Saturday;
			ObjectName item = new ObjectName(dayOfWeek, global::a.a("ᒭᓊᓢ"));
			ObjectName item2 = new ObjectName(dayOfWeek2, global::a.a("ᓀᓎᓎᓔᒉᓍᓊᓢ"));
			ObjectName item3 = new ObjectName(dayOfWeek3, global::a.a("ᓀᓎᓎᓔᓎᓗᓍᒉᓍᓊᓢ"));
			ObjectName item4 = new ObjectName(DayOfWeek.Sunday, global::a.a("ᒼᓞᓗᓍᓊᓢ"));
			ObjectName item5 = new ObjectName(DayOfWeek.Monday, global::a.a("ᒶᓘᓗᓍᓊᓢ"));
			ObjectName item6 = new ObjectName(DayOfWeek.Tuesday, global::a.a("ᒽᓞᓎᓜᓍᓊᓢ"));
			ObjectName item7 = new ObjectName(DayOfWeek.Wednesday, global::a.a("ᓀᓎᓍᓗᓎᓜᓍᓊᓢ"));
			ObjectName item8 = new ObjectName(DayOfWeek.Thursday, global::a.a("ᒽᓑᓞᓛᓜᓍᓊᓢ"));
			ObjectName item9 = new ObjectName(DayOfWeek.Friday, global::a.a("ᒯᓛᓒᓍᓊᓢ"));
			ObjectName item10 = new ObjectName(DayOfWeek.Saturday, global::a.a("ᒼᓊᓝᓞᓛᓍᓊᓢ"));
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
			this.e.Items.Add(new ObjectName(1, global::a.a("ᒳᓊᓗᓞᓊᓛᓢ")));
			this.e.Items.Add(new ObjectName(2, global::a.a("ᒯᓎᓋᓛᓞᓊᓛᓢ")));
			this.e.Items.Add(new ObjectName(3, global::a.a("ᒶᓊᓛᓌᓑ")));
			this.e.Items.Add(new ObjectName(4, global::a.a("ᒪᓙᓛᓒᓕ")));
			this.e.Items.Add(new ObjectName(5, global::a.a("ᒶᓊᓢ")));
			this.e.Items.Add(new ObjectName(6, global::a.a("ᒳᓞᓗᓎ")));
			this.e.Items.Add(new ObjectName(7, global::a.a("ᒳᓞᓕᓢ")));
			this.e.Items.Add(new ObjectName(8, global::a.a("ᒪᓞᓐᓞᓜᓝ")));
			this.e.Items.Add(new ObjectName(9, global::a.a("ᒼᓎᓙᓝᓎᓖᓋᓎᓛ")));
			this.e.Items.Add(new ObjectName(10, global::a.a("ᒸᓌᓝᓘᓋᓎᓛ")));
			this.e.Items.Add(new ObjectName(11, global::a.a("ᒷᓘᓟᓎᓖᓋᓎᓛ")));
			this.e.Items.Add(new ObjectName(12, global::a.a("ᒭᓎᓌᓎᓖᓋᓎᓛ")));
			this.e.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.e.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.f.Items.Add(new ObjectName(1, global::a.a("ᒳᓊᓗᓞᓊᓛᓢ")));
			this.f.Items.Add(new ObjectName(2, global::a.a("ᒯᓎᓋᓛᓞᓊᓛᓢ")));
			this.f.Items.Add(new ObjectName(3, global::a.a("ᒶᓊᓛᓌᓑ")));
			this.f.Items.Add(new ObjectName(4, global::a.a("ᒪᓙᓛᓒᓕ")));
			this.f.Items.Add(new ObjectName(5, global::a.a("ᒶᓊᓢ")));
			this.f.Items.Add(new ObjectName(6, global::a.a("ᒳᓞᓗᓎ")));
			this.f.Items.Add(new ObjectName(7, global::a.a("ᒳᓞᓕᓢ")));
			this.f.Items.Add(new ObjectName(8, global::a.a("ᒪᓞᓐᓞᓜᓝ")));
			this.f.Items.Add(new ObjectName(9, global::a.a("ᒼᓎᓙᓝᓎᓖᓋᓎᓛ")));
			this.f.Items.Add(new ObjectName(10, global::a.a("ᒸᓌᓝᓘᓋᓎᓛ")));
			this.f.Items.Add(new ObjectName(11, global::a.a("ᒷᓘᓟᓎᓖᓋᓎᓛ")));
			this.f.Items.Add(new ObjectName(12, global::a.a("ᒭᓎᓌᓎᓖᓋᓎᓛ")));
			this.f.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.f.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0003E060 File Offset: 0x0003C260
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
						this.a.DayOfWeek = (DayOfWeek)((ObjectName)this.a.SelectedItem).Object;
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
						this.a.MonthOfYear = (int)((ObjectName)this.f.SelectedItem).Object;
						this.a.OccurrenceInMonth = (OccurrenceInMonth)this.c.SelectedItem;
						this.a.DayOfWeek = (DayOfWeek)((ObjectName)this.d.SelectedItem).Object;
					}
					else
					{
						this.a.RecurrenceType = RecurrenceType.Yearly;
						this.a.MonthOfYear = (int)((ObjectName)this.e.SelectedItem).Object;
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

		// Token: 0x06000A41 RID: 2625 RVA: 0x0003E41C File Offset: 0x0003C61C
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

		// Token: 0x06000A42 RID: 2626 RVA: 0x0003E468 File Offset: 0x0003C668
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0003E470 File Offset: 0x0003C670
		private void a(ComboBox A_1, object A_2)
		{
			foreach (object obj in A_1.Items)
			{
				ObjectName objectName = (ObjectName)obj;
				if (objectName.Object.Equals(A_2))
				{
					A_1.SelectedItem = objectName;
					break;
				}
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0003E4DC File Offset: 0x0003C6DC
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

		// Token: 0x06000A45 RID: 2629 RVA: 0x0003E570 File Offset: 0x0003C770
		private void d(object A_1, EventArgs A_2)
		{
			this.b.Visible = this.f.Checked;
			if (this.a != null && this.f != null)
			{
				this.a.SetDefaultValuesForDate(this.c.Value);
				this.c.Text = this.a.Interval.ToString();
				this.d();
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0003E5E0 File Offset: 0x0003C7E0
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

		// Token: 0x06000A47 RID: 2631 RVA: 0x0003E6BC File Offset: 0x0003C8BC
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

		// Token: 0x06000A48 RID: 2632 RVA: 0x0003E792 File Offset: 0x0003C992
		private void g(object A_1, EventArgs A_2)
		{
			this.a(null);
			base.Close();
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0003E7A1 File Offset: 0x0003C9A1
		private void h(object A_1, EventArgs A_2)
		{
			if (this.e.Checked)
			{
				this.d.Enabled = true;
				return;
			}
			this.d.Enabled = false;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0003E7CC File Offset: 0x0003C9CC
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

		// Token: 0x0400047E RID: 1150
		private DateTimePicker a;

		// Token: 0x0400047F RID: 1151
		private Label a;

		// Token: 0x04000480 RID: 1152
		private Label b;

		// Token: 0x04000481 RID: 1153
		private DateTimePicker b;

		// Token: 0x04000482 RID: 1154
		private RadioButton a;

		// Token: 0x04000483 RID: 1155
		private RadioButton b;

		// Token: 0x04000484 RID: 1156
		private Button a;

		// Token: 0x04000485 RID: 1157
		private Button b;

		// Token: 0x04000486 RID: 1158
		private DateTimePicker c;

		// Token: 0x04000487 RID: 1159
		private Label c;

		// Token: 0x04000488 RID: 1160
		private RadioButton c;

		// Token: 0x04000489 RID: 1161
		private RadioButton d;

		// Token: 0x0400048A RID: 1162
		private DateTimePicker d;

		// Token: 0x0400048B RID: 1163
		private TextBox a;

		// Token: 0x0400048C RID: 1164
		private RadioButton e;

		// Token: 0x0400048D RID: 1165
		private RadioButton f;

		// Token: 0x0400048E RID: 1166
		private GroupBox a;

		// Token: 0x0400048F RID: 1167
		private CheckBox a;

		// Token: 0x04000490 RID: 1168
		private CheckBox b;

		// Token: 0x04000491 RID: 1169
		private CheckBox c;

		// Token: 0x04000492 RID: 1170
		private CheckBox d;

		// Token: 0x04000493 RID: 1171
		private CheckBox e;

		// Token: 0x04000494 RID: 1172
		private CheckBox f;

		// Token: 0x04000495 RID: 1173
		private GroupBox b;

		// Token: 0x04000496 RID: 1174
		private GroupBox c;

		// Token: 0x04000497 RID: 1175
		private TextBox b;

		// Token: 0x04000498 RID: 1176
		private GroupBox d;

		// Token: 0x04000499 RID: 1177
		private CheckBox g;

		// Token: 0x0400049A RID: 1178
		private RadioButton g;

		// Token: 0x0400049B RID: 1179
		private Label d;

		// Token: 0x0400049C RID: 1180
		private TextBox c;

		// Token: 0x0400049D RID: 1181
		private Label e;

		// Token: 0x0400049E RID: 1182
		private RadioButton h;

		// Token: 0x0400049F RID: 1183
		private GroupBox e;

		// Token: 0x040004A0 RID: 1184
		private Label f;

		// Token: 0x040004A1 RID: 1185
		private ComboBox a;

		// Token: 0x040004A2 RID: 1186
		private TextBox d;

		// Token: 0x040004A3 RID: 1187
		private Label g;

		// Token: 0x040004A4 RID: 1188
		private TextBox e;

		// Token: 0x040004A5 RID: 1189
		private RadioButton i;

		// Token: 0x040004A6 RID: 1190
		private RadioButton j;

		// Token: 0x040004A7 RID: 1191
		private Label h;

		// Token: 0x040004A8 RID: 1192
		private Label i;

		// Token: 0x040004A9 RID: 1193
		private TextBox f;

		// Token: 0x040004AA RID: 1194
		private GroupBox f;

		// Token: 0x040004AB RID: 1195
		private ComboBox b;

		// Token: 0x040004AC RID: 1196
		private RadioButton k;

		// Token: 0x040004AD RID: 1197
		private Label j;

		// Token: 0x040004AE RID: 1198
		private ComboBox c;

		// Token: 0x040004AF RID: 1199
		private TextBox g;

		// Token: 0x040004B0 RID: 1200
		private Label k;

		// Token: 0x040004B1 RID: 1201
		private RadioButton l;

		// Token: 0x040004B2 RID: 1202
		private ComboBox d;

		// Token: 0x040004B3 RID: 1203
		private ComboBox e;

		// Token: 0x040004B4 RID: 1204
		private ComboBox f;

		// Token: 0x040004B5 RID: 1205
		private Label l;

		// Token: 0x040004B6 RID: 1206
		private GroupBox g;

		// Token: 0x040004B7 RID: 1207
		private RadioButton m;

		// Token: 0x040004B8 RID: 1208
		private Button c;

		// Token: 0x040004B9 RID: 1209
		private RadioButton n;

		// Token: 0x040004BB RID: 1211
		private WorkingHourRecurrencePattern a;
	}
}
