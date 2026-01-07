using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x0200018F RID: 399
	internal class JNSDP : UserControl, JNSI
	{
		// Token: 0x06001B90 RID: 7056 RVA: 0x000A4940 File Offset: 0x000A2B40
		public JNSDP(GridEXBuiltInTextList textList)
		{
			this.b();
			this.a = textList;
			this.a();
			this.a.ColumnButtonClick += this.a;
			this.a.RootTable.Columns[global::a.a("ᒻᓎᓜᓎᓝ")].AllowSize = false;
			this.a.RootTable.Columns[global::a.a("ᒻᓎᓜᓎᓝ")].Width = 45;
			this.a.RootTable.Columns[global::a.a("ᒻᓎᓜᓎᓝ")].TextAlignment = TextAlignment.Center;
			this.a.RootTable.Columns[0].Width = 100;
			this.a.VisualStyleAreas.EditControlsStyle = VisualStyle.Office2003;
			this.a.ThemedAreas = (this.a.ThemedAreas ^ ThemedArea.EditControls);
			this.a.CellToolTip = CellToolTip.TruncatedText;
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x000A4A3F File Offset: 0x000A2C3F
		private void a(object A_1, ColumnActionEventArgs A_2)
		{
			this.a.SetValue(global::a.a("ᒿᓊᓕᓞᓎ"), DBNull.Value);
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000A4A5C File Offset: 0x000A2C5C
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
			int num = Enum.GetNames(typeof(GridEXBuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				GridEXBuiltInText gridEXBuiltInText = (GridEXBuiltInText)i;
				DataRow dataRow = this.a.NewRow();
				dataRow[column] = i;
				dataRow[dataColumn] = gridEXBuiltInText.ToString();
				dataRow[dataColumn2] = this.a.a(gridEXBuiltInText);
				dataRow[column2] = this.a.b(gridEXBuiltInText);
				this.a.Rows.Add(dataRow);
			}
			this.a.DataSource = this.a;
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000A4BDD File Offset: 0x000A2DDD
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x000A4BFC File Offset: 0x000A2DFC
		private void b()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			this.a = new GridEX();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.ColumnAutoResize = true;
			gridEXLayout.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒬᓘᓕᓞᓖᓗᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒬᓘᓕᓞᓖᓗᒙᒉᒲᒭᒦᒋᒲᒭᒋᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒲᒭᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒮᓍᓒᓝᒽᓢᓙᓎᒧᒷᓘᒮᓍᓒᓝᒥᒘᒮᓍᓒᓝᒽᓢᓙᓎᒧᒥᒴᓎᓢᒧᒲᒭᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒙᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒥᓀᓒᓍᓝᓑᒧᒚᒝᒟᒥᒘᓀᓒᓍᓝᓑᒧᒥᒘᒬᓘᓕᓞᓖᓗᒙᒧᒥᒬᓘᓕᓞᓖᓗᒚᒉᒲᒭᒦᒋᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎᒋᒧᒥᒬᓊᓙᓝᓒᓘᓗᒧᒭᓎᓏᓊᓞᓕᓝᒉᒿᓊᓕᓞᓎᒥᒘᒬᓊᓙᓝᓒᓘᓗᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒮᓍᓒᓝᒽᓢᓙᓎᒧᒷᓘᒮᓍᓒᓝᒥᒘᒮᓍᓒᓝᒽᓢᓙᓎᒧᒥᒴᓎᓢᒧᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒚᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒧᒥᓀᓒᓍᓝᓑᒧᒚᒝᒟᒥᒘᓀᓒᓍᓝᓑᒧᒥᒘᒬᓘᓕᓞᓖᓗᒚᒧᒥᒬᓘᓕᓞᓖᓗᒛᒉᒲᒭᒦᒋᒿᓊᓕᓞᓎᒋᒧᒥᒬᓊᓙᓝᓒᓘᓗᒧᒿᓊᓕᓞᓎᒥᒘᒬᓊᓙᓝᓒᓘᓗᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒿᓊᓕᓞᓎᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒴᓎᓢᒧᒿᓊᓕᓞᓎᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒛᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᓀᓒᓍᓝᓑᒧᒟᒡᒥᒘᓀᓒᓍᓝᓑᒧᒥᒘᒬᓘᓕᓞᓖᓗᒛᒧᒥᒬᓘᓕᓞᓖᓗᒜᒉᒲᒭᒦᒋᒻᓎᓜᓎᓝᒋᒧᒥᒫᓘᓞᓗᓍᒧᒯᓊᓕᓜᓎᒥᒘᒫᓘᓞᓗᓍᒧᒥᒫᓞᓝᓝᓘᓗᒽᓎᓡᓝᒧᒻᓎᓜᓎᓝᒥᒘᒫᓞᓝᓝᓘᓗᒽᓎᓡᓝᒧᒥᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎᒧᒫᓞᓝᓝᓘᓗᒬᓎᓕᓕᒥᒘᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎᒧᒥᒮᓍᓒᓝᒽᓢᓙᓎᒧᒷᓘᒮᓍᓒᓝᒥᒘᒮᓍᓒᓝᒽᓢᓙᓎᒧᒥᒴᓎᓢᒧᒻᓎᓜᓎᓝᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒜᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᓀᓒᓍᓝᓑᒧᒟᒡᒥᒘᓀᓒᓍᓝᓑᒧᒥᒘᒬᓘᓕᓞᓖᓗᒜᒧᒥᒘᒬᓘᓕᓞᓖᓗᓜᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.a.DesignTimeLayout = gridEXLayout;
			this.a.Dock = DockStyle.Fill;
			this.a.EditorsControlStyle.ButtonAppearance = ButtonAppearance.Regular;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.GroupByBoxVisible = false;
			this.a.Name = global::a.a("ᓐᓛᓒᓍ");
			this.a.Size = new Size(432, 360);
			this.a.TabIndex = 0;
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

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000A4D49 File Offset: 0x000A2F49
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x000A4D51 File Offset: 0x000A2F51
		object JNSI.SelectedObject
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06001B97 RID: 7063 RVA: 0x000A4D5A File Offset: 0x000A2F5A
		// (remove) Token: 0x06001B98 RID: 7064 RVA: 0x000A4D73 File Offset: 0x000A2F73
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

		// Token: 0x06001B99 RID: 7065 RVA: 0x000A4D8C File Offset: 0x000A2F8C
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x000A4DA4 File Offset: 0x000A2FA4
		bool JNSI.CommitChanges()
		{
			this.a.UpdateData();
			foreach (object obj in this.a.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				GridEXBuiltInText textID = (GridEXBuiltInText)dataRow[global::a.a("ᒲᒭᒿᓊᓕᓞᓎ")];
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
			return true;
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000A4E60 File Offset: 0x000A3060
		void JNSI.SetSite(ISite site)
		{
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x000A4E62 File Offset: 0x000A3062
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x000A4E65 File Offset: 0x000A3065
		Image JNSI.ItemImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06001B9E RID: 7070 RVA: 0x000A4E67 File Offset: 0x000A3067
		// (remove) Token: 0x06001B9F RID: 7071 RVA: 0x000A4E7A File Offset: 0x000A307A
		event EventHandler JNSI.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSDP.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDP.b, value);
			}
		}

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06001BA0 RID: 7072 RVA: 0x000A4E8D File Offset: 0x000A308D
		// (remove) Token: 0x06001BA1 RID: 7073 RVA: 0x000A4EA0 File Offset: 0x000A30A0
		event EventHandler JNSI.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSDP.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDP.c, value);
			}
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x000A4EB3 File Offset: 0x000A30B3
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x000A4ECC File Offset: 0x000A30CC
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000A4EE5 File Offset: 0x000A30E5
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x000A4EFC File Offset: 0x000A30FC
		bool JNSI.Support(ToolbarOptions option)
		{
			return false;
		}

		// Token: 0x04000B8F RID: 2959
		private Container a;

		// Token: 0x04000B90 RID: 2960
		private GridEXBuiltInTextList a;

		// Token: 0x04000B91 RID: 2961
		private DataTable a;

		// Token: 0x04000B92 RID: 2962
		private GridEX a;

		// Token: 0x04000B93 RID: 2963
		private object a;

		// Token: 0x04000B94 RID: 2964
		private static object b = new object();

		// Token: 0x04000B95 RID: 2965
		private static object c = new object();

		// Token: 0x04000B96 RID: 2966
		private EventHandler a;

		// Token: 0x04000B97 RID: 2967
		private EventHandler b;
	}
}
