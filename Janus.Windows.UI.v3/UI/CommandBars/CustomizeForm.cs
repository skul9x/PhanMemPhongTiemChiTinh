using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AE RID: 174
	[SuppressUnmanagedCodeSecurity]
	public partial class CustomizeForm : Form
	{
		// Token: 0x06001378 RID: 4984 RVA: 0x000780EC File Offset: 0x000762EC
		public CustomizeForm()
		{
			this.a();
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x000781A8 File Offset: 0x000763A8
		private void a()
		{
			this.janusTab = new UITab();
			this.jtpToolbars = new UITabPage();
			this.lvwToolbars = new ListView();
			this.columnHeader1 = new ColumnHeader();
			this.btnReset = new UIButton();
			this.btnNew = new UIButton();
			this.btnRename = new UIButton();
			this.btnDelete = new UIButton();
			this.lblToolbars = new Label();
			this.jtpCommands = new UITabPage();
			this.btnModifySelection = new UIButton();
			this.lbCategories = new ListBox();
			this.lblCategories = new Label();
			this.lblInfo1 = new Label();
			this.lblCommands = new Label();
			this.lbCommands = new ListBox();
			this.lblSelected = new Label();
			this.btnDescription = new UIButton();
			this.jtpOptions = new UITabPage();
			this.chkAlwaysShow = new UICheckBox();
			this.lblAnimation = new Label();
			this.jcboAnimation = new UIComboBox();
			this.lblOther = new Label();
			this.btnResetUsageData = new UIButton();
			this.lblPersonalize = new Label();
			this.chkShowAfterDelay = new UICheckBox();
			this.chkLargeIcons = new UICheckBox();
			this.chkFontName = new UICheckBox();
			this.chkScreenTips = new UICheckBox();
			this.chkShortcutTips = new UICheckBox();
			this.btnClose = new UIButton();
			this.btnKeyboard = new UIButton();
			((ISupportInitialize)this.janusTab).BeginInit();
			this.janusTab.SuspendLayout();
			this.jtpToolbars.SuspendLayout();
			this.jtpCommands.SuspendLayout();
			this.jtpOptions.SuspendLayout();
			base.SuspendLayout();
			this.janusTab.BackColor = Color.Transparent;
			this.janusTab.Location = new Point(8, 12);
			this.janusTab.Name = global::a.a("ᓓᓊᓗᓞᓜᒽᓊᓋ");
			this.janusTab.Size = new Size(364, 284);
			this.janusTab.TabIndex = 0;
			this.janusTab.TabPages.AddRange(new UITabPage[]
			{
				this.jtpToolbars,
				this.jtpCommands,
				this.jtpOptions
			});
			this.jtpToolbars.Controls.Add(this.lvwToolbars);
			this.jtpToolbars.Controls.Add(this.btnReset);
			this.jtpToolbars.Controls.Add(this.btnNew);
			this.jtpToolbars.Controls.Add(this.btnRename);
			this.jtpToolbars.Controls.Add(this.btnDelete);
			this.jtpToolbars.Controls.Add(this.lblToolbars);
			this.jtpToolbars.Location = new Point(1, 21);
			this.jtpToolbars.Name = global::a.a("ᓓᓝᓙᒽᓘᓘᓕᓋᓊᓛᓜ");
			this.jtpToolbars.Size = new Size(360, 260);
			this.jtpToolbars.TabStop = true;
			this.jtpToolbars.Text = global::a.a("ᒽᓘᓘᓕᓋᓊᓛᓜ");
			this.lvwToolbars.CheckBoxes = true;
			this.lvwToolbars.Columns.AddRange(new ColumnHeader[]
			{
				this.columnHeader1
			});
			this.lvwToolbars.FullRowSelect = true;
			this.lvwToolbars.HeaderStyle = ColumnHeaderStyle.None;
			this.lvwToolbars.HideSelection = false;
			this.lvwToolbars.LabelWrap = false;
			this.lvwToolbars.Location = new Point(8, 28);
			this.lvwToolbars.MultiSelect = false;
			this.lvwToolbars.Name = global::a.a("ᓕᓟᓠᒽᓘᓘᓕᓋᓊᓛᓜ");
			this.lvwToolbars.Size = new Size(264, 228);
			this.lvwToolbars.TabIndex = 11;
			this.lvwToolbars.UseCompatibleStateImageBehavior = false;
			this.lvwToolbars.View = View.Details;
			this.lvwToolbars.SelectedIndexChanged += this.q;
			this.lvwToolbars.ItemCheck += this.a;
			this.columnHeader1.Width = 260;
			this.btnReset.Location = new Point(280, 118);
			this.btnReset.Name = global::a.a("ᓋᓝᓗᒻᓎᓜᓎᓝ");
			this.btnReset.Size = new Size(73, 23);
			this.btnReset.TabIndex = 9;
			this.btnReset.Text = global::a.a("ᒏᒻᓎᓜᓎᓝᒗᒗᒗ");
			this.btnReset.Click += this.f;
			this.btnNew.Location = new Point(280, 28);
			this.btnNew.Name = global::a.a("ᓋᓝᓗᒷᓎᓠ");
			this.btnNew.Size = new Size(73, 23);
			this.btnNew.TabIndex = 6;
			this.btnNew.Text = global::a.a("ᒏᒷᓎᓠᒗᒗᒗ");
			this.btnNew.Click += this.d;
			this.btnRename.Enabled = false;
			this.btnRename.Location = new Point(280, 58);
			this.btnRename.Name = global::a.a("ᓋᓝᓗᒻᓎᓗᓊᓖᓎ");
			this.btnRename.Size = new Size(73, 23);
			this.btnRename.TabIndex = 7;
			this.btnRename.Text = global::a.a("ᒻᒏᓎᓗᓊᓖᓎᒗᒗᒗ");
			this.btnRename.Click += this.e;
			this.btnDelete.Enabled = false;
			this.btnDelete.Location = new Point(280, 88);
			this.btnDelete.Name = global::a.a("ᓋᓝᓗᒭᓎᓕᓎᓝᓎ");
			this.btnDelete.Size = new Size(73, 23);
			this.btnDelete.TabIndex = 8;
			this.btnDelete.Text = global::a.a("ᒏᒭᓎᓕᓎᓝᓎ");
			this.btnDelete.Click += this.g;
			this.lblToolbars.AutoSize = true;
			this.lblToolbars.BackColor = Color.Transparent;
			this.lblToolbars.Location = new Point(8, 8);
			this.lblToolbars.Name = global::a.a("ᓕᓋᓕᒽᓘᓘᓕᓋᓊᓛᓜ");
			this.lblToolbars.Size = new Size(52, 13);
			this.lblToolbars.TabIndex = 10;
			this.lblToolbars.Text = global::a.a("ᒽᓘᓘᓕᓋᒏᓊᓛᓜᒣ");
			this.jtpCommands.Controls.Add(this.btnModifySelection);
			this.jtpCommands.Controls.Add(this.lbCategories);
			this.jtpCommands.Controls.Add(this.lblCategories);
			this.jtpCommands.Controls.Add(this.lblInfo1);
			this.jtpCommands.Controls.Add(this.lblCommands);
			this.jtpCommands.Controls.Add(this.lbCommands);
			this.jtpCommands.Controls.Add(this.lblSelected);
			this.jtpCommands.Controls.Add(this.btnDescription);
			this.jtpCommands.Location = new Point(1, 21);
			this.jtpCommands.Name = global::a.a("ᓓᓝᓙᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.jtpCommands.Size = new Size(360, 260);
			this.jtpCommands.TabStop = true;
			this.jtpCommands.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.btnModifySelection.Location = new Point(114, 233);
			this.btnModifySelection.Name = global::a.a("ᓋᓝᓗᒶᓘᓍᓒᓏᓢᒼᓎᓕᓎᓌᓝᓒᓘᓗ");
			this.btnModifySelection.Size = new Size(100, 24);
			this.btnModifySelection.TabIndex = 3;
			this.btnModifySelection.Text = global::a.a("ᒏᒶᓘᓍᓒᓏᓢᒉᒼᓎᓕᓎᓌᓝᓒᓘᓗ");
			this.btnModifySelection.Click += this.t;
			this.lbCategories.Location = new Point(8, 52);
			this.lbCategories.Name = global::a.a("ᓕᓋᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ");
			this.lbCategories.Size = new Size(120, 160);
			this.lbCategories.TabIndex = 1;
			this.lbCategories.SelectedIndexChanged += this.r;
			this.lblCategories.BackColor = Color.Transparent;
			this.lblCategories.Location = new Point(8, 36);
			this.lblCategories.Name = global::a.a("ᓕᓋᓕᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ");
			this.lblCategories.Size = new Size(63, 13);
			this.lblCategories.TabIndex = 0;
			this.lblCategories.Text = global::a.a("ᒬᓊᓝᓎᒏᓐᓘᓛᓒᓎᓜᒣ");
			this.lblInfo1.BackColor = Color.Transparent;
			this.lblInfo1.Location = new Point(8, 4);
			this.lblInfo1.Name = global::a.a("ᓕᓋᓕᒲᓗᓏᓘᒚ");
			this.lblInfo1.Size = new Size(344, 32);
			this.lblInfo1.TabIndex = 0;
			this.lblInfo1.Text = global::a.a("ᒽᓘᒉᓊᓍᓍᒉᓊᒉᓌᓘᓖᓖᓊᓗᓍᒉᓝᓘᒉᓊᒉᓝᓘᓘᓕᓋᓊᓛᒣᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓌᓊᓝᓎᓐᓘᓛᓢᒉᓊᓗᓍᒉᓍᓛᓊᓐᒉᓝᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᓘᓞᓝᒉᓘᓏᒉᓝᓑᓒᓜᒉᓍᓒᓊᓕᓘᓐᒉᓋᓘᓡᒉᓝᓘᒉᓊᒉᓝᓘᓘᓕᓋᓊᓛ");
			this.lblCommands.BackColor = Color.Transparent;
			this.lblCommands.Location = new Point(144, 36);
			this.lblCommands.Name = global::a.a("ᓕᓋᓕᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.lblCommands.Size = new Size(70, 13);
			this.lblCommands.TabIndex = 2;
			this.lblCommands.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᒏᓍᓜᒣ");
			this.lbCommands.DrawMode = DrawMode.OwnerDrawVariable;
			this.lbCommands.Location = new Point(144, 52);
			this.lbCommands.Name = global::a.a("ᓕᓋᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.lbCommands.Size = new Size(208, 160);
			this.lbCommands.TabIndex = 1;
			this.lbCommands.DrawItem += this.a;
			this.lbCommands.MeasureItem += this.a;
			this.lbCommands.MouseDown += this.a;
			this.lblSelected.AutoSize = true;
			this.lblSelected.BackColor = Color.Transparent;
			this.lblSelected.Location = new Point(8, 215);
			this.lblSelected.Name = global::a.a("ᓕᓋᓕᒼᓎᓕᓎᓌᓝᓎᓍ");
			this.lblSelected.Size = new Size(100, 13);
			this.lblSelected.TabIndex = 0;
			this.lblSelected.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒉᓌᓘᓖᓖᓊᓗᓍᒣ");
			this.btnDescription.Location = new Point(8, 233);
			this.btnDescription.Name = global::a.a("ᓋᓝᓗᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ");
			this.btnDescription.Size = new Size(100, 24);
			this.btnDescription.TabIndex = 3;
			this.btnDescription.Text = global::a.a("ᒭᓎᓜᓌᓛᓒᒏᓙᓝᓒᓘᓗ");
			this.btnDescription.Click += this.s;
			this.jtpOptions.Controls.Add(this.chkAlwaysShow);
			this.jtpOptions.Controls.Add(this.lblAnimation);
			this.jtpOptions.Controls.Add(this.jcboAnimation);
			this.jtpOptions.Controls.Add(this.lblOther);
			this.jtpOptions.Controls.Add(this.btnResetUsageData);
			this.jtpOptions.Controls.Add(this.lblPersonalize);
			this.jtpOptions.Controls.Add(this.chkShowAfterDelay);
			this.jtpOptions.Controls.Add(this.chkLargeIcons);
			this.jtpOptions.Controls.Add(this.chkFontName);
			this.jtpOptions.Controls.Add(this.chkScreenTips);
			this.jtpOptions.Controls.Add(this.chkShortcutTips);
			this.jtpOptions.Location = new Point(1, 21);
			this.jtpOptions.Name = global::a.a("ᓓᓝᓙᒸᓙᓝᓒᓘᓗᓜ");
			this.jtpOptions.Size = new Size(364, 284);
			this.jtpOptions.TabStop = true;
			this.jtpOptions.Text = global::a.a("ᒸᓙᓝᓒᓘᓗᓜ");
			this.chkAlwaysShow.BackColor = Color.Transparent;
			this.chkAlwaysShow.Location = new Point(20, 34);
			this.chkAlwaysShow.Name = global::a.a("ᓌᓑᓔᒪᓕᓠᓊᓢᓜᒼᓑᓘᓠ");
			this.chkAlwaysShow.Size = new Size(140, 16);
			this.chkAlwaysShow.TabIndex = 12;
			this.chkAlwaysShow.Text = global::a.a("ᒪᓕᓠᓊᓢᓜᒉᓜᓑᓘᓠᒉᓏᓞᓕᓕᒉᓖᓎᒏᓗᓞᓜ");
			this.chkAlwaysShow.CheckedChanged += this.j;
			this.lblAnimation.AutoSize = true;
			this.lblAnimation.BackColor = Color.Transparent;
			this.lblAnimation.Location = new Point(8, 219);
			this.lblAnimation.Name = global::a.a("ᓕᓋᓕᒪᓗᓒᓖᓊᓝᓒᓘᓗ");
			this.lblAnimation.Size = new Size(91, 13);
			this.lblAnimation.TabIndex = 6;
			this.lblAnimation.Text = global::a.a("ᒏᒶᓎᓗᓞᒉᓊᓗᓒᓖᓊᓝᓒᓘᓗᓜᒣ");
			this.jcboAnimation.ComboStyle = ComboStyle.DropDownList;
			this.jcboAnimation.DropListFont = new Font(global::a.a("ᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒼᓊᓗᓜᒉᒼᓎᓛᓒᓏ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.jcboAnimation.Location = new Point(108, 216);
			this.jcboAnimation.Name = global::a.a("ᓓᓌᓋᓘᒪᓗᓒᓖᓊᓝᓒᓘᓗ");
			this.jcboAnimation.Size = new Size(148, 21);
			this.jcboAnimation.TabIndex = 5;
			this.jcboAnimation.SelectedValueChanged += this.p;
			this.lblOther.AutoSize = true;
			this.lblOther.BackColor = Color.Transparent;
			this.lblOther.Location = new Point(4, 108);
			this.lblOther.Name = global::a.a("ᓕᓋᓕᒸᓝᓑᓎᓛ");
			this.lblOther.Size = new Size(35, 13);
			this.lblOther.TabIndex = 4;
			this.lblOther.Text = global::a.a("ᒸᓝᓑᓎᓛ");
			this.btnResetUsageData.Location = new Point(20, 74);
			this.btnResetUsageData.Name = global::a.a("ᓋᓝᓗᒻᓎᓜᓎᓝᒾᓜᓊᓐᓎᒭᓊᓝᓊ");
			this.btnResetUsageData.Size = new Size(216, 24);
			this.btnResetUsageData.TabIndex = 5;
			this.btnResetUsageData.Text = global::a.a("ᒏᒻᓎᓜᓎᓝᒉᓖᓎᓗᓞᒉᓊᓗᓍᒉᓝᓘᓘᓕᓋᓊᓛᒉᓞᓜᓊᓐᓎᒉᓍᓊᓝᓊ");
			this.btnResetUsageData.Click += this.h;
			this.lblPersonalize.AutoSize = true;
			this.lblPersonalize.BackColor = Color.Transparent;
			this.lblPersonalize.Location = new Point(4, 12);
			this.lblPersonalize.Name = global::a.a("ᓕᓋᓕᒹᓎᓛᓜᓘᓗᓊᓕᓒᓣᓎ");
			this.lblPersonalize.Size = new Size(166, 13);
			this.lblPersonalize.TabIndex = 0;
			this.lblPersonalize.Text = global::a.a("ᒹᓎᓛᓜᓘᓗᓊᓕᓒᓣᓎᓍᒉᒶᓎᓗᓞᓜᒉᓊᓗᓍᒉᒽᓘᓘᓕᓋᓊᓛᓜ");
			this.chkShowAfterDelay.BackColor = Color.Transparent;
			this.chkShowAfterDelay.Location = new Point(36, 54);
			this.chkShowAfterDelay.Name = global::a.a("ᓌᓑᓔᒼᓑᓘᓠᒪᓏᓝᓎᓛᒭᓎᓕᓊᓢ");
			this.chkShowAfterDelay.Size = new Size(200, 16);
			this.chkShowAfterDelay.TabIndex = 12;
			this.chkShowAfterDelay.Text = global::a.a("ᒼᓑᓘᓠᒉᓏᒏᓞᓕᓕᒉᓖᓎᓗᓞᓜᒉᓊᓏᓝᓎᓛᒉᓊᒉᓜᓑᓘᓛᓝᒉᓍᓎᓕᓊᓢ");
			this.chkShowAfterDelay.CheckedChanged += this.k;
			this.chkLargeIcons.BackColor = Color.Transparent;
			this.chkLargeIcons.Location = new Point(20, 132);
			this.chkLargeIcons.Name = global::a.a("ᓌᓑᓔᒵᓊᓛᓐᓎᒲᓌᓘᓗᓜ");
			this.chkLargeIcons.Size = new Size(84, 16);
			this.chkLargeIcons.TabIndex = 12;
			this.chkLargeIcons.Text = global::a.a("ᒏᒵᓊᓛᓐᓎᒉᓒᓌᓘᓗᓜ");
			this.chkLargeIcons.CheckedChanged += this.l;
			this.chkFontName.BackColor = Color.Transparent;
			this.chkFontName.Location = new Point(20, 153);
			this.chkFontName.Name = global::a.a("ᓌᓑᓔᒯᓘᓗᓝᒷᓊᓖᓎ");
			this.chkFontName.Size = new Size(160, 16);
			this.chkFontName.TabIndex = 12;
			this.chkFontName.Text = global::a.a("ᒵᓒᓜᓝᒉᒏᓏᓘᓗᓝᒉᓗᓊᓖᓎᓜᒉᓒᓗᒉᓝᓑᓎᓒᓛᒉᓏᓘᓗᓝ");
			this.chkFontName.CheckedChanged += this.n;
			this.chkScreenTips.BackColor = Color.Transparent;
			this.chkScreenTips.Location = new Point(20, 174);
			this.chkScreenTips.Name = global::a.a("ᓌᓑᓔᒼᓌᓛᓎᓎᓗᒽᓒᓙᓜ");
			this.chkScreenTips.Size = new Size(168, 16);
			this.chkScreenTips.TabIndex = 12;
			this.chkScreenTips.Text = global::a.a("ᒼᓑᓘᓠᒉᒼᓌᓛᓎᓎᓗᒏᒽᓒᓙᓜᒉᓘᓗᒉᓝᓘᓘᓕᓋᓊᓛᓜ");
			this.chkScreenTips.CheckedChanged += this.o;
			this.chkShortcutTips.BackColor = Color.Transparent;
			this.chkShortcutTips.Location = new Point(40, 195);
			this.chkShortcutTips.Name = global::a.a("ᓌᓑᓔᒼᓑᓘᓛᓝᓌᓞᓝᒽᓒᓙᓜ");
			this.chkShortcutTips.Size = new Size(192, 16);
			this.chkShortcutTips.TabIndex = 12;
			this.chkShortcutTips.Text = global::a.a("ᒼᓑᓘᓠᒉᓜᒏᓑᓘᓛᓝᓌᓞᓝᒉᓔᓎᓢᓜᒉᒉᓒᓗᒉᒼᓌᓛᓎᓎᓗᒽᓒᓙᓜ");
			this.chkShortcutTips.CheckedChanged += this.m;
			this.btnClose.Location = new Point(296, 304);
			this.btnClose.Name = global::a.a("ᓋᓝᓗᒬᓕᓘᓜᓎ");
			this.btnClose.Size = new Size(75, 23);
			this.btnClose.TabIndex = 1;
			this.btnClose.Text = global::a.a("ᒬᓕᓘᓜᓎ");
			this.btnClose.Click += this.b;
			this.btnKeyboard.Location = new Point(212, 304);
			this.btnKeyboard.Name = global::a.a("ᓋᓝᓗᒴᓎᓢᓋᓘᓊᓛᓍ");
			this.btnKeyboard.Size = new Size(76, 23);
			this.btnKeyboard.TabIndex = 2;
			this.btnKeyboard.Text = global::a.a("ᒏᒴᓎᓢᓋᓘᓊᓛᓍᒗᒗᒗ");
			this.btnKeyboard.Click += this.i;
			base.ClientSize = new Size(377, 332);
			base.Controls.Add(this.janusTab);
			base.Controls.Add(this.btnClose);
			base.Controls.Add(this.btnKeyboard);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎᒯᓘᓛᓖ");
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎᒉ");
			((ISupportInitialize)this.janusTab).EndInit();
			this.janusTab.ResumeLayout(false);
			this.jtpToolbars.ResumeLayout(false);
			this.jtpToolbars.PerformLayout();
			this.jtpCommands.ResumeLayout(false);
			this.jtpCommands.PerformLayout();
			this.jtpOptions.ResumeLayout(false);
			this.jtpOptions.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0007962C File Offset: 0x0007782C
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 28)
			{
				if (this.a != null)
				{
					this.i();
				}
				if (!(m.WParam != IntPtr.Zero))
				{
					foreach (object obj in this.CommandManager.CommandBars)
					{
						UICommandBar uicommandBar = (UICommandBar)obj;
						uicommandBar.a(null);
					}
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000796BC File Offset: 0x000778BC
		internal UICommandCollection b()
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

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x00079850 File Offset: 0x00077A50
		// (set) Token: 0x0600137E RID: 4990 RVA: 0x00079858 File Offset: 0x00077A58
		[Localizable(true)]
		[Description("Represents the text for the System option in the AnimationStyle combo.")]
		[DefaultValue("")]
		public string AnimationTextSystem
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

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x00079861 File Offset: 0x00077A61
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x00079869 File Offset: 0x00077A69
		[Description("Represents the text for the Fade option in the AnimationStyle combo.")]
		[Localizable(true)]
		[DefaultValue("")]
		public string AnimationTextFade
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00079872 File Offset: 0x00077A72
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x0007987A File Offset: 0x00077A7A
		[Description("Represents the text for the None option in the AnimationStyle combo.")]
		[Localizable(true)]
		[DefaultValue("")]
		public string AnimationTextNone
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00079883 File Offset: 0x00077A83
		// (set) Token: 0x06001384 RID: 4996 RVA: 0x0007988B File Offset: 0x00077A8B
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Represents the text for the Slide option in the AnimationStyle combo.")]
		public string AnimationTextSlide
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x00079894 File Offset: 0x00077A94
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x0007989C File Offset: 0x00077A9C
		[Description("Represents the text for the All Commands item in the categories list box.")]
		[Localizable(true)]
		[DefaultValue("")]
		public string AllCommandsText
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x000798A5 File Offset: 0x00077AA5
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x000798AD File Offset: 0x00077AAD
		[Description("Represents the text for the Unfold option in the AnimationStyle combo.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string AnimationTextUnfold
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x000798B6 File Offset: 0x00077AB6
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x000798BE File Offset: 0x00077ABE
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Represents the text for the Random option in the AnimationStyle combo.")]
		public string AnimationTextRandom
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x000798C8 File Offset: 0x00077AC8
		internal UICommandCategoryCollection c()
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

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x000799EC File Offset: 0x00077BEC
		[Browsable(false)]
		public UICommandManager CommandManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x000799F4 File Offset: 0x00077BF4
		internal void a(UICommandManager A_1)
		{
			this.a = A_1;
			this.a.g(new EventHandler(this.a));
			this.btnModifySelection.Enabled = false;
			this.btnDescription.Enabled = false;
			this.chkFontName.Checked = this.CommandManager.UseFontInFontNames;
			this.chkLargeIcons.Checked = (this.CommandManager.View == View.LargeIcons);
			this.chkScreenTips.Checked = this.CommandManager.ShowToolTips;
			this.chkAlwaysShow.Checked = this.CommandManager.AlwaysShowFullMenus;
			this.chkShowAfterDelay.Checked = (this.CommandManager.ShowFullMenuDelay >= 0);
			this.chkShortcutTips.Checked = this.CommandManager.ShowShortcutInToolTips;
			this.a(A_1.UseThemes);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00079AD0 File Offset: 0x00077CD0
		private void a(bool A_1)
		{
			this.btnClose.UseThemes = A_1;
			this.btnDelete.UseThemes = A_1;
			this.btnDescription.UseThemes = A_1;
			this.btnKeyboard.UseThemes = A_1;
			this.btnModifySelection.UseThemes = A_1;
			this.btnNew.UseThemes = A_1;
			this.btnRename.UseThemes = A_1;
			this.btnReset.UseThemes = A_1;
			this.btnResetUsageData.UseThemes = A_1;
			this.chkAlwaysShow.UseThemes = A_1;
			this.chkFontName.UseThemes = A_1;
			this.chkLargeIcons.UseThemes = A_1;
			this.chkScreenTips.UseThemes = A_1;
			this.chkShortcutTips.UseThemes = A_1;
			this.chkShowAfterDelay.UseThemes = A_1;
			this.janusTab.UseThemes = A_1;
			this.jcboAnimation.UseThemes = A_1;
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00079BAC File Offset: 0x00077DAC
		private void a(object A_1, EventArgs A_2)
		{
			this.i();
			if (this.a.n() != null)
			{
				this.btnModifySelection.Enabled = true;
				this.btnDescription.Enabled = true;
				return;
			}
			this.btnModifySelection.Enabled = false;
			this.btnDescription.Enabled = false;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00079C00 File Offset: 0x00077E00
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (base.DesignMode)
			{
				return;
			}
			this.a = new JNSCE(this.lbCommands);
			if (this.CommandManager != null)
			{
				this.lbCommands.BackColor = JNSBD.a(ColorName.Control, this.CommandManager.o());
				this.a = new JNSBX(this.CommandManager);
				this.CommandManager.CommandBarAdded += this.a;
				this.CommandManager.CommandBarRemoved += this.b;
				foreach (object obj in this.CommandManager.CommandBars)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					uicommandBar.VisibleChanged += this.c;
					ListViewItem listViewItem = new ListViewItem(uicommandBar.Text);
					listViewItem.Checked = uicommandBar.Visible;
					listViewItem.Tag = uicommandBar;
					this.lvwToolbars.Items.Add(listViewItem);
				}
				this.lbCategories.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
				this.lbCategories.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
				string name = global::a.a("ᒪᓕᓕᒉᒬᓘᓖᓖᓊᓗᓍᓜ");
				if (this.e.Length > 0)
				{
					name = this.e;
				}
				ON item = new ON(null, name);
				this.lbCategories.Items.Add(item);
				foreach (object obj2 in this.c())
				{
					UICommandCategory uicommandCategory = (UICommandCategory)obj2;
					item = new ON(uicommandCategory, uicommandCategory.CategoryName);
					this.lbCategories.Items.Add(item);
				}
				this.lbCategories.SelectedIndex = 0;
				base.Owner = JNSBD.a(this.CommandManager.ContainerControl);
			}
			else
			{
				this.lbCommands.BackColor = SystemColors.Control;
			}
			if (this.lvwToolbars.Items.Count > 0)
			{
				this.lvwToolbars.Items[0].Selected = true;
			}
			this.d();
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00079E5C File Offset: 0x0007805C
		private void d()
		{
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem(DropDownAnimation.Fade);
			if (this.AnimationTextFade.Length > 0)
			{
				uicomboBoxItem.Text = this.AnimationTextFade;
			}
			else
			{
				uicomboBoxItem.Text = global::a.a("ᒯᓊᓍᓎ");
			}
			this.jcboAnimation.Items.Add(uicomboBoxItem);
			uicomboBoxItem = new UIComboBoxItem(DropDownAnimation.None);
			if (this.AnimationTextNone.Length > 0)
			{
				uicomboBoxItem.Text = this.AnimationTextNone;
			}
			else
			{
				uicomboBoxItem.Text = global::a.a("ᒷᓘᓗᓎ");
			}
			this.jcboAnimation.Items.Add(uicomboBoxItem);
			uicomboBoxItem = new UIComboBoxItem(DropDownAnimation.Random);
			if (this.AnimationTextRandom.Length > 0)
			{
				uicomboBoxItem.Text = this.AnimationTextRandom;
			}
			else
			{
				uicomboBoxItem.Text = global::a.a("ᒻᓊᓗᓍᓘᓖ");
			}
			this.jcboAnimation.Items.Add(uicomboBoxItem);
			uicomboBoxItem = new UIComboBoxItem(DropDownAnimation.Slide);
			if (this.AnimationTextSlide.Length > 0)
			{
				uicomboBoxItem.Text = this.AnimationTextSlide;
			}
			else
			{
				uicomboBoxItem.Text = global::a.a("ᒼᓕᓒᓍᓎ");
			}
			this.jcboAnimation.Items.Add(uicomboBoxItem);
			uicomboBoxItem = new UIComboBoxItem(DropDownAnimation.System);
			if (this.AnimationTextSystem.Length > 0)
			{
				uicomboBoxItem.Text = this.AnimationTextSystem;
			}
			else
			{
				uicomboBoxItem.Text = global::a.a("ᒼᓢᓜᓝᓎᓖ");
			}
			this.jcboAnimation.Items.Add(uicomboBoxItem);
			uicomboBoxItem = new UIComboBoxItem(DropDownAnimation.Unfold);
			if (this.AnimationTextUnfold.Length > 0)
			{
				uicomboBoxItem.Text = this.AnimationTextUnfold;
			}
			else
			{
				uicomboBoxItem.Text = global::a.a("ᒾᓗᓏᓘᓕᓍ");
			}
			this.jcboAnimation.Items.Add(uicomboBoxItem);
			this.jcboAnimation.SelectedValue = this.CommandManager.MenuAnimation;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0007A03C File Offset: 0x0007823C
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0007A044 File Offset: 0x00078244
		private void c(object A_1, EventArgs A_2)
		{
			if (this.lvwToolbars != null && !this.lvwToolbars.IsDisposed)
			{
				for (int i = 0; i < this.lvwToolbars.Items.Count; i++)
				{
					ListViewItem listViewItem = this.lvwToolbars.Items[i];
					if (listViewItem.Tag == A_1)
					{
						UICommandBar uicommandBar = (UICommandBar)listViewItem.Tag;
						if (listViewItem.Checked != uicommandBar.Visible)
						{
							listViewItem.Selected = uicommandBar.Visible;
						}
					}
				}
			}
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0007A0C4 File Offset: 0x000782C4
		private void a(object A_1, CommandBarEventArgs A_2)
		{
			ListViewItem listViewItem = new ListViewItem(A_2.CommandBar.Text);
			listViewItem.Checked = A_2.CommandBar.Visible;
			listViewItem.Tag = A_2.CommandBar;
			if (this.lvwToolbars != null && !this.lvwToolbars.IsDisposed)
			{
				this.lvwToolbars.Items.Add(listViewItem);
			}
			A_2.CommandBar.VisibleChanged += this.c;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0007A140 File Offset: 0x00078340
		private void b(object A_1, CommandBarEventArgs A_2)
		{
			A_2.CommandBar.VisibleChanged -= this.c;
			if (this.lvwToolbars != null && !this.lvwToolbars.IsDisposed)
			{
				foreach (object obj in this.lvwToolbars.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					if (listViewItem.Tag == A_2.CommandBar)
					{
						this.lvwToolbars.Items.Remove(listViewItem);
						break;
					}
				}
			}
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0007A1E4 File Offset: 0x000783E4
		private void d(object A_1, EventArgs A_2)
		{
			this.CommandManager.a(null);
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0007A1F4 File Offset: 0x000783F4
		private void e(object A_1, EventArgs A_2)
		{
			if (this.lvwToolbars.SelectedItems.Count > 0 && this.lvwToolbars.SelectedItems[0].Tag is UICommandBar)
			{
				UICommandBar a_ = (UICommandBar)this.lvwToolbars.SelectedItems[0].Tag;
				this.CommandManager.a(a_);
			}
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0007A25C File Offset: 0x0007845C
		private void f(object A_1, EventArgs A_2)
		{
			if (this.lvwToolbars.SelectedItems.Count > 0 && this.lvwToolbars.SelectedItems[0].Tag is UICommandBar)
			{
				UICommandBar uicommandBar = (UICommandBar)this.lvwToolbars.SelectedItems[0].Tag;
				string text = this.a.BuiltInTexts[CommandsBuiltInText.ResetToolBarWarning];
				string caption = global::a.a("");
				if (this.CommandManager.z() != null)
				{
					caption = this.CommandManager.z().Text;
				}
				DialogResult dialogResult;
				if (text.IndexOf(global::a.a("ᓤᒙᓦ")) >= 0)
				{
					dialogResult = MessageBox.Show(this, string.Format(text, uicommandBar.Text), caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				}
				else
				{
					dialogResult = MessageBox.Show(this, text, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				}
				if (dialogResult == DialogResult.OK)
				{
					uicommandBar.ResetCommands();
				}
			}
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0007A33C File Offset: 0x0007853C
		private void g(object A_1, EventArgs A_2)
		{
			if (this.lvwToolbars.SelectedItems.Count > 0 && this.lvwToolbars.SelectedItems[0].Tag is UICommandBar)
			{
				UICommandBar commandBar = (UICommandBar)this.lvwToolbars.SelectedItems[0].Tag;
				this.CommandManager.CommandBars.Remove(commandBar);
			}
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0007A3A8 File Offset: 0x000785A8
		private void h(object A_1, EventArgs A_2)
		{
			string text = this.a.BuiltInTexts[CommandsBuiltInText.ResetUsageDataMessage];
			string caption = global::a.a("");
			if (this.CommandManager.z() != null)
			{
				caption = this.CommandManager.z().Text;
			}
			DialogResult dialogResult = MessageBox.Show(this, text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.Yes)
			{
				this.CommandManager.ResetUsageData();
			}
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0007A40C File Offset: 0x0007860C
		private void i(object A_1, EventArgs A_2)
		{
			this.CommandManager.s();
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x0007A419 File Offset: 0x00078619
		private void j(object A_1, EventArgs A_2)
		{
			this.a.AlwaysShowFullMenus = this.chkAlwaysShow.Checked;
			if (this.chkAlwaysShow.Checked)
			{
				this.chkShowAfterDelay.Enabled = false;
				return;
			}
			this.chkShowAfterDelay.Enabled = true;
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0007A457 File Offset: 0x00078657
		private void k(object A_1, EventArgs A_2)
		{
			if (this.chkShowAfterDelay.Checked)
			{
				this.CommandManager.ShowFullMenuDelay = 5000;
				return;
			}
			this.CommandManager.ShowFullMenuDelay = -1;
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0007A483 File Offset: 0x00078683
		private void l(object A_1, EventArgs A_2)
		{
			if (this.chkLargeIcons.Checked)
			{
				this.CommandManager.View = View.LargeIcons;
				return;
			}
			this.CommandManager.View = View.SmallIcons;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0007A4AB File Offset: 0x000786AB
		private void m(object A_1, EventArgs A_2)
		{
			this.CommandManager.ShowShortcutInToolTips = this.chkShortcutTips.Enabled;
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0007A4C3 File Offset: 0x000786C3
		private void n(object A_1, EventArgs A_2)
		{
			this.CommandManager.UseFontInFontNames = this.chkFontName.Checked;
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0007A4DB File Offset: 0x000786DB
		private void o(object A_1, EventArgs A_2)
		{
			this.CommandManager.ShowToolTips = this.chkScreenTips.Checked;
			if (this.chkScreenTips.Checked)
			{
				this.chkShortcutTips.Enabled = true;
				return;
			}
			this.chkShortcutTips.Enabled = false;
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0007A519 File Offset: 0x00078719
		private void p(object A_1, EventArgs A_2)
		{
			this.CommandManager.MenuAnimation = (DropDownAnimation)this.jcboAnimation.SelectedItem.Value;
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0007A53C File Offset: 0x0007873C
		private void q(object A_1, EventArgs A_2)
		{
			if (this.lvwToolbars.SelectedItems.Count > 0)
			{
				if (this.lvwToolbars.SelectedItems[0].Tag is UICommandBar)
				{
					UICommandBar uicommandBar = (UICommandBar)this.lvwToolbars.SelectedItems[0].Tag;
					if (uicommandBar.AllowDelete)
					{
						this.btnDelete.Enabled = true;
					}
					if (uicommandBar.AllowRename)
					{
						this.btnRename.Enabled = true;
					}
					if (uicommandBar.Commands.b != null && !uicommandBar.Commands.b)
					{
						this.btnReset.Enabled = true;
						return;
					}
					this.btnReset.Enabled = false;
					return;
				}
			}
			else
			{
				this.btnRename.Enabled = false;
				this.btnDelete.Enabled = false;
				this.btnReset.Enabled = false;
			}
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0007A61C File Offset: 0x0007881C
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			UICommandBar uicommandBar = (UICommandBar)this.lvwToolbars.Items[A_2.Index].Tag;
			if (A_2.NewValue != CheckState.Checked)
			{
				if (uicommandBar.p())
				{
					uicommandBar.Visible = false;
				}
			}
			else
			{
				uicommandBar.Visible = (A_2.NewValue == CheckState.Checked);
			}
			ListViewItem listViewItem = this.lvwToolbars.Items[A_2.Index];
			listViewItem.Focused = true;
			listViewItem.Selected = true;
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0007A698 File Offset: 0x00078898
		protected override void OnClosing(CancelEventArgs e)
		{
			this.a = true;
			base.OnClosing(e);
			if (this.CommandManager.z() != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					this.a.z().Activate();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0007A6F8 File Offset: 0x000788F8
		private VisualStyle e()
		{
			return this.CommandManager.VisualStyle;
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0007A708 File Offset: 0x00078908
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			try
			{
				Bitmap bitmap = new Bitmap(A_2.Bounds.Width, A_2.Bounds.Height);
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
				JNSE jnse = (JNSE)this.a.a(A_2.Index);
				jnse.d((A_2.State & DrawItemState.Selected) != DrawItemState.None);
				jnse.b(true);
				this.a.a(graphics, jnse, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
				A_2.Graphics.DrawImage(bitmap, A_2.Bounds, 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel);
				graphics.Dispose();
				bitmap.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0007A7E0 File Offset: 0x000789E0
		private void a(object A_1, MeasureItemEventArgs A_2)
		{
			try
			{
				UICommand uicommand = (UICommand)this.lbCommands.Items[A_2.Index];
				JNSE jnse = new JNSE(uicommand, uicommand.p());
				if (jnse.a.Length == 0)
				{
					jnse.a = jnse.a.Key;
				}
				A_2.ItemHeight = this.a.a(uicommand, this.lbCommands.Font);
				this.a.a(jnse);
			}
			catch
			{
			}
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0007A874 File Offset: 0x00078A74
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.lbCommands.SelectedIndex >= 0)
			{
				this.a(null);
				UICommand uicommand = (UICommand)this.lbCommands.Items[this.lbCommands.SelectedIndex];
				if (uicommand != null)
				{
					JNSDF jnsdf = new JNSDF(this.a, uicommand);
					jnsdf.a();
				}
			}
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0007A8CD File Offset: 0x00078ACD
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Escape)
			{
				base.Close();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0007A8E3 File Offset: 0x00078AE3
		internal UICommandBar f()
		{
			return this.a;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0007A8EB File Offset: 0x00078AEB
		internal void a(UICommandBar A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.h(null);
					this.a.a(null);
				}
				this.a = A_1;
			}
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0007A91D File Offset: 0x00078B1D
		private bool a(IntPtr A_1)
		{
			return JNSBI.a(base.Handle, A_1) || ((JNSZ)this.jcboAnimation).DropWindowHandle == A_1 || this.b(A_1);
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0007A94C File Offset: 0x00078B4C
		private bool b(IntPtr A_1)
		{
			foreach (object obj in this.a.D())
			{
				JNSAV jnsav = (JNSAV)obj;
				if (jnsav.Handle == A_1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0007A9B8 File Offset: 0x00078BB8
		private void g()
		{
			foreach (object obj in this.a.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				Point pt = uicommandBar.PointToClient(Cursor.Position);
				if (uicommandBar.a != null && uicommandBar.a.c.Contains(pt))
				{
					if (this.a == IntPtr.Zero)
					{
						this.a = JNSBI.d(JNSBI.a(IntPtr.Zero, 32646U));
					}
					return;
				}
			}
			JNSBI.d(JNSBI.a(IntPtr.Zero, 32512U));
			this.a = IntPtr.Zero;
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0007AA84 File Offset: 0x00078C84
		internal void h()
		{
			try
			{
				JNSBI.b b = default(JNSBI.b);
				while (!this.a)
				{
					if (JNSBI.a())
					{
						while (!this.a && JNSBI.a(ref b, 0, 0U, 0U, 0U))
						{
							bool flag = false;
							if (base.Handle != b.a && !this.a(b.a))
							{
								int num = b.a;
								if (num <= 172)
								{
									if (num == 32)
									{
										flag = true;
										goto IL_6F4;
									}
									switch (num)
									{
									case 161:
									case 164:
									case 167:
									case 171:
										goto IL_131;
									case 162:
									case 165:
									case 168:
									case 172:
										break;
									case 163:
									case 166:
									case 169:
									case 170:
										goto IL_6F4;
									default:
										goto IL_6F4;
									}
								}
								else
								{
									switch (num)
									{
									case 256:
									case 257:
									case 260:
									case 261:
										flag = true;
										goto IL_6F4;
									case 258:
									case 259:
										goto IL_6F4;
									default:
										switch (num)
										{
										case 512:
											this.g();
											flag = true;
											JNSBD.a(this, true);
											goto IL_6F4;
										case 513:
											flag = true;
											goto IL_6F4;
										case 514:
										case 517:
										case 520:
										case 524:
											break;
										case 515:
										case 518:
										case 521:
										case 522:
											goto IL_6F4;
										case 516:
										case 519:
										case 523:
											goto IL_131;
										default:
											goto IL_6F4;
										}
										break;
									}
								}
								flag = true;
								goto IL_6F4;
								IL_131:
								flag = true;
							}
							else if (base.Handle == b.a)
							{
								Point position = Cursor.Position;
								IntPtr intPtr = JNSBI.a(new JNSBI.j
								{
									a = position.X,
									b = position.Y
								});
								bool flag2 = intPtr == base.Handle || JNSBI.a(base.Handle, intPtr);
								if (!base.Bounds.Contains(position) || !flag2)
								{
									int num2 = b.a;
									if (num2 != 32)
									{
										switch (num2)
										{
										case 161:
										case 164:
										case 167:
										case 171:
											goto IL_53B;
										case 162:
										case 165:
										case 168:
										case 172:
											break;
										case 163:
										case 166:
										case 169:
										case 170:
											goto IL_6F4;
										default:
										{
											Point position2;
											switch (num2)
											{
											case 512:
												if (this.f() != null && this.f().a != null)
												{
													this.a.a.b(Cursor.Position);
													goto IL_6F4;
												}
												flag = true;
												foreach (object obj in this.a.D())
												{
													JNSAV jnsav = (JNSAV)obj;
													if (jnsav.Bounds.Contains(position))
													{
														if (!jnsav.d().e(position))
														{
															JNSBD.a(this, false);
															flag = false;
															break;
														}
														break;
													}
												}
												if (flag)
												{
													this.g();
													JNSBD.a(this, true);
													goto IL_6F4;
												}
												goto IL_6F4;
											case 513:
											{
												position2 = Cursor.Position;
												flag = true;
												bool flag3 = false;
												if (this.f() != null && this.a.e(position2))
												{
													this.a.g(position2);
													JNSBD.a(this, true);
													flag3 = true;
													goto IL_6F4;
												}
												if (!flag3)
												{
													foreach (object obj2 in this.CommandManager.CommandBars)
													{
														UICommandBar uicommandBar = (UICommandBar)obj2;
														if (uicommandBar.e(position2))
														{
															this.a(uicommandBar);
															this.a.g(position2);
															JNSBD.a(this, true);
															flag3 = true;
															break;
														}
													}
												}
												if (flag3)
												{
													goto IL_6F4;
												}
												using (IEnumerator enumerator3 = this.CommandManager.D().GetEnumerator())
												{
													while (enumerator3.MoveNext())
													{
														object obj3 = enumerator3.Current;
														JNSAV jnsav2 = (JNSAV)obj3;
														if (jnsav2.Bounds.Contains(position2))
														{
															JNSBD.a(this, false);
															flag = false;
														}
													}
													goto IL_6F4;
												}
												break;
											}
											case 514:
											case 517:
											case 520:
											case 524:
												goto IL_317;
											case 515:
											case 518:
											case 521:
											case 522:
												goto IL_6F4;
											case 516:
												break;
											case 519:
											case 523:
												goto IL_53B;
											default:
												goto IL_6F4;
											}
											flag = true;
											position2 = Cursor.Position;
											if (this.f() != null && this.a.e(position2))
											{
												JNSBD.a(this, true);
												JNSBI.b b2 = default(JNSBI.b);
												JNSBI.a(ref b2, IntPtr.Zero, 0U, 0U);
												this.a.f(Cursor.Position);
												JNSBD.a(this, true);
												goto IL_6F4;
											}
											using (IEnumerator enumerator4 = this.CommandManager.CommandBars.GetEnumerator())
											{
												while (enumerator4.MoveNext())
												{
													object obj4 = enumerator4.Current;
													UICommandBar uicommandBar2 = (UICommandBar)obj4;
													if (uicommandBar2.e(position2))
													{
														JNSBD.a(this, true);
														JNSBI.b b3 = default(JNSBI.b);
														JNSBI.a(ref b3, IntPtr.Zero, 0U, 0U);
														this.a(uicommandBar2);
														this.a.f(position2);
														JNSBD.a(this, true);
														break;
													}
												}
												goto IL_6F4;
											}
											goto IL_53B;
										}
										}
										IL_317:
										if (this.f() != null && this.f().a != null)
										{
											this.f().a.a();
										}
										flag = true;
										goto IL_6F4;
										IL_53B:
										flag = true;
									}
								}
								else if (b.a == 512)
								{
									if (!this.b(b.a))
									{
										JNSBD.a(this, false);
									}
								}
								else if (this.a != null)
								{
									int num3 = b.a;
									if (num3 <= 172)
									{
										if (num3 <= 165)
										{
											if (num3 != 162 && num3 != 165)
											{
												goto IL_6F4;
											}
										}
										else if (num3 != 168 && num3 != 172)
										{
											goto IL_6F4;
										}
									}
									else if (num3 <= 517)
									{
										if (num3 != 514 && num3 != 517)
										{
											goto IL_6F4;
										}
									}
									else if (num3 != 520 && num3 != 524)
									{
										goto IL_6F4;
									}
									this.i();
								}
								else if (b.a == 256)
								{
									KeyEventArgs keyEventArgs = new KeyEventArgs((Keys)262222);
									base.OnKeyDown(keyEventArgs);
								}
							}
							else if (b.a == 512)
							{
								if (!this.b(b.a))
								{
									JNSBD.a(this, false);
								}
							}
							else if (this.a != null)
							{
								int num4 = b.a;
								if (num4 <= 172)
								{
									if (num4 <= 165)
									{
										if (num4 != 162 && num4 != 165)
										{
											goto IL_6F4;
										}
									}
									else if (num4 != 168 && num4 != 172)
									{
										goto IL_6F4;
									}
								}
								else if (num4 <= 517)
								{
									if (num4 != 514 && num4 != 517)
									{
										goto IL_6F4;
									}
								}
								else if (num4 != 520 && num4 != 524)
								{
									goto IL_6F4;
								}
								if (b.a != this.btnDescription.Handle)
								{
									this.i();
								}
							}
							IL_6F4:
							if (flag)
							{
								JNSBI.b b4 = default(JNSBI.b);
								JNSBI.a(ref b4, IntPtr.Zero, 0U, 0U);
							}
							else if (JNSBI.a(ref b, IntPtr.Zero, 0U, 0U))
							{
								Message message = Message.Create(b.a, b.a, b.b, b.c);
								if (!this.PreProcessMessage(ref message))
								{
									JNSBI.a(ref b);
									JNSBI.b(ref b);
								}
							}
						}
					}
				}
			}
			catch
			{
				this.a = true;
			}
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0007B29C File Offset: 0x0007949C
		private void a(UICommandCategory A_1)
		{
			if (this.a != null)
			{
				this.a.Clear();
			}
			this.lbCommands.Items.Clear();
			if (A_1 == null)
			{
				using (IEnumerator enumerator = this.b().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommand uicommand = (UICommand)obj;
						if (!uicommand.ag() && uicommand.CommandType != CommandType.ControlContainer && uicommand.CommandType != CommandType.ControlPopup)
						{
							this.lbCommands.Items.Add(uicommand);
						}
					}
					goto IL_E1;
				}
			}
			UICommand[] commandsByCategory = this.b().GetCommandsByCategory(A_1);
			foreach (UICommand uicommand2 in commandsByCategory)
			{
				if (!uicommand2.ag() && uicommand2.CommandType != CommandType.ControlContainer && uicommand2.CommandType != CommandType.ControlPopup)
				{
					this.lbCommands.Items.Add(uicommand2);
				}
			}
			IL_E1:
			this.lbCommands.Invalidate();
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x0007B3A8 File Offset: 0x000795A8
		private void r(object A_1, EventArgs A_2)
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

		// Token: 0x060013B3 RID: 5043 RVA: 0x0007B3F0 File Offset: 0x000795F0
		internal void i()
		{
			if (this.a != null)
			{
				this.a.q();
				this.a = null;
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0007B40C File Offset: 0x0007960C
		private void s(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.i();
				return;
			}
			if (this.CommandManager.n() != null)
			{
				string text = this.CommandManager.n().Description;
				if (text.Length <= 0)
				{
					text = this.a.BuiltInTexts[CommandsBuiltInText.NoDescriptionAvailable];
				}
				this.a = new JNSCC(this.Font, this.CommandManager.o(), this.CommandManager.UseCompatibleTextRendering);
				this.a.g = true;
				Point point = this.btnDescription.PointToScreen(new Point(0, 8));
				this.a.a = point;
				this.a.a(text, this);
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0007B4C4 File Offset: 0x000796C4
		private void t(object A_1, EventArgs A_2)
		{
			if (this.a.n() != null)
			{
				Point a_ = this.btnModifySelection.PointToScreen(new Point(0, 0));
				this.a.a(a_, this.btnModifySelection.Height);
			}
		}

		// Token: 0x04000762 RID: 1890
		public UITab janusTab;

		// Token: 0x04000763 RID: 1891
		public UIButton btnClose;

		// Token: 0x04000764 RID: 1892
		public UIButton btnKeyboard;

		// Token: 0x04000765 RID: 1893
		public UITabPage jtpToolbars;

		// Token: 0x04000766 RID: 1894
		public UITabPage jtpCommands;

		// Token: 0x04000767 RID: 1895
		public UITabPage jtpOptions;

		// Token: 0x04000768 RID: 1896
		public UIButton btnNew;

		// Token: 0x04000769 RID: 1897
		public UIButton btnRename;

		// Token: 0x0400076A RID: 1898
		public UIButton btnDelete;

		// Token: 0x0400076B RID: 1899
		public Label lblToolbars;

		// Token: 0x0400076C RID: 1900
		public Label lblPersonalize;

		// Token: 0x0400076D RID: 1901
		public UIButton btnResetUsageData;

		// Token: 0x0400076E RID: 1902
		public Label lblOther;

		// Token: 0x0400076F RID: 1903
		public UIComboBox jcboAnimation;

		// Token: 0x04000770 RID: 1904
		public Label lblAnimation;

		// Token: 0x04000771 RID: 1905
		public ListView lvwToolbars;

		// Token: 0x04000772 RID: 1906
		public UIButton btnReset;

		// Token: 0x04000773 RID: 1907
		public ColumnHeader columnHeader1;

		// Token: 0x04000774 RID: 1908
		public Label lblInfo1;

		// Token: 0x04000775 RID: 1909
		public Label lblCategories;

		// Token: 0x04000776 RID: 1910
		public Label lblCommands;

		// Token: 0x04000777 RID: 1911
		public ListBox lbCategories;

		// Token: 0x04000778 RID: 1912
		public UIButton btnModifySelection;

		// Token: 0x04000779 RID: 1913
		public ListBox lbCommands;

		// Token: 0x0400077A RID: 1914
		public Label lblSelected;

		// Token: 0x0400077B RID: 1915
		public UIButton btnDescription;

		// Token: 0x0400077C RID: 1916
		public UICheckBox chkAlwaysShow;

		// Token: 0x0400077D RID: 1917
		public UICheckBox chkShowAfterDelay;

		// Token: 0x0400077E RID: 1918
		public UICheckBox chkLargeIcons;

		// Token: 0x0400077F RID: 1919
		public UICheckBox chkFontName;

		// Token: 0x04000780 RID: 1920
		public UICheckBox chkScreenTips;

		// Token: 0x04000781 RID: 1921
		public UICheckBox chkShortcutTips;

		// Token: 0x04000783 RID: 1923
		private UICommandCollection a;

		// Token: 0x04000784 RID: 1924
		private string a = global::a.a("");

		// Token: 0x04000785 RID: 1925
		private string b = global::a.a("");

		// Token: 0x04000786 RID: 1926
		private string c = global::a.a("");

		// Token: 0x04000787 RID: 1927
		private string d = global::a.a("");

		// Token: 0x04000788 RID: 1928
		private string e = global::a.a("");

		// Token: 0x04000789 RID: 1929
		private string f = global::a.a("");

		// Token: 0x0400078A RID: 1930
		private string g = global::a.a("");

		// Token: 0x0400078B RID: 1931
		private UICommandCategoryCollection a;

		// Token: 0x0400078C RID: 1932
		private UICommandManager a;

		// Token: 0x0400078D RID: 1933
		private JNSBX a;

		// Token: 0x0400078E RID: 1934
		private JNSCE a;

		// Token: 0x0400078F RID: 1935
		private UICommandBar a;

		// Token: 0x04000790 RID: 1936
		private IntPtr a = IntPtr.Zero;

		// Token: 0x04000792 RID: 1938
		private JNSCC a;
	}
}
