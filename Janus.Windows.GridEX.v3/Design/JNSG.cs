using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design.Designer;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200005C RID: 92
	internal partial class JNSG : Form
	{
		// Token: 0x06000EB7 RID: 3767 RVA: 0x0006114C File Offset: 0x0005F34C
		internal JNSG()
		{
			this.a();
			this.a.a(new EventHandler(this.a));
			this.b.a(new EventHandler(this.b));
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x000611AA File Offset: 0x0005F3AA
		private void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.j());
			this.a(this.a.k());
			this.f();
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x000611D4 File Offset: 0x0005F3D4
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.m();
				this.f();
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0006120C File Offset: 0x0005F40C
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSG));
			this.a = new ImageList(this.a);
			this.a = new Panel();
			this.l = new Label();
			this.h = new Label();
			this.a = new JNSJ();
			this.b = new Panel();
			this.a = new GridEX();
			this.a = new Label();
			this.a = new Button();
			this.b = new Button();
			this.c = new Button();
			this.c = new Panel();
			this.i = new Label();
			this.a = new JNSDF();
			this.d = new Panel();
			this.e = new Panel();
			this.a = new GroupBox();
			this.e = new Label();
			this.b = new ComboBox();
			this.c = new ComboBox();
			this.f = new Label();
			this.g = new Label();
			this.c = new Label();
			this.d = new Label();
			this.a = new ComboBox();
			this.b = new Label();
			this.f = new Panel();
			this.k = new Label();
			this.d = new ComboBox();
			this.a = new TextBox();
			this.j = new Label();
			this.a = new MultiColumnCombo();
			this.g = new Panel();
			this.n = new Label();
			this.e = new ComboBox();
			this.o = new Label();
			this.m = new Label();
			this.b = new JNSJ();
			this.a.SuspendLayout();
			this.b.SuspendLayout();
			((ISupportInitialize)this.a).BeginInit();
			this.c.SuspendLayout();
			this.d.SuspendLayout();
			this.e.SuspendLayout();
			this.a.SuspendLayout();
			this.f.SuspendLayout();
			((ISupportInitialize)this.a).BeginInit();
			this.g.SuspendLayout();
			base.SuspendLayout();
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Empty;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Controls.Add(this.l);
			this.a.Controls.Add(this.h);
			this.a.Controls.Add(this.a);
			this.a.Location = new Point(8, 0);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒼᓝᓎᓙᒚ");
			this.a.Size = new Size(448, 266);
			this.a.TabIndex = 8;
			this.a.Visible = false;
			this.l.Location = new Point(13, 12);
			this.l.Name = global::a.a("ᓕᓋᓕᒼᓎᓕᓎᓌᓝᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎ");
			this.l.Size = new Size(408, 17);
			this.l.TabIndex = 11;
			this.l.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓏᓘᓛᒉᓝᓑᓎᒉᒭᓛᓘᓙᒉᒭᓘᓠᓗᒉᒵᓒᓜᓝᒣ");
			this.h.Location = new Point(16, 223);
			this.h.Name = global::a.a("ᓕᓋᓕᓀᓊᓛᓗᓒᓗᓐ");
			this.h.Size = new Size(408, 40);
			this.h.TabIndex = 10;
			this.h.Text = global::a.a("ᒓᒓᒷᓘᓝᓎᒣᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓊᓗᓍᒉᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓙᓛᓎᓜᓎᓛᓟᓎᓍᒉᓊᓝᒉᓍᓎᓜᓒᓐᓗᒉᓝᓒᓖᓎᒗᒉᓂᓘᓞᒉᓗᓎᓎᓍᒉᓝᓘᒉᓜᓎᓝᒉᓝᓑᓘᓜᓎᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓒᓗᒉᓝᓑᓎᒉᓍᓛᓘᓙᓍᓘᓠᓗᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓏᓘᓛᓖᒉᓒᓜᒉᓕᓘᓊᓍᓎᓍᒗ");
			this.a.Location = new Point(0, 32);
			this.a.Name = global::a.a("ᓍᓊᓝᓊᒼᓘᓞᓛᓌᓎᒬᓘᓗᓝᓛᓘᓕᒚ");
			this.a.Size = new Size(448, 188);
			this.a.TabIndex = 12;
			this.b.Controls.Add(this.a);
			this.b.Controls.Add(this.a);
			this.b.Location = new Point(8, 0);
			this.b.Name = global::a.a("ᓙᓊᓗᓎᓕᒼᓝᓎᓙᒛ");
			this.b.Size = new Size(448, 266);
			this.b.TabIndex = 9;
			this.b.Visible = false;
			this.a.ColumnAutoResize = true;
			this.a.GridLineStyle = GridLineStyle.Solid;
			this.a.GroupByBoxVisible = false;
			this.a.Location = new Point(8, 32);
			this.a.Name = global::a.a("ᓐᓛᓒᓍᒮᓁᒚ");
			this.a.SaveSettings = false;
			this.a.ScrollBarWidth = 17;
			this.a.Size = new Size(432, 231);
			this.a.TabIndex = 1;
			this.a.ThemedAreas = ThemedArea.None;
			this.a.VisualStyle = VisualStyle.Office2003;
			this.a.Location = new Point(8, 8);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.a.Size = new Size(352, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᓜᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓜᓎᓎᒉᓒᓗᒉᓝᓑᓎᒉᓍᓛᓘᓙᓍᓘᓠᓗᒉᓕᓒᓜᓝ");
			this.a.Enabled = false;
			this.a.Location = new Point(285, 272);
			this.a.Name = global::a.a("ᓋᓝᓗᒷᓎᓡᓝ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 12;
			this.a.Text = global::a.a("ᒷᓎᓡᓝᒉᒖᒧ");
			this.a.Click += this.e;
			this.b.Enabled = false;
			this.b.Location = new Point(197, 272);
			this.b.Name = global::a.a("ᓋᓝᓗᒹᓛᓎᓟᓒᓘᓞᓜ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 13;
			this.b.Text = global::a.a("ᒥᒖᒉᒹᓛᓎᓟᓒᓘᓞᓜ");
			this.b.Click += this.d;
			this.c.Location = new Point(373, 272);
			this.c.Name = global::a.a("ᓋᓝᓗᒯᓒᓗᓒᓜᓑ");
			this.c.Size = new Size(80, 24);
			this.c.TabIndex = 14;
			this.c.Text = global::a.a("ᒯᓒᓗᓒᓜᓑ");
			this.c.Click += this.f;
			this.c.Controls.Add(this.i);
			this.c.Controls.Add(this.a);
			this.c.Location = new Point(8, 0);
			this.c.Name = global::a.a("ᓙᓊᓗᓎᓕᒼᓝᓎᓙᒜ");
			this.c.Size = new Size(448, 266);
			this.c.TabIndex = 15;
			this.c.Visible = false;
			this.i.Location = new Point(8, 8);
			this.i.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒙ");
			this.i.Size = new Size(344, 16);
			this.i.TabIndex = 17;
			this.i.Text = global::a.a("ᒭᓎᓏᓒᓗᓎᒉᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓕᓞᓖᓗᓜᒣ");
			this.a.Location = new Point(8, 24);
			this.a.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᓜᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ");
			this.a.Size = new Size(432, 239);
			this.a.TabIndex = 16;
			this.d.Controls.Add(this.e);
			this.d.Controls.Add(this.f);
			this.d.Location = new Point(8, 0);
			this.d.Name = global::a.a("ᓙᓊᓗᓎᓕᒼᓝᓎᓙᒝ");
			this.d.Size = new Size(448, 263);
			this.d.TabIndex = 16;
			this.d.Visible = false;
			this.e.Controls.Add(this.a);
			this.e.Dock = DockStyle.Fill;
			this.e.Location = new Point(0, 92);
			this.e.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.e.Size = new Size(448, 171);
			this.e.TabIndex = 9;
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.f);
			this.a.Controls.Add(this.g);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.d);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Location = new Point(3, 6);
			this.a.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒚ");
			this.a.Size = new Size(442, 161);
			this.a.TabIndex = 9;
			this.a.TabStop = false;
			this.a.Text = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒼᓎᓝᓝᓒᓗᓐᓜᒣ");
			this.e.AutoSize = true;
			this.e.Location = new Point(6, 17);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒠ");
			this.e.Size = new Size(303, 13);
			this.e.TabIndex = 6;
			this.e.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓝᓘᒉᓞᓜᓎᒉᓊᓜᒉᓝᓑᓎᒉᓊᓌᓝᓞᓊᓕᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			this.b.DropDownStyle = ComboBoxStyle.DropDownList;
			this.b.Location = new Point(110, 85);
			this.b.Name = global::a.a("ᓌᓋᓘᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛ");
			this.b.Size = new Size(308, 21);
			this.b.TabIndex = 3;
			this.c.DropDownStyle = ComboBoxStyle.DropDownList;
			this.c.Location = new Point(110, 133);
			this.c.Name = global::a.a("ᓌᓋᓘᒲᓖᓊᓐᓎᒬᓘᓕᓞᓖᓗ");
			this.c.Size = new Size(308, 21);
			this.c.TabIndex = 5;
			this.f.AutoSize = true;
			this.f.Location = new Point(6, 65);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒡ");
			this.f.Size = new Size(267, 13);
			this.f.TabIndex = 7;
			this.f.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓝᓘᒉᓞᓜᓎᒉᓊᓜᒉᓝᓑᓎᒉᒽᓎᓡᓝᒉᓏᓘᓛᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			this.g.AutoSize = true;
			this.g.Location = new Point(6, 113);
			this.g.Name = global::a.a("ᓕᓊᓋᓎᓕᒢ");
			this.g.Size = new Size(310, 13);
			this.g.TabIndex = 8;
			this.g.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓝᓑᓊᓝᒉᓌᓘᓗᓝᓊᓒᓗᓜᒉᓝᓑᓎᒉᓒᓖᓊᓐᓎᒉᓝᓘᒉᓞᓜᓎᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			this.c.Location = new Point(6, 85);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.c.Size = new Size(96, 16);
			this.c.TabIndex = 2;
			this.c.Text = global::a.a("ᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒣ");
			this.d.Location = new Point(6, 133);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒟ");
			this.d.Size = new Size(96, 16);
			this.d.TabIndex = 4;
			this.d.Text = global::a.a("ᒲᓖᓊᓐᓎᒬᓘᓕᓞᓖᓗᒣ");
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.Location = new Point(110, 37);
			this.a.Name = global::a.a("ᓌᓋᓘᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛ");
			this.a.Size = new Size(308, 21);
			this.a.TabIndex = 1;
			this.b.Location = new Point(6, 37);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.b.Size = new Size(96, 16);
			this.b.TabIndex = 0;
			this.b.Text = global::a.a("ᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒣ");
			this.f.Controls.Add(this.k);
			this.f.Controls.Add(this.d);
			this.f.Controls.Add(this.a);
			this.f.Controls.Add(this.j);
			this.f.Dock = DockStyle.Top;
			this.f.Location = new Point(0, 0);
			this.f.Name = global::a.a("ᓙᓗᓕᒭᓛᓘᓙᒭᓘᓠᓗᒹᓛᓘᓙᓜ");
			this.f.Size = new Size(448, 92);
			this.f.TabIndex = 10;
			this.k.AutoSize = true;
			this.k.Location = new Point(8, 40);
			this.k.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒜ");
			this.k.Size = new Size(228, 13);
			this.k.TabIndex = 11;
			this.k.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᒬᓘᓕᓞᓖᓗᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓞᓜᓎᒉᓝᓑᓒᓜᒉᓍᓛᓘᓙᓍᓘᓠᓗᒣ");
			this.d.DropDownStyle = ComboBoxStyle.DropDownList;
			this.d.Location = new Point(113, 56);
			this.d.Name = global::a.a("ᓌᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.d.Size = new Size(308, 21);
			this.d.TabIndex = 9;
			this.a.Location = new Point(112, 8);
			this.a.Name = global::a.a("ᓝᓎᓡᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(309, 21);
			this.a.TabIndex = 8;
			this.j.Location = new Point(8, 10);
			this.j.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒚ");
			this.j.Size = new Size(32, 16);
			this.j.TabIndex = 7;
			this.j.Text = global::a.a("ᒴᓎᓢᒣ");
			this.a.Location = new Point(5, 280);
			this.a.Name = global::a.a("ᓝᓎᓖᓙ");
			this.a.SelectedIndex = -1;
			this.a.SelectedItem = null;
			this.a.Size = new Size(176, 21);
			this.a.TabIndex = 10;
			this.a.TextAlignment = TextAlignment.Near;
			this.a.UseCompatibleTextRendering = false;
			this.a.Visible = false;
			this.g.Controls.Add(this.n);
			this.g.Controls.Add(this.e);
			this.g.Controls.Add(this.o);
			this.g.Controls.Add(this.m);
			this.g.Controls.Add(this.b);
			this.g.Location = new Point(8, 0);
			this.g.Name = global::a.a("ᓙᓊᓗᓎᓕᒼᓝᓎᓙᒞ");
			this.g.Size = new Size(448, 266);
			this.g.TabIndex = 17;
			this.g.Visible = false;
			this.n.AutoSize = true;
			this.n.Location = new Point(16, 211);
			this.n.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.n.Size = new Size(303, 13);
			this.n.TabIndex = 15;
			this.n.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓝᓘᒉᓞᓜᓎᒉᓊᓜᒉᓝᓑᓎᒉᓊᓌᓝᓞᓊᓕᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			this.e.DropDownStyle = ComboBoxStyle.DropDownList;
			this.e.Location = new Point(157, 232);
			this.e.Name = global::a.a("ᓌᓋᓘᒿᓊᓕᓞᓎᒲᓝᓎᓖᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.e.Size = new Size(288, 21);
			this.e.TabIndex = 14;
			this.o.Location = new Point(33, 234);
			this.o.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒛ");
			this.o.Size = new Size(127, 15);
			this.o.TabIndex = 13;
			this.o.Text = global::a.a("ᒿᓊᓕᓞᓎᒲᓝᓎᓖᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.m.Location = new Point(8, 12);
			this.m.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.m.Size = new Size(408, 17);
			this.m.TabIndex = 11;
			this.m.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓝᓑᓊᓝᒉᓌᓘᓗᓝᓊᓒᓗᓜᒉᓝᓑᓎᒉᒿᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓛᓎᒉᓌᓑᓎᓌᓔᓎᓍᒣ");
			this.b.Location = new Point(0, 32);
			this.b.Name = global::a.a("ᓍᓊᓝᓊᒼᓘᓞᓛᓌᓎᒬᓘᓗᓝᓛᓘᓕᒛ");
			this.b.Size = new Size(448, 176);
			this.b.TabIndex = 12;
			base.ClientSize = new Size(460, 302);
			base.Controls.Add(this.g);
			base.Controls.Add(this.d);
			base.Controls.Add(this.a);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᓀᓒᓣᓊᓛᓍ");
			base.StartPosition = FormStartPosition.CenterScreen;
			this.a.ResumeLayout(false);
			this.b.ResumeLayout(false);
			((ISupportInitialize)this.a).EndInit();
			this.c.ResumeLayout(false);
			this.d.ResumeLayout(false);
			this.e.ResumeLayout(false);
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.f.ResumeLayout(false);
			this.f.PerformLayout();
			((ISupportInitialize)this.a).EndInit();
			this.g.ResumeLayout(false);
			this.g.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00062732 File Offset: 0x00060932
		internal object b()
		{
			return this.a;
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0006273A File Offset: 0x0006093A
		internal void a(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d();
			}
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00062752 File Offset: 0x00060952
		private string c()
		{
			return this.a;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0006275A File Offset: 0x0006095A
		private void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d();
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00062777 File Offset: 0x00060977
		private void d()
		{
			this.f();
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0006277F File Offset: 0x0006097F
		private string a(IComponent A_1, string A_2)
		{
			return A_1.Site.Name + global::a.a("ᒗ") + A_2;
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0006279C File Offset: 0x0006099C
		private void a(GridEXDropDown A_1, GridEXDropDown A_2)
		{
			A_2.SetDataBinding(A_1.DataSource, A_1.DataMember);
			MemoryStream memoryStream = new MemoryStream();
			A_1.SaveLayoutFile(memoryStream);
			memoryStream.Position = 0L;
			A_2.LoadLayoutFile(memoryStream);
			memoryStream.Close();
			A_2.ValueMember = A_1.ValueMember;
			A_2.DisplayMember = A_1.DisplayMember;
			if (A_1.ImageColumn != null)
			{
				A_2.ImageColumn = A_2.Columns[A_1.ImageColumn.Key];
				return;
			}
			A_2.ImageColumn = null;
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00062824 File Offset: 0x00060A24
		private void e()
		{
			this.d.Items.Clear();
			this.d.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.d.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			foreach (object obj in this.b.Tables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj;
				foreach (object obj2 in gridEXTable.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj2;
					GridEXValueListItem item = new GridEXValueListItem(gridEXColumn, gridEXColumn.Key);
					this.d.Items.Add(item);
				}
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00062920 File Offset: 0x00060B20
		internal DialogResult a(GridEXDropDown A_1, IContainer A_2)
		{
			this.a = 4;
			this.Text = global::a.a("ᒶᓞᓕᓝᓒᒬᓘᓕᓞᓖᓗᒬᓘᓖᓋᓘᒉᒬᓘᓗᓏᓒᓐᓞᓛᓊᓝᓒᓘᓗᒉᓀᓒᓣᓊᓛᓍ");
			this.a(A_1, this.a.DropDownList);
			this.a.a(A_2);
			this.a.a(A_1.DataSource);
			this.a.c(A_1.DataMember);
			if (A_1.a == null)
			{
				this.f.Visible = true;
				this.a.Text = A_1.Key;
				if (this.b != null)
				{
					this.e();
				}
			}
			else
			{
				this.h.Visible = false;
				if (A_1.a is CheckedComboBox)
				{
					this.a = 5;
					this.b.a(A_2);
					this.a.a(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒣ"));
					this.a.b(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ"));
					this.b.a(global::a.a("ᒿᓊᓕᓞᓎᓜᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒣ"));
					this.b.b(global::a.a("ᒿᓊᓕᓞᓎᓜᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ"));
					this.a = (CheckedComboBox)A_1.a;
					this.Text = global::a.a("ᒬᓑᓎᓌᓔᓎᓍᒬᓘᓖᓋᓘᒫᓘᓡᒉᒬᓘᓗᓏᓒᓐᓞᓛᓊᓝᓒᓘᓗᒉᓀᓒᓣᓊᓛᓍ");
				}
				this.f.Visible = false;
			}
			this.a = A_1.DataSource;
			this.a = A_1.DataMember;
			this.a(A_1);
			this.f();
			this.a(1);
			DialogResult dialogResult = base.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				this.a(this.a.DropDownList, A_1);
				if (this.a.SelectedIndex == 0)
				{
					A_1.ValueMember = global::a.a("");
				}
				else
				{
					A_1.ValueMember = this.a.Text;
				}
				if (this.b.SelectedIndex == 0)
				{
					A_1.DisplayMember = global::a.a("");
				}
				else
				{
					A_1.DisplayMember = this.b.Text;
				}
				GridEXColumn gridEXColumn = (GridEXColumn)((GridEXValueListItem)this.c.SelectedItem).Value;
				if (gridEXColumn != null)
				{
					A_1.ImageColumn = A_1.Columns[gridEXColumn.Key];
				}
				else
				{
					A_1.ImageColumn = null;
				}
				if (A_1.a == null)
				{
					A_1.Key = this.a.Text;
					if (this.d.SelectedIndex != -1)
					{
						GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)this.d.SelectedItem;
						this.a = (GridEXColumn)gridEXValueListItem.Value;
						this.a.DropDown = A_1;
					}
				}
				else if (this.a != null)
				{
					this.a.ValuesDataMember = this.b.k();
					this.a.ValuesDataSource = this.b.j();
					this.a.ValueItemDataMember = this.e.Text;
				}
			}
			return dialogResult;
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x00062BFB File Offset: 0x00060DFB
		private void a(GridEXDropDown A_1)
		{
			this.a.DataSource = A_1.DataSource;
			this.a.DataMember = A_1.DataMember;
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00062C1F File Offset: 0x00060E1F
		private void c(object A_1, EventArgs A_2)
		{
			this.a.Visible = true;
			this.a.BringToFront();
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00062C38 File Offset: 0x00060E38
		private void f()
		{
			if (this.p())
			{
				this.a.Enabled = (this.g() != this.a);
				this.c.Enabled = (this.g() == this.a);
			}
			else
			{
				this.a.Enabled = false;
				this.c.Enabled = false;
			}
			this.b.Enabled = (this.g() != 1);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00062CB3 File Offset: 0x00060EB3
		private int g()
		{
			return this.b;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00062CBC File Offset: 0x00060EBC
		private void a(int A_1)
		{
			if (this.b != A_1)
			{
				try
				{
					this.a(this.b < A_1);
					this.b = A_1;
					this.k();
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00062D10 File Offset: 0x00060F10
		private void a(bool A_1)
		{
			switch (this.b)
			{
			case 1:
				this.a.DataSource = this.b();
				this.a.DataMember = this.c();
				this.a.Visible = false;
				return;
			case 2:
				if (A_1)
				{
					this.j();
				}
				this.b.Visible = false;
				return;
			case 3:
				((JNSI)this.a).CommitChanges();
				this.c.Visible = false;
				return;
			case 4:
				this.i();
				this.d.Visible = false;
				return;
			case 5:
				this.h();
				this.g.Visible = false;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00062DC4 File Offset: 0x00060FC4
		private void h()
		{
			if (this.e.SelectedIndex <= -1)
			{
				this.a.ValueItemDataMember = global::a.a("");
				return;
			}
			this.a.ValueItemDataMember = ((GridEXValueListItem)this.e.SelectedItem).Text;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00062E18 File Offset: 0x00061018
		private void i()
		{
			if (this.a.SelectedIndex <= -1)
			{
				this.a.ValueMember = global::a.a("");
			}
			else
			{
				this.a.ValueMember = ((GridEXValueListItem)this.a.SelectedItem).Text;
			}
			if (this.b.SelectedIndex == -1)
			{
				this.a.DisplayMember = global::a.a("");
			}
			else
			{
				this.a.DisplayMember = this.b.Text;
			}
			GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)this.c.SelectedItem;
			if (gridEXValueListItem != null)
			{
				this.a.DropDownList.ImageColumn = (GridEXColumn)gridEXValueListItem.Value;
				return;
			}
			this.a.DropDownList.ImageColumn = null;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00062EE8 File Offset: 0x000610E8
		private void j()
		{
			try
			{
				GridEXRow[] checkedRows = this.a.GetCheckedRows();
				ArrayList arrayList = new ArrayList();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					string text = (string)gridEXRow.Cells[global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ")].Value;
					if (!this.b(text))
					{
						arrayList.Add(text);
					}
				}
				for (int j = this.a.DropDownList.Columns.Count - 1; j >= 0; j--)
				{
					GridEXColumn gridEXColumn = this.a.DropDownList.Columns[j];
					if (gridEXColumn.BoundMode == ColumnBoundMode.Bound)
					{
						bool flag = false;
						foreach (GridEXRow gridEXRow2 in checkedRows)
						{
							string strA = (string)gridEXRow2.Cells[global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ")].Value;
							if (string.Compare(strA, gridEXColumn.DataMember, true, CultureInfo.InvariantCulture) == 0)
							{
								flag = true;
							}
						}
						if (!flag)
						{
							this.a.DropDownList.Columns.RemoveAt(j);
						}
					}
				}
				if (arrayList.Count > 0)
				{
					GridEX gridEX = new GridEX();
					gridEX.SetDataBinding(this.b(), this.c());
					gridEX.RetrieveStructure();
					foreach (object obj in arrayList)
					{
						string key = (string)obj;
						if (gridEX.RootTable.Columns.Contains(key))
						{
							GridEXColumn column = gridEX.RootTable.Columns[key];
							gridEX.RootTable.Columns.Remove(column);
							this.a.DropDownList.Columns.Add(column);
						}
					}
				}
				if (this.a != null)
				{
					bool flag2 = false;
					foreach (object obj2 in this.a.DropDownList.Columns)
					{
						GridEXColumn gridEXColumn2 = (GridEXColumn)obj2;
						if (gridEXColumn2.ActAsSelector || gridEXColumn2.ShowRowSelector)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						GridEXColumn gridEXColumn3 = new GridEXColumn();
						gridEXColumn3.ActAsSelector = true;
						gridEXColumn3.Width = 24;
						gridEXColumn3.Key = this.a.Name + global::a.a("ᓈᒼᓎᓕᓎᓌᓝᓘᓛ");
						this.a.DropDownList.Columns.Insert(0, gridEXColumn3);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000631F4 File Offset: 0x000613F4
		private void k()
		{
			switch (this.b)
			{
			case 1:
				this.a.Visible = true;
				break;
			case 2:
				this.o();
				this.b.Visible = true;
				break;
			case 3:
				this.n();
				this.c.Visible = true;
				break;
			case 4:
				this.l();
				this.d.Visible = true;
				break;
			case 5:
				this.g.Visible = true;
				break;
			}
			this.f();
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00063284 File Offset: 0x00061484
		private void l()
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			arrayList3.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			arrayList.Add(new GridEXValueListItem(global::a.a(""), global::a.a("ᒑᒷᓘᓗᓎᒒ")));
			arrayList2.Add(new GridEXValueListItem(global::a.a(""), global::a.a("ᒑᒷᓘᓗᓎᒒ")));
			if (this.b() == null)
			{
				this.b.DropDownStyle = ComboBoxStyle.DropDown;
				this.a.DropDownStyle = ComboBoxStyle.DropDown;
				using (IEnumerator enumerator = this.a.DropDownList.Columns.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridEXColumn gridEXColumn = (GridEXColumn)obj;
						if (gridEXColumn.BoundMode == ColumnBoundMode.Bound && gridEXColumn.DataMember.Length > 0)
						{
							arrayList.Add(new GridEXValueListItem(gridEXColumn.DataMember, gridEXColumn.DataMember));
						}
					}
					goto IL_1AF;
				}
			}
			this.b.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			CurrencyManager currencyManager = (CurrencyManager)this.BindingContext[this.b(), this.c()];
			PropertyDescriptorCollection itemProperties = currencyManager.GetItemProperties();
			foreach (object obj2 in itemProperties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
				arrayList.Add(new GridEXValueListItem(propertyDescriptor.Name, propertyDescriptor.Name));
				arrayList2.Add(new GridEXValueListItem(propertyDescriptor.Name, propertyDescriptor.Name));
			}
			IL_1AF:
			int selectedIndex = 0;
			foreach (object obj3 in this.a.DropDownList.Columns)
			{
				GridEXColumn gridEXColumn2 = (GridEXColumn)obj3;
				if (gridEXColumn2.ColumnType == ColumnType.BoundImage || gridEXColumn2.ColumnType == ColumnType.Image || gridEXColumn2.ColumnType == ColumnType.ImageAndText)
				{
					arrayList3.Add(new GridEXValueListItem(gridEXColumn2, gridEXColumn2.DataMember));
					if (gridEXColumn2 == this.a.DropDownList.ImageColumn)
					{
						selectedIndex = arrayList3.Count - 1;
					}
				}
			}
			this.b.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.b.DataSource = arrayList;
			if (this.a.DisplayMember == global::a.a(""))
			{
				this.b.SelectedIndex = 0;
			}
			else
			{
				this.b.SelectedIndex = this.b.FindString(this.a.DisplayMember);
			}
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.DataSource = arrayList2;
			if (this.a.ValueMember == global::a.a(""))
			{
				this.a.SelectedIndex = 0;
			}
			else
			{
				this.a.SelectedIndex = this.a.FindString(this.a.ValueMember);
			}
			this.c.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.c.DataSource = arrayList3;
			this.c.SelectedIndex = selectedIndex;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0006360C File Offset: 0x0006180C
		private void m()
		{
			if (this.a == null)
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new GridEXValueListItem(global::a.a(""), global::a.a("ᒑᒷᓘᓗᓎᒒ")));
			object obj = this.b.j();
			string dataMember = this.b.k();
			if (obj == null)
			{
				this.e.DropDownStyle = ComboBoxStyle.DropDown;
			}
			else
			{
				this.e.DropDownStyle = ComboBoxStyle.DropDownList;
				CurrencyManager currencyManager = (CurrencyManager)this.BindingContext[obj, dataMember];
				PropertyDescriptorCollection itemProperties = currencyManager.GetItemProperties();
				foreach (object obj2 in itemProperties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
					arrayList.Add(new GridEXValueListItem(propertyDescriptor.Name, propertyDescriptor.Name));
				}
			}
			this.e.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.e.DataSource = arrayList;
			if (this.a.ValueItemDataMember == global::a.a(""))
			{
				this.e.SelectedIndex = 0;
				return;
			}
			this.e.SelectedIndex = this.e.FindString(this.a.ValueItemDataMember);
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00063768 File Offset: 0x00061968
		private void n()
		{
			JNSI jnsi = this.a;
			jnsi.SelectedObject = null;
			jnsi.SelectedObject = this.a.DropDownList.Columns;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0006379C File Offset: 0x0006199C
		private void o()
		{
			CurrencyManager currencyManager = (CurrencyManager)this.BindingContext[this.b(), this.c()];
			PropertyDescriptorCollection itemProperties = currencyManager.GetItemProperties();
			ArrayList arrayList = new ArrayList();
			foreach (object obj in itemProperties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				GridEXValueListItem value = new GridEXValueListItem(propertyDescriptor.Name, propertyDescriptor.Name);
				arrayList.Add(value);
			}
			this.a.DataSource = arrayList;
			this.a.GroupByBoxVisible = false;
			GridEXTable gridEXTable = new GridEXTable();
			GridEXColumn gridEXColumn = gridEXTable.Columns.Add(global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"));
			gridEXColumn.ActAsSelector = true;
			gridEXColumn.AllowSize = false;
			gridEXColumn.Caption = global::a.a("");
			gridEXColumn.i = 24;
			gridEXColumn = gridEXTable.Columns.Add(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"));
			gridEXColumn.DataMember = global::a.a("ᒽᓎᓡᓝ");
			gridEXColumn.Selectable = false;
			gridEXColumn.AllowSize = true;
			this.a.RootTable = gridEXTable;
			this.a.ColumnAutoResize = true;
			GridEXRow[] rows = this.a.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (this.b((string)gridEXRow.Cells[global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ")].Value))
				{
					gridEXRow.IsChecked = true;
				}
			}
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00063944 File Offset: 0x00061B44
		private bool b(string A_1)
		{
			foreach (object obj in this.a.DropDownList.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.BoundMode == ColumnBoundMode.Bound && string.Compare(gridEXColumn.DataMember, A_1, true, CultureInfo.InvariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000639C4 File Offset: 0x00061BC4
		private bool p()
		{
			int num = this.b;
			return num != 1 || this.a.f();
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000639E9 File Offset: 0x00061BE9
		private void d(object A_1, EventArgs A_2)
		{
			if (this.b == 3 && this.b() == null)
			{
				this.a(1);
				return;
			}
			this.a(this.g() - 1);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00063A12 File Offset: 0x00061C12
		private void e(object A_1, EventArgs A_2)
		{
			if (this.b == 1 && this.b() == null)
			{
				this.a(3);
				return;
			}
			this.a(this.g() + 1);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00063A3B File Offset: 0x00061C3B
		private void f(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x040004E3 RID: 1251
		private int a = 4;

		// Token: 0x040004E4 RID: 1252
		private JNSDF a;

		// Token: 0x040004E5 RID: 1253
		private Panel a;

		// Token: 0x040004E6 RID: 1254
		private Panel b;

		// Token: 0x040004E7 RID: 1255
		internal MultiColumnCombo a;

		// Token: 0x040004E8 RID: 1256
		private ImageList a;

		// Token: 0x040004E9 RID: 1257
		private Button a;

		// Token: 0x040004EA RID: 1258
		private Button b;

		// Token: 0x040004EB RID: 1259
		private Button c;

		// Token: 0x040004EC RID: 1260
		private Label a;

		// Token: 0x040004ED RID: 1261
		private GridEX a;

		// Token: 0x040004EE RID: 1262
		private Panel c;

		// Token: 0x040004EF RID: 1263
		private Panel d;

		// Token: 0x040004F0 RID: 1264
		private Label b;

		// Token: 0x040004F1 RID: 1265
		private ComboBox a;

		// Token: 0x040004F2 RID: 1266
		private ComboBox b;

		// Token: 0x040004F3 RID: 1267
		private Label c;

		// Token: 0x040004F4 RID: 1268
		private ComboBox c;

		// Token: 0x040004F5 RID: 1269
		private Label d;

		// Token: 0x040004F6 RID: 1270
		private Label e;

		// Token: 0x040004F7 RID: 1271
		private Label f;

		// Token: 0x040004F8 RID: 1272
		private Label g;

		// Token: 0x040004F9 RID: 1273
		private Label h;

		// Token: 0x040004FA RID: 1274
		private Label i;

		// Token: 0x040004FB RID: 1275
		private Panel e;

		// Token: 0x040004FC RID: 1276
		private Label j;

		// Token: 0x040004FD RID: 1277
		private Panel f;

		// Token: 0x040004FE RID: 1278
		private TextBox a;

		// Token: 0x040004FF RID: 1279
		private ComboBox d;

		// Token: 0x04000500 RID: 1280
		private Label k;

		// Token: 0x04000502 RID: 1282
		private Label l;

		// Token: 0x04000503 RID: 1283
		private GroupBox a;

		// Token: 0x04000504 RID: 1284
		private JNSJ a;

		// Token: 0x04000505 RID: 1285
		private Panel g;

		// Token: 0x04000506 RID: 1286
		private Label m;

		// Token: 0x04000507 RID: 1287
		private JNSJ b;

		// Token: 0x04000508 RID: 1288
		private Label n;

		// Token: 0x04000509 RID: 1289
		private ComboBox e;

		// Token: 0x0400050A RID: 1290
		private Label o;

		// Token: 0x0400050B RID: 1291
		private CheckedComboBox a;

		// Token: 0x0400050C RID: 1292
		private object a;

		// Token: 0x0400050D RID: 1293
		private string a = global::a.a("");

		// Token: 0x0400050E RID: 1294
		internal GridEX b;

		// Token: 0x0400050F RID: 1295
		internal GridEXColumn a;

		// Token: 0x04000510 RID: 1296
		private int b;
	}
}
