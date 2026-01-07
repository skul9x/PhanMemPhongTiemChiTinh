using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000CF RID: 207
	public partial class AddPanelWizard : Form
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x0009AB3C File Offset: 0x00098D3C
		public AddPanelWizard()
		{
			this.c();
			this.a = 0;
			this.a = new Control[3];
			this.a[0] = this.d;
			this.a[1] = this.a;
			this.a[2] = this.b;
			this.b = 3;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0009ABA0 File Offset: 0x00098DA0
		private bool a()
		{
			return this.a;
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0009ABA8 File Offset: 0x00098DA8
		private void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0009ABC0 File Offset: 0x00098DC0
		private void b()
		{
			this.a.Panels.Clear();
			if (!this.a)
			{
				this.a = new UIPanel();
			}
			else
			{
				this.a = new UIPanelGroup((PanelGroupStyle)this.d.SelectedItem.Value);
				((UIPanelGroup)this.a).StaticGroup = true;
				((UIPanelGroup)this.a).Panels.Add(new UIPanel(global::a.a("ᒼᓊᓖᓙᓕᓎᒉᒬᓑᓒᓕᓍᒉᒹᓊᓗᓎᓕ")));
				((UIPanelGroup)this.a).Panels.Add(new UIPanel(global::a.a("ᒼᓊᓖᓙᓕᓎᒉᒬᓑᓒᓕᓍᒉᒹᓊᓗᓎᓕ")));
			}
			this.a.Text = this.a.Text;
			this.a.Panels.Add(this.a);
			this.a.a(this.a);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0009ACC8 File Offset: 0x00098EC8
		private void c()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(AddPanelWizard));
			this.a = new Button();
			this.b = new Button();
			this.a = new ImageList(this.a);
			this.a = new Panel();
			this.e = new GroupBox();
			this.b = new TextBox();
			this.f = new Label();
			this.h = new Label();
			this.a = new TextBox();
			this.a = new JNSDD();
			this.d = new GroupBox();
			this.c = new Panel();
			this.n = new Label();
			this.a = new Label();
			this.b = new Label();
			this.c = new Button();
			this.a = new RadioButton();
			this.b = new Panel();
			this.c = new GroupBox();
			this.e = new UIComboBox();
			this.f = new UIComboBox();
			this.p = new Label();
			this.d = new PictureBox();
			this.b = new RadioButton();
			this.b = new GroupBox();
			this.c = new Label();
			this.a = new UIComboBox();
			this.r = new Label();
			this.c = new PictureBox();
			this.c = new RadioButton();
			this.o = new Label();
			this.a = new GroupBox();
			this.e = new PictureBox();
			this.q = new Label();
			this.a = new CheckBox();
			this.e = new Label();
			this.c = new UIComboBox();
			this.b = new UIComboBox();
			this.d = new Label();
			this.d = new Panel();
			this.g = new UIComboBox();
			this.f = new PictureBox();
			this.f = new RadioButton();
			this.b = new PictureBox();
			this.a = new PictureBox();
			this.m = new Label();
			this.l = new Label();
			this.k = new Label();
			this.j = new Label();
			this.i = new Label();
			this.g = new Label();
			this.d = new UIComboBox();
			this.e = new RadioButton();
			this.d = new RadioButton();
			this.d = new Button();
			this.a.SuspendLayout();
			this.e.SuspendLayout();
			this.d.SuspendLayout();
			this.b.SuspendLayout();
			this.c.SuspendLayout();
			((ISupportInitialize)this.d).BeginInit();
			this.b.SuspendLayout();
			((ISupportInitialize)this.c).BeginInit();
			this.a.SuspendLayout();
			((ISupportInitialize)this.e).BeginInit();
			this.d.SuspendLayout();
			((ISupportInitialize)this.f).BeginInit();
			((ISupportInitialize)this.b).BeginInit();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(419, 348);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.ImageAlign = ContentAlignment.MiddleRight;
			this.b.ImageIndex = 2;
			this.b.ImageList = this.a;
			this.b.Location = new Point(327, 348);
			this.b.Name = global::a.a("ᓌᓖᓍᒷᓎᓡᓝ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 6;
			this.b.Text = global::a.a("ᒉᒉᒉᒷᓎᓡᓝ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.b.Click += this.c;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓊᓐᓎᒵᓒᓜᓝᒚᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.d);
			this.a.Controls.Add(this.n);
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓜᓝᓎᓙᒛ");
			this.a.Size = new Size(586, 340);
			this.a.TabIndex = 7;
			this.a.Visible = false;
			this.e.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.e.Controls.Add(this.b);
			this.e.Controls.Add(this.f);
			this.e.Controls.Add(this.h);
			this.e.Controls.Add(this.a);
			this.e.Controls.Add(this.a);
			this.e.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.e.Location = new Point(10, 40);
			this.e.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒝ");
			this.e.Size = new Size(340, 290);
			this.e.TabIndex = 26;
			this.e.TabStop = false;
			this.e.Text = global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒣ");
			this.b.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.b.Location = new Point(61, 22);
			this.b.Name = global::a.a("ᓝᓡᓝᒷᓊᓖᓎ");
			this.b.Size = new Size(110, 21);
			this.b.TabIndex = 0;
			this.f.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.f.Location = new Point(181, 25);
			this.f.Name = global::a.a("ᓕᓋᓕᒽᓎᓡᓝ");
			this.f.Size = new Size(35, 13);
			this.f.TabIndex = 4;
			this.f.Text = global::a.a("ᒽᓎᓡᓝᒣ");
			this.h.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.h.Location = new Point(13, 24);
			this.h.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.h.Size = new Size(43, 15);
			this.h.TabIndex = 1;
			this.h.Text = global::a.a("ᒷᓊᓖᓎᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(220, 22);
			this.a.Name = global::a.a("ᓝᓡᓝᒽᓎᓡᓝ");
			this.a.Size = new Size(110, 21);
			this.a.TabIndex = 3;
			this.a.TextChanged += this.k;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(9, 52);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒬᓘᓗᓝᓛᓘᓕᒚ");
			this.a.Size = new Size(324, 230);
			this.a.TabIndex = 15;
			this.d.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right);
			this.d.Controls.Add(this.c);
			this.d.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.d.Location = new Point(358, 40);
			this.d.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒜ");
			this.d.Size = new Size(228, 290);
			this.d.TabIndex = 25;
			this.d.TabStop = false;
			this.d.Text = global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒣ");
			this.c.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.c.BackColor = SystemColors.AppWorkspace;
			this.c.Location = new Point(8, 17);
			this.c.Name = global::a.a("ᓙᓊᓗᓎᓕᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
			this.c.Size = new Size(212, 262);
			this.c.TabIndex = 13;
			this.n.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.n.BackColor = SystemColors.ControlDark;
			this.n.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.n.ForeColor = SystemColors.ControlLightLight;
			this.n.ImageAlign = ContentAlignment.MiddleLeft;
			this.n.Location = new Point(8, 8);
			this.n.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒛ");
			this.n.Size = new Size(572, 25);
			this.n.TabIndex = 24;
			this.n.Text = global::a.a("ᒉᒉᒹᓊᓗᓎᓕᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒣ");
			this.n.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Location = new Point(23, 45);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.a.Size = new Size(63, 13);
			this.a.TabIndex = 10;
			this.a.Text = global::a.a("ᒭᓘᓌᓔᒼᓝᓊᓝᓎᒣ");
			this.b.Location = new Point(281, 45);
			this.b.Name = global::a.a("ᓕᓋᓕᒭᓘᓌᓔᒼᓝᓢᓕᓎ");
			this.b.Size = new Size(72, 15);
			this.b.TabIndex = 8;
			this.b.Text = global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎᒣ");
			this.c.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.c.ImageAlign = ContentAlignment.MiddleLeft;
			this.c.ImageIndex = 3;
			this.c.ImageList = this.a;
			this.c.Location = new Point(244, 348);
			this.c.Name = global::a.a("ᓌᓖᓍᒹᓛᓎᓟᓒᓘᓞᓜ");
			this.c.Size = new Size(80, 24);
			this.c.TabIndex = 8;
			this.c.Text = global::a.a("ᒉᒉᒉᒹᓛᓎᓟᓒᓘᓞᓜ");
			this.c.TextAlign = ContentAlignment.MiddleRight;
			this.c.Click += this.g;
			this.a.Location = new Point(43, 43);
			this.a.Name = global::a.a("ᓘᓙᓝᒹᓊᓛᓎᓗᓝᒚ");
			this.a.Size = new Size(77, 17);
			this.a.TabIndex = 13;
			this.a.Text = global::a.a("ᒻᓘᓘᓝᒉᒹᓊᓗᓎᓕ");
			this.a.CheckedChanged += this.h;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.b.Controls.Add(this.a);
			this.b.Controls.Add(this.c);
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.c);
			this.b.Controls.Add(this.o);
			this.b.Controls.Add(this.a);
			this.b.Location = new Point(0, 0);
			this.b.Name = global::a.a("ᓜᓝᓎᓙᒜ");
			this.b.Size = new Size(586, 340);
			this.b.TabIndex = 9;
			this.b.Visible = false;
			this.c.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.c.Controls.Add(this.a);
			this.c.Controls.Add(this.e);
			this.c.Controls.Add(this.f);
			this.c.Controls.Add(this.b);
			this.c.Controls.Add(this.p);
			this.c.Controls.Add(this.d);
			this.c.Location = new Point(29, 45);
			this.c.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒛ");
			this.c.Size = new Size(530, 76);
			this.c.TabIndex = 28;
			this.c.TabStop = false;
			this.e.ComboStyle = ComboStyle.DropDownList;
			this.e.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.e.Enabled = false;
			this.e.ImageList = this.a;
			this.e.Location = new Point(115, 43);
			this.e.Name = global::a.a("ᓌᓋᓘᒭᓘᓌᓔᒼᓝᓊᓝᓎ");
			this.e.Size = new Size(144, 22);
			this.e.TabIndex = 24;
			this.e.SelectedItemChanged += this.m;
			this.f.ComboStyle = ComboStyle.DropDownList;
			this.f.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.f.Enabled = false;
			this.f.ImageList = this.a;
			this.f.Location = new Point(351, 43);
			this.f.Name = global::a.a("ᓌᓋᓘᒭᓘᓌᓔᒼᓝᓢᓕᓎ");
			this.f.Size = new Size(144, 22);
			this.f.TabIndex = 25;
			this.f.SelectedItemChanged += this.n;
			this.p.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.p.Location = new Point(115, 18);
			this.p.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.p.Size = new Size(391, 12);
			this.p.TabIndex = 29;
			this.p.Text = global::a.a("ᒪᓗᒉᓒᓗᓍᓎᓙᓎᓗᓍᓎᓗᓝᒉᒹᓊᓗᓎᓕᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓋᓎᒉᓕᓘᓌᓊᓝᓎᓍᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓝᓑᓎᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒗ");
			this.d.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒝᒗᒲᓖᓊᓐᓎ"));
			this.d.Location = new Point(43, 19);
			this.d.Name = global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒝ");
			this.d.Size = new Size(16, 16);
			this.d.TabIndex = 30;
			this.d.TabStop = false;
			this.b.Location = new Point(43, 135);
			this.b.Name = global::a.a("ᓘᓙᓝᒹᓊᓛᓎᓗᓝᒛ");
			this.b.Size = new Size(159, 17);
			this.b.TabIndex = 14;
			this.b.Text = global::a.a("ᒪᓍᓍᒉᓝᓘᒉᒮᓡᓒᓜᓝᓒᓗᓐᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙ");
			this.b.CheckedChanged += this.i;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.b.Controls.Add(this.c);
			this.b.Controls.Add(this.a);
			this.b.Controls.Add(this.r);
			this.b.Controls.Add(this.c);
			this.b.Location = new Point(29, 134);
			this.b.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒚ");
			this.b.Size = new Size(530, 76);
			this.b.TabIndex = 27;
			this.b.TabStop = false;
			this.c.Location = new Point(23, 50);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.c.Size = new Size(73, 16);
			this.c.TabIndex = 17;
			this.c.Text = global::a.a("ᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᓜᒣ");
			this.a.ComboStyle = ComboStyle.DropDownList;
			this.a.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Enabled = false;
			this.a.ImageList = this.a;
			this.a.Location = new Point(115, 46);
			this.a.Name = global::a.a("ᓌᓋᓘᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᓜ");
			this.a.Size = new Size(256, 22);
			this.a.TabIndex = 15;
			this.r.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.r.Location = new Point(115, 21);
			this.r.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒝ");
			this.r.Size = new Size(313, 12);
			this.r.TabIndex = 31;
			this.r.Text = global::a.a("ᒽᓑᓒᓜᒉᒹᓊᓗᓎᓕᒉᓠᓒᓕᓕᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓊᓗᒉᓎᓡᓒᓜᓝᓒᓗᓐᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒗ");
			this.c.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒜᒗᒲᓖᓊᓐᓎ"));
			this.c.Location = new Point(21, 20);
			this.c.Name = global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒜ");
			this.c.Size = new Size(88, 24);
			this.c.SizeMode = PictureBoxSizeMode.AutoSize;
			this.c.TabIndex = 31;
			this.c.TabStop = false;
			this.c.Location = new Point(43, 225);
			this.c.Name = global::a.a("ᓘᓙᓝᒹᓊᓛᓎᓗᓝᒜ");
			this.c.Size = new Size(148, 16);
			this.c.TabIndex = 16;
			this.c.Text = global::a.a("ᒉᒬᓛᓎᓊᓝᓎᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒉᓠᓒᓝᓑᒣ");
			this.c.CheckedChanged += this.j;
			this.o.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.o.BackColor = SystemColors.ControlDark;
			this.o.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.o.ForeColor = SystemColors.ControlLightLight;
			this.o.ImageAlign = ContentAlignment.MiddleLeft;
			this.o.Location = new Point(8, 8);
			this.o.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒜ");
			this.o.Size = new Size(572, 25);
			this.o.TabIndex = 26;
			this.o.Text = global::a.a("ᒉᒉᒹᓊᓗᓎᓕᒉᒼᓎᓝᓝᓒᓗᓐᓜᒣ");
			this.o.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.q);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.d);
			this.a.Enabled = false;
			this.a.Location = new Point(29, 223);
			this.a.Name = global::a.a("ᓐᓛᓙᒰᓛᓘᓞᓙᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.Size = new Size(530, 108);
			this.a.TabIndex = 23;
			this.a.TabStop = false;
			this.e.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒞᒗᒲᓖᓊᓐᓎ"));
			this.e.Location = new Point(21, 20);
			this.e.Name = global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒞ");
			this.e.Size = new Size(88, 24);
			this.e.TabIndex = 32;
			this.e.TabStop = false;
			this.q.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.q.Location = new Point(113, 26);
			this.q.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.q.Size = new Size(371, 12);
			this.q.TabIndex = 30;
			this.q.Text = global::a.a("ᒽᓑᓒᓜᒉᒹᓊᓗᓎᓕᒉᓠᓒᓕᓕᒉᓌᓛᓎᓊᓝᓎᒉᓊᒉᒷᓎᓠᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒉᓜᓎᓕᓎᓌᓝᓎᓍᒉᓋᓎᓕᓘᓠᒗ");
			this.a.CheckAlign = ContentAlignment.MiddleRight;
			this.a.Location = new Point(416, 74);
			this.a.Name = global::a.a("ᓌᓑᓎᓌᓔᒫᓘᓡᒚ");
			this.a.Size = new Size(92, 24);
			this.a.TabIndex = 24;
			this.a.Text = global::a.a("ᒼᓝᓊᓝᓒᓌᒉᒰᓛᓘᓞᓙ");
			this.e.Location = new Point(22, 81);
			this.e.Name = global::a.a("ᓕᓋᓕᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ");
			this.e.Size = new Size(72, 15);
			this.e.TabIndex = 23;
			this.e.Text = global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎᒣ");
			this.c.ComboStyle = ComboStyle.DropDownList;
			this.c.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.c.Enabled = false;
			this.c.Location = new Point(113, 77);
			this.c.Name = global::a.a("ᓌᓋᓘᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ");
			this.c.Size = new Size(256, 21);
			this.c.TabIndex = 20;
			this.b.ComboStyle = ComboStyle.DropDownList;
			this.b.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.b.Enabled = false;
			this.b.Location = new Point(113, 51);
			this.b.Name = global::a.a("ᓌᓋᓘᒹᓊᓗᓎᓕᓜ");
			this.b.Size = new Size(256, 21);
			this.b.TabIndex = 18;
			this.d.Location = new Point(22, 55);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.d.Size = new Size(88, 16);
			this.d.TabIndex = 19;
			this.d.Text = global::a.a("ᒹᓊᓗᓎᓕᒣ");
			this.d.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.d.Controls.Add(this.g);
			this.d.Controls.Add(this.f);
			this.d.Controls.Add(this.f);
			this.d.Controls.Add(this.b);
			this.d.Controls.Add(this.a);
			this.d.Controls.Add(this.m);
			this.d.Controls.Add(this.l);
			this.d.Controls.Add(this.k);
			this.d.Controls.Add(this.j);
			this.d.Controls.Add(this.i);
			this.d.Controls.Add(this.g);
			this.d.Controls.Add(this.d);
			this.d.Controls.Add(this.e);
			this.d.Controls.Add(this.d);
			this.d.Location = new Point(0, 0);
			this.d.Name = global::a.a("ᓜᓝᓎᓙᒚ");
			this.d.Size = new Size(586, 340);
			this.d.TabIndex = 10;
			this.g.ComboStyle = ComboStyle.DropDownList;
			this.g.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.g.Enabled = false;
			this.g.Location = new Point(193, 291);
			this.g.Name = global::a.a("ᓌᓋᓘᒮᓡᓒᓜᓝᓒᓗᓐᒹᓊᓗᓎᓕᓜ");
			this.g.Size = new Size(286, 21);
			this.g.TabIndex = 32;
			this.g.Visible = false;
			this.g.SelectedIndexChanged += this.p;
			this.f.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓒᓖᓐᒮᓡᓒᓜᓝᓒᓗᓐᒹᓊᓗᓎᓕᒗᒲᓖᓊᓐᓎ"));
			this.f.Location = new Point(43, 291);
			this.f.Name = global::a.a("ᓒᓖᓐᒮᓡᓒᓜᓝᓒᓗᓐᒹᓊᓗᓎᓕ");
			this.f.Size = new Size(16, 16);
			this.f.TabIndex = 31;
			this.f.TabStop = false;
			this.f.Visible = false;
			this.f.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.f.Location = new Point(23, 288);
			this.f.Name = global::a.a("ᓘᓙᓝᒮᓡᓒᓜᓝᓒᓗᓐᒹᓊᓗᓎᓕ");
			this.f.Size = new Size(237, 24);
			this.f.TabIndex = 30;
			this.f.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒾᓜᓎᒉᒮᓡᓒᓜᓝᓒᓗᓐᒉᒹᓊᓗᓎᓕᒣ");
			this.f.Visible = false;
			this.f.CheckedChanged += this.q;
			this.b.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒛᒗᒲᓖᓊᓐᓎ"));
			this.b.Location = new Point(40, 163);
			this.b.Name = global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒛ");
			this.b.Size = new Size(16, 16);
			this.b.TabIndex = 29;
			this.b.TabStop = false;
			this.a.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒚᒗᒲᓖᓊᓐᓎ"));
			this.a.Location = new Point(40, 63);
			this.a.Name = global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒚ");
			this.a.Size = new Size(16, 16);
			this.a.TabIndex = 28;
			this.a.TabStop = false;
			this.m.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.m.Location = new Point(67, 244);
			this.m.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒚ");
			this.m.Size = new Size(507, 48);
			this.m.TabIndex = 27;
			this.m.Text = global::a.a("ᒼᓝᓊᓝᓒᓌᒉᒰᓛᓘᓞᓙᓜᒉᓠᓘᓛᓔᒉᓊᓜᒉᓊᒉᒼᓒᓗᓐᓕᓎᒉᒹᓊᓗᓎᓕᒉᓋᓞᓝᒉᓒᓗᓜᓝᓎᓊᓍᒉᓘᓏᒉᓑᓘᓜᓝᓒᓗᓐᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓝᓑᓎᓢᒉᓠᓒᓕᓕᒉᓌᓘᓗᓝᓊᓒᓗᒉᓘᓝᓑᓎᓛᒉᓙᓊᓗᓎᓕᓜᒗᒉᒉᒉᒉᒉᒉᒉᒉᒉᒉᒉᒉᒉᒉᒪᓏᓝᓎᓛᒉᓌᓛᓎᓊᓝᓒᓗᓐᒉᓝᓑᓎᒉᒼᓝᓊᓝᓒᓌᒉᒰᓛᓘᓞᓙᒉᓢᓘᓞᒉᓌᓊᓗᒉᓊᓍᓍᒉᓜᓒᓗᓐᓕᓎᒉᓙᓊᓗᓎᓕᓜᒉᓝᓘᒉᓒᓝᒗ");
			this.l.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.l.Location = new Point(67, 110);
			this.l.Name = global::a.a("ᓕᓊᓋᓎᓕᒚᒙ");
			this.l.Size = new Size(476, 30);
			this.l.TabIndex = 26;
			this.l.Text = global::a.a("ᒹᓊᓗᓎᓕᓜᒉᓌᓊᓗᒉᓋᓎᒉᓍᓘᓌᓔᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒕᒉᓋᓎᒉᓙᓊᓛᓝᒉᓘᓏᒉᓊᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒉᓘᓛᒉᓏᓕᓘᓊᓝᒉᓒᓗᒉᓊᒉᓜᓎᓙᓊᓛᓊᓝᓎᒉᓠᓒᓗᓍᓘᓠᒗ");
			this.k.Location = new Point(67, 222);
			this.k.Name = global::a.a("ᓕᓊᓋᓎᓕᒢ");
			this.k.Size = new Size(507, 22);
			this.k.TabIndex = 25;
			this.k.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓒᓜᒉᓘᓙᓝᓒᓘᓗᒉᓠᓑᓎᓗᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓛᓎᓊᓝᓎᒉᓊᒉᓐᓛᓘᓞᓙᒉᓘᓏᒉᓙᓊᓗᓎᓕᓜᒉᓝᓑᓊᓝᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓖᓘᓍᓒᓏᓒᓎᓍᒉᓋᓢᒉᓝᓑᓎᒉᓞᓜᓎᓛᒗᒉ");
			this.j.Location = new Point(67, 91);
			this.j.Name = global::a.a("ᓕᓊᓋᓎᓕᒡ");
			this.j.Size = new Size(483, 17);
			this.j.TabIndex = 24;
			this.j.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓒᓜᒉᓘᓙᓝᓒᓘᓗᒉᓠᓑᓎᓗᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓛᓎᓊᓝᓎᒉᓊᒉᓙᓊᓗᓎᓕᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓌᓘᓗᓝᓊᓒᓗᒉᓘᓝᓑᓎᓛᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓒᓗᒉᓒᓝᒗᒉ");
			this.i.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.i.BackColor = SystemColors.ControlDark;
			this.i.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.i.ForeColor = SystemColors.ControlLightLight;
			this.i.ImageAlign = ContentAlignment.MiddleLeft;
			this.i.Location = new Point(8, 8);
			this.i.Name = global::a.a("ᓕᓊᓋᓎᓕᒠ");
			this.i.Size = new Size(572, 25);
			this.i.TabIndex = 23;
			this.i.Text = global::a.a("ᒉᒉᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓝᓢᓙᓎᒉᓘᓏᒉᓙᓊᓗᓎᓕᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓛᓎᓊᓝᓎᒣ");
			this.i.TextAlign = ContentAlignment.MiddleLeft;
			this.g.Location = new Point(69, 185);
			this.g.Name = global::a.a("ᓕᓊᓋᓎᓕᒟ");
			this.g.Size = new Size(78, 24);
			this.g.TabIndex = 22;
			this.g.Text = global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎᒣ");
			this.g.TextAlign = ContentAlignment.MiddleLeft;
			this.d.ComboStyle = ComboStyle.DropDownList;
			this.d.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.d.Enabled = false;
			this.d.Location = new Point(154, 188);
			this.d.Name = global::a.a("ᓌᓋᓘᒼᓝᓊᓝᓒᓌᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ");
			this.d.Size = new Size(184, 21);
			this.d.TabIndex = 21;
			this.e.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.e.Location = new Point(21, 158);
			this.e.Name = global::a.a("ᓘᓙᓝᒬᓛᓎᓊᓝᓎᒼᓝᓊᓝᓒᓌᒰᓛᓘᓞᓙ");
			this.e.Size = new Size(283, 24);
			this.e.TabIndex = 1;
			this.e.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒬᓛᓎᓊᓝᓎᒉᒼᓝᓊᓝᓒᓌᒉᒰᓛᓘᓞᓙᒗᒗᒗ");
			this.e.CheckedChanged += this.l;
			this.d.Checked = true;
			this.d.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.d.Location = new Point(21, 61);
			this.d.Name = global::a.a("ᓘᓙᓝᒬᓛᓎᓊᓝᓎᒹᓊᓗᓎᓕ");
			this.d.Size = new Size(160, 24);
			this.d.TabIndex = 0;
			this.d.TabStop = true;
			this.d.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒬᓛᓎᓊᓝᓎᒉᒹᓊᓗᓎᓕᒗᒗᒗ");
			this.d.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.d.DialogResult = DialogResult.Cancel;
			this.d.Location = new Point(504, 348);
			this.d.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.d.Size = new Size(80, 24);
			this.d.TabIndex = 11;
			this.d.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.d.Click += this.o;
			base.AcceptButton = this.a;
			this.AutoScaleBaseSize = new Size(5, 14);
			base.CancelButton = this.d;
			base.ClientSize = new Size(592, 380);
			base.Controls.Add(this.d);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.d);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Icon = (Icon)componentResourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒪᓍᓍᒹᓊᓗᓎᓕᓀᓒᓣᓊᓛᓍ");
			base.ShowInTaskbar = false;
			base.SizeGripStyle = SizeGripStyle.Hide;
			this.Text = global::a.a("ᒪᓍᓍᒉᒹᓊᓗᓎᓕᒉᓀᓒᓣᓊᓛᓍ");
			base.Load += this.b;
			this.a.ResumeLayout(false);
			this.e.ResumeLayout(false);
			this.e.PerformLayout();
			this.d.ResumeLayout(false);
			this.b.ResumeLayout(false);
			this.c.ResumeLayout(false);
			((ISupportInitialize)this.d).EndInit();
			this.b.ResumeLayout(false);
			this.b.PerformLayout();
			((ISupportInitialize)this.c).EndInit();
			this.a.ResumeLayout(false);
			((ISupportInitialize)this.e).EndInit();
			this.d.ResumeLayout(false);
			((ISupportInitialize)this.f).EndInit();
			((ISupportInitialize)this.b).EndInit();
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0009D2AC File Offset: 0x0009B4AC
		private void a(object A_1, EventArgs A_2)
		{
			DialogResult dialogResult = DialogResult.OK;
			if (this.f.Checked)
			{
				if (this.g.SelectedItem == null)
				{
					MessageBox.Show(global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓊᓍᓍᒉᓝᓘᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
					JNSBD.a(this.g);
					dialogResult = DialogResult.None;
				}
			}
			else
			{
				if (this.a == 0)
				{
					this.a(1);
				}
				if (!this.a(this.b, this.b.Text))
				{
					MessageBox.Show(global::a.a("ᒷᓊᓖᓎᒣᒉᒐ") + this.b.Text + global::a.a("ᒐᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓜᓜᓒᓐᓗᓎᓍᒗ"));
					JNSBD.a(this.b);
					dialogResult = DialogResult.None;
				}
				if (this.b.Checked)
				{
					if (this.a.SelectedItem == null)
					{
						MessageBox.Show(global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒉᓝᓘᒉᓠᓑᓒᓌᓑᒉᓝᓑᓎᒉᓗᓎᓠᒉᓙᓊᓗᓎᓕᒉᓠᓒᓕᓕᒉᓋᓎᒉᓊᓍᓍᓎᓍᒗ"));
						JNSBD.a(this.a);
						dialogResult = DialogResult.None;
					}
				}
				else if (this.c.Checked && this.b.SelectedItem == null)
				{
					MessageBox.Show(global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒉᓝᓘᒉᓐᓛᓘᓞᓙᒉᓝᓑᓎᒉᓗᓎᓠᒉᓙᓊᓗᓎᓕᒉᓠᓒᓝᓑᒗ"));
					this.b.Focus();
					dialogResult = DialogResult.None;
				}
			}
			base.DialogResult = dialogResult;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0009D3D4 File Offset: 0x0009B5D4
		internal UIPanelBase a(UIPanelManager A_1)
		{
			this.b = A_1;
			this.a = new UIPanelManager();
			this.a.ImageList = this.b.ImageList;
			this.a.LoadLayout(this.b.GetLayout());
			this.a.AllowPanelDrag = false;
			this.a.AllowPanelDrop = false;
			this.a.Panels.Clear();
			this.a.ContainerControl = this.c;
			this.b();
			if (base.ShowDialog() == DialogResult.OK)
			{
				return this.d();
			}
			return null;
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0009D470 File Offset: 0x0009B670
		internal UIPanelBase a(UIPanelManager A_1, bool A_2)
		{
			this.b = A_1;
			this.a = new UIPanelManager();
			this.a.ImageList = this.b.ImageList;
			this.a.LoadLayout(this.b.GetLayout());
			this.a.AllowPanelDrag = false;
			this.a.AllowPanelDrop = false;
			this.a.Panels.Clear();
			this.b = A_2;
			if (!A_2)
			{
				this.b = 2;
				this.f.Visible = true;
				this.g.Visible = true;
				this.f.Visible = true;
				this.f();
			}
			this.a.ContainerControl = this.c;
			this.b();
			if (base.ShowDialog() == DialogResult.OK)
			{
				return this.d();
			}
			return null;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0009D548 File Offset: 0x0009B748
		private bool a(UIPanelManager A_1, string A_2)
		{
			INameCreationService nameCreationService = (INameCreationService)A_1.Site.GetService(typeof(INameCreationService));
			if (nameCreationService != null)
			{
				try
				{
					if (!nameCreationService.IsValidName(A_2))
					{
						return false;
					}
				}
				catch
				{
				}
			}
			foreach (object obj in A_1.O())
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (string.Compare(uipanelBase.Name, A_2, true) == 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0009D5F0 File Offset: 0x0009B7F0
		private UIPanelBase d()
		{
			UIPanelBase result;
			try
			{
				if (this.f.Checked)
				{
					result = (UIPanelBase)this.g.SelectedItem.Value;
				}
				else
				{
					if (this.a is UIPanelGroup)
					{
						((UIPanelGroup)this.a).Panels.Clear();
					}
					UIPanelBase uipanelBase = this.a;
					uipanelBase.Name = this.b.Text;
					if (this.b)
					{
						if (this.b.Container != null && uipanelBase.Container == null)
						{
							this.b.Container.Add(uipanelBase, uipanelBase.Name);
							if (uipanelBase is UIPanel)
							{
								this.b.Container.Add(((UIPanel)uipanelBase).InnerContainer, uipanelBase.Name + global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
							}
						}
						if (uipanelBase.ContainerCaptionControl != null && uipanelBase.ContainerCaptionControl.Container == null)
						{
							this.b.Container.Add(uipanelBase.ContainerCaptionControl, uipanelBase.Name + global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
						}
					}
					if (this.a.Checked)
					{
						uipanelBase.DockState = (PanelDockState)this.e.SelectedItem.Value;
						uipanelBase.DockStyle = (PanelDockStyle)this.f.SelectedItem.Value;
						if (this.b)
						{
							if (uipanelBase.PanelManager != null && uipanelBase.PanelManager.Equals(this.a))
							{
								uipanelBase.PanelManager.Panels.Remove(uipanelBase);
							}
							this.b.Panels.Add(uipanelBase);
						}
					}
					else if (this.b.Checked)
					{
						UIPanelGroup uipanelGroup = (UIPanelGroup)this.a.SelectedItem.Value;
						uipanelGroup.Panels.Add(uipanelBase);
					}
					else
					{
						UIPanelBase uipanelBase2 = (UIPanelBase)this.b.SelectedItem.Value;
						PanelGroupStyle groupStyle = (PanelGroupStyle)this.c.SelectedValue;
						UIPanelGroup uipanelGroup2 = uipanelBase2.CreateGroup(groupStyle, uipanelBase);
						if (this.a.Checked)
						{
							uipanelGroup2.StaticGroup = true;
						}
					}
					uipanelBase.AutoHide = false;
					result = uipanelBase;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				result = null;
			}
			return result;
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0009D854 File Offset: 0x0009BA54
		private void b(object A_1, EventArgs A_2)
		{
			this.a(typeof(PanelDockState), this.e, PanelDockState.Docked);
			this.a(typeof(PanelDockStyle), this.f, PanelDockStyle.Left);
			this.a(typeof(PanelGroupStyle), this.c, PanelGroupStyle.HorizontalTiles);
			this.a(typeof(PanelGroupStyle), this.d, PanelGroupStyle.HorizontalTiles);
			this.g();
			this.e();
			this.a.Checked = true;
			this.k();
			this.c.Enabled = false;
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0009D8FB File Offset: 0x0009BAFB
		private void e()
		{
			this.a(this.b, this.b.Panels, 0);
			if (this.b.Items.Count == 0)
			{
				this.c.Enabled = false;
			}
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0009D933 File Offset: 0x0009BB33
		private void f()
		{
			this.a(this.g, this.b.Panels, 0);
			if (this.g.Items.Count == 0)
			{
				this.f.Enabled = false;
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0009D96C File Offset: 0x0009BB6C
		private void a(UIComboBox A_1, UIPanelCollection A_2, int A_3)
		{
			foreach (object obj in ((IEnumerable)A_2))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = (UIPanelGroup)uipanelBase;
					string text = uipanelBase.Name + global::a.a("ᒣᒉᓤ") + uipanelGroup.GroupStyle;
					if (A_3 == 0)
					{
						text = text + global::a.a("ᒕᒉ") + uipanelGroup.DockState;
						if (uipanelGroup.DockState == PanelDockState.Docked)
						{
							text = text + global::a.a("ᒕᒉ") + uipanelGroup.DockStyle;
						}
					}
					text += global::a.a("ᓦ");
					UIComboBoxItem uicomboBoxItem = new UIComboBoxItem(uipanelGroup, 0);
					uicomboBoxItem.Text = text;
					uicomboBoxItem.IndentLevel = A_3;
					A_1.Items.Add(uicomboBoxItem);
					this.a(A_1, uipanelGroup.Panels, A_3 + 1);
				}
				else
				{
					string text2 = uipanelBase.Name + global::a.a("ᒣᒉᓤᒐ") + uipanelBase.Text + global::a.a("ᒐ");
					if (A_3 == 0)
					{
						text2 = text2 + global::a.a("ᒕᒉ") + uipanelBase.DockState;
						if (uipanelBase.DockState == PanelDockState.Docked)
						{
							text2 = text2 + global::a.a("ᒕᒉ") + uipanelBase.DockStyle;
						}
					}
					text2 += global::a.a("ᓦ");
					UIComboBoxItem uicomboBoxItem2 = new UIComboBoxItem(uipanelBase, 0);
					uicomboBoxItem2.Text = text2;
					uicomboBoxItem2.IndentLevel = A_3;
					A_1.Items.Add(uicomboBoxItem2);
				}
			}
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0009DB38 File Offset: 0x0009BD38
		private void g()
		{
			this.a(this.b.Panels, 0);
			if (this.a.Items.Count == 0)
			{
				this.b.Enabled = false;
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0009DB6C File Offset: 0x0009BD6C
		private void a(UIPanelCollection A_1, int A_2)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = (UIPanelGroup)uipanelBase;
					string text = uipanelBase.Name + global::a.a("ᒣᒉᓤ") + uipanelGroup.GroupStyle;
					if (A_2 == 0)
					{
						text = text + global::a.a("ᒕᒉ") + uipanelGroup.DockState;
						if (uipanelGroup.DockState == PanelDockState.Docked)
						{
							text = text + global::a.a("ᒕᒉ") + uipanelGroup.DockStyle;
						}
					}
					text += global::a.a("ᓦ");
					UIComboBoxItem uicomboBoxItem = new UIComboBoxItem(uipanelGroup, 0);
					uicomboBoxItem.IndentLevel = A_2;
					uicomboBoxItem.Text = text;
					this.a.Items.Add(uicomboBoxItem);
					this.a(uipanelGroup.Panels, A_2 + 1);
				}
			}
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0009DC84 File Offset: 0x0009BE84
		private void a(Type A_1, UIComboBox A_2, object A_3)
		{
			Array values = Enum.GetValues(A_1);
			foreach (object obj in values)
			{
				new UIComboBoxItem(obj.ToString(), obj);
				A_2.Items.Add(obj);
			}
			A_2.SelectedValue = A_3;
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0009DCF4 File Offset: 0x0009BEF4
		private void c(object A_1, EventArgs A_2)
		{
			this.a(this.h() + 1);
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0009DD04 File Offset: 0x0009BF04
		private int h()
		{
			return this.a;
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0009DD0C File Offset: 0x0009BF0C
		private void a(int A_1)
		{
			if (this.a != A_1)
			{
				if (!this.i())
				{
					return;
				}
				this.a[this.a].Visible = false;
				this.a = A_1;
				this.a[this.a].Visible = true;
				if (this.a == this.b - 1)
				{
					this.b.Enabled = false;
				}
				else
				{
					this.b.Enabled = true;
				}
				this.j();
			}
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0009DD88 File Offset: 0x0009BF88
		private bool i()
		{
			switch (this.a)
			{
			default:
				return true;
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0009DDAC File Offset: 0x0009BFAC
		private void j()
		{
			switch (this.a)
			{
			case 0:
				this.a(false);
				break;
			case 1:
				this.a(this.e.Checked);
				break;
			}
			this.c.Enabled = (this.a != 0);
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0009DE04 File Offset: 0x0009C004
		private void k()
		{
			int num = 0;
			string arg = global::a.a("ᓞᓒᒹᓊᓗᓎᓕ");
			string text = arg + num;
			while (!this.a(this.b, text))
			{
				num++;
				text = arg + num;
			}
			this.b.Text = text;
			this.a.Text = global::a.a("ᒹᓊᓗᓎᓕᒉ") + num;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0009DE79 File Offset: 0x0009C079
		private void d(object A_1, EventArgs A_2)
		{
			this.k();
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0009DE81 File Offset: 0x0009C081
		private void e(object A_1, EventArgs A_2)
		{
			this.k();
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0009DE89 File Offset: 0x0009C089
		private void f(object A_1, EventArgs A_2)
		{
			this.k();
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0009DE91 File Offset: 0x0009C091
		private void g(object A_1, EventArgs A_2)
		{
			this.a(this.h() - 1);
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0009DEA1 File Offset: 0x0009C0A1
		private void h(object A_1, EventArgs A_2)
		{
			this.e.Enabled = this.a.Checked;
			this.f.Enabled = this.a.Checked;
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0009DECF File Offset: 0x0009C0CF
		private void i(object A_1, EventArgs A_2)
		{
			this.a.Enabled = this.b.Checked;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0009DEE8 File Offset: 0x0009C0E8
		private void j(object A_1, EventArgs A_2)
		{
			this.b.Enabled = this.c.Checked;
			this.c.Enabled = this.c.Checked;
			this.a.Enabled = this.c.Checked;
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0009DF37 File Offset: 0x0009C137
		private void k(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Text = this.a.Text;
			}
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0009DF57 File Offset: 0x0009C157
		private void l(object A_1, EventArgs A_2)
		{
			this.d.Enabled = this.e.Checked;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0009DF70 File Offset: 0x0009C170
		private void m(object A_1, EventArgs A_2)
		{
			object value = this.e.SelectedItem.Value;
			if (value != null)
			{
				if ((PanelDockState)value == PanelDockState.Floating)
				{
					this.f.Visible = false;
					this.b.Visible = false;
					return;
				}
				this.f.Visible = true;
				this.b.Visible = true;
			}
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0009DFCC File Offset: 0x0009C1CC
		private void n(object A_1, EventArgs A_2)
		{
			object value = this.f.SelectedItem.Value;
			if (value != null)
			{
				PanelDockStyle panelDockStyle = (PanelDockStyle)value;
				if (panelDockStyle == PanelDockStyle.Fill)
				{
					foreach (object obj in ((IEnumerable)this.b.Panels))
					{
						UIPanelBase uipanelBase = (UIPanelBase)obj;
						if (uipanelBase.DockState == PanelDockState.Docked && uipanelBase.DockStyle == PanelDockStyle.Fill)
						{
							MessageBox.Show(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᒉᓙᓊᓗᓎᓕᒉᓠᓒᓝᓑᒉᒭᓘᓌᓔᒼᓝᓢᓕᓎᒉᒐᒯᓒᓕᓕᒐᒗᑳᑳᑶᒸᓗᓕᓢᒉᓘᓗᓎᒉᓙᓊᓗᓎᓕᒉᓒᓗᒉᓝᓑᓎᒉᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓌᓊᓗᒉᓞᓜᓎᒉᓝᓑᓒᓜᒉᒭᓘᓌᓔᒼᓝᓢᓕᓎᒗ"));
							this.f.SelectedValue = PanelDockStyle.Left;
						}
					}
				}
			}
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0009E078 File Offset: 0x0009C278
		private void o(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0009E07A File Offset: 0x0009C27A
		private void p(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0009E07C File Offset: 0x0009C27C
		private void q(object A_1, EventArgs A_2)
		{
			if (this.f.Checked)
			{
				this.g.Enabled = true;
				this.b.Enabled = false;
				return;
			}
			this.g.Enabled = false;
			this.b.Enabled = true;
		}

		// Token: 0x0400096A RID: 2410
		private Button a;

		// Token: 0x0400096B RID: 2411
		private Button b;

		// Token: 0x0400096D RID: 2413
		private int a;

		// Token: 0x0400096E RID: 2414
		private Panel a;

		// Token: 0x0400096F RID: 2415
		private Button c;

		// Token: 0x04000970 RID: 2416
		private Label a;

		// Token: 0x04000971 RID: 2417
		private Label b;

		// Token: 0x04000972 RID: 2418
		private RadioButton a;

		// Token: 0x04000973 RID: 2419
		private Panel b;

		// Token: 0x04000974 RID: 2420
		private RadioButton b;

		// Token: 0x04000975 RID: 2421
		private Label c;

		// Token: 0x04000976 RID: 2422
		private UIComboBox a;

		// Token: 0x04000977 RID: 2423
		private Label d;

		// Token: 0x04000978 RID: 2424
		private UIComboBox b;

		// Token: 0x04000979 RID: 2425
		private ImageList a;

		// Token: 0x0400097A RID: 2426
		private RadioButton c;

		// Token: 0x0400097B RID: 2427
		private UIComboBox c;

		// Token: 0x0400097C RID: 2428
		private GroupBox a;

		// Token: 0x0400097D RID: 2429
		private Label e;

		// Token: 0x0400097E RID: 2430
		private CheckBox a;

		// Token: 0x0400097F RID: 2431
		private Panel c;

		// Token: 0x04000980 RID: 2432
		private JNSDD a;

		// Token: 0x04000981 RID: 2433
		private TextBox a;

		// Token: 0x04000982 RID: 2434
		private Label f;

		// Token: 0x04000983 RID: 2435
		private Panel d;

		// Token: 0x04000984 RID: 2436
		private RadioButton d;

		// Token: 0x04000985 RID: 2437
		private Label g;

		// Token: 0x04000986 RID: 2438
		private TextBox b;

		// Token: 0x04000987 RID: 2439
		private Label h;

		// Token: 0x04000988 RID: 2440
		private Label i;

		// Token: 0x04000989 RID: 2441
		private Label j;

		// Token: 0x0400098A RID: 2442
		private Label k;

		// Token: 0x0400098B RID: 2443
		private UIComboBox d;

		// Token: 0x0400098C RID: 2444
		private RadioButton e;

		// Token: 0x0400098D RID: 2445
		private Control[] a;

		// Token: 0x0400098E RID: 2446
		private UIComboBox e;

		// Token: 0x0400098F RID: 2447
		private UIComboBox f;

		// Token: 0x04000990 RID: 2448
		private Label l;

		// Token: 0x04000991 RID: 2449
		private Label m;

		// Token: 0x04000992 RID: 2450
		private PictureBox a;

		// Token: 0x04000993 RID: 2451
		private PictureBox b;

		// Token: 0x04000994 RID: 2452
		private Label n;

		// Token: 0x04000995 RID: 2453
		private Label o;

		// Token: 0x04000996 RID: 2454
		private GroupBox b;

		// Token: 0x04000997 RID: 2455
		private GroupBox c;

		// Token: 0x04000998 RID: 2456
		private GroupBox d;

		// Token: 0x04000999 RID: 2457
		private GroupBox e;

		// Token: 0x0400099A RID: 2458
		private Label p;

		// Token: 0x0400099B RID: 2459
		private Label q;

		// Token: 0x0400099C RID: 2460
		private Label r;

		// Token: 0x0400099D RID: 2461
		private PictureBox c;

		// Token: 0x0400099E RID: 2462
		private PictureBox d;

		// Token: 0x0400099F RID: 2463
		private PictureBox e;

		// Token: 0x040009A0 RID: 2464
		private Button d;

		// Token: 0x040009A1 RID: 2465
		private int b;

		// Token: 0x040009A2 RID: 2466
		private UIComboBox g;

		// Token: 0x040009A3 RID: 2467
		private RadioButton f;

		// Token: 0x040009A4 RID: 2468
		private PictureBox f;

		// Token: 0x040009A5 RID: 2469
		private bool a;

		// Token: 0x040009A6 RID: 2470
		private UIPanelBase a;

		// Token: 0x040009A7 RID: 2471
		private UIPanelManager a;

		// Token: 0x040009A8 RID: 2472
		private UIPanelManager b;

		// Token: 0x040009A9 RID: 2473
		private bool b = true;
	}
}
