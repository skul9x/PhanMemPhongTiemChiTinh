using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000FC RID: 252
	internal partial class JNSBN : Form
	{
		// Token: 0x0600178A RID: 6026 RVA: 0x0008FC62 File Offset: 0x0008DE62
		internal JNSBN()
		{
			this.a();
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0008FC70 File Offset: 0x0008DE70
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0008FC74 File Offset: 0x0008DE74
		internal DialogResult a(GridEXSelfReferencingSettings A_1)
		{
			this.a = A_1.a();
			switch (this.a.HierarchicalMode)
			{
			case HierarchicalMode.UseChildTables:
				this.a.Checked = true;
				break;
			case HierarchicalMode.SelfReferencing:
				this.b.Checked = true;
				break;
			case HierarchicalMode.SelfReferencingChildList:
				this.c.Checked = true;
				break;
			}
			this.a(this.b, this.a.a(true, false));
			this.b.Text = A_1.ParentDataMember;
			this.a(this.a, this.a.a(true, false));
			this.a.Text = A_1.ChildDataMember;
			this.f.DataSource = Enum.GetValues(typeof(HierarchicalGroupMode));
			this.f.SelectedItem = A_1.HierarchicalGroupMode;
			this.c.DataSource = Enum.GetValues(typeof(ParentRootMode));
			this.c.SelectedItem = A_1.ParentRootMode;
			this.a(this.a);
			this.a.a(A_1.ParentRootValue);
			this.a.Checked = A_1.TreatOrphanRowsAsRoot;
			this.a(this.d, this.a.a(false, true));
			this.d.Text = A_1.ChildListMember;
			DialogResult dialogResult = base.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				if (this.a.Checked)
				{
					this.a.HierarchicalMode = HierarchicalMode.UseChildTables;
				}
				else if (this.b.Checked)
				{
					this.a.HierarchicalMode = HierarchicalMode.SelfReferencing;
				}
				else if (this.c.Checked)
				{
					this.a.HierarchicalMode = HierarchicalMode.SelfReferencingChildList;
				}
				this.a.SelfReferencingSettings.ChildListMember = this.d.Text;
				this.a.SelfReferencingSettings.ChildDataMember = this.a.Text;
				object selectedValue = this.e.SelectedValue;
				if (selectedValue == DBNull.Value)
				{
					this.a.SelfReferencingSettings.ExpandColumn = null;
				}
				else
				{
					this.a.SelfReferencingSettings.ExpandColumn = (GridEXColumn)selectedValue;
				}
				this.a.SelfReferencingSettings.HierarchicalGroupMode = (HierarchicalGroupMode)this.f.SelectedItem;
				this.a.SelfReferencingSettings.ParentDataMember = this.b.Text;
				this.a.SelfReferencingSettings.ParentRootMode = (ParentRootMode)this.c.SelectedItem;
				if (this.a.SelfReferencingSettings.ParentRootMode == ParentRootMode.UseParentRootValue)
				{
					this.a.SelfReferencingSettings.ParentRootValue = this.a.b();
				}
				else
				{
					this.a.SelfReferencingSettings.ParentRootValue = null;
				}
				this.a.SelfReferencingSettings.TreatOrphanRowsAsRoot = this.a.Checked;
			}
			return dialogResult;
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x0008FF6C File Offset: 0x0008E16C
		private void a(ComboBox A_1, PropertyDescriptor[] A_2)
		{
			if (A_2 != null)
			{
				foreach (PropertyDescriptor propertyDescriptor in A_2)
				{
					A_1.Items.Add(propertyDescriptor.Name);
				}
			}
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0008FFA4 File Offset: 0x0008E1A4
		private void a(GridEXTable A_1)
		{
			this.e.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.e.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			GridEXValueListItemCollection gridEXValueListItemCollection = new GridEXValueListItemCollection();
			gridEXValueListItemCollection.Add(DBNull.Value, global::a.a("ᒑᒷᓘᓗᓎᒒ"));
			foreach (object obj in A_1.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				gridEXValueListItemCollection.Add(gridEXColumn, gridEXColumn.Key);
			}
			this.e.DataSource = gridEXValueListItemCollection;
			GridEXColumn expandColumn = A_1.SelfReferencingSettings.ExpandColumn;
			if (expandColumn == null)
			{
				this.e.SelectedValue = DBNull.Value;
				return;
			}
			this.e.SelectedValue = expandColumn;
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x00090088 File Offset: 0x0008E288
		private void b(object A_1, EventArgs A_2)
		{
			ParentRootMode parentRootMode = (ParentRootMode)this.c.SelectedItem;
			this.c.Enabled = (parentRootMode == ParentRootMode.UseParentRootValue);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000900B5 File Offset: 0x0008E2B5
		private void c(object A_1, EventArgs A_2)
		{
			this.f.Enabled = !this.a.Checked;
			this.e.Enabled = !this.a.Checked;
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000900E9 File Offset: 0x0008E2E9
		private void d(object A_1, EventArgs A_2)
		{
			this.a.Enabled = this.b.Checked;
			this.a.BringToFront();
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0009010C File Offset: 0x0008E30C
		private void e(object A_1, EventArgs A_2)
		{
			this.b.Enabled = this.c.Checked;
			this.b.BringToFront();
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x00090150 File Offset: 0x0008E350
		private void a()
		{
			this.a = new GroupBox();
			this.c = new GroupBox();
			this.a = new JNSF();
			this.e = new Label();
			this.a = new CheckBox();
			this.c = new ComboBox();
			this.c = new Label();
			this.a = new ComboBox();
			this.b = new ComboBox();
			this.a = new Label();
			this.b = new Label();
			this.b = new GroupBox();
			this.d = new ComboBox();
			this.d = new Label();
			this.f = new Label();
			this.e = new ComboBox();
			this.g = new Label();
			this.f = new ComboBox();
			this.d = new GroupBox();
			this.c = new RadioButton();
			this.b = new RadioButton();
			this.a = new RadioButton();
			this.a = new Button();
			this.b = new Button();
			this.a.SuspendLayout();
			this.c.SuspendLayout();
			this.b.SuspendLayout();
			this.d.SuspendLayout();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Enabled = false;
			this.a.Location = new Point(20, 64);
			this.a.Name = global::a.a("ᓐᓋᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐ");
			this.a.Size = new Size(518, 207);
			this.a.TabIndex = 2;
			this.a.TabStop = false;
			this.a.Text = global::a.a("ᒼᓙᓎᓌᓒᓏᓢᒉᓝᓑᓎᒉᓔᓎᓢᓜᒉᓝᓑᓊᓝᒉᓛᓎᓕᓊᓝᓎᒉᓛᓘᓠᓜᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒣ");
			this.c.Controls.Add(this.a);
			this.c.Enabled = false;
			this.c.Location = new Point(19, 118);
			this.c.Name = global::a.a("ᓐᓋᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎ");
			this.c.Size = new Size(311, 80);
			this.c.TabIndex = 11;
			this.c.TabStop = false;
			this.c.Text = global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(18, 19);
			this.a.Name = global::a.a("ᓘᓋᓎᓌᓝᒽᓢᓙᓎᒬᓘᓗᓝᓛᓘᓕᒚ");
			this.a.Size = new Size(287, 60);
			this.a.TabIndex = 6;
			this.e.AutoSize = true;
			this.e.Location = new Point(16, 69);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒢ");
			this.e.Size = new Size(395, 13);
			this.e.TabIndex = 10;
			this.e.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓌᓛᓒᓝᓎᓛᓒᓊᒉᓝᓘᒉᓞᓜᓎᒉᓠᓑᓎᓗᒉᓍᓎᓏᓒᓗᓒᓗᓐᒉᓠᓑᓒᓌᓑᒉᓛᓘᓠᓜᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓊᓛᓎᒉᓛᓘᓘᓝᒉᓛᓘᓠᓜ");
			this.a.AutoSize = true;
			this.a.CheckAlign = ContentAlignment.MiddleRight;
			this.a.Location = new Point(358, 118);
			this.a.Name = global::a.a("ᓌᓑᓔᒽᓛᓎᓊᓝᒸᓛᓙᓑᓊᓗᒻᓘᓠᓜᒪᓜᒻᓘᓘᓝ");
			this.a.Size = new Size(148, 17);
			this.a.TabIndex = 7;
			this.a.Text = global::a.a("ᒽᓛᓎᓊᓝᒸᓛᓙᓑᓊᓗᒻᓘᓠᓜᒪᓜᒻᓘᓘᓝ");
			this.c.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.c.DropDownStyle = ComboBoxStyle.DropDownList;
			this.c.FormattingEnabled = true;
			this.c.Location = new Point(130, 91);
			this.c.Name = global::a.a("ᓌᓋᓘᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒶᓘᓍᓎ");
			this.c.Size = new Size(265, 21);
			this.c.TabIndex = 5;
			this.c.SelectedIndexChanged += this.b;
			this.c.AutoSize = true;
			this.c.Location = new Point(16, 91);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.c.Size = new Size(97, 13);
			this.c.TabIndex = 4;
			this.c.Text = global::a.a("ᒹᓊᓛᓎᓗᓝᒉᒻᓘᓘᓝᒉᒶᓘᓍᓎᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(266, 40);
			this.a.Name = global::a.a("ᓌᓋᓘᒬᓑᓒᓕᓍᒶᓎᓖᓋᓎᓛ");
			this.a.Size = new Size(240, 21);
			this.a.TabIndex = 3;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.b.FormattingEnabled = true;
			this.b.Location = new Point(19, 40);
			this.b.Name = global::a.a("ᓌᓋᓘᒹᓊᓛᓎᓗᓝᒶᓎᓖᓋᓎᓛ");
			this.b.Size = new Size(240, 21);
			this.b.TabIndex = 2;
			this.a.AutoSize = true;
			this.a.Location = new Point(16, 20);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.a.Size = new Size(102, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒹᓊᓛᓎᓗᓝᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(263, 20);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.b.Size = new Size(94, 13);
			this.b.TabIndex = 0;
			this.b.Text = global::a.a("ᒬᓑᓒᓕᓍᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.b.Controls.Add(this.d);
			this.b.Controls.Add(this.d);
			this.b.Location = new Point(20, 64);
			this.b.Name = global::a.a("ᓐᓋᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛ");
			this.b.Size = new Size(518, 207);
			this.b.TabIndex = 6;
			this.b.TabStop = false;
			this.b.Text = global::a.a("ᒼᓙᓎᓌᓒᓏᓢᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓘᓛᒉᓛᓎᓕᓊᓝᓒᓘᓗᒉᓝᓑᓊᓝᒉᓛᓎᓝᓞᓛᓗᓜᒉᓝᓑᓎᒉᓕᓒᓜᓝᒉᓘᓏᒉᓌᓑᓒᓕᓍᒉᓛᓘᓠᓜᒉᓘᓏᒉᓊᒉᓛᓘᓠᒣ");
			this.d.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.d.FormattingEnabled = true;
			this.d.Location = new Point(130, 36);
			this.d.Name = global::a.a("ᓌᓋᓘᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛ");
			this.d.Size = new Size(265, 21);
			this.d.TabIndex = 2;
			this.d.AutoSize = true;
			this.d.Location = new Point(34, 39);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒟ");
			this.d.Size = new Size(87, 13);
			this.d.TabIndex = 1;
			this.d.Text = global::a.a("ᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛᒣ");
			this.f.AutoSize = true;
			this.f.Location = new Point(23, 311);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.f.Size = new Size(81, 13);
			this.f.TabIndex = 10;
			this.f.Text = global::a.a("ᒮᓡᓙᓊᓗᓍᒬᓘᓕᓞᓖᓗᒣ");
			this.e.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.e.DropDownStyle = ComboBoxStyle.DropDownList;
			this.e.FormattingEnabled = true;
			this.e.Location = new Point(150, 308);
			this.e.Name = global::a.a("ᓌᓋᓘᒮᓡᓙᓊᓗᓍᒬᓘᓕᓞᓖᓗ");
			this.e.Size = new Size(265, 21);
			this.e.TabIndex = 9;
			this.g.AutoSize = true;
			this.g.Location = new Point(23, 284);
			this.g.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.g.Size = new Size(122, 13);
			this.g.TabIndex = 8;
			this.g.Text = global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎᒣ");
			this.f.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.f.DropDownStyle = ComboBoxStyle.DropDownList;
			this.f.FormattingEnabled = true;
			this.f.Location = new Point(150, 281);
			this.f.Name = global::a.a("ᓌᓋᓘᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎ");
			this.f.Size = new Size(265, 21);
			this.f.TabIndex = 7;
			this.d.Controls.Add(this.c);
			this.d.Controls.Add(this.b);
			this.d.Controls.Add(this.a);
			this.d.Location = new Point(20, 6);
			this.d.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒛ");
			this.d.Size = new Size(518, 52);
			this.d.TabIndex = 11;
			this.d.TabStop = false;
			this.d.Text = global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒉᒶᓘᓍᓎᒣ");
			this.c.AutoSize = true;
			this.c.Location = new Point(366, 29);
			this.c.Name = global::a.a("ᓘᓙᓝᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒬᓑᓒᓕᓍᒵᓒᓜᓝ");
			this.c.Size = new Size(140, 17);
			this.c.TabIndex = 2;
			this.c.TabStop = true;
			this.c.Text = global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒬᓑᓒᓕᓍᒵᓒᓜᓝ");
			this.c.UseVisualStyleBackColor = true;
			this.c.CheckedChanged += this.e;
			this.b.AutoSize = true;
			this.b.Location = new Point(192, 29);
			this.b.Name = global::a.a("ᓘᓙᓝᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐ");
			this.b.Size = new Size(101, 17);
			this.b.TabIndex = 1;
			this.b.TabStop = true;
			this.b.Text = global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐ");
			this.b.UseVisualStyleBackColor = true;
			this.b.CheckedChanged += this.d;
			this.a.AutoSize = true;
			this.a.Location = new Point(20, 29);
			this.a.Name = global::a.a("ᓘᓙᓝᒾᓜᓎᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓜ");
			this.a.Size = new Size(99, 17);
			this.a.TabIndex = 0;
			this.a.TabStop = true;
			this.a.Text = global::a.a("ᒾᓜᓎᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓜ");
			this.a.UseVisualStyleBackColor = true;
			this.a.CheckedChanged += this.c;
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(372, 348);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 12;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(458, 348);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 13;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.UseVisualStyleBackColor = true;
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.b;
			base.ClientSize = new Size(544, 378);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.d);
			base.Controls.Add(this.f);
			base.Controls.Add(this.e);
			base.Controls.Add(this.g);
			base.Controls.Add(this.f);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			this.MinimumSize = new Size(450, 400);
			base.Name = global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᓀᓒᓣᓊᓛᓍ");
			this.Text = global::a.a("ᒼᓎᓕᓏᒉᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒉᒼᓎᓝᓝᓒᓗᓐᓜ");
			base.Load += this.a;
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.c.ResumeLayout(false);
			this.b.ResumeLayout(false);
			this.b.PerformLayout();
			this.d.ResumeLayout(false);
			this.d.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040008E4 RID: 2276
		private GridEXTable a;

		// Token: 0x040008E6 RID: 2278
		private GroupBox a;

		// Token: 0x040008E7 RID: 2279
		private Label a;

		// Token: 0x040008E8 RID: 2280
		private Label b;

		// Token: 0x040008E9 RID: 2281
		private ComboBox a;

		// Token: 0x040008EA RID: 2282
		private ComboBox b;

		// Token: 0x040008EB RID: 2283
		private ComboBox c;

		// Token: 0x040008EC RID: 2284
		private Label c;

		// Token: 0x040008ED RID: 2285
		private CheckBox a;

		// Token: 0x040008EE RID: 2286
		private JNSF a;

		// Token: 0x040008EF RID: 2287
		private GroupBox b;

		// Token: 0x040008F0 RID: 2288
		private ComboBox d;

		// Token: 0x040008F1 RID: 2289
		private Label d;

		// Token: 0x040008F2 RID: 2290
		private Label e;

		// Token: 0x040008F3 RID: 2291
		private Label f;

		// Token: 0x040008F4 RID: 2292
		private ComboBox e;

		// Token: 0x040008F5 RID: 2293
		private Label g;

		// Token: 0x040008F6 RID: 2294
		private ComboBox f;

		// Token: 0x040008F7 RID: 2295
		private GroupBox c;

		// Token: 0x040008F8 RID: 2296
		private GroupBox d;

		// Token: 0x040008F9 RID: 2297
		private RadioButton a;

		// Token: 0x040008FA RID: 2298
		private RadioButton b;

		// Token: 0x040008FB RID: 2299
		private RadioButton c;

		// Token: 0x040008FC RID: 2300
		private Button a;

		// Token: 0x040008FD RID: 2301
		private Button b;
	}
}
