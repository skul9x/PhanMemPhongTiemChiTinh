using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200008E RID: 142
	[ToolboxItem(false)]
	internal class JNSAX : UserControl, JNSAM
	{
		// Token: 0x06000CEF RID: 3311 RVA: 0x0005FCF4 File Offset: 0x0005DEF4
		internal JNSAX()
		{
			this.a();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0005FD0E File Offset: 0x0005DF0E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0005FD30 File Offset: 0x0005DF30
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSAX));
			this.a = new ToolBar();
			this.a = new ImageList(this.a);
			this.a = new PropertyGrid();
			base.SuspendLayout();
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Name = global::a.a("ᓝᓋᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(456, 25);
			this.a.TabIndex = 0;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.ButtonClick += this.a;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓖᓊᓐᓎᒵᓒᓜᓝᒚᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.CommandsVisibleIfAvailable = true;
			this.a.Dock = DockStyle.Fill;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(0, 25);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(456, 367);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ToolbarVisible = false;
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a
			});
			base.Name = global::a.a("ᒸᓋᓓᓎᓌᓝᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Size = new Size(456, 392);
			base.ResumeLayout(false);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0005FF85 File Offset: 0x0005E185
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0005FF8D File Offset: 0x0005E18D
		object JNSAM.SelectedObject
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

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0005FF9C File Offset: 0x0005E19C
		private void b()
		{
			this.a.SelectedObject = this.a;
			this.a.Visible = false;
			this.a.Buttons.Clear();
			if (this.a is Schedule)
			{
				ToolBarButton[] array = new ToolBarButton[2];
				array[0] = new ToolBarButton(global::a.a("ᒻᓎᓜᓎᓝᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ"));
				array[0].Tag = global::a.a("ᒻᓎᓜᓎᓝᒼᓌᓑᓎᓍᓞᓕᓎᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
				array[0].ImageIndex = 2;
				array[1] = new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒯᓒᓎᓕᓍᓜ"));
				array[1].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒯᓕᓊᓝᒼᓝᓛᓞᓌᓝᓞᓛᓎ");
				array[1].ImageIndex = 1;
				this.a.Buttons.AddRange(array);
				this.a.Visible = true;
			}
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00060063 File Offset: 0x0005E263
		bool JNSAM.CommitChanges()
		{
			return true;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00060066 File Offset: 0x0005E266
		void JNSAM.SetSite(ISite site)
		{
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00060068 File Offset: 0x0005E268
		void JNSAM.Unload()
		{
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0006006A File Offset: 0x0005E26A
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x0006006D File Offset: 0x0005E26D
		Image JNSAM.ItemImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0006006F File Offset: 0x0005E26F
		bool JNSAM.Support(ToolbarOptions option)
		{
			return (this.a & option) != ToolbarOptions.None;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00060080 File Offset: 0x0005E280
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string text;
			if ((text = (string)A_2.Button.Tag) != null)
			{
				if (!(text == global::a.a("ᒻᓎᓜᓎᓝᒼᓌᓑᓎᓍᓞᓕᓎᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ")))
				{
					if (!(text == global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒯᓕᓊᓝᒼᓝᓛᓞᓌᓝᓞᓛᓎ")))
					{
						return;
					}
					this.a((Schedule)this.a);
				}
				else if (MessageBox.Show(global::a.a("ᒪᓛᓎᒉᓢᓘᓞᒉᓜᓞᓛᓎᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓕᓘᓜᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓌᓑᓊᓗᓐᓎᓜᒉᓒᓗᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒨ"), global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					((Schedule)this.a).Reset();
					this.c();
					return;
				}
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00060114 File Offset: 0x0005E314
		private void a(Schedule A_1)
		{
			if (A_1.Fields.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓏᓒᓎᓕᓍᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᑳᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			A_1.RetrieveFields();
			this.c();
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00060160 File Offset: 0x0005E360
		private void c()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000CFE RID: 3326 RVA: 0x0006016D File Offset: 0x0005E36D
		// (remove) Token: 0x06000CFF RID: 3327 RVA: 0x00060180 File Offset: 0x0005E380
		event EventHandler JNSAM.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSAX.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAX.b, value);
			}
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000D00 RID: 3328 RVA: 0x00060193 File Offset: 0x0005E393
		// (remove) Token: 0x06000D01 RID: 3329 RVA: 0x000601A6 File Offset: 0x0005E3A6
		event EventHandler JNSAM.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSAX.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAX.c, value);
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000601BC File Offset: 0x0005E3BC
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSAX.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x040005FB RID: 1531
		private IContainer a;

		// Token: 0x040005FC RID: 1532
		private ToolBar a;

		// Token: 0x040005FD RID: 1533
		private PropertyGrid a;

		// Token: 0x040005FE RID: 1534
		private ImageList a;

		// Token: 0x040005FF RID: 1535
		private object a;

		// Token: 0x04000600 RID: 1536
		private ToolbarOptions a;

		// Token: 0x04000601 RID: 1537
		private static object b = new object();

		// Token: 0x04000602 RID: 1538
		private static object c = new object();
	}
}
