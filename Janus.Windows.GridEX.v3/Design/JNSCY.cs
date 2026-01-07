using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000BE RID: 190
	[ToolboxItem(false)]
	internal class JNSCY : UserControl
	{
		// Token: 0x060014D2 RID: 5330 RVA: 0x00080C51 File Offset: 0x0007EE51
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x00080C70 File Offset: 0x0007EE70
		private void a()
		{
			this.a = new TableLayoutPanel();
			this.d = new Button();
			this.b = new ListBox();
			this.a = new ListBox();
			this.a = new Label();
			this.b = new Label();
			this.a = new Panel();
			this.b = new Button();
			this.c = new Button();
			this.a = new Button();
			this.a.SuspendLayout();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.ColumnCount = 4;
			this.a.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			this.a.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90f));
			this.a.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
			this.a.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
			this.a.Controls.Add(this.d, 3, 2);
			this.a.Controls.Add(this.b, 2, 1);
			this.a.Controls.Add(this.a, 0, 1);
			this.a.Controls.Add(this.a, 0, 0);
			this.a.Controls.Add(this.b, 2, 0);
			this.a.Controls.Add(this.a, 1, 1);
			this.a.Controls.Add(this.a, 2, 2);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓊᓋᓕᓎᒵᓊᓢᓘᓞᓝᒹᓊᓗᓎᓕᒚ");
			this.a.RowCount = 3;
			this.a.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
			this.a.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			this.a.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));
			this.a.Size = new Size(680, 363);
			this.a.TabIndex = 0;
			this.d.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			this.d.Dock = DockStyle.Fill;
			this.d.Location = new Point(535, 338);
			this.d.Name = global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗ");
			this.d.Size = new Size(142, 22);
			this.d.TabIndex = 5;
			this.d.Text = global::a.a("ᒶᓘᓟᓎᒉᒭᓘᓠᓗ");
			this.d.UseVisualStyleBackColor = true;
			this.d.Click += this.g;
			this.a.SetColumnSpan(this.b, 2);
			this.b.Dock = DockStyle.Fill;
			this.b.FormattingEnabled = true;
			this.b.Location = new Point(388, 23);
			this.b.Name = global::a.a("ᓕᓋᒼᓎᓕᓎᓌᓝᓎᓍ");
			this.b.Size = new Size(289, 303);
			this.b.TabIndex = 3;
			this.b.DoubleClick += this.e;
			this.b.SelectedIndexChanged += this.c;
			this.a.Dock = DockStyle.Fill;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(3, 23);
			this.a.Name = global::a.a("ᓕᓋᒪᓟᓊᓒᓕᓊᓋᓕᓎ");
			this.a.Size = new Size(289, 303);
			this.a.TabIndex = 0;
			this.a.DoubleClick += this.b;
			this.a.AutoSize = true;
			this.a.Location = new Point(4, 4);
			this.a.Margin = new Padding(4);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(96, 12);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒪᓟᓊᓒᓕᓊᓋᓕᓎᒉᒬᓘᓕᓞᓖᓗᓜᒣ");
			this.b.AutoSize = true;
			this.a.SetColumnSpan(this.b, 2);
			this.b.Location = new Point(389, 4);
			this.b.Margin = new Padding(4);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(98, 12);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᓜᒉᒽᓘᒉᒰᓛᓘᓞᓙᒣ");
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.c);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(298, 23);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(84, 309);
			this.a.TabIndex = 4;
			this.b.Location = new Point(0, 38);
			this.b.Name = global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.b.Size = new Size(84, 24);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒥᒖᒉᒻᓎᓖᓘᓟᓎ");
			this.b.UseVisualStyleBackColor = true;
			this.b.Click += this.d;
			this.c.Location = new Point(0, 8);
			this.c.Name = global::a.a("ᓋᓝᓗᒪᓍᓍ");
			this.c.Size = new Size(84, 24);
			this.c.TabIndex = 0;
			this.c.Text = global::a.a("ᒪᓍᓍᒉᒖᒧ");
			this.c.UseVisualStyleBackColor = true;
			this.c.Click += this.a;
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(388, 338);
			this.a.Name = global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒾᓙ");
			this.a.Size = new Size(141, 22);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒶᓘᓟᓎᒉᒾᓙ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.f;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗᓜᒬᓑᓘᓘᓜᓎᓛ");
			base.Size = new Size(680, 363);
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0008144D File Offset: 0x0007F64D
		public JNSCY()
		{
			this.a();
			this.a = new List<GridEXColumn>();
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x00081466 File Offset: 0x0007F666
		internal GridEXTable b()
		{
			return this.a;
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0008146E File Offset: 0x0007F66E
		internal void a(GridEXTable A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d();
			}
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x00081486 File Offset: 0x0007F686
		public GridEXColumn[] c()
		{
			return this.a.ToArray();
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x00081493 File Offset: 0x0007F693
		public void a(GridEXColumn[] A_1)
		{
			if (A_1 != null)
			{
				this.a = new List<GridEXColumn>(A_1);
			}
			else
			{
				this.a = new List<GridEXColumn>();
			}
			this.a(true, true);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x000814B9 File Offset: 0x0007F6B9
		private void d()
		{
			this.a(true, false);
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x000814C4 File Offset: 0x0007F6C4
		private void a(bool A_1, bool A_2)
		{
			if (A_1)
			{
				this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
				this.a.Items.Clear();
				if (this.a != null)
				{
					foreach (object obj in this.a.Columns)
					{
						GridEXColumn gridEXColumn = (GridEXColumn)obj;
						if (!this.a.Contains(gridEXColumn))
						{
							this.a.Items.Add(new GridEXValueListItem(gridEXColumn, JNSCY.a(gridEXColumn.Index, gridEXColumn)));
						}
					}
				}
				if (this.a.Items.Count > 0)
				{
					this.a.SelectedIndex = 0;
				}
			}
			if (A_2)
			{
				this.b.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
				this.b.Items.Clear();
				foreach (GridEXColumn gridEXColumn2 in this.a)
				{
					this.b.Items.Add(new GridEXValueListItem(gridEXColumn2, JNSCY.a(gridEXColumn2.Index, gridEXColumn2)));
				}
				if (this.b.Items.Count > 0)
				{
					this.b.SelectedIndex = 0;
				}
			}
			this.e();
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x00081650 File Offset: 0x0007F850
		internal static string a(int A_0, object A_1)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_1).Find(global::a.a("ᒴᓎᓢ"), true);
			string text = global::a.a("");
			if (propertyDescriptor != null)
			{
				text = (string)propertyDescriptor.GetValue(A_1);
			}
			if (text.Length > 0)
			{
				return string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_0,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					text,
					global::a.a("ᒐ")
				});
			}
			return string.Concat(new object[]
			{
				global::a.a("ᓄ"),
				A_0,
				global::a.a("ᓆᒉᒖᒉᓤ"),
				A_1.GetType().Name,
				global::a.a("ᓦ")
			});
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00081728 File Offset: 0x0007F928
		private void e()
		{
			this.c.Enabled = (this.a.SelectedIndex >= 0);
			this.d.Enabled = (this.b.SelectedIndex < this.b.Items.Count - 1);
			this.a.Enabled = (this.b.SelectedIndex > 0);
			this.b.Enabled = (this.b.SelectedIndex >= 0);
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x000817B0 File Offset: 0x0007F9B0
		private void a(object A_1, EventArgs A_2)
		{
			this.f();
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000817B8 File Offset: 0x0007F9B8
		private void f()
		{
			GridEXValueListItem gridEXValueListItem = this.a.SelectedItem as GridEXValueListItem;
			if (gridEXValueListItem != null)
			{
				int selectedIndex = this.a.SelectedIndex;
				this.a.Add((GridEXColumn)gridEXValueListItem.Value);
				this.a(true, true);
				if (selectedIndex < this.a.Items.Count - 1)
				{
					this.a.SelectedIndex = selectedIndex;
					return;
				}
				this.a.SelectedIndex = this.a.Items.Count - 1;
			}
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x00081844 File Offset: 0x0007FA44
		private void g()
		{
			GridEXValueListItem gridEXValueListItem = this.b.SelectedItem as GridEXValueListItem;
			if (gridEXValueListItem != null)
			{
				int selectedIndex = this.b.SelectedIndex;
				this.a.Remove((GridEXColumn)gridEXValueListItem.Value);
				this.a(true, true);
				if (selectedIndex < this.b.Items.Count - 1)
				{
					this.b.SelectedIndex = selectedIndex;
					return;
				}
				this.b.SelectedIndex = this.b.Items.Count - 1;
			}
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x000818CF File Offset: 0x0007FACF
		private void b(object A_1, EventArgs A_2)
		{
			this.f();
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x000818D7 File Offset: 0x0007FAD7
		private void c(object A_1, EventArgs A_2)
		{
			this.e();
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000818DF File Offset: 0x0007FADF
		private void d(object A_1, EventArgs A_2)
		{
			this.g();
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x000818E7 File Offset: 0x0007FAE7
		private void e(object A_1, EventArgs A_2)
		{
			this.g();
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x000818F0 File Offset: 0x0007FAF0
		private void f(object A_1, EventArgs A_2)
		{
			int num = this.b.SelectedIndex;
			GridEXColumn item = this.a[num];
			this.a.RemoveAt(num);
			num--;
			this.a.Insert(num, item);
			this.a(false, true);
			this.b.SelectedIndex = num;
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x00081948 File Offset: 0x0007FB48
		private void g(object A_1, EventArgs A_2)
		{
			int num = this.b.SelectedIndex;
			GridEXColumn item = this.a[num];
			this.a.RemoveAt(num);
			num++;
			this.a.Insert(num, item);
			this.a(false, true);
			this.b.SelectedIndex = num;
		}

		// Token: 0x0400076E RID: 1902
		private IContainer a;

		// Token: 0x0400076F RID: 1903
		private TableLayoutPanel a;

		// Token: 0x04000770 RID: 1904
		private ListBox a;

		// Token: 0x04000771 RID: 1905
		private Label a;

		// Token: 0x04000772 RID: 1906
		private Label b;

		// Token: 0x04000773 RID: 1907
		private ListBox b;

		// Token: 0x04000774 RID: 1908
		private Panel a;

		// Token: 0x04000775 RID: 1909
		private Button a;

		// Token: 0x04000776 RID: 1910
		private Button b;

		// Token: 0x04000777 RID: 1911
		private Button c;

		// Token: 0x04000778 RID: 1912
		private Button d;

		// Token: 0x04000779 RID: 1913
		private GridEXTable a;

		// Token: 0x0400077A RID: 1914
		private List<GridEXColumn> a;
	}
}
