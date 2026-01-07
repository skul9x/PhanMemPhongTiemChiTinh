using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000101 RID: 257
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class JNSBO : Form
	{
		// Token: 0x060017B1 RID: 6065 RVA: 0x00091610 File Offset: 0x0008F810
		internal JNSBO()
		{
			this.a();
			this.a.c(new EventHandler(this.c));
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x00091654 File Offset: 0x0008F854
		private void a()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSBO));
			this.a = new JNSEQ();
			this.a = new JNSDL();
			this.a = new Button();
			this.b = new Button();
			this.a = new Label();
			this.b = new Label();
			this.a = new Panel();
			this.a = new PropertyGrid();
			this.e = new Label();
			this.c = new Label();
			this.b = new Panel();
			this.i = new Label();
			this.h = new Label();
			this.b = new ComboBox();
			this.a = new ComboBox();
			this.c = new NumericUpDown();
			this.g = new Label();
			this.b = new NumericUpDown();
			this.f = new Label();
			this.a = new NumericUpDown();
			this.d = new Label();
			this.c = new Button();
			this.d = new Button();
			this.e = new Button();
			this.f = new Button();
			this.a.SuspendLayout();
			this.b.SuspendLayout();
			((ISupportInitialize)this.c).BeginInit();
			((ISupportInitialize)this.b).BeginInit();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.AllowDrop = true;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(160, 64);
			this.a.Name = global::a.a("ᓍᓎᓜᓒᓐᓗᓎᓛ");
			this.a.ScrollBarWidth = 17;
			this.a.Size = new Size(400, 120);
			this.a.TabIndex = 0;
			this.a.a(new EventHandler(this.d));
			this.a.AllowDrop = true;
			this.a.a(null);
			this.a.b(0);
			this.a.Location = new Point(8, 64);
			this.a.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᒵᓒᓜᓝ");
			this.a.a(8);
			this.a.ScrollBarWidth = 17;
			this.a.Size = new Size(144, 120);
			this.a.TabIndex = 7;
			this.a.Location = new Point(216, 8);
			this.a.Name = global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.a.Size = new Size(104, 24);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒬᓕᓎᓊᓛᒉᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ");
			this.a.Click += this.f;
			this.b.Location = new Point(8, 8);
			this.b.Name = global::a.a("ᓋᓝᓗᒪᓍᓍ");
			this.b.Size = new Size(96, 24);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒪᓍᓍᒉᒬᓘᓕᓞᓖᓗᒼᓎᓝ");
			this.b.Click += this.a;
			this.a.BackColor = SystemColors.ActiveCaption;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.ForeColor = SystemColors.ActiveCaptionText;
			this.a.Location = new Point(8, 40);
			this.a.Name = global::a.a("ᓕᓋᓕᒬᓘᓕᓞᓖᓗᓜ");
			this.a.Size = new Size(144, 24);
			this.a.TabIndex = 8;
			this.a.Text = global::a.a("ᒪᓟᓊᓒᓕᓊᓋᓕᓎᒉᓌᓘᓕᓞᓖᓗᓜ");
			this.a.TextAlign = ContentAlignment.MiddleLeft;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.b.BackColor = SystemColors.ActiveCaption;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.ForeColor = SystemColors.ActiveCaptionText;
			this.b.Location = new Point(160, 40);
			this.b.Name = global::a.a("ᓕᓋᓕᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.b.Size = new Size(400, 24);
			this.b.TabIndex = 9;
			this.b.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒉᒵᓊᓢᓘᓞᓝ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.b);
			this.a.Location = new Point(8, 192);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(552, 160);
			this.a.TabIndex = 11;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.HelpVisible = false;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(224, 24);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(328, 136);
			this.a.TabIndex = 18;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			this.e.BackColor = SystemColors.ActiveCaption;
			this.e.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.e.ForeColor = SystemColors.ActiveCaptionText;
			this.e.Location = new Point(0, 0);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.e.Size = new Size(216, 24);
			this.e.TabIndex = 17;
			this.e.Text = global::a.a("ᒽᓊᓋᓕᓎᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.e.TextAlign = ContentAlignment.MiddleLeft;
			this.c.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.c.BackColor = SystemColors.ActiveCaption;
			this.c.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.c.ForeColor = SystemColors.ActiveCaptionText;
			this.c.Location = new Point(224, 0);
			this.c.Name = global::a.a("ᓕᓋᓕᒼᓎᓕᓎᓌᓝᓎᓍᒸᓋᓓᓎᓌᓝ");
			this.c.Size = new Size(328, 24);
			this.c.TabIndex = 15;
			this.c.Text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			this.c.TextAlign = ContentAlignment.MiddleLeft;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.b.BorderStyle = BorderStyle.FixedSingle;
			this.b.Controls.Add(this.i);
			this.b.Controls.Add(this.h);
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.a);
			this.b.Controls.Add(this.c);
			this.b.Controls.Add(this.g);
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.f);
			this.b.Controls.Add(this.a);
			this.b.Controls.Add(this.d);
			this.b.Location = new Point(0, 24);
			this.b.Name = global::a.a("ᓙᓊᓗᓎᓕᒛ");
			this.b.Size = new Size(216, 136);
			this.b.TabIndex = 16;
			this.i.AutoSize = true;
			this.i.Location = new Point(8, 115);
			this.i.Name = global::a.a("ᓕᓊᓋᓎᓕᒟ");
			this.i.Size = new Size(86, 13);
			this.i.TabIndex = 24;
			this.i.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒣ");
			this.h.AutoSize = true;
			this.h.Location = new Point(8, 88);
			this.h.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.h.Size = new Size(102, 13);
			this.h.TabIndex = 23;
			this.h.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᓜᒣ");
			this.b.DropDownStyle = ComboBoxStyle.DropDownList;
			this.b.Location = new Point(128, 112);
			this.b.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜ");
			this.b.Size = new Size(80, 21);
			this.b.TabIndex = 22;
			this.b.SelectedIndexChanged += this.n;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.Location = new Point(128, 85);
			this.a.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᓜ");
			this.a.Size = new Size(80, 21);
			this.a.TabIndex = 21;
			this.a.SelectedIndexChanged += this.m;
			this.c.Location = new Point(128, 58);
			NumericUpDown numericUpDown = this.c;
			int[] array = new int[4];
			array[0] = 256;
			numericUpDown.Maximum = new decimal(array);
			NumericUpDown numericUpDown2 = this.c;
			int[] array2 = new int[4];
			array2[0] = 1;
			numericUpDown2.Minimum = new decimal(array2);
			this.c.Name = global::a.a("ᓑᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜ");
			this.c.Size = new Size(80, 21);
			this.c.TabIndex = 20;
			this.c.TextAlign = HorizontalAlignment.Right;
			NumericUpDown numericUpDown3 = this.c;
			int[] array3 = new int[4];
			array3[0] = 1;
			numericUpDown3.Value = new decimal(array3);
			this.c.ValueChanged += this.h;
			this.g.AutoSize = true;
			this.g.Location = new Point(8, 61);
			this.g.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.g.Size = new Size(70, 13);
			this.g.TabIndex = 19;
			this.g.Text = global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜᒣ");
			this.b.Location = new Point(128, 31);
			NumericUpDown numericUpDown4 = this.b;
			int[] array4 = new int[4];
			array4[0] = 256;
			numericUpDown4.Maximum = new decimal(array4);
			NumericUpDown numericUpDown5 = this.b;
			int[] array5 = new int[4];
			array5[0] = 1;
			numericUpDown5.Minimum = new decimal(array5);
			this.b.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓍᓎᓛᒵᓒᓗᓎᓜ");
			this.b.Size = new Size(80, 21);
			this.b.TabIndex = 18;
			this.b.TextAlign = HorizontalAlignment.Right;
			NumericUpDown numericUpDown6 = this.b;
			int[] array6 = new int[4];
			array6[0] = 1;
			numericUpDown6.Value = new decimal(array6);
			this.b.ValueChanged += this.g;
			this.f.AutoSize = true;
			this.f.Location = new Point(8, 34);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.f.Size = new Size(121, 13);
			this.f.TabIndex = 17;
			this.f.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᓜᒣ");
			this.a.Location = new Point(128, 4);
			NumericUpDown numericUpDown7 = this.a;
			int[] array7 = new int[4];
			array7[0] = 256;
			numericUpDown7.Maximum = new decimal(array7);
			NumericUpDown numericUpDown8 = this.a;
			int[] array8 = new int[4];
			array8[0] = 1;
			numericUpDown8.Minimum = new decimal(array8);
			this.a.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᒼᓎᓝᒻᓘᓠᒬᓘᓞᓗᓝ");
			this.a.Size = new Size(80, 21);
			this.a.TabIndex = 16;
			this.a.TextAlign = HorizontalAlignment.Right;
			NumericUpDown numericUpDown9 = this.a;
			int[] array9 = new int[4];
			array9[0] = 1;
			numericUpDown9.Value = new decimal(array9);
			this.a.ValueChanged += this.e;
			this.d.AutoSize = true;
			this.d.Location = new Point(8, 7);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.d.Size = new Size(112, 13);
			this.d.TabIndex = 15;
			this.d.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒻᓘᓠᒬᓘᓞᓗᓝᒣ");
			this.c.Enabled = false;
			this.c.Location = new Point(112, 8);
			this.c.Name = global::a.a("ᓌᓖᓍᒻᓎᓖᓘᓟᓎ");
			this.c.Size = new Size(96, 24);
			this.c.TabIndex = 12;
			this.c.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.c.Click += this.i;
			this.d.Location = new Point(328, 8);
			this.d.Name = global::a.a("ᓌᓖᓍᒬᓕᓎᓊᓛᒬᓘᓕᓞᓖᓗᓜ");
			this.d.Size = new Size(104, 24);
			this.d.TabIndex = 13;
			this.d.Text = global::a.a("ᒻᓎᓖᓘᓟᓎᒉᒬᓘᓕᓞᓖᓗᓜ");
			this.d.Click += this.j;
			this.e.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.e.DialogResult = DialogResult.OK;
			this.e.Location = new Point(395, 357);
			this.e.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.e.Size = new Size(80, 24);
			this.e.TabIndex = 14;
			this.e.Text = global::a.a("ᒸᒴ");
			this.e.Click += this.k;
			this.f.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.f.DialogResult = DialogResult.Cancel;
			this.f.Location = new Point(479, 357);
			this.f.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.f.Size = new Size(80, 24);
			this.f.TabIndex = 15;
			this.f.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.f.Click += this.l;
			base.AcceptButton = this.e;
			base.CancelButton = this.f;
			base.ClientSize = new Size(564, 386);
			base.Controls.Add(this.f);
			base.Controls.Add(this.e);
			base.Controls.Add(this.d);
			base.Controls.Add(this.c);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Icon = (Icon)componentResourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒭᓎᓜᓒᓐᓗᓎᓛᒯᓘᓛᓖ");
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Load += this.b;
			this.a.ResumeLayout(false);
			this.b.ResumeLayout(false);
			this.b.PerformLayout();
			((ISupportInitialize)this.c).EndInit();
			((ISupportInitialize)this.b).EndInit();
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x00092874 File Offset: 0x00090A74
		private void a(object A_1, EventArgs A_2)
		{
			GridEXColumnSet a_ = this.a.ColumnSets.Add();
			this.a.a(a_);
			this.a.a();
			this.b();
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x000928B0 File Offset: 0x00090AB0
		internal DialogResult a(GridEX A_1, GridEXTable A_2)
		{
			MemoryStream memoryStream = new MemoryStream();
			A_1.SaveLayoutFile(memoryStream);
			memoryStream.Position = 0L;
			this.a = A_2;
			CellLayoutMode cellLayoutMode = A_2.CellLayoutMode;
			A_2.CellLayoutMode = CellLayoutMode.UseColumnSets;
			bool columnAutoResize = A_1.ColumnAutoResize;
			A_1.ColumnAutoResize = false;
			this.a = A_2.ColumnHeaders;
			this.b = A_2.ColumnSetHeaders;
			A_2.ColumnHeaders = InheritableBoolean.True;
			A_2.ColumnSetHeaders = InheritableBoolean.True;
			this.a = A_1;
			this.a.Value = A_2.ColumnSetRowCount;
			this.b.Value = A_2.ColumnSetHeaderLines;
			this.c.Value = A_2.HeaderLines;
			this.b.Items.Clear();
			this.b.Items.Add(InheritableBoolean.Default);
			this.b.Items.Add(InheritableBoolean.True);
			this.b.Items.Add(InheritableBoolean.False);
			this.a.Items.Add(InheritableBoolean.Default);
			this.a.Items.Add(InheritableBoolean.True);
			this.a.Items.Add(InheritableBoolean.False);
			this.b.SelectedItem = this.a;
			this.a.SelectedItem = this.b;
			this.a.a(A_1, A_2);
			this.a.ThemedAreas = A_1.ThemedAreas;
			this.a.a(true);
			this.a.a(A_1);
			this.a.a(A_2);
			this.a.a(this.a);
			this.a.a(6);
			this.b();
			base.ShowDialog();
			A_2.CellLayoutMode = cellLayoutMode;
			A_2.ColumnHeaders = this.a;
			A_2.ColumnSetHeaders = this.b;
			this.a.ColumnAutoResize = columnAutoResize;
			if (base.DialogResult == DialogResult.OK)
			{
				A_2.CellLayoutMode = CellLayoutMode.UseColumnSets;
			}
			else
			{
				this.a.LoadLayoutFile(memoryStream);
			}
			memoryStream.Close();
			return base.DialogResult;
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x00092AF0 File Offset: 0x00090CF0
		private void b()
		{
			Size size = this.a.a(new Size(this.a.ClientSize.Width, this.a.e()));
			if (size.Height < this.a.Height)
			{
				this.a.Height = this.a.Height;
			}
			else
			{
				this.a.Height = size.Height;
			}
			this.a.Top = this.a.Bottom + 4;
			base.ClientSize = new Size(base.ClientSize.Width, this.a.Bottom + 30);
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x00092BA9 File Offset: 0x00090DA9
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.b();
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x00092BB8 File Offset: 0x00090DB8
		private void b(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x00092BBA File Offset: 0x00090DBA
		private void c(object A_1, EventArgs A_2)
		{
			this.a.k();
			this.a.f();
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00092BD4 File Offset: 0x00090DD4
		private void d(object A_1, EventArgs A_2)
		{
			bool enabled = true;
			object selectedObject;
			if (this.a.c() is GridEXColumnSet)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)this.a.c();
				this.c.Text = string.Concat(new object[]
				{
					global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓄ"),
					gridEXColumnSet.Index,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					gridEXColumnSet.Key,
					global::a.a("ᒐ")
				});
				selectedObject = gridEXColumnSet;
			}
			else if (this.a.c() is GridEXColumn)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)this.a.c();
				this.c.Text = string.Concat(new object[]
				{
					global::a.a("ᒬᓘᓕᓞᓖᓗᓄ"),
					gridEXColumn.Index,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					gridEXColumn.Key,
					global::a.a("ᒐ")
				});
				selectedObject = new JNSBP(gridEXColumn);
			}
			else
			{
				enabled = false;
				this.c.Text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
				selectedObject = null;
			}
			this.a.SelectedObject = selectedObject;
			this.c.Enabled = enabled;
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00092D24 File Offset: 0x00090F24
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			this.a.a();
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00092D34 File Offset: 0x00090F34
		private void e(object A_1, EventArgs A_2)
		{
			int columnSetRowCount = (int)this.a.Value;
			this.a.ColumnSetRowCount = columnSetRowCount;
			this.a.a();
			this.b();
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00092D6F File Offset: 0x00090F6F
		private void f(object A_1, EventArgs A_2)
		{
			this.a.ColumnSets.Clear();
			this.a.a(null);
			this.a.a();
			this.a.a(null);
			this.b();
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00092DAA File Offset: 0x00090FAA
		private void g(object A_1, EventArgs A_2)
		{
			this.a.ColumnSetHeaderLines = (int)this.b.Value;
			this.a.a();
			this.b();
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00092DD8 File Offset: 0x00090FD8
		private void h(object A_1, EventArgs A_2)
		{
			this.a.HeaderLines = (int)this.c.Value;
			this.a.a();
			this.b();
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x00092E08 File Offset: 0x00091008
		private void i(object A_1, EventArgs A_2)
		{
			try
			{
				if (this.a.c() is GridEXColumnSet)
				{
					this.a.ColumnSets.Remove((GridEXColumnSet)this.a.c());
				}
				else if (this.a.c() is GridEXColumn)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)this.a.c();
					gridEXColumn.a.Remove(gridEXColumn);
					this.a.f();
				}
				this.a.a();
				this.a.a(null);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00092EBC File Offset: 0x000910BC
		private void j(object A_1, EventArgs A_2)
		{
			foreach (object obj in this.a.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.a != null)
				{
					gridEXColumn.a.Remove(gridEXColumn);
				}
			}
			this.a.f();
			this.a.a();
			this.b();
			this.a.a(null);
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x00092F50 File Offset: 0x00091150
		private void k(object A_1, EventArgs A_2)
		{
			this.a.ColumnSetHeaders = (InheritableBoolean)this.a.SelectedItem;
			base.Close();
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x00092F73 File Offset: 0x00091173
		private void l(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x00092F7B File Offset: 0x0009117B
		private void m(object A_1, EventArgs A_2)
		{
			this.b = (InheritableBoolean)this.a.SelectedItem;
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00092F93 File Offset: 0x00091193
		private void n(object A_1, EventArgs A_2)
		{
			this.b = (InheritableBoolean)this.b.SelectedItem;
		}

		// Token: 0x0400090D RID: 2317
		private Button a;

		// Token: 0x0400090E RID: 2318
		private Button b;

		// Token: 0x0400090F RID: 2319
		private JNSEQ a;

		// Token: 0x04000910 RID: 2320
		private Label a;

		// Token: 0x04000911 RID: 2321
		private Label b;

		// Token: 0x04000912 RID: 2322
		private Panel a;

		// Token: 0x04000913 RID: 2323
		private Label c;

		// Token: 0x04000914 RID: 2324
		private Panel b;

		// Token: 0x04000915 RID: 2325
		private NumericUpDown a;

		// Token: 0x04000916 RID: 2326
		private Label d;

		// Token: 0x04000917 RID: 2327
		private Label e;

		// Token: 0x04000918 RID: 2328
		private NumericUpDown b;

		// Token: 0x04000919 RID: 2329
		private Label f;

		// Token: 0x0400091A RID: 2330
		private NumericUpDown c;

		// Token: 0x0400091B RID: 2331
		private Label g;

		// Token: 0x0400091C RID: 2332
		private ComboBox a;

		// Token: 0x0400091D RID: 2333
		private ComboBox b;

		// Token: 0x0400091E RID: 2334
		private Label h;

		// Token: 0x0400091F RID: 2335
		private Label i;

		// Token: 0x04000920 RID: 2336
		private Button c;

		// Token: 0x04000921 RID: 2337
		private Button d;

		// Token: 0x04000922 RID: 2338
		private JNSDL a;

		// Token: 0x04000923 RID: 2339
		private Button e;

		// Token: 0x04000924 RID: 2340
		private Button f;

		// Token: 0x04000925 RID: 2341
		private PropertyGrid a;

		// Token: 0x04000926 RID: 2342
		private GridEXTable a;

		// Token: 0x04000927 RID: 2343
		private GridEX a;

		// Token: 0x04000928 RID: 2344
		private InheritableBoolean a;

		// Token: 0x04000929 RID: 2345
		private InheritableBoolean b;
	}
}
