using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000093 RID: 147
	internal class JNSBQ : UserControl, JNSZ
	{
		// Token: 0x06000CDF RID: 3295 RVA: 0x000543FF File Offset: 0x000525FF
		public JNSBQ(BuiltInTextList textList)
		{
			this.b();
			this.a = textList;
			this.a();
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0005441C File Offset: 0x0005261C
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
			int num = Enum.GetNames(typeof(RibbonBuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				RibbonBuiltInText ribbonBuiltInText = (RibbonBuiltInText)i;
				DataRow dataRow = this.a.NewRow();
				dataRow[column] = i;
				dataRow[dataColumn] = ribbonBuiltInText.ToString();
				dataRow[dataColumn2] = this.a.a(ribbonBuiltInText);
				dataRow[column2] = this.a.b(ribbonBuiltInText);
				this.a.Rows.Add(dataRow);
			}
			this.a.DefaultView.AllowNew = false;
			this.a.DefaultView.Sort = global::a.a("ᒲᒭ");
			this.a.DataSource = this.a;
			this.a.Columns[global::a.a("ᒲᒭᒿᓊᓕᓞᓎ")].Visible = false;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000545E8 File Offset: 0x000527E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00054608 File Offset: 0x00052808
		private void b()
		{
			this.a = new Container();
			this.a = new DataGridView();
			this.a = new ImageList(this.a);
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.BorderStyle = BorderStyle.None;
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓍᓊᓝᓊᒰᓛᓒᓍᒚ");
			this.a.RowHeadersVisible = false;
			this.a.Size = new Size(432, 360);
			this.a.TabIndex = 0;
			this.a.Resize += this.a;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.TransparentColor = Color.Transparent;
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜᒹᓊᓐᓎ");
			base.Size = new Size(432, 360);
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0005476C File Offset: 0x0005296C
		private void a(object A_1, EventArgs A_2)
		{
			DataGridViewColumn dataGridViewColumn = this.a.Columns[global::a.a("ᒲᒭ")];
			DataGridViewColumn dataGridViewColumn2 = this.a.Columns[global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ")];
			DataGridViewColumn dataGridViewColumn3 = this.a.Columns[global::a.a("ᒹᓛᓘᓙᓘᓜᓎᓍᒿᓊᓕᓞᓎ")];
			int num;
			if (this.a == 0)
			{
				num = (int)((double)this.a.Width * 0.2);
			}
			else
			{
				float num2 = (float)dataGridViewColumn.Width / (float)this.a;
				num = (int)((float)this.a.Width * num2);
			}
			dataGridViewColumn.Width = num;
			int num3;
			if (this.a == 0)
			{
				num3 = (int)((double)this.a.Width * 0.4);
			}
			else
			{
				float num4 = (float)dataGridViewColumn2.Width / (float)this.a;
				num3 = (int)((double)this.a.Width * 0.4);
			}
			dataGridViewColumn2.Width = num3;
			dataGridViewColumn3.Width = this.a.Width - num - num3 - SystemInformation.VerticalScrollBarWidth;
			this.a = this.a.Width;
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0005489B File Offset: 0x00052A9B
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x000548A3 File Offset: 0x00052AA3
		object JNSZ.SelectedObject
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

		// Token: 0x06000CE6 RID: 3302 RVA: 0x000548B2 File Offset: 0x00052AB2
		private void c()
		{
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06000CE7 RID: 3303 RVA: 0x000548B4 File Offset: 0x00052AB4
		// (remove) Token: 0x06000CE8 RID: 3304 RVA: 0x000548CD File Offset: 0x00052ACD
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

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000548E6 File Offset: 0x00052AE6
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00054900 File Offset: 0x00052B00
		bool JNSZ.CommitChanges()
		{
			foreach (object obj in this.a.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				RibbonBuiltInText textID = (RibbonBuiltInText)dataRow[global::a.a("ᒲᒭᒿᓊᓕᓞᓎ")];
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
			return true;
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x000549B0 File Offset: 0x00052BB0
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x000549B3 File Offset: 0x00052BB3
		Image JNSZ.ItemImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000549B5 File Offset: 0x00052BB5
		void JNSZ.SetSite(ISite site)
		{
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06000CEE RID: 3310 RVA: 0x000549B7 File Offset: 0x00052BB7
		// (remove) Token: 0x06000CEF RID: 3311 RVA: 0x000549CA File Offset: 0x00052BCA
		event EventHandler JNSZ.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSBQ.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSBQ.b, value);
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06000CF0 RID: 3312 RVA: 0x000549DD File Offset: 0x00052BDD
		// (remove) Token: 0x06000CF1 RID: 3313 RVA: 0x000549F0 File Offset: 0x00052BF0
		event EventHandler JNSZ.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSBQ.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSBQ.c, value);
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00054A04 File Offset: 0x00052C04
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSBQ.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06000CF3 RID: 3315 RVA: 0x00054A32 File Offset: 0x00052C32
		// (remove) Token: 0x06000CF4 RID: 3316 RVA: 0x00054A4B File Offset: 0x00052C4B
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

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00054A64 File Offset: 0x00052C64
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00054A7B File Offset: 0x00052C7B
		bool JNSZ.Support(ToolbarOptions option)
		{
			return false;
		}

		// Token: 0x04000694 RID: 1684
		private IContainer a;

		// Token: 0x04000695 RID: 1685
		private BuiltInTextList a;

		// Token: 0x04000696 RID: 1686
		private ImageList a;

		// Token: 0x04000697 RID: 1687
		private DataTable a;

		// Token: 0x04000698 RID: 1688
		private DataGridView a;

		// Token: 0x04000699 RID: 1689
		private int a;

		// Token: 0x0400069A RID: 1690
		private object a;

		// Token: 0x0400069B RID: 1691
		private static object b = new object();

		// Token: 0x0400069C RID: 1692
		private static object c = new object();

		// Token: 0x0400069D RID: 1693
		private EventHandler a;

		// Token: 0x0400069E RID: 1694
		private EventHandler b;
	}
}
