using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x0200000E RID: 14
	public partial class BuiltInTextEditor : Form
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00005634 File Offset: 0x00003834
		public BuiltInTextEditor(BuiltInTextList textList)
		{
			this.b();
			this.a = textList;
			this.a();
			this.a.ColumnButtonClick += this.a;
			this.a.RootTable.Columns[global::a.a("ᒻᓎᓜᓎᓝ")].AllowSize = false;
			this.a.RootTable.Columns[global::a.a("ᒻᓎᓜᓎᓝ")].Width = 45;
			this.a.RootTable.Columns[global::a.a("ᒻᓎᓜᓎᓝ")].TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.a.RootTable.Columns[0].Width = 100;
			this.a.VisualStyleAreas.EditControlsStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
			this.a.ThemedAreas = (this.a.ThemedAreas ^ ThemedArea.EditControls);
			this.a.CellToolTip = CellToolTip.TruncatedText;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005734 File Offset: 0x00003934
		private void a()
		{
			this.a = new DataTable(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"));
			DataColumn column = new DataColumn(global::a.a("ᒲᒭᒿᓊᓕᓞᓎ"), typeof(int));
			this.a.Columns.Add(column);
			DataColumn dataColumn = new DataColumn(global::a.a("ᒲᒭ"), typeof(string));
			dataColumn.ReadOnly = true;
			this.a.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), typeof(string));
			dataColumn2.ReadOnly = true;
			this.a.Columns.Add(dataColumn2);
			DataColumn column2 = new DataColumn(global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string));
			this.a.Columns.Add(column2);
			int num = Enum.GetNames(typeof(BuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				BuiltInText builtInText = (BuiltInText)i;
				DataRow dataRow = this.a.NewRow();
				dataRow[column] = i;
				dataRow[dataColumn] = builtInText.ToString();
				dataRow[dataColumn2] = this.a.a(builtInText);
				dataRow[column2] = this.a.b(builtInText);
				this.a.Rows.Add(dataRow);
			}
			this.a.DataSource = this.a;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000058B5 File Offset: 0x00003AB5
		private void a(object A_1, ColumnActionEventArgs A_2)
		{
			this.a.SetValue(global::a.a("ᒿᓊᓕᓞᓎ"), DBNull.Value);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000058D4 File Offset: 0x00003AD4
		private void a(object A_1, EventArgs A_2)
		{
			foreach (object obj in this.a.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				BuiltInText textID = (BuiltInText)dataRow[global::a.a("ᒲᒭᒿᓊᓕᓞᓎ")];
				object obj2 = dataRow[global::a.a("ᒿᓊᓕᓞᓎ")];
				if (obj2 == null || obj2 == DBNull.Value)
				{
					this.a[textID] = null;
				}
				else
				{
					this.a[textID] = (string)obj2;
				}
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000059A4 File Offset: 0x00003BA4
		private void b()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BuiltInTextEditor));
			this.a = new UIButton();
			this.b = new UIButton();
			this.a = new GridEX();
			this.a = new UIGroupBox();
			((ISupportInitialize)this.a).BeginInit();
			((ISupportInitialize)this.a).BeginInit();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.Cancel;
			this.a.Location = new Point(632, 376);
			this.a.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.a.Size = new Size(86, 23);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.a.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.OK;
			this.b.Location = new Point(540, 376);
			this.b.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.b.Size = new Size(86, 23);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒸᒴ");
			this.b.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.b.Click += this.a;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString(global::a.a("ᓐᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒚᒗᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"));
			this.a.DesignTimeLayout = gridEXLayout;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f);
			this.a.GroupByBoxVisible = false;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓐᓛᓒᓍ");
			this.a.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.a.SaveSettings = false;
			this.a.Size = new Size(730, 367);
			this.a.TabIndex = 1;
			this.a.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
			this.a.BackgroundStyle = BackgroundStyle.Panel;
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Fill;
			this.a.FrameStyle = Janus.Windows.EditControls.FrameStyle.None;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓐᓛᓋᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍ");
			this.a.Size = new Size(730, 411);
			this.a.TabIndex = 4;
			this.a.VisualStyle = PanelVisualStyle.Office2003;
			base.ClientSize = new Size(730, 411);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Icon = (Icon)componentResourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᒮᓍᓒᓝᓘᓛ");
			this.Text = global::a.a("ᒫᓞᓒᓕᓝᒖᓒᓗᒉᓝᓎᓡᓝᓜᒉᓎᓍᓒᓝᓘᓛ");
			((ISupportInitialize)this.a).EndInit();
			((ISupportInitialize)this.a).EndInit();
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000063 RID: 99
		private BuiltInTextList a;

		// Token: 0x04000064 RID: 100
		private DataTable a;

		// Token: 0x04000066 RID: 102
		private UIButton a;

		// Token: 0x04000067 RID: 103
		private UIButton b;

		// Token: 0x04000068 RID: 104
		private GridEX a;

		// Token: 0x04000069 RID: 105
		private UIGroupBox a;
	}
}
