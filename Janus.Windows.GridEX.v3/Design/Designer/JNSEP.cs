using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x02000190 RID: 400
	[ToolboxItem(false)]
	internal class JNSEP : UserControl, JNSI
	{
		// Token: 0x06001BA7 RID: 7079 RVA: 0x000A4F15 File Offset: 0x000A3115
		internal JNSEP()
		{
			this.a();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000A4F2F File Offset: 0x000A312F
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06001BA9 RID: 7081 RVA: 0x000A4F4E File Offset: 0x000A314E
		// (remove) Token: 0x06001BAA RID: 7082 RVA: 0x000A4F67 File Offset: 0x000A3167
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

		// Token: 0x06001BAB RID: 7083 RVA: 0x000A4F80 File Offset: 0x000A3180
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000A4F98 File Offset: 0x000A3198
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSEP));
			this.a = new ToolBar();
			this.a = new ImageList(this.a);
			this.a = new PropertyGrid();
			base.SuspendLayout();
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.Divider = false;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓋᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(456, 26);
			this.a.TabIndex = 0;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.ButtonClick += this.a;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓊᓐᓎᒵᓒᓜᓝᒚᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Magenta;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Images.SetKeyName(4, global::a.a("ᓜᓎᓕᓏᓛᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᓠᓒᓣᓊᓛᓍ"));
			this.a.Dock = DockStyle.Fill;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(0, 26);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(456, 366);
			this.a.TabIndex = 1;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒸᓋᓓᓎᓌᓝᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Size = new Size(456, 392);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x000A523F File Offset: 0x000A343F
		// (set) Token: 0x06001BAE RID: 7086 RVA: 0x000A5247 File Offset: 0x000A3447
		object JNSI.SelectedObject
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.b();
			}
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x000A5256 File Offset: 0x000A3456
		void JNSI.SetSite(ISite site)
		{
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x000A5258 File Offset: 0x000A3458
		private void b()
		{
			this.a.SelectedObject = this.a;
			this.a.Visible = false;
			this.a.Buttons.Clear();
			if (this.a is GridEXDropDown)
			{
				ToolBarButton[] array = new ToolBarButton[]
				{
					new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒼᓝᓛᓞᓌᓝᓞᓛᓎ"))
				};
				array[0].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒭᓛᓘᓙᒭᓘᓠᓗᒼᓝᓛᓞᓌᓝᓞᓛᓎ");
				array[0].ImageIndex = 1;
				this.a.Buttons.AddRange(array);
				this.a.Visible = true;
				return;
			}
			if (this.a is GridEXSelfReferencingSettings)
			{
				ToolBarButton[] array = new ToolBarButton[]
				{
					new ToolBarButton(global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒉᓀᓒᓣᓊᓛᓍᒗᒗᒗ"))
				};
				array[0].Tag = global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐ");
				array[0].ImageKey = global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᓀᓒᓣᓊᓛᓍ");
				this.a.Buttons.AddRange(array);
				this.a.Visible = true;
				return;
			}
			if (this.a is GridEX)
			{
				ToolBarButton[] array = new ToolBarButton[4];
				array[0] = new ToolBarButton(global::a.a("ᒬᓛᓎᓊᓝᓎᒉᒻᓘᓘᓝᒉᒽᓊᓋᓕᓎ"));
				array[0].Tag = global::a.a("ᒷᓎᓠᒻᓘᓘᓝᒽᓊᓋᓕᓎ");
				array[0].ImageIndex = 0;
				if (((GridEX)this.a).RootTable != null)
				{
					array[0].Enabled = false;
				}
				array[1] = new ToolBarButton(global::a.a("ᒻᓎᓜᓎᓝᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ"));
				array[1].Tag = global::a.a("ᒻᓎᓜᓎᓝᒰᓛᓒᓍᒮᓁᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
				array[1].ImageIndex = 2;
				array[2] = new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒼᓝᓛᓞᓌᓝᓞᓛᓎ"));
				array[2].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒯᓕᓊᓝᒼᓝᓛᓞᓌᓝᓞᓛᓎ");
				array[2].ImageIndex = 1;
				array[3] = new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒉᒼᓝᓛᓞᓌᓝᓞᓛᓎ"));
				array[3].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒼᓝᓛᓞᓌᓝᓞᓛᓎ");
				array[3].ImageIndex = 1;
				if (((GridEX)this.a).DataSource == null)
				{
					array[2].Enabled = false;
					array[3].Enabled = false;
				}
				this.a.Buttons.AddRange(array);
				this.a.Visible = true;
				return;
			}
			if (this.a is GridEXTable)
			{
				ToolBarButton[] array;
				if (((GridEXTable)this.a).a())
				{
					array = new ToolBarButton[]
					{
						null,
						null,
						new ToolBarButton(global::a.a("ᒻᓎᓖᓘᓟᓎᒉᒻᓘᓘᓝᒉᒽᓊᓋᓕᓎ"))
					};
					array[2].Tag = global::a.a("ᒻᓎᓖᓘᓟᓎᒻᓘᓘᓝᒽᓊᓋᓕᓎ");
					array[2].ImageIndex = 3;
				}
				else
				{
					array = new ToolBarButton[2];
				}
				array[0] = new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒬᓘᓕᓞᓖᓗᓜ"));
				array[0].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒽᓊᓋᓕᓎᒼᓝᓛᓞᓌᓝᓞᓛᓎ");
				array[0].ImageIndex = 1;
				array[1] = new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒬᓑᓒᓕᓍᒉᒽᓊᓋᓕᓎᓜ"));
				array[1].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓜ");
				array[1].ImageIndex = 1;
				if (((GridEXTable)this.a).GridEX.DataSource == null)
				{
					array[0].Enabled = false;
					array[1].Enabled = false;
				}
				this.a.Buttons.AddRange(array);
				this.a.Visible = true;
			}
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x000A5582 File Offset: 0x000A3782
		bool JNSI.CommitChanges()
		{
			return true;
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x000A5585 File Offset: 0x000A3785
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x000A5588 File Offset: 0x000A3788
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

		// Token: 0x06001BB4 RID: 7092 RVA: 0x000A558A File Offset: 0x000A378A
		bool JNSI.Support(ToolbarOptions option)
		{
			return (this.a & option) != ToolbarOptions.None;
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x000A559C File Offset: 0x000A379C
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string key;
			switch (key = (string)A_2.Button.Tag)
			{

				((GridEX)this.a).RootTable = new GridEXTable();
				this.OnDataChanged(EventArgs.Empty);
				this.c();
				return;

				if (MessageBox.Show(global::a.a("ᒪᓛᓎᒉᓢᓘᓞᒉᓜᓞᓛᓎᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓕᓘᓘᓜᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓌᓑᓊᓗᓐᓎᓜᒉᓒᓗᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒨ"), global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					((GridEX)this.a).Reset();
					this.OnDataChanged(EventArgs.Empty);
					this.c();
					return;
				}
				break;

				this.a((GridEX)this.a, false);
				this.OnDataChanged(EventArgs.Empty);
				return;

				this.a((GridEX)this.a, true);
				this.OnDataChanged(EventArgs.Empty);
				return;

				this.a((GridEXTable)this.a);
				this.OnDataChanged(EventArgs.Empty);
				return;

				this.b((GridEXTable)this.a);
				this.OnDataChanged(EventArgs.Empty);
				return;

				((GridEXTable)this.a).GridEX.RootTable = null;
				this.OnDataChanged(EventArgs.Empty);
				this.c();
				return;

				this.a((GridEXDropDown)this.a);
				this.OnDataChanged(EventArgs.Empty);
				return;
			{
				JNSBN jnsbn = new JNSBN();
				if (jnsbn.a((GridEXSelfReferencingSettings)this.a) == DialogResult.OK)
				{
					this.a.SelectedObject = null;
					this.a.SelectedObject = this.a;
					this.OnDataChanged(EventArgs.Empty);
				}
				break;
			}

				return;
			}
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x000A5820 File Offset: 0x000A3A20
		private void a(GridEXDropDown A_1)
		{
			if (A_1.Columns.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			DataSourceDialog dataSourceDialog = new DataSourceDialog();
			dataSourceDialog.Owner = base.ParentForm;
			if (A_1.DropDownCollection != null)
			{
				dataSourceDialog.a(A_1.DropDownCollection.GridEX, A_1.DataSource, A_1.DataMember);
			}
			if (A_1.DropDownCollection == null || dataSourceDialog.DialogResult == DialogResult.OK)
			{
				if (A_1.DropDownCollection != null)
				{
					A_1.SetDataBinding(dataSourceDialog.b(), dataSourceDialog.c());
				}
				if (A_1.a != null)
				{
					A_1.a.RetrieveStructure();
				}
				else
				{
					A_1.RetrieveStructure(false);
				}
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x000A58EC File Offset: 0x000A3AEC
		private void a(GridEXTable A_1)
		{
			if (A_1.Columns.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			A_1.l();
			this.c();
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000A5938 File Offset: 0x000A3B38
		private void b(GridEXTable A_1)
		{
			if (A_1.ChildTables.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓌᓑᓒᓕᓍᒉᓝᓊᓋᓕᓎᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			A_1.m();
			this.c();
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000A5984 File Offset: 0x000A3B84
		private void a(GridEX A_1, bool A_2)
		{
			if (A_1.RootTable != null && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᒽᓊᓋᓕᓎᒖᒬᓘᓕᓞᓖᓗᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			A_1.RetrieveStructure(A_2);
			A_1.Hierarchical = A_2;
			this.c();
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x000A59D2 File Offset: 0x000A3BD2
		private void c()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06001BBB RID: 7099 RVA: 0x000A59DF File Offset: 0x000A3BDF
		// (remove) Token: 0x06001BBC RID: 7100 RVA: 0x000A59F2 File Offset: 0x000A3BF2
		event EventHandler JNSI.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSEP.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSEP.b, value);
			}
		}

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06001BBD RID: 7101 RVA: 0x000A5A05 File Offset: 0x000A3C05
		// (remove) Token: 0x06001BBE RID: 7102 RVA: 0x000A5A18 File Offset: 0x000A3C18
		event EventHandler JNSI.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSEP.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSEP.c, value);
			}
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x000A5A2C File Offset: 0x000A3C2C
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSEP.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000A5A5C File Offset: 0x000A3C5C
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			if (this.a is GridEX && !(this.a is GridEXDropDown))
			{
				if (((GridEX)this.a).DataSource == null)
				{
					this.a.Buttons[2].Enabled = false;
					this.a.Buttons[3].Enabled = false;
				}
				else
				{
					this.a.Buttons[2].Enabled = true;
					this.a.Buttons[3].Enabled = true;
				}
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x04000B98 RID: 2968
		private IContainer a;

		// Token: 0x04000B99 RID: 2969
		private EventHandler a;

		// Token: 0x04000B9A RID: 2970
		private ToolBar a;

		// Token: 0x04000B9B RID: 2971
		private PropertyGrid a;

		// Token: 0x04000B9C RID: 2972
		private ImageList a;

		// Token: 0x04000B9D RID: 2973
		private object a;

		// Token: 0x04000B9E RID: 2974
		private ToolbarOptions a;

		// Token: 0x04000B9F RID: 2975
		private static object b = new object();

		// Token: 0x04000BA0 RID: 2976
		private static object c = new object();
	}
}
