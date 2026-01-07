using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200014F RID: 335
	[ToolboxItem(false)]
	internal class JNSBB : UserControl, JNSW
	{
		// Token: 0x06001D1D RID: 7453 RVA: 0x000B7EA5 File Offset: 0x000B60A5
		internal JNSBB()
		{
			this.a();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000B7EBF File Offset: 0x000B60BF
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000B7EE0 File Offset: 0x000B60E0
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSBB));
			this.a = new ImageList(this.a);
			this.a = new PropertyGrid();
			base.SuspendLayout();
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
			this.a.PropertyValueChanged += this.a;
			base.Controls.AddRange(new Control[]
			{
				this.a
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒸᓋᓓᓎᓌᓝᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Size = new Size(456, 392);
			base.ResumeLayout(false);
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x000B80C5 File Offset: 0x000B62C5
		// (set) Token: 0x06001D21 RID: 7457 RVA: 0x000B80CD File Offset: 0x000B62CD
		object JNSW.SelectedObject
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

		// Token: 0x06001D22 RID: 7458 RVA: 0x000B80DC File Offset: 0x000B62DC
		private void b()
		{
			this.a.SelectedObject = this.a;
			this.a.Enabled = this.c();
			this.a.Invalidate();
			this.a.Update();
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000B8118 File Offset: 0x000B6318
		private bool c()
		{
			if (this.a is UICommand)
			{
				return ((UICommand)this.a).b();
			}
			if (this.a is UICommandBar)
			{
				return ((UICommandBar)this.a).e();
			}
			return !(this.a is UIContextMenu) || ((UIContextMenu)this.a).b();
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x000B8180 File Offset: 0x000B6380
		bool JNSW.CommitChanges()
		{
			return true;
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x000B8183 File Offset: 0x000B6383
		void JNSW.SetSite(ISite site)
		{
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x000B8185 File Offset: 0x000B6385
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x000B8188 File Offset: 0x000B6388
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

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06001D28 RID: 7464 RVA: 0x000B818A File Offset: 0x000B638A
		// (remove) Token: 0x06001D29 RID: 7465 RVA: 0x000B81A3 File Offset: 0x000B63A3
		public event EventHandler DisableCancel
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

		// Token: 0x06001D2A RID: 7466 RVA: 0x000B81BC File Offset: 0x000B63BC
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x000B81D3 File Offset: 0x000B63D3
		bool JNSW.Support(ToolbarOptions option)
		{
			return (this.a & option) != ToolbarOptions.None;
		}

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06001D2C RID: 7468 RVA: 0x000B81E3 File Offset: 0x000B63E3
		// (remove) Token: 0x06001D2D RID: 7469 RVA: 0x000B81FC File Offset: 0x000B63FC
		public event EventHandler DataChanged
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

		// Token: 0x06001D2E RID: 7470 RVA: 0x000B8215 File Offset: 0x000B6415
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x000B822C File Offset: 0x000B642C
		private void d()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06001D30 RID: 7472 RVA: 0x000B8239 File Offset: 0x000B6439
		// (remove) Token: 0x06001D31 RID: 7473 RVA: 0x000B824C File Offset: 0x000B644C
		event EventHandler JNSW.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSBB.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSBB.b, value);
			}
		}

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06001D32 RID: 7474 RVA: 0x000B825F File Offset: 0x000B645F
		// (remove) Token: 0x06001D33 RID: 7475 RVA: 0x000B8272 File Offset: 0x000B6472
		event EventHandler JNSW.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSBB.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSBB.c, value);
			}
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x000B8288 File Offset: 0x000B6488
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSBB.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000B82B8 File Offset: 0x000B64B8
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
			string displayName = A_2.ChangedItem.PropertyDescriptor.DisplayName;
			if (displayName == global::a.a("ᒴᓎᓢ") || displayName == global::a.a("ᒷᓊᓖᓎ") || displayName == global::a.a("ᒲᓜᒮᓗᓝᓒᓝᓢᒹᓊᓗᓎᓕ") || displayName == global::a.a("ᒼᓒᓝᓎ"))
			{
				this.d();
			}
		}

		// Token: 0x04000C5E RID: 3166
		private IContainer a;

		// Token: 0x04000C5F RID: 3167
		private PropertyGrid a;

		// Token: 0x04000C60 RID: 3168
		private ImageList a;

		// Token: 0x04000C61 RID: 3169
		private object a;

		// Token: 0x04000C62 RID: 3170
		private EventHandler a;

		// Token: 0x04000C63 RID: 3171
		private ToolbarOptions a;

		// Token: 0x04000C64 RID: 3172
		private EventHandler b;

		// Token: 0x04000C65 RID: 3173
		private static object b = new object();

		// Token: 0x04000C66 RID: 3174
		private static object c = new object();
	}
}
