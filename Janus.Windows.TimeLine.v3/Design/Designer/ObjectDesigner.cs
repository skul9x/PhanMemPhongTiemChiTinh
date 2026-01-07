using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x02000050 RID: 80
	[ToolboxItem(false)]
	public class ObjectDesigner : UserControl, JNSF
	{
		// Token: 0x06000843 RID: 2115 RVA: 0x00030BBD File Offset: 0x0002EDBD
		internal ObjectDesigner()
		{
			this.a();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00030BD7 File Offset: 0x0002EDD7
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00030BF8 File Offset: 0x0002EDF8
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(ObjectDesigner));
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00030E4D File Offset: 0x0002F04D
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00030E55 File Offset: 0x0002F055
		object JNSF.SelectedObject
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

		// Token: 0x06000848 RID: 2120 RVA: 0x00030E64 File Offset: 0x0002F064
		private void b()
		{
			this.a.SelectedObject = this.a;
			this.a.Visible = false;
			this.a.Buttons.Clear();
			if (this.a is TimeLine)
			{
				ToolBarButton[] array = new ToolBarButton[2];
				array[0] = new ToolBarButton(global::a.a("ᒻᓎᓜᓎᓝᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ"));
				array[0].Tag = global::a.a("ᒻᓎᓜᓎᓝᒽᓒᓖᓎᒵᓒᓗᓎᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
				array[0].ImageIndex = 2;
				array[1] = new ToolBarButton(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒯᓒᓎᓕᓍᓜ"));
				array[1].Tag = global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒯᓕᓊᓝᒼᓝᓛᓞᓌᓝᓞᓛᓎ");
				array[1].ImageIndex = 1;
				this.a.Buttons.AddRange(array);
				this.a.Visible = true;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00030F2B File Offset: 0x0002F12B
		bool JNSF.CommitChanges()
		{
			return true;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00030F2E File Offset: 0x0002F12E
		void JNSF.SetSite(ISite site)
		{
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00030F30 File Offset: 0x0002F130
		void JNSF.Unload()
		{
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00030F32 File Offset: 0x0002F132
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00030F35 File Offset: 0x0002F135
		Image JNSF.ItemImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00030F37 File Offset: 0x0002F137
		bool JNSF.Support(ToolbarOptions option)
		{
			return (this.a & option) != ToolbarOptions.None;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00030F48 File Offset: 0x0002F148
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string text;
			if ((text = (string)A_2.Button.Tag) != null)
			{
				if (!(text == global::a.a("ᒻᓎᓜᓎᓝᒽᓒᓖᓎᒵᓒᓗᓎᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ")))
				{
					if (!(text == global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒯᓕᓊᓝᒼᓝᓛᓞᓌᓝᓞᓛᓎ")))
					{
						return;
					}
					this.a((TimeLine)this.a);
				}
				else if (MessageBox.Show(global::a.a("ᒪᓛᓎᒉᓢᓘᓞᒉᓜᓞᓛᓎᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓕᓘᓜᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓌᓑᓊᓗᓐᓎᓜᒉᓒᓗᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒨ"), global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					((TimeLine)this.a).Reset();
					this.c();
					return;
				}
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00030FDC File Offset: 0x0002F1DC
		private void a(TimeLine A_1)
		{
			if (A_1.Fields.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓏᓒᓎᓕᓍᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			A_1.RetrieveFields();
			this.c();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00031028 File Offset: 0x0002F228
		private void c()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000852 RID: 2130 RVA: 0x00031035 File Offset: 0x0002F235
		// (remove) Token: 0x06000853 RID: 2131 RVA: 0x00031048 File Offset: 0x0002F248
		event EventHandler JNSF.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(ObjectDesigner.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDesigner.b, value);
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000854 RID: 2132 RVA: 0x0003105B File Offset: 0x0002F25B
		// (remove) Token: 0x06000855 RID: 2133 RVA: 0x0003106E File Offset: 0x0002F26E
		event EventHandler JNSF.RefreshTree
		{
			add
			{
				base.Events.AddHandler(ObjectDesigner.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(ObjectDesigner.c, value);
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00031084 File Offset: 0x0002F284
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[ObjectDesigner.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x0400036F RID: 879
		private IContainer a;

		// Token: 0x04000370 RID: 880
		private ToolBar a;

		// Token: 0x04000371 RID: 881
		private PropertyGrid a;

		// Token: 0x04000372 RID: 882
		private ImageList a;

		// Token: 0x04000373 RID: 883
		private object a;

		// Token: 0x04000374 RID: 884
		private ToolbarOptions a;

		// Token: 0x04000375 RID: 885
		private static object b = new object();

		// Token: 0x04000376 RID: 886
		private static object c = new object();
	}
}
