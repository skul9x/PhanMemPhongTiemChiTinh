using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000DD RID: 221
	internal partial class JNSBF : Form
	{
		// Token: 0x0600166C RID: 5740 RVA: 0x00089A0C File Offset: 0x00087C0C
		internal JNSBF()
		{
			this.a();
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00089A4C File Offset: 0x00087C4C
		private void a()
		{
			this.a = new Container();
			GridEXLayout gridEXLayout = new GridEXLayout();
			this.a = new GridEX();
			this.a = new GroupBox();
			this.a = new Label();
			this.a = new MaskEdit();
			this.a = new NumericEdit();
			this.a = new Button();
			this.b = new GroupBox();
			this.q = new Button();
			this.p = new Button();
			this.o = new Button();
			this.n = new Button();
			this.m = new Button();
			this.l = new Button();
			this.k = new Button();
			this.j = new Button();
			this.i = new Button();
			this.h = new Button();
			this.g = new Button();
			this.f = new Button();
			this.e = new Button();
			this.d = new Button();
			this.a = new CheckBox();
			this.b = new Label();
			this.a = new ComboBox();
			this.a = new TextBox();
			this.c = new Label();
			this.c = new Button();
			this.a = new ImageList(this.a);
			this.b = new Button();
			this.c = new GroupBox();
			this.e = new Label();
			this.d = new Label();
			this.a = new IntegerUpDown();
			this.f = new Label();
			this.a = new ToolTip(this.a);
			((ISupportInitialize)this.a).BeginInit();
			this.a.SuspendLayout();
			this.b.SuspendLayout();
			this.c.SuspendLayout();
			base.SuspendLayout();
			this.a.BuiltInTextsData = global::a.a("ᒥᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊᒉᒲᒭᒦᒋᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒼᓝᓛᓒᓗᓐᓜᒋᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒧᓀᓑᓒᓌᓑᒉᓒᓗᓙᓞᓝᒉᓖᓊᓜᓔᒉᓖᓊᓝᓌᓑᓎᓜᒉᓑᓘᓠᒉᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓍᓊᓝᓊᒉᓝᓘᒉᓕᓘᓘᓔᒥᒘᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒧᒥᒘᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊᒧ");
			this.a.ColumnAutoResize = true;
			gridEXLayout.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒬᓘᓕᓞᓖᓗᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒬᓘᓕᓞᓖᓗᒙᒉᒲᒭᒦᒋᒲᓗᓙᓞᓝᒶᓊᓜᓔᒋᒧᒥᒫᓘᓞᓗᓍᒧᒯᓊᓕᓜᓎᒥᒘᒫᓘᓞᓗᓍᒧᒥᒬᓊᓙᓝᓒᓘᓗᒧᒲᓗᓙᓞᓝᒉᒶᓊᓜᓔᒣᒥᒘᒬᓊᓙᓝᓒᓘᓗᒧᒥᒮᓍᓒᓝᒽᓢᓙᓎᒧᒬᓊᓕᓎᓗᓍᓊᓛᒭᓛᓘᓙᒭᓘᓠᓗᒥᒘᒮᓍᓒᓝᒽᓢᓙᓎᒧᒥᒴᓎᓢᒧᒲᓗᓙᓞᓝᒶᓊᓜᓔᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒙᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒥᓀᓒᓍᓝᓑᒧᒚᒞᒞᒥᒘᓀᓒᓍᓝᓑᒧᒥᒘᒬᓘᓕᓞᓖᓗᒙᒧᒥᒬᓘᓕᓞᓖᓗᒚᒉᒲᒭᒦᒋᒼᓊᓖᓙᓕᓎᒭᓊᓝᓊᒋᒧᒥᒫᓘᓞᓗᓍᒧᒯᓊᓕᓜᓎᒥᒘᒫᓘᓞᓗᓍᒧᒥᒬᓊᓙᓝᓒᓘᓗᒧᒼᓊᓖᓙᓕᓎᒉᒭᓊᓝᓊᒣᒥᒘᒬᓊᓙᓝᓒᓘᓗᒧᒥᒴᓎᓢᒧᒼᓊᓖᓙᓕᓎᒭᓊᓝᓊᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒚᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒥᓀᓒᓍᓝᓑᒧᒚᒙᒡᒥᒘᓀᓒᓍᓝᓑᒧᒥᒘᒬᓘᓕᓞᓖᓗᒚᒧᒥᒬᓘᓕᓞᓖᓗᒛᒉᒲᒭᒦᒋᒬᓊᓝᓎᓐᓘᓛᓢᒋᒧᒥᒫᓘᓞᓗᓍᒧᒯᓊᓕᓜᓎᒥᒘᒫᓘᓞᓗᓍᒧᒥᒬᓊᓙᓝᓒᓘᓗᒧᒬᓊᓝᓎᓐᓘᓛᓢᒥᒘᒬᓊᓙᓝᓒᓘᓗᒧᒥᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡᒉᒘᒧᒥᒴᓎᓢᒧᒬᓊᓝᓎᓐᓘᓛᓢᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒛᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒿᓒᓜᓒᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒿᓒᓜᓒᓋᓕᓎᒧᒥᒘᒬᓘᓕᓞᓖᓗᒛᒧᒥᒘᒬᓘᓕᓞᓖᓗᓜᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒰᓛᓘᓞᓙᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒰᓛᓘᓞᓙᒙᒉᒲᒭᒦᒋᒰᓛᓘᓞᓙᒙᒋᒧᒥᒬᓘᓕᒲᓗᓍᓎᓡᒧᒛᒥᒘᒬᓘᓕᒲᓗᓍᓎᓡᒧᒥᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕᒧᒿᓊᓕᓞᓎᒥᒘᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕᒧᒥᒘᒰᓛᓘᓞᓙᒙᒧᒥᒘᒰᓛᓘᓞᓙᓜᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.a.DesignTimeLayout = gridEXLayout;
			this.a.EditorsControlStyle.ButtonAppearance = ButtonAppearance.Regular;
			this.a.EmptyRows = true;
			this.a.ExpandableGroups = InheritableBoolean.False;
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.Font = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.GridLineColor = SystemColors.Control;
			this.a.GridLines = GridLines.None;
			this.a.GridLineStyle = GridLineStyle.Solid;
			this.a.GroupByBoxFormatStyle.BackColor = SystemColors.Control;
			this.a.GroupByBoxInfoFormatStyle.BackColor = SystemColors.Info;
			this.a.GroupByBoxInfoFormatStyle.ForeColor = SystemColors.InfoText;
			this.a.GroupByBoxVisible = false;
			this.a.GroupRowFormatStyle.FontBold = TriState.True;
			this.a.HeaderFormatStyle.Appearance = Appearance.Flat;
			this.a.HideSelection = HideSelection.Highlight;
			this.a.Location = new Point(7, 26);
			this.a.Name = global::a.a("ᓐᓛᓒᓍᒮᓁᒚ");
			this.a.ScrollBars = ScrollBars.Vertical;
			this.a.Size = new Size(300, 150);
			this.a.TabIndex = 0;
			this.a.TabKeyBehavior = TabKeyBehavior.ControlNavigation;
			this.a.ThemedAreas = (ThemedArea.ScrollBars | ThemedArea.ControlBorder);
			this.a.FormattingRow += this.b;
			this.a.DoubleClick += this.b;
			this.a.SelectionChanged += this.b;
			this.a.LoadingRow += this.a;
			this.a.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a
			});
			this.a.Location = new Point(7, 267);
			this.a.Name = global::a.a("ᓐᓛᓙᒽᓛᓢᒲᓝ");
			this.a.Size = new Size(301, 36);
			this.a.TabIndex = 2;
			this.a.TabStop = false;
			this.a.Location = new Point(6, 10);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(42, 20);
			this.a.TabIndex = 3;
			this.a.Text = global::a.a("ᒽᓛᓢᒉᒲᓝᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(50, 13);
			this.a.Name = global::a.a("ᓖᓊᓜᓔᒮᓍᓒᓝᒚ");
			this.a.Size = new Size(245, 21);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("");
			this.a.Validating += this.b;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(50, 11);
			this.a.Name = global::a.a("ᓗᓞᓖᓎᓛᓒᓌᒮᓍᓒᓝᒚ");
			this.a.Size = new Size(245, 21);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒙᒗᒙᒙ");
			NumericEdit numericEdit = this.a;
			int[] bits = new int[4];
			numericEdit.Value = new decimal(bits);
			this.a.Visible = false;
			this.a.WordWrap = false;
			this.a.Validating += this.a;
			this.a.Location = new Point(316, 28);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 5;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			this.b.Controls.AddRange(new Control[]
			{
				this.q,
				this.p,
				this.o,
				this.n,
				this.m,
				this.l,
				this.k,
				this.j,
				this.i,
				this.h,
				this.g,
				this.f,
				this.e,
				this.d,
				this.a,
				this.b,
				this.a,
				this.a,
				this.c,
				this.c
			});
			this.b.Location = new Point(7, 175);
			this.b.Name = global::a.a("ᓐᓛᓙᒶᓊᓜᓔᒮᓍᓒᓝ");
			this.b.Size = new Size(301, 92);
			this.b.TabIndex = 1;
			this.b.TabStop = false;
			this.q.Location = new Point(210, 37);
			this.q.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒠ");
			this.q.Size = new Size(72, 22);
			this.q.TabIndex = 22;
			this.q.TabStop = false;
			this.q.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.q.Click += this.i;
			this.p.Location = new Point(264, 10);
			this.p.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒟ");
			this.p.Size = new Size(20, 20);
			this.p.TabIndex = 21;
			this.p.TabStop = false;
			this.p.Tag = global::a.a("ᓅ");
			this.p.Text = global::a.a("ᓅ");
			this.a.SetToolTip(this.p, global::a.a("ᒬᓊᓞᓜᓎᓜᒉᓝᓑᓎᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓝᓑᓊᓝᒉᓏᓘᓕᓕᓘᓠᓜᒉᓝᓘᒉᓋᓎᒉᓍᓒᓜᓙᓕᓊᓢᓎᓍᒉᓊᓜᒉᓊᒉᓕᓒᓝᓎᓛᓊᓕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒗᒉᒾᓜᓎᓍᒉᓝᓘᒉᓍᓒᓜᓙᓕᓊᓢᒉᓊᓗᓢᒉᓘᓏᒉᓝᓑᓎᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᓜᒉᓕᓒᓜᓝᓎᓍᒉᓒᓗᒉᓝᓑᓒᓜᒉᓝᓊᓋᓕᓎᒉᓊᓜᒉᓕᓒᓝᓎᓛᓊᓕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᓜᒉᒑᓏᓘᓛᒉᓎᓡᓊᓖᓙᓕᓎᒕᒉᓅᒬᒉᓒᓜᒉᓍᓒᓜᓙᓕᓊᓢᓎᓍᒉᓊᓜᒉᓓᓞᓜᓝᒉᒬᒒᒗ"));
			this.p.Click += this.f;
			this.p.Enter += this.h;
			this.o.Location = new Point(244, 10);
			this.o.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒞ");
			this.o.Size = new Size(20, 20);
			this.o.TabIndex = 20;
			this.o.TabStop = false;
			this.o.Tag = global::a.a("ᒊ");
			this.o.Text = global::a.a("ᒊ");
			this.a.SetToolTip(this.o, global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓒᓗᓌᓕᓞᓍᓎᒉᓝᓑᓎᒉᓎᓡᓌᓕᓊᓖᓊᓝᓒᓘᓗᒉᓙᓘᓒᓗᓝᒉᓊᓗᓢᓠᓑᓎᓛᓎᒉᓒᓗᒉᓝᓑᓎᒉᓒᓗᓙᓞᓝᒉᓖᓊᓜᓔᒗᒉᓀᓑᓎᓗᒉᓝᓑᓒᓜᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓒᓜᒉᓞᓜᓎᓍᒉᓒᓗᒉᓊᒉᓖᓊᓜᓔᒕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᓜᒉᓊᓛᓎᒉᓍᓒᓜᓙᓕᓊᓢᓎᓍᒉᓏᓛᓘᓖᒉᓛᓒᓐᓑᓝᒉᓝᓘᒉᓕᓎᓏᓝᒕᒉᓛᓊᓝᓑᓎᓛᒉᓝᓑᓊᓗᒉᓏᓛᓘᓖᒉᓕᓎᓏᓝᒉᓝᓘᒉᓛᓒᓐᓑᓝᒉᓠᓑᓎᓗᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᒉᓝᓎᓡᓝᒉᓠᓒᓝᓑᒉᓗᓘᓗᒉᓛᓎᓚᓞᓒᓛᓎᓍᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᓜᒗᒉᒉᒓᒬᓑᓊᓛᓊᓌᓝᓎᓛᓜᒉᓝᓢᓙᓎᓍᒉᓒᓗᓝᓘᒉᓝᓑᓎᒉᓖᓊᓜᓔᒉᓊᓕᓠᓊᓢᓜᒉᓏᓒᓕᓕᒉᓏᓛᓘᓖᒉᓕᓎᓏᓝᒉᓝᓘᒉᓛᓒᓐᓑᓝᒗᒉ"));
			this.o.Click += this.g;
			this.o.Enter += this.h;
			this.n.Location = new Point(224, 10);
			this.n.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒝ");
			this.n.Size = new Size(20, 20);
			this.n.TabIndex = 19;
			this.n.TabStop = false;
			this.n.Tag = global::a.a("ᒘ");
			this.n.Text = global::a.a("ᒘ");
			this.a.SetToolTip(this.n, global::a.a("ᒭᓊᓝᓎᒉᓜᓎᓙᓊᓛᓊᓝᓘᓛᒉᓙᓕᓊᓌᓎᓑᓘᓕᓍᓎᓛᒗᒉᒑᒽᓑᓎᒉᓊᓌᓝᓞᓊᓕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓞᓜᓎᓍᒉᓍᓎᓙᓎᓗᓍᓜᒉᓘᓗᒉᓝᓑᓎᒉᓛᓎᓐᓒᓘᓗᓊᓕᒉᓜᓎᓝᓝᓒᓗᓐᓜᒗᒒ"));
			this.n.Click += this.f;
			this.n.Enter += this.h;
			this.m.Location = new Point(204, 10);
			this.m.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒜ");
			this.m.Size = new Size(20, 20);
			this.m.TabIndex = 18;
			this.m.TabStop = false;
			this.m.Tag = global::a.a("ᒣ");
			this.m.Text = global::a.a("ᒣ");
			this.a.SetToolTip(this.m, global::a.a("ᒽᓒᓖᓎᒉᓜᓎᓙᓊᓛᓊᓝᓘᓛᒉᓙᓕᓊᓌᓎᓑᓘᓕᓍᓎᓛᒗᒉᒑᒽᓑᓎᒉᓊᓌᓝᓞᓊᓕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓞᓜᓎᓍᒉᓍᓎᓙᓎᓗᓍᓜᒉᓘᓗᒉᓝᓑᓎᒉᓛᓎᓐᓒᓘᓗᓊᓕᒉᓜᓎᓝᓝᓒᓗᓐᓜᒗᒒ"));
			this.m.Click += this.f;
			this.m.Enter += this.h;
			this.l.Location = new Point(184, 10);
			this.l.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒛ");
			this.l.Size = new Size(20, 20);
			this.l.TabIndex = 17;
			this.l.TabStop = false;
			this.l.Tag = global::a.a("ᒕ");
			this.l.Text = global::a.a("ᒕ");
			this.a.SetToolTip(this.l, global::a.a("ᒽᓑᓘᓞᓜᓊᓗᓍᓜᒉᓜᓎᓙᓊᓛᓊᓝᓘᓛᒉᓙᓕᓊᓌᓎᓑᓘᓕᓍᓎᓛᒗᒉᒑᒽᓑᓎᒉᓊᓌᓝᓞᓊᓕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓞᓜᓎᓍᒉᓍᓎᓙᓎᓗᓍᓜᒉᓘᓗᒉᓝᓑᓎᒉᓛᓎᓐᓒᓘᓗᓊᓕᒉᓜᓎᓝᓝᓒᓗᓐᓜᒗᒒ"));
			this.l.Click += this.f;
			this.l.Enter += this.h;
			this.k.Location = new Point(164, 10);
			this.k.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒚ");
			this.k.Size = new Size(20, 20);
			this.k.TabIndex = 16;
			this.k.TabStop = false;
			this.k.Tag = global::a.a("ᒗ");
			this.k.Text = global::a.a("ᒗ");
			this.a.SetToolTip(this.k, global::a.a("ᒭᓎᓌᓒᓖᓊᓕᒉᓜᓎᓙᓊᓛᓊᓝᓘᓛᒉᓙᓕᓊᓌᓎᓑᓘᓕᓍᓎᓛᒗᒉᒑᒽᓑᓎᒉᓊᓌᓝᓞᓊᓕᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓞᓜᓎᓍᒉᓍᓎᓙᓎᓗᓍᓜᒉᓘᓗᒉᓝᓑᓎᒉᓛᓎᓐᓒᓘᓗᓊᓕᒉᓜᓎᓝᓝᓒᓗᓐᓜᒗᒒ"));
			this.k.Click += this.f;
			this.k.Enter += this.h;
			this.j.Location = new Point(144, 10);
			this.j.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚᒙ");
			this.j.Size = new Size(20, 20);
			this.j.TabIndex = 15;
			this.j.TabStop = false;
			this.j.Tag = global::a.a("ᒬ");
			this.j.Text = global::a.a("ᒬ");
			this.a.SetToolTip(this.j, global::a.a("ᒪᓗᓢᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓘᓛᒉᓊᒉᓜᓙᓊᓌᓎᒗᒉᒑᒮᓗᓝᓛᓢᒉᓘᓙᓝᓒᓘᓗᓊᓕᒒ"));
			this.j.Click += this.f;
			this.j.Enter += this.h;
			this.i.Location = new Point(124, 10);
			this.i.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒢ");
			this.i.Size = new Size(20, 20);
			this.i.TabIndex = 14;
			this.i.TabStop = false;
			this.i.Tag = global::a.a("ᒏ");
			this.i.Text = global::a.a("ᒏᒏ");
			this.a.SetToolTip(this.i, global::a.a("ᒪᓗᓢᒉᓌᓑᓊᓛᓊᓌᓝᓎᓛᒉᓘᓛᒉᓊᒉᓜᓙᓊᓌᓎᒗᒉᒑᒮᓗᓝᓛᓢᒉᓛᓎᓚᓞᓒᓛᓎᓍᒒ"));
			this.i.Click += this.f;
			this.i.Enter += this.h;
			this.h.Location = new Point(104, 10);
			this.h.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒡ");
			this.h.Size = new Size(20, 20);
			this.h.TabIndex = 13;
			this.h.TabStop = false;
			this.h.Tag = global::a.a("ᓊ");
			this.h.Text = global::a.a("ᓊ");
			this.a.SetToolTip(this.h, global::a.a("ᒵᓎᓝᓝᓎᓛᒉᓘᓛᒉᓍᓒᓐᓒᓝᒗᒉᒑᒮᓗᓝᓛᓢᒉᓘᓙᓝᓒᓘᓗᓊᓕᒒ"));
			this.h.Click += this.f;
			this.h.Enter += this.h;
			this.g.Location = new Point(84, 10);
			this.g.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒠ");
			this.g.Size = new Size(20, 20);
			this.g.TabIndex = 12;
			this.g.TabStop = false;
			this.g.Tag = global::a.a("ᒪ");
			this.g.Text = global::a.a("ᒪ");
			this.a.SetToolTip(this.g, global::a.a("ᒵᓎᓝᓝᓎᓛᒉᓘᓛᒉᓍᓒᓐᓒᓝᒗᒉᒑᒮᓗᓝᓛᓢᒉᓛᓎᓚᓞᓒᓛᓎᓍᒒ"));
			this.g.Click += this.f;
			this.g.Enter += this.h;
			this.f.Location = new Point(64, 10);
			this.f.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒟ");
			this.f.Size = new Size(20, 20);
			this.f.TabIndex = 11;
			this.f.TabStop = false;
			this.f.Tag = global::a.a("ᒨ");
			this.f.Text = global::a.a("ᒨ");
			this.a.SetToolTip(this.f, global::a.a("ᒵᓎᓝᓝᓎᓛᒉᒑᒪᒉ㑼ᒉᓃᒒᒗᒉᒑᒮᓗᓝᓛᓢᒉᓘᓙᓝᓒᓘᓗᓊᓕᒒ"));
			this.f.Click += this.f;
			this.f.Enter += this.h;
			this.e.Location = new Point(44, 10);
			this.e.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒞ");
			this.e.Size = new Size(20, 20);
			this.e.TabIndex = 10;
			this.e.TabStop = false;
			this.e.Tag = global::a.a("ᒵ");
			this.e.Text = global::a.a("ᒵ");
			this.a.SetToolTip(this.e, global::a.a("ᒵᓎᓝᓝᓎᓛᒉᒑᒪᒉ㑼ᒉᓃᒒᒗᒉᒑᒮᓗᓝᓛᓢᒉᓛᓎᓚᓞᓒᓛᓎᓍᒒ"));
			this.e.Click += this.f;
			this.e.Enter += this.h;
			this.d.Location = new Point(24, 10);
			this.d.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒝ");
			this.d.Size = new Size(20, 20);
			this.d.TabIndex = 9;
			this.d.TabStop = false;
			this.d.Tag = global::a.a("ᒌ");
			this.d.Text = global::a.a("ᒌ");
			this.a.SetToolTip(this.d, global::a.a("ᒭᓒᓐᓒᓝᒉᓘᓛᒉᓜᓙᓊᓌᓎᒗᒉᒑᒮᓗᓝᓛᓢᒉᓘᓙᓝᓒᓘᓗᓊᓕᒒ"));
			this.d.Click += this.f;
			this.d.Enter += this.h;
			this.a.CheckAlign = ContentAlignment.MiddleRight;
			this.a.Checked = true;
			this.a.CheckState = CheckState.Checked;
			this.a.Location = new Point(187, 66);
			this.a.Name = global::a.a("ᓌᓑᓔᒲᓗᓌᓕᓞᓍᓎᒵᓒᓝᓎᓛᓊᓕᓜ");
			this.a.Size = new Size(109, 21);
			this.a.TabIndex = 3;
			this.a.Text = global::a.a("ᒲᓗᓌᓕᓞᓍᓎᒉᒵᓒᓝᓎᓛᓊᓕᓜᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(5, 66);
			this.b.Name = global::a.a("ᓕᓋᓕᒶᓊᓜᓔᒹᓛᓘᓖᓙᓝ");
			this.b.Size = new Size(73, 14);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒶᓊᓜᓔᒉᒹᓛᓘᓖᓙᓝᒣ");
			this.a.Items.AddRange(new object[]
			{
				global::a.a("ᓈ"),
				global::a.a("ᒥᒼᓙᓊᓌᓎᒧ"),
				global::a.a("ᒓ"),
				global::a.a("ᒌ")
			});
			this.a.Location = new Point(80, 64);
			this.a.MaxLength = 1;
			this.a.Name = global::a.a("ᓌᓋᓘᒶᓊᓜᓔᒹᓛᓘᓖᓙᓝ");
			this.a.Size = new Size(103, 21);
			this.a.TabIndex = 2;
			this.a.TextChanged += this.e;
			this.a.Location = new Point(50, 37);
			this.a.Name = global::a.a("ᓝᓡᓝᒶᓊᓜᓔ");
			this.a.Size = new Size(157, 21);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("");
			this.a.TextChanged += this.c;
			this.c.AutoSize = true;
			this.c.Location = new Point(7, 39);
			this.c.Name = global::a.a("ᓕᓋᓕᒶᓊᓜᓔ");
			this.c.Size = new Size(34, 14);
			this.c.TabIndex = 0;
			this.c.Text = global::a.a("ᒶᓊᓜᓔᒣ");
			this.c.Location = new Point(4, 10);
			this.c.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒜ");
			this.c.Size = new Size(20, 20);
			this.c.TabIndex = 8;
			this.c.TabStop = false;
			this.c.Tag = global::a.a("ᒙ");
			this.c.Text = global::a.a("ᒙ");
			this.a.SetToolTip(this.c, global::a.a("ᒭᓒᓐᓒᓝᒉᒑᒙᒖᒢᒒᒗᒉᒑᒮᓗᓝᓛᓢᒉᓛᓎᓚᓞᓒᓛᓎᓍᒒ"));
			this.c.Click += this.f;
			this.c.Enter += this.h;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(1, 16);
			this.a.TransparentColor = Color.Transparent;
			this.b.Location = new Point(316, 55);
			this.b.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒛ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 6;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.d;
			this.c.Controls.AddRange(new Control[]
			{
				this.e,
				this.d,
				this.a
			});
			this.c.Location = new Point(7, 175);
			this.c.Name = global::a.a("ᓐᓛᓙᒷᓞᓖᓎᓛᓒᓌ");
			this.c.Size = new Size(301, 92);
			this.c.TabIndex = 6;
			this.c.TabStop = false;
			this.c.Visible = false;
			this.e.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.e.Location = new Point(7, 39);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.e.Size = new Size(287, 43);
			this.e.TabIndex = 2;
			this.e.Text = global::a.a("ᒲᓏᒉᒖᒚᒉᓒᓜᒉᓞᓜᓎᓍᒕᒉᓝᓑᓎᒉᓗᓞᓖᓋᓎᓛᒉᓘᓏᒉᓍᓎᓌᓒᓖᓊᓕᓜᒉᓜᓙᓎᓌᓒᓏᓒᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓛᓎᓐᓒᓘᓗᓊᓕᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓒᓜᒉᓞᓜᓎᓍᒉᓘᓛᒉᒙᒉᓒᓏᒉᓝᓑᓎᒉᒽᓢᓙᓎᒉᓘᓏᒉᓝᓑᓎᒉᓟᓊᓕᓞᓎᒉᓒᓜᒉᓊᓗᒉᓒᓗᓝᓎᓐᓛᓊᓕᒉᓝᓢᓙᓎᒗ");
			this.d.AutoSize = true;
			this.d.Location = new Point(10, 17);
			this.d.Name = global::a.a("ᓕᓋᓕᒭᓎᓌᓒᓖᓊᓕᓜ");
			this.d.Size = new Size(79, 14);
			this.d.TabIndex = 1;
			this.d.Text = global::a.a("ᒭᓎᓌᓒᓖᓊᓕᒉᒭᓒᓐᓒᓝᓜᒣ");
			this.a.BorderStyle = BorderStyle.SunkenLight3D;
			this.a.Location = new Point(96, 14);
			this.a.Maximum = 20;
			this.a.Minimum = -1;
			this.a.Name = global::a.a("ᓗᓎᒭᓎᓌᓒᓖᓊᓕᒭᓒᓐᓒᓝᓜ");
			this.a.Size = new Size(48, 21);
			this.a.TabIndex = 0;
			this.a.TextAlignment = TextAlignment.Center;
			this.a.UpDownStyle = UpDownStyle.UpDownList;
			this.f.Location = new Point(9, 5);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.f.Size = new Size(242, 18);
			this.f.TabIndex = 7;
			this.f.Text = global::a.a("ᒬᓘᓖᓖᓘᓗᒉᒶᓊᓜᓔᓜᒣ");
			this.f.TextAlign = ContentAlignment.MiddleLeft;
			this.a.ShowAlways = true;
			base.ClientSize = new Size(402, 308);
			base.ControlBox = false;
			base.Controls.AddRange(new Control[]
			{
				this.f,
				this.b,
				this.a,
				this.a,
				this.a,
				this.b,
				this.c
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = global::a.a("ᒲᓗᓙᓞᓝᒶᓊᓜᓔᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.Text = global::a.a("ᒲᓗᓙᓞᓝᒉᒶᓊᓜᓔ");
			((ISupportInitialize)this.a).EndInit();
			this.a.ResumeLayout(false);
			this.b.ResumeLayout(false);
			this.c.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x0008B449 File Offset: 0x00089649
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x0008B451 File Offset: 0x00089651
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x0008B45A File Offset: 0x0008965A
		internal bool c()
		{
			return this.a.Checked;
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x0008B467 File Offset: 0x00089667
		internal void b(bool A_1)
		{
			this.a.Checked = A_1;
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x0008B478 File Offset: 0x00089678
		internal string d()
		{
			if (this.a.Text.Length == 0)
			{
				return global::a.a("ᓈ");
			}
			if (this.a.Text == (string)this.a.Items[1])
			{
				return global::a.a("ᒉ");
			}
			return this.a.Text;
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x0008B4E0 File Offset: 0x000896E0
		internal void a(string A_1)
		{
			if (A_1 == global::a.a("ᒉ"))
			{
				this.a.SelectedIndex = 1;
				return;
			}
			this.a.Text = A_1;
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x0008B50D File Offset: 0x0008970D
		internal void e()
		{
			this.f();
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x0008B518 File Offset: 0x00089718
		private void f()
		{
			string text = global::a.a("ᒪ");
			string text2 = global::a.a("ᒬ");
			string text3 = global::a.a("ᒫ");
			GridEXColumn gridEXColumn = this.a.RootTable.Columns[global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢ")];
			gridEXColumn.HasValueList = true;
			gridEXColumn.ValueList.Add(new GridEXValueListItem(global::a.a("ᒪ"), global::a.a("ᒽᓎᓡᓝᒉᒶᓊᓜᓔᓜ")));
			gridEXColumn.ValueList.Add(new GridEXValueListItem(global::a.a("ᒬ"), global::a.a("ᒭᓊᓝᓎᒽᓒᓖᓎᒉᒶᓊᓜᓔᓜ")));
			gridEXColumn.ValueList.Add(new GridEXValueListItem(global::a.a("ᒫ"), global::a.a("ᒷᓞᓖᓎᓛᓒᓌᒉᒶᓊᓜᓔᓜ")));
			if (this.a)
			{
				this.a = new string[11][];
			}
			else
			{
				this.a = new string[7][];
			}
			this.a[0] = new string[]
			{
				global::a.a("ᒹᓑᓘᓗᓎᒉᒷᓞᓖᓋᓎᓛ"),
				global::a.a("ᒊᒑᒌᒌᒌᒒᒉᒙᒙᒙᒖᒙᒙᒙᒙ"),
				global::a.a("ᒑᒜᒝᒞᒒᒉᒞᒟᒛᒖᒞᒠᒡᒚ"),
				text
			};
			this.a[1] = new string[]
			{
				global::a.a("ᒼᓘᓌᓒᓊᓕᒉᒼᓎᓌᓞᓛᓒᓝᓢᒉᒷᓞᓖᓋᓎᓛ"),
				global::a.a("ᒙᒙᒙᒖᒙᒙᒖᒙᒙᒙᒙ"),
				global::a.a("ᒞᒟᒡᒖᒛᒝᒖᒞᒡᒠᒞ"),
				text
			};
			this.a[2] = new string[]
			{
				global::a.a("ᓃᒲᒹᒉᒬᓘᓍᓎ"),
				global::a.a("ᒙᒙᒙᒙᒙᒖᒌᒌᒌᒌ"),
				global::a.a("ᒢᒞᒛᒡᒙᒖᒠᒢᒟᒟ"),
				text
			};
			this.a[3] = new string[]
			{
				global::a.a("ᒼᓑᓘᓛᓝᒉᒭᓊᓝᓎ"),
				global::a.a("ᒙᒙᒘᒙᒙᒘᒙᒙᒙᒙ"),
				global::a.a("ᒙᒢᒘᒚᒛᒘᒛᒙᒙᒛ"),
				text2
			};
			this.a[4] = new string[]
			{
				global::a.a("ᒶᓎᓍᓒᓞᓖᒉᒭᓊᓝᓎ"),
				global::a.a("ᒙᒙᒖᒵᒵᒵᒖᒙᒙ"),
				global::a.a("ᒢᒘᒭᓎᓌᒘᒛᒙᒙᒛ"),
				text2
			};
			this.a[5] = new string[]
			{
				global::a.a("ᒼᓑᓘᓛᓝᒉᒽᓒᓖᓎ"),
				global::a.a("ᒙᒙᒣᒙᒙ"),
				global::a.a("ᒚᒜᒣᒙᒙ"),
				text2
			};
			this.a[6] = new string[]
			{
				global::a.a("ᒶᓎᓍᓒᓞᓖᒉᒽᓒᓖᓎ"),
				global::a.a("ᒙᒙᒣᒙᒙᒉᒵᒵ"),
				global::a.a("ᒙᒚᒣᒙᒙᒉᒹᒶ"),
				text2
			};
			if (this.a)
			{
				this.a[7] = new string[]
				{
					global::a.a("ᒰᓎᓗᓎᓛᓊᓕ"),
					global::a.a("ᒰᓎᓗᓎᓛᓊᓕ"),
					1450f.ToString(global::a.a("ᒰ")),
					text3
				};
				this.a[8] = new string[]
				{
					global::a.a("ᒷᓞᓖᓋᓎᓛ"),
					global::a.a("ᒷᓞᓖᓋᓎᓛ"),
					1450f.ToString(global::a.a("ᒷ")),
					text3
				};
				this.a[9] = new string[]
				{
					global::a.a("ᒬᓞᓛᓛᓎᓗᓌᓢ"),
					global::a.a("ᒬᓞᓛᓛᓎᓗᓌᓢ"),
					1450f.ToString(global::a.a("ᒬ")),
					text3
				};
				this.a[10] = new string[]
				{
					global::a.a("ᒹᓎᓛᓌᓎᓗᓝ"),
					global::a.a("ᒹᓎᓛᓌᓎᓗᓝ"),
					0.25f.ToString(global::a.a("ᒹ")),
					text3
				};
			}
			this.a.DataSource = this.a;
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x0008B920 File Offset: 0x00089B20
		private void a(object A_1, RowLoadEventArgs A_2)
		{
			string[] array = (string[])A_2.Row.DataRow;
			A_2.Row.Cells[0].Value = array[0];
			A_2.Row.Cells[1].Value = array[2];
			A_2.Row.Cells[2].Value = array[3];
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x0008B989 File Offset: 0x00089B89
		private void a(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.OK;
			base.Hide();
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x0008B998 File Offset: 0x00089B98
		private void b(object A_1, EventArgs A_2)
		{
			GridEXRow row = this.a.GetRow();
			if (row != null && row.RowType == RowType.Record)
			{
				string[] array = (string[])row.DataRow;
				if (array[3] == global::a.a("ᒫ"))
				{
					this.c(true);
				}
				else
				{
					this.c(false);
					this.a.Text = array[1];
				}
				this.a = array[1];
			}
			else
			{
				this.c(false);
				this.a.Text = global::a.a("");
			}
			this.i();
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x0008BA28 File Offset: 0x00089C28
		internal string g()
		{
			if (!this.h())
			{
				return this.a;
			}
			if (this.a.Value != -1)
			{
				return this.a + this.a.Value;
			}
			return this.a;
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x0008BA74 File Offset: 0x00089C74
		internal void b(string A_1)
		{
			if (this.a && JNSDI.a(A_1))
			{
				this.c(true);
				return;
			}
			this.c(false);
			this.a = A_1;
			this.a.Text = this.a;
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x0008BAAD File Offset: 0x00089CAD
		internal bool h()
		{
			return this.b;
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x0008BAB8 File Offset: 0x00089CB8
		internal void c(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				if (this.b)
				{
					this.b.Visible = false;
					this.c.Visible = true;
					this.a.Visible = false;
					this.a.Visible = true;
					this.a.Value = -1;
				}
				else
				{
					this.b.Visible = true;
					this.c.Visible = false;
					this.a.Visible = false;
					this.a.Visible = true;
				}
				this.i();
			}
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x0008BB54 File Offset: 0x00089D54
		private void i()
		{
			if (this.b)
			{
				string text;
				if ((text = this.a.ToUpper(CultureInfo.InvariantCulture)) != null)
				{
					if (!(text == global::a.a("ᒰᒮᒷᒮᒻᒪᒵ")))
					{
						if (!(text == global::a.a("ᒬᒾᒻᒻᒮᒷᒬᓂ")))
						{
							if (!(text == global::a.a("ᒷᒾᒶᒫᒮᒻ")))
							{
								if (text == global::a.a("ᒹᒮᒻᒬᒮᒷᒽ"))
								{
									this.a.FormatMask = NumericEditFormatMask.Percent;
								}
							}
							else
							{
								this.a.FormatMask = NumericEditFormatMask.Number;
							}
						}
						else
						{
							this.a.FormatMask = NumericEditFormatMask.Currency;
						}
					}
					else
					{
						this.a.FormatMask = NumericEditFormatMask.General;
					}
				}
				this.a.DecimalDigits = this.a.Value;
				return;
			}
			this.a.Text = global::a.a("");
			try
			{
				this.a.PromptChar = char.Parse(this.d());
			}
			catch
			{
				this.a.PromptChar = '_';
			}
			this.a.IncludeLiterals = this.c();
			this.a.Mask = this.a.Text;
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x0008BC90 File Offset: 0x00089E90
		private void c(object A_1, EventArgs A_2)
		{
			this.a = this.a.Text;
			this.i();
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x0008BCA9 File Offset: 0x00089EA9
		private void d(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Hide();
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x0008BCB8 File Offset: 0x00089EB8
		private void b(object A_1, RowLoadEventArgs A_2)
		{
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x0008BCBA File Offset: 0x00089EBA
		private void e(object A_1, EventArgs A_2)
		{
			this.a.PromptChar = char.Parse(this.d());
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x0008BCD4 File Offset: 0x00089ED4
		private void f(object A_1, EventArgs A_2)
		{
			Button button = (Button)A_1;
			this.a.SelectedText = (string)button.Tag;
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0008BD00 File Offset: 0x00089F00
		private void g(object A_1, EventArgs A_2)
		{
			if (!this.a.Text.StartsWith(global::a.a("ᒊ")))
			{
				this.a.Text = global::a.a("ᒊ") + this.a.Text;
			}
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x0008BD4E File Offset: 0x00089F4E
		private void h(object A_1, EventArgs A_2)
		{
			this.a.Focus();
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x0008BD5C File Offset: 0x00089F5C
		private void i(object A_1, EventArgs A_2)
		{
			this.a.Text = global::a.a("");
			this.a.Focus();
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x0008BD7F File Offset: 0x00089F7F
		private void a(object A_1, CancelEventArgs A_2)
		{
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x0008BD84 File Offset: 0x00089F84
		private void b(object A_1, CancelEventArgs A_2)
		{
			if (!this.a.IsTextValid())
			{
				MessageBox.Show(string.Concat(new string[]
				{
					global::a.a("ᒐ"),
					this.a.Text,
					global::a.a("ᒐᒉᓒᓜᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒉᓏᓘᓛᒉᒶᓊᓜᓔᒣᒉᒐ"),
					this.a.Mask,
					global::a.a("ᒐ")
				}));
			}
		}

		// Token: 0x04000838 RID: 2104
		private GridEX a;

		// Token: 0x04000839 RID: 2105
		private Label a;

		// Token: 0x0400083A RID: 2106
		private MaskEdit a;

		// Token: 0x0400083B RID: 2107
		private Button a;

		// Token: 0x0400083C RID: 2108
		private GroupBox a;

		// Token: 0x0400083D RID: 2109
		private NumericEdit a;

		// Token: 0x0400083E RID: 2110
		private Button b;

		// Token: 0x0400083F RID: 2111
		private GroupBox b;

		// Token: 0x04000840 RID: 2112
		private TextBox a;

		// Token: 0x04000841 RID: 2113
		private CheckBox a;

		// Token: 0x04000842 RID: 2114
		private ComboBox a;

		// Token: 0x04000843 RID: 2115
		private Label b;

		// Token: 0x04000844 RID: 2116
		private Label c;

		// Token: 0x04000845 RID: 2117
		private GroupBox c;

		// Token: 0x04000846 RID: 2118
		private Label d;

		// Token: 0x04000847 RID: 2119
		private Label e;

		// Token: 0x04000848 RID: 2120
		private IntegerUpDown a;

		// Token: 0x04000849 RID: 2121
		private Label f;

		// Token: 0x0400084A RID: 2122
		private ImageList a;

		// Token: 0x0400084B RID: 2123
		private ToolTip a;

		// Token: 0x0400084C RID: 2124
		private Button c;

		// Token: 0x0400084D RID: 2125
		private Button d;

		// Token: 0x0400084E RID: 2126
		private Button e;

		// Token: 0x0400084F RID: 2127
		private Button f;

		// Token: 0x04000850 RID: 2128
		private Button g;

		// Token: 0x04000851 RID: 2129
		private Button h;

		// Token: 0x04000852 RID: 2130
		private Button i;

		// Token: 0x04000853 RID: 2131
		private Button j;

		// Token: 0x04000854 RID: 2132
		private Button k;

		// Token: 0x04000855 RID: 2133
		private Button l;

		// Token: 0x04000856 RID: 2134
		private Button m;

		// Token: 0x04000857 RID: 2135
		private Button n;

		// Token: 0x04000858 RID: 2136
		private Button o;

		// Token: 0x04000859 RID: 2137
		private Button p;

		// Token: 0x0400085A RID: 2138
		private Button q;

		// Token: 0x0400085C RID: 2140
		private bool a;

		// Token: 0x0400085D RID: 2141
		private string[][] a;

		// Token: 0x0400085E RID: 2142
		private string a = global::a.a("");

		// Token: 0x0400085F RID: 2143
		private bool b;
	}
}
