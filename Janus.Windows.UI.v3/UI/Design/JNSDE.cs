using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000172 RID: 370
	internal class JNSDE : UserControl, JNSW
	{
		// Token: 0x06001E46 RID: 7750 RVA: 0x000BD846 File Offset: 0x000BBA46
		public JNSDE(Janus.Windows.UI.CommandBars.BuiltInTextList textList)
		{
			this.b();
			this.a = textList;
			this.a();
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000BD861 File Offset: 0x000BBA61
		public JNSDE(Janus.Windows.UI.Dock.BuiltInTextList textList)
		{
			this.b();
			this.a = textList;
			this.a();
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000BD87C File Offset: 0x000BBA7C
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
			DataColumn column2 = new DataColumn(global::a.a("ᒹᓛᓘᓙᓘᓜᓎᓍᒿᓊᓕᓞᓎ"), typeof(string));
			this.a.Columns.Add(column2);
			if (this.a != null)
			{
				int num = Enum.GetNames(typeof(CommandsBuiltInText)).Length;
				for (int i = 0; i < num; i++)
				{
					CommandsBuiltInText commandsBuiltInText = (CommandsBuiltInText)i;
					DataRow dataRow = this.a.NewRow();
					dataRow[column] = i;
					dataRow[dataColumn] = commandsBuiltInText.ToString();
					dataRow[dataColumn2] = this.a.a(commandsBuiltInText);
					dataRow[column2] = this.a.b(commandsBuiltInText);
					this.a.Rows.Add(dataRow);
				}
			}
			else
			{
				int num2 = Enum.GetNames(typeof(PanelsBuiltInText)).Length;
				for (int j = 0; j < num2; j++)
				{
					PanelsBuiltInText panelsBuiltInText = (PanelsBuiltInText)j;
					DataRow dataRow2 = this.a.NewRow();
					dataRow2[column] = j;
					dataRow2[dataColumn] = panelsBuiltInText.ToString();
					dataRow2[dataColumn2] = this.a.a(panelsBuiltInText);
					dataRow2[column2] = this.a.b(panelsBuiltInText);
					this.a.Rows.Add(dataRow2);
				}
			}
			this.a.DefaultView.AllowNew = false;
			this.a.DefaultView.Sort = global::a.a("ᒲᒭ");
			this.a.DataSource = this.a;
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000BDACC File Offset: 0x000BBCCC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000BDAEC File Offset: 0x000BBCEC
		private void b()
		{
			this.a = new DataGrid();
			this.a = new DataGridTableStyle();
			this.a = new DataGridTextBoxColumn();
			this.b = new DataGridTextBoxColumn();
			this.c = new DataGridTextBoxColumn();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.BorderStyle = BorderStyle.None;
			this.a.CaptionBackColor = SystemColors.Control;
			this.a.DataMember = global::a.a("");
			this.a.Dock = DockStyle.Fill;
			this.a.HeaderForeColor = SystemColors.ControlText;
			this.a.Name = global::a.a("ᓍᓊᓝᓊᒰᓛᓒᓍᒚ");
			this.a.RowHeadersVisible = false;
			this.a.Size = new Size(432, 360);
			this.a.TabIndex = 0;
			this.a.TableStyles.AddRange(new DataGridTableStyle[]
			{
				this.a
			});
			this.a.Resize += this.a;
			this.a.DataGrid = this.a;
			this.a.GridColumnStyles.AddRange(new DataGridColumnStyle[]
			{
				this.a,
				this.b,
				this.c
			});
			this.a.HeaderForeColor = SystemColors.ControlText;
			this.a.MappingName = global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ");
			this.a.RowHeadersVisible = false;
			this.a.Format = global::a.a("");
			this.a.FormatInfo = null;
			this.a.HeaderText = global::a.a("ᒲᒭ");
			this.a.MappingName = global::a.a("ᒲᒭ");
			this.a.ReadOnly = true;
			this.a.Width = 0;
			this.b.Format = global::a.a("");
			this.b.FormatInfo = null;
			this.b.HeaderText = global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒉᒿᓊᓕᓞᓎ");
			this.b.MappingName = global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ");
			this.b.ReadOnly = true;
			this.b.Width = 0;
			this.c.Format = global::a.a("");
			this.c.FormatInfo = null;
			this.c.HeaderText = global::a.a("ᒹᓛᓘᓙᓘᓜᓎᓍᒉᒿᓊᓕᓞᓎ");
			this.c.MappingName = global::a.a("ᒹᓛᓘᓙᓘᓜᓎᓍᒿᓊᓕᓞᓎ");
			this.c.NullText = global::a.a("");
			this.c.Width = 0;
			base.Controls.AddRange(new Control[]
			{
				this.a
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜᒹᓊᓐᓎ");
			base.Size = new Size(432, 360);
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000BDE24 File Offset: 0x000BC024
		private void a(object A_1, EventArgs A_2)
		{
			int num;
			if (this.a == 0)
			{
				num = (int)((double)this.a.Width * 0.2);
			}
			else
			{
				float num2 = (float)this.a.Width / (float)this.a;
				num = (int)((float)this.a.Width * num2);
			}
			this.a.Width = num;
			int num3;
			if (this.a == 0)
			{
				num3 = (int)((double)this.a.Width * 0.4);
			}
			else
			{
				float num4 = (float)this.b.Width / (float)this.a;
				num3 = (int)((double)this.a.Width * 0.4);
			}
			this.b.Width = num3;
			this.c.Width = this.a.Width - num - num3 - SystemInformation.VerticalScrollBarWidth;
			this.a = this.a.Width;
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x000BDF14 File Offset: 0x000BC114
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x000BDF1C File Offset: 0x000BC11C
		object JNSW.SelectedObject
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.c();
			}
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000BDF2B File Offset: 0x000BC12B
		private void c()
		{
		}

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x06001E4F RID: 7759 RVA: 0x000BDF2D File Offset: 0x000BC12D
		// (remove) Token: 0x06001E50 RID: 7760 RVA: 0x000BDF46 File Offset: 0x000BC146
		public event EventHandler DataChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000BDF5F File Offset: 0x000BC15F
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x000BDF78 File Offset: 0x000BC178
		bool JNSW.CommitChanges()
		{
			foreach (object obj in this.a.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (this.a != null)
				{
					CommandsBuiltInText textID = (CommandsBuiltInText)dataRow[global::a.a("ᒲᒭᒿᓊᓕᓞᓎ")];
					object obj2 = dataRow[global::a.a("ᒹᓛᓘᓙᓘᓜᓎᓍᒿᓊᓕᓞᓎ")];
					if (obj2 == null || obj2 == DBNull.Value)
					{
						this.a[textID] = null;
					}
					else
					{
						this.a[textID] = (string)obj2;
					}
				}
				else
				{
					PanelsBuiltInText textID2 = (PanelsBuiltInText)dataRow[global::a.a("ᒲᒭᒿᓊᓕᓞᓎ")];
					object obj3 = dataRow[global::a.a("ᒹᓛᓘᓙᓘᓜᓎᓍᒿᓊᓕᓞᓎ")];
					if (obj3 == null || obj3 == DBNull.Value)
					{
						this.a[textID2] = null;
					}
					else
					{
						this.a[textID2] = (string)obj3;
					}
				}
			}
			return true;
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x000BE094 File Offset: 0x000BC294
		// (set) Token: 0x06001E54 RID: 7764 RVA: 0x000BE097 File Offset: 0x000BC297
		Image JNSW.ItemImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x000BE099 File Offset: 0x000BC299
		void JNSW.SetSite(ISite site)
		{
		}

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x06001E56 RID: 7766 RVA: 0x000BE09B File Offset: 0x000BC29B
		// (remove) Token: 0x06001E57 RID: 7767 RVA: 0x000BE0AE File Offset: 0x000BC2AE
		event EventHandler JNSW.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSDE.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDE.b, value);
			}
		}

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x06001E58 RID: 7768 RVA: 0x000BE0C1 File Offset: 0x000BC2C1
		// (remove) Token: 0x06001E59 RID: 7769 RVA: 0x000BE0D4 File Offset: 0x000BC2D4
		event EventHandler JNSW.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSDE.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDE.c, value);
			}
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000BE0E8 File Offset: 0x000BC2E8
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSDE.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x06001E5B RID: 7771 RVA: 0x000BE116 File Offset: 0x000BC316
		// (remove) Token: 0x06001E5C RID: 7772 RVA: 0x000BE12F File Offset: 0x000BC32F
		public event EventHandler DisableCancel
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x000BE148 File Offset: 0x000BC348
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x000BE15F File Offset: 0x000BC35F
		bool JNSW.Support(ToolbarOptions option)
		{
			return false;
		}

		// Token: 0x04000D16 RID: 3350
		private Container a;

		// Token: 0x04000D17 RID: 3351
		private DataGridTableStyle a;

		// Token: 0x04000D18 RID: 3352
		private DataGridTextBoxColumn a;

		// Token: 0x04000D19 RID: 3353
		private DataGridTextBoxColumn b;

		// Token: 0x04000D1A RID: 3354
		private DataGridTextBoxColumn c;

		// Token: 0x04000D1B RID: 3355
		private Janus.Windows.UI.CommandBars.BuiltInTextList a;

		// Token: 0x04000D1C RID: 3356
		private Janus.Windows.UI.Dock.BuiltInTextList a;

		// Token: 0x04000D1D RID: 3357
		private DataTable a;

		// Token: 0x04000D1E RID: 3358
		private DataGrid a;

		// Token: 0x04000D1F RID: 3359
		private int a;

		// Token: 0x04000D20 RID: 3360
		private object a;

		// Token: 0x04000D21 RID: 3361
		private static object b = new object();

		// Token: 0x04000D22 RID: 3362
		private static object c = new object();

		// Token: 0x04000D23 RID: 3363
		private EventHandler a;

		// Token: 0x04000D24 RID: 3364
		private EventHandler b;
	}
}
