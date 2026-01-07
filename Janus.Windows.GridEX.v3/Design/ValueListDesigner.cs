using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000191 RID: 401
	public partial class ValueListDesigner : Form
	{
		// Token: 0x06001BC2 RID: 7106 RVA: 0x000A5B14 File Offset: 0x000A3D14
		internal ValueListDesigner()
		{
			this.a();
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000A5B44 File Offset: 0x000A3D44
		internal void a(GridEXValueListItemCollection A_1, Type A_2, ImageList A_3)
		{
			if (this.a != A_1)
			{
				try
				{
					this.a = A_1;
					this.a = A_2;
					if (this.a != null)
					{
						this.a.SetDataBinding(A_1, global::a.a(""));
						this.a.RetrieveStructure();
						this.a.RootTable.Columns[global::a.a("ᒿᓊᓕᓞᓎ")].Position = 0;
						this.a.RootTable.Columns[global::a.a("ᒽᓎᓡᓝ")].Position = 1;
						this.a.RootTable.Columns[global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ")].Position = 2;
						this.a.RootTable.Columns[global::a.a("ᒲᓖᓊᓐᓎ")].Position = 3;
						GridEXColumn gridEXColumn = this.a.RootTable.Columns[global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ")];
						gridEXColumn.HasValueList = true;
						if (A_3 == null)
						{
							A_3 = new ImageList();
						}
						this.a.ImageList = A_3;
						gridEXColumn.ValueList.Add(new GridEXValueListItem(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ"), -1));
						for (int i = 0; i < A_3.Images.Count; i++)
						{
							gridEXColumn.ValueList.Add(new GridEXValueListItem(i, global::a.a("ᒲᓖᓊᓐᓎᓜᓄ") + i + global::a.a("ᓆ"), i));
						}
						gridEXColumn.ColumnType = ColumnType.ImageAndText;
						gridEXColumn.EditType = EditType.DropDownList;
						this.a.RootTable.Columns[global::a.a("ᒲᓖᓊᓐᓎ")].ButtonStyle = ButtonStyle.Ellipsis;
						this.a.RootTable.Columns[global::a.a("ᒲᓖᓊᓐᓎ")].BoundImageSize = new Size(16, 16);
						this.a.RootTable.Columns[global::a.a("ᒿᓊᓕᓞᓎ")].EditType = EditType.TextBox;
						this.a.RootTable.Columns[global::a.a("ᒿᓊᓕᓞᓎ")].FormatMode = FormatMode.UseStringFormat;
						this.a.RootTable.Columns[global::a.a("ᒿᓊᓕᓞᓎ")].FormatString = global::a.a("ᓤᒙᓦ");
						this.a.Checked = this.a.ReplaceValues;
					}
					else
					{
						this.a.SetDataBinding(null, global::a.a(""));
						this.a.RetrieveStructure();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000A5E14 File Offset: 0x000A4014
		private void a()
		{
			ResourceManager resourceManager = new ResourceManager(typeof(ValueListDesigner));
			this.a = new GridEX();
			this.a = new OpenFileDialog();
			this.a = new Button();
			this.a = new CheckBox();
			this.b = new Button();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.AllowAddNew = InheritableBoolean.True;
			this.a.AllowDelete = InheritableBoolean.True;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.ColumnAutoResize = true;
			this.a.DataMember = null;
			this.a.EmptyRows = true;
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.GroupByBoxVisible = false;
			this.a.GroupRowVisualStyle = GroupRowVisualStyle.Standard;
			this.a.Location = new Point(8, 32);
			this.a.Name = global::a.a("ᓐᓛᓒᓍ");
			this.a.Size = new Size(344, 184);
			this.a.TabIndex = 0;
			this.a.UpdatingCell += this.a;
			this.a.ColumnButtonClick += this.a;
			this.a.GetNewRow += this.a;
			this.a.KeyDown += this.a;
			this.a.AddExtension = false;
			this.a.Filter = global::a.a("ᒲᓖᓊᓐᓎᒉᒯᓒᓕᓎᓜᓥᒓᒗᓋᓖᓙᒤᒓᒗᓓᓙᓐᒤᒓᒗᓐᓒᓏᒤᒓᒗᓒᓌᓘᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
			this.a.Title = global::a.a("ᒸᓙᓎᓗᒉᒹᓒᓌᓝᓞᓛᓎᒉᒯᓒᓕᓎ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.Location = new Point(232, 4);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.a.Size = new Size(120, 24);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.a.Click += this.a;
			this.a.Location = new Point(12, 8);
			this.a.Name = global::a.a("ᓌᓑᓎᓌᓔᒫᓘᓡᒚ");
			this.a.Size = new Size(148, 20);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒉᒿᓊᓕᓞᓎᓜ");
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.OK;
			this.b.Location = new Point(260, 224);
			this.b.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.b.Size = new Size(92, 24);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒸᒴ");
			this.b.Click += this.b;
			base.AcceptButton = this.b;
			base.ClientSize = new Size(360, 254);
			base.Controls.AddRange(new Control[]
			{
				this.b,
				this.a,
				this.a,
				this.a
			});
			base.Icon = (Icon)resourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ");
			base.Load += this.c;
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000A6200 File Offset: 0x000A4400
		private void a(object A_1, UpdatingCellEventArgs A_2)
		{
			if (A_2.Column.Key == global::a.a("ᒿᓊᓕᓞᓎ") && this.a != null)
			{
				try
				{
					A_2.Value = Convert.ChangeType(A_2.Value, this.a);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000A6260 File Offset: 0x000A4460
		private void a(object A_1, ColumnActionEventArgs A_2)
		{
			if (A_2.Column.Key == global::a.a("ᒲᓖᓊᓐᓎ") && this.a.ShowDialog() == DialogResult.OK)
			{
				Image image = null;
				try
				{
					image = Image.FromFile(this.a.FileName);
				}
				catch
				{
					MessageBox.Show(global::a.a("ᒾᓗᓊᓋᓕᓎᒉᓝᓘᒉᓘᓙᓎᓗᒉᓒᓖᓊᓐᓎᒉᓏᓒᓕᓎ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				if (image != null)
				{
					this.a.SetValue(A_2.Column, image);
				}
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000A62F4 File Offset: 0x000A44F4
		private void a(object A_1, GetNewRowEventArgs A_2)
		{
			A_2.NewRow = new GridEXValueListItem();
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000A6301 File Offset: 0x000A4501
		private void a(object A_1, EventArgs A_2)
		{
			this.a.Clear();
			this.a.Refetch();
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000A6319 File Offset: 0x000A4519
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000A6321 File Offset: 0x000A4521
		private void c(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000A6324 File Offset: 0x000A4524
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete && this.a.CurrentColumn != null && string.Compare(this.a.CurrentColumn.Key, global::a.a("ᒲᓖᓊᓐᓎ"), true) == 0)
			{
				this.a.SetValue(this.a.CurrentColumn, null);
				A_2.Handled = true;
			}
		}

		// Token: 0x04000BA2 RID: 2978
		private OpenFileDialog a;

		// Token: 0x04000BA3 RID: 2979
		private Button a;

		// Token: 0x04000BA4 RID: 2980
		private CheckBox a;

		// Token: 0x04000BA5 RID: 2981
		private Button b;

		// Token: 0x04000BA6 RID: 2982
		private GridEX a;

		// Token: 0x04000BA7 RID: 2983
		private GridEXValueListItemCollection a;

		// Token: 0x04000BA8 RID: 2984
		private Type a;
	}
}
