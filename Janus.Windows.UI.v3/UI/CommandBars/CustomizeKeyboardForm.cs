using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.EditControls;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000176 RID: 374
	public partial class CustomizeKeyboardForm : Form
	{
		// Token: 0x06001E73 RID: 7795 RVA: 0x000BF609 File Offset: 0x000BD809
		public CustomizeKeyboardForm()
		{
			this.a();
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x000BF648 File Offset: 0x000BD848
		private void a()
		{
			this.lblInfo1 = new Label();
			this.lblCategories = new Label();
			this.lblCommands = new Label();
			this.lblInfo2 = new Label();
			this.lblCurrentShortcut = new Label();
			this.lblNewShortcut = new Label();
			this.cboShortcuts = new UIComboBox();
			this.btnAssign = new UIButton();
			this.btnRemove = new UIButton();
			this.btnReset = new UIButton();
			this.btnClose = new UIButton();
			this.lblAssigned = new Label();
			this.lblAssignedTo = new Label();
			this.lbCommands = new ListBox();
			this.lbCategories = new ListBox();
			this.lbCurrentShortcut = new ListBox();
			this.grpDescription = new UIGroupBox();
			this.lblDescription = new Label();
			((ISupportInitialize)this.grpDescription).BeginInit();
			this.grpDescription.SuspendLayout();
			base.SuspendLayout();
			this.lblInfo1.AutoSize = true;
			this.lblInfo1.FlatStyle = FlatStyle.System;
			this.lblInfo1.Location = new Point(4, 8);
			this.lblInfo1.Name = global::a.a("ᓕᓋᓕᒲᓗᓏᓘᒚ");
			this.lblInfo1.Size = new Size(100, 13);
			this.lblInfo1.TabIndex = 0;
			this.lblInfo1.Text = global::a.a("ᒼᓙᓎᓌᓒᓏᓢᒉᓊᒉᓌᓘᓖᓖᓊᓗᓍ");
			this.lblCategories.AutoSize = true;
			this.lblCategories.FlatStyle = FlatStyle.System;
			this.lblCategories.Location = new Point(12, 28);
			this.lblCategories.Name = global::a.a("ᓕᓋᓕᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ");
			this.lblCategories.Size = new Size(60, 13);
			this.lblCategories.TabIndex = 1;
			this.lblCategories.Text = global::a.a("ᒏᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜᒣ");
			this.lblCommands.AutoSize = true;
			this.lblCommands.FlatStyle = FlatStyle.System;
			this.lblCommands.Location = new Point(156, 28);
			this.lblCommands.Name = global::a.a("ᓕᓋᓕᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.lblCommands.Size = new Size(62, 13);
			this.lblCommands.TabIndex = 3;
			this.lblCommands.Text = global::a.a("ᒬᒏᓘᓖᓖᓊᓗᓍᓜᒣ");
			this.lblInfo2.AutoSize = true;
			this.lblInfo2.FlatStyle = FlatStyle.System;
			this.lblInfo2.Location = new Point(4, 156);
			this.lblInfo2.Name = global::a.a("ᓕᓋᓕᒲᓗᓏᓘᒛ");
			this.lblInfo2.Size = new Size(95, 13);
			this.lblInfo2.TabIndex = 0;
			this.lblInfo2.Text = global::a.a("ᒼᓙᓎᓌᓒᓏᓢᒉᓊᒉᓜᓑᓘᓛᓝᓌᓞᓝᒣ");
			this.lblCurrentShortcut.AutoSize = true;
			this.lblCurrentShortcut.FlatStyle = FlatStyle.System;
			this.lblCurrentShortcut.Location = new Point(12, 180);
			this.lblCurrentShortcut.Name = global::a.a("ᓕᓋᓕᒬᓞᓛᓛᓎᓗᓝᒼᓑᓘᓛᓝᓌᓞᓝ");
			this.lblCurrentShortcut.Size = new Size(85, 13);
			this.lblCurrentShortcut.TabIndex = 4;
			this.lblCurrentShortcut.Text = global::a.a("ᒬᒏᓞᓛᓛᓎᓗᓝᒉᓜᓑᓘᓛᓝᓌᓞᓝᒣ");
			this.lblNewShortcut.AutoSize = true;
			this.lblNewShortcut.FlatStyle = FlatStyle.System;
			this.lblNewShortcut.Location = new Point(156, 180);
			this.lblNewShortcut.Name = global::a.a("ᓕᓋᓕᒷᓎᓠᒼᓑᓘᓛᓝᓌᓞᓝ");
			this.lblNewShortcut.Size = new Size(113, 13);
			this.lblNewShortcut.TabIndex = 4;
			this.lblNewShortcut.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓊᒉᒏᓗᓎᓠᒉᓜᓑᓘᓛᓝᓌᓞᓝᒣ");
			this.cboShortcuts.ComboStyle = ComboStyle.DropDownList;
			this.cboShortcuts.Location = new Point(156, 204);
			this.cboShortcuts.Name = global::a.a("ᓌᓋᓘᒼᓑᓘᓛᓝᓌᓞᓝᓜ");
			this.cboShortcuts.Size = new Size(176, 20);
			this.cboShortcuts.TabIndex = 6;
			this.cboShortcuts.SelectedIndexChanged += this.e;
			this.btnAssign.Location = new Point(8, 336);
			this.btnAssign.Name = global::a.a("ᓋᓝᓗᒪᓜᓜᓒᓐᓗ");
			this.btnAssign.Size = new Size(74, 23);
			this.btnAssign.TabIndex = 7;
			this.btnAssign.Text = global::a.a("ᒏᒪᓜᓜᓒᓐᓗ");
			this.btnAssign.Click += this.a;
			this.btnRemove.Location = new Point(88, 336);
			this.btnRemove.Name = global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.btnRemove.Size = new Size(74, 23);
			this.btnRemove.TabIndex = 8;
			this.btnRemove.Text = global::a.a("ᒏᒻᓎᓖᓘᓟᓎ");
			this.btnRemove.Click += this.c;
			this.btnReset.Location = new Point(168, 336);
			this.btnReset.Name = global::a.a("ᓋᓝᓗᒻᓎᓜᓎᓝ");
			this.btnReset.Size = new Size(80, 23);
			this.btnReset.TabIndex = 9;
			this.btnReset.Text = global::a.a("ᒻᓎᒏᓜᓎᓝᒉᒪᓕᓕᒗᒗᒗ");
			this.btnReset.Click += this.b;
			this.btnClose.DialogResult = DialogResult.Cancel;
			this.btnClose.Location = new Point(256, 336);
			this.btnClose.Name = global::a.a("ᓋᓝᓗᒬᓕᓘᓜᓎ");
			this.btnClose.Size = new Size(72, 23);
			this.btnClose.TabIndex = 0;
			this.btnClose.Text = global::a.a("ᒬᓕᓘᓜᓎ");
			this.btnClose.Click += this.d;
			this.lblAssigned.AutoSize = true;
			this.lblAssigned.FlatStyle = FlatStyle.System;
			this.lblAssigned.Location = new Point(12, 236);
			this.lblAssigned.Name = global::a.a("ᓕᓋᓕᒪᓜᓜᓒᓐᓗᓎᓍ");
			this.lblAssigned.Size = new Size(103, 13);
			this.lblAssigned.TabIndex = 0;
			this.lblAssigned.Text = global::a.a("ᒬᓞᓛᓛᓎᓗᓝᓕᓢᒉᓊᓜᓒᓐᓗᓎᓍᒉᓝᓘᒣ");
			this.lblAssigned.Visible = false;
			this.lblAssignedTo.AutoSize = true;
			this.lblAssignedTo.Location = new Point(156, 236);
			this.lblAssignedTo.Name = global::a.a("ᓕᓋᓕᒪᓜᓜᓒᓐᓗᓎᓍᒽᓘ");
			this.lblAssignedTo.Size = new Size(0, 13);
			this.lblAssignedTo.TabIndex = 0;
			this.lbCommands.Location = new Point(156, 48);
			this.lbCommands.Name = global::a.a("ᓕᓋᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.lbCommands.Size = new Size(176, 95);
			this.lbCommands.TabIndex = 4;
			this.lbCommands.SelectedIndexChanged += this.f;
			this.lbCategories.Location = new Point(12, 48);
			this.lbCategories.Name = global::a.a("ᓕᓋᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ");
			this.lbCategories.Size = new Size(132, 95);
			this.lbCategories.TabIndex = 2;
			this.lbCategories.SelectedIndexChanged += this.h;
			this.lbCurrentShortcut.IntegralHeight = false;
			this.lbCurrentShortcut.Location = new Point(12, 204);
			this.lbCurrentShortcut.Name = global::a.a("ᓕᓋᒬᓞᓛᓛᓎᓗᓝᒼᓑᓘᓛᓝᓌᓞᓝ");
			this.lbCurrentShortcut.Size = new Size(132, 21);
			this.lbCurrentShortcut.TabIndex = 5;
			this.lbCurrentShortcut.SelectedIndexChanged += this.g;
			this.grpDescription.Controls.Add(this.lblDescription);
			this.grpDescription.Location = new Point(12, 264);
			this.grpDescription.Name = global::a.a("ᓐᓛᓙᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ");
			this.grpDescription.Size = new Size(320, 60);
			this.grpDescription.TabIndex = 0;
			this.grpDescription.Text = global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ");
			this.lblDescription.FlatStyle = FlatStyle.System;
			this.lblDescription.Location = new Point(8, 16);
			this.lblDescription.Name = global::a.a("ᓕᓋᓕᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ");
			this.lblDescription.Size = new Size(308, 40);
			this.lblDescription.TabIndex = 1;
			base.ClientSize = new Size(337, 368);
			base.Controls.Add(this.grpDescription);
			base.Controls.Add(this.lbCurrentShortcut);
			base.Controls.Add(this.lbCategories);
			base.Controls.Add(this.lbCommands);
			base.Controls.Add(this.btnAssign);
			base.Controls.Add(this.cboShortcuts);
			base.Controls.Add(this.lblCurrentShortcut);
			base.Controls.Add(this.lblInfo1);
			base.Controls.Add(this.lblCategories);
			base.Controls.Add(this.lblCommands);
			base.Controls.Add(this.lblInfo2);
			base.Controls.Add(this.lblNewShortcut);
			base.Controls.Add(this.lblAssigned);
			base.Controls.Add(this.btnRemove);
			base.Controls.Add(this.btnReset);
			base.Controls.Add(this.btnClose);
			base.Controls.Add(this.lblAssignedTo);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎᒴᓎᓢᓋᓘᓊᓛᓍᒯᓘᓛᓖ");
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎᒉᒴᓎᓢᓋᓘᓊᓛᓍ");
			((ISupportInitialize)this.grpDescription).EndInit();
			this.grpDescription.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x000C00F6 File Offset: 0x000BE2F6
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 28 && m.WParam != IntPtr.Zero)
			{
				base.BringToFront();
			}
			base.WndProc(ref m);
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000C0124 File Offset: 0x000BE324
		protected override void OnLoad(EventArgs e)
		{
			if (base.DesignMode)
			{
				return;
			}
			base.OnLoad(e);
			Array values = Enum.GetValues(typeof(Shortcut));
			foreach (object value in values)
			{
				this.cboShortcuts.Items.Add(value);
			}
			UIComboBoxItem uicomboBoxItem = this.cboShortcuts.Items[Shortcut.None];
			if (uicomboBoxItem != null)
			{
				this.cboShortcuts.Items.Remove(uicomboBoxItem);
			}
			this.lbCategories.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.lbCategories.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			string name = global::a.a("ᒪᓕᓕᒉᒬᓘᓖᓖᓊᓗᓍᓜ");
			if (this.AllCommandsText.Length > 0)
			{
				name = this.AllCommandsText;
			}
			ON item = new ON(null, name);
			this.lbCategories.Items.Add(item);
			foreach (object obj in this.e())
			{
				UICommandCategory uicommandCategory = (UICommandCategory)obj;
				item = new ON(uicommandCategory, uicommandCategory.CategoryName);
				this.lbCategories.Items.Add(item);
			}
			this.lbCategories.SelectedIndex = 0;
			if (this.lbCommands.Items.Count > 0)
			{
				this.lbCommands.SelectedIndex = 0;
			}
			this.lbCategories.SelectedIndex = 0;
			this.lbCommands.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.lbCommands.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.btnAssign.Enabled = false;
			this.btnRemove.Enabled = false;
			this.b();
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000C0324 File Offset: 0x000BE524
		private void b()
		{
			foreach (object obj in this.d())
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.ae() != null)
				{
					this.btnReset.Enabled = true;
					return;
				}
			}
			this.btnReset.Enabled = false;
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x000C0398 File Offset: 0x000BE598
		internal UICommand c()
		{
			if (this.lbCommands.SelectedItem != null)
			{
				return (UICommand)((ON)this.lbCommands.SelectedItem).Object;
			}
			return null;
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000C03C4 File Offset: 0x000BE5C4
		private void a(object A_1, EventArgs A_2)
		{
			if (this.cboShortcuts.SelectedItem != null)
			{
				this.lbCurrentShortcut.Items.Clear();
				Shortcut shortcut = (Shortcut)this.cboShortcuts.SelectedValue;
				this.lbCurrentShortcut.Items.Add(shortcut);
				this.lbCurrentShortcut.SelectedIndex = 0;
				if (this.c() != null)
				{
					this.c().a(this.c().Shortcut);
					this.c().Shortcut = (Shortcut)this.lbCurrentShortcut.SelectedItem;
				}
				this.b();
			}
			this.btnAssign.Enabled = false;
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000C0478 File Offset: 0x000BE678
		private void b(object A_1, EventArgs A_2)
		{
			foreach (object obj in this.d())
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.V();
			}
			this.lbCurrentShortcut.Items.Clear();
			if (this.lbCommands.SelectedItem != null)
			{
				UICommand uicommand2 = (UICommand)((ON)this.lbCommands.SelectedItem).Object;
				if (uicommand2.Shortcut != Shortcut.None)
				{
					this.lbCurrentShortcut.Items.Add(JNSBD.a(uicommand2.Shortcut));
				}
			}
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000C052C File Offset: 0x000BE72C
		private void c(object A_1, EventArgs A_2)
		{
			if (this.lbCurrentShortcut.SelectedItem != null)
			{
				if (this.c() != null)
				{
					this.c().a(this.c().Shortcut);
					this.c().Shortcut = Shortcut.None;
				}
				this.lbCommands.SelectedItem = null;
				this.b();
			}
			this.btnRemove.Enabled = false;
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x000C0593 File Offset: 0x000BE793
		private void d(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x000C059C File Offset: 0x000BE79C
		private void e(object A_1, EventArgs A_2)
		{
			UICommand uicommand = null;
			if (this.cboShortcuts.SelectedItem != null)
			{
				this.btnAssign.Enabled = true;
				uicommand = this.CommandManager.a((Shortcut)this.cboShortcuts.SelectedValue);
			}
			else
			{
				this.btnAssign.Enabled = false;
			}
			if (uicommand == null)
			{
				this.lblAssigned.Visible = false;
				this.lblAssignedTo.Visible = false;
				return;
			}
			this.lblAssigned.Visible = true;
			this.lblAssignedTo.Visible = true;
			this.lblAssignedTo.Text = uicommand.p();
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000C0634 File Offset: 0x000BE834
		private void f(object A_1, EventArgs A_2)
		{
			this.lbCurrentShortcut.Items.Clear();
			if (this.lbCommands.SelectedItem != null)
			{
				UICommand uicommand = (UICommand)((ON)this.lbCommands.SelectedItem).Object;
				this.lblDescription.Text = uicommand.Description;
				this.cboShortcuts.SelectedItem = null;
				if (uicommand.Shortcut != Shortcut.None)
				{
					this.lbCurrentShortcut.Items.Add(JNSBD.a(uicommand.Shortcut));
					return;
				}
			}
			else
			{
				this.lblDescription.Text = global::a.a("");
			}
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x000C06D0 File Offset: 0x000BE8D0
		private void g(object A_1, EventArgs A_2)
		{
			if (this.lbCurrentShortcut.SelectedItem != null)
			{
				this.btnRemove.Enabled = true;
				return;
			}
			this.btnRemove.Enabled = false;
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000C06F8 File Offset: 0x000BE8F8
		[Browsable(false)]
		public UICommandManager CommandManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x000C0700 File Offset: 0x000BE900
		internal UICommandCollection d()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a.A() == null)
			{
				this.a = new UICommandCollection(this.a);
				using (IEnumerator enumerator = this.CommandManager.Commands.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommand uicommand = (UICommand)obj;
						if (uicommand.ShowInCustomizeDialog)
						{
							this.a.d(uicommand);
						}
					}
					goto IL_159;
				}
			}
			this.a = new UICommandCollection(this.a);
			foreach (object obj2 in this.CommandManager.Commands)
			{
				UICommand uicommand2 = (UICommand)obj2;
				if (uicommand2.ShowInCustomizeDialog)
				{
					this.a.d(uicommand2);
				}
			}
			foreach (object obj3 in this.CommandManager.A().Commands)
			{
				UICommand uicommand3 = (UICommand)obj3;
				if (uicommand3.ShowInCustomizeDialog && this.CommandManager.Commands.b(uicommand3.Key) == null)
				{
					this.a.d(uicommand3);
				}
			}
			IL_159:
			return this.a;
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x000C0894 File Offset: 0x000BEA94
		// (set) Token: 0x06001E84 RID: 7812 RVA: 0x000C089C File Offset: 0x000BEA9C
		[DefaultValue("")]
		[Description("Represents the text for the All Commands item in the categories list box.")]
		[Localizable(true)]
		public string AllCommandsText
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

		// Token: 0x06001E85 RID: 7813 RVA: 0x000C08A8 File Offset: 0x000BEAA8
		internal UICommandCategoryCollection e()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a.A() == null)
			{
				this.a = this.a.Categories;
			}
			else
			{
				this.a = new UICommandCategoryCollection(this.a);
				foreach (object obj in this.CommandManager.Categories)
				{
					UICommandCategory category = (UICommandCategory)obj;
					this.a.Add(category);
				}
				foreach (object obj2 in this.CommandManager.A().Categories)
				{
					UICommandCategory uicommandCategory = (UICommandCategory)obj2;
					if (!this.CommandManager.Categories.a(uicommandCategory.CategoryName))
					{
						this.a.Add(uicommandCategory);
					}
				}
			}
			return this.a;
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000C09CC File Offset: 0x000BEBCC
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000C09D8 File Offset: 0x000BEBD8
		private void a(UICommandCategory A_1)
		{
			this.lbCommands.Items.Clear();
			if (A_1 == null)
			{
				using (IEnumerator enumerator = this.d().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommand uicommand = (UICommand)obj;
						if (!uicommand.ag())
						{
							string text = uicommand.Text.Replace(global::a.a("ᒏ"), global::a.a(""));
							if (text.Length > 0)
							{
								this.lbCommands.Items.Add(new ON(uicommand, text));
							}
							else
							{
								this.lbCommands.Items.Add(new ON(uicommand, uicommand.Key));
							}
						}
					}
					goto IL_151;
				}
			}
			UICommand[] commandsByCategory = this.d().GetCommandsByCategory(A_1);
			foreach (UICommand uicommand2 in commandsByCategory)
			{
				if (!uicommand2.ag())
				{
					string text2 = uicommand2.Text.Replace(global::a.a("ᒏ"), global::a.a(""));
					if (text2.Length > 0)
					{
						this.lbCommands.Items.Add(new ON(uicommand2, text2));
					}
					else
					{
						this.lbCommands.Items.Add(new ON(uicommand2, uicommand2.Key));
					}
				}
			}
			IL_151:
			this.lbCommands.Invalidate();
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x000C0B54 File Offset: 0x000BED54
		private void h(object A_1, EventArgs A_2)
		{
			if (this.lbCategories.SelectedItem != null)
			{
				ON on = (ON)this.lbCategories.SelectedItem;
				UICommandCategory a_ = null;
				if (on.Object != null)
				{
					a_ = (UICommandCategory)on.Object;
				}
				this.a(a_);
			}
		}

		// Token: 0x04000D43 RID: 3395
		public UIComboBox cboShortcuts;

		// Token: 0x04000D44 RID: 3396
		public UIButton btnAssign;

		// Token: 0x04000D45 RID: 3397
		public UIButton btnRemove;

		// Token: 0x04000D46 RID: 3398
		public UIButton btnReset;

		// Token: 0x04000D47 RID: 3399
		public UIButton btnClose;

		// Token: 0x04000D48 RID: 3400
		public Label lblAssigned;

		// Token: 0x04000D49 RID: 3401
		public Label lblAssignedTo;

		// Token: 0x04000D4A RID: 3402
		public ListBox lbCommands;

		// Token: 0x04000D4B RID: 3403
		public ListBox lbCategories;

		// Token: 0x04000D4C RID: 3404
		public Label lblInfo1;

		// Token: 0x04000D4D RID: 3405
		public Label lblInfo2;

		// Token: 0x04000D4E RID: 3406
		public ListBox lbCurrentShortcut;

		// Token: 0x04000D4F RID: 3407
		public UIGroupBox grpDescription;

		// Token: 0x04000D50 RID: 3408
		public Label lblDescription;

		// Token: 0x04000D51 RID: 3409
		public Label lblCategories;

		// Token: 0x04000D52 RID: 3410
		public Label lblCommands;

		// Token: 0x04000D53 RID: 3411
		public Label lblCurrentShortcut;

		// Token: 0x04000D54 RID: 3412
		public Label lblNewShortcut;

		// Token: 0x04000D55 RID: 3413
		internal UICommandManager a;

		// Token: 0x04000D56 RID: 3414
		private UICommandCollection a;

		// Token: 0x04000D57 RID: 3415
		private string a = global::a.a("");

		// Token: 0x04000D58 RID: 3416
		private UICommandCategoryCollection a;
	}
}
