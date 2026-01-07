using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000094 RID: 148
	[ToolboxItem(false)]
	internal class JNSBF : UserControl, JNSZ
	{
		// Token: 0x06000CF8 RID: 3320 RVA: 0x00054A94 File Offset: 0x00052C94
		internal JNSBF()
		{
			this.a();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00054AAE File Offset: 0x00052CAE
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00054AD0 File Offset: 0x00052CD0
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSBF));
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

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x00054CB5 File Offset: 0x00052EB5
		// (set) Token: 0x06000CFC RID: 3324 RVA: 0x00054CBD File Offset: 0x00052EBD
		object JNSZ.SelectedObject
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

		// Token: 0x06000CFD RID: 3325 RVA: 0x00054CCC File Offset: 0x00052ECC
		private void b()
		{
			this.a.SelectedObject = this.a;
			this.a.Enabled = this.c();
			this.a.Invalidate();
			this.a.Update();
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00054D08 File Offset: 0x00052F08
		private bool c()
		{
			if (this.a is CommandCollection)
			{
				return ((CommandBase)this.a).b();
			}
			if (this.a is RibbonGroupCollection)
			{
				return ((RibbonGroup)this.a).b();
			}
			if (this.a is RibbonTabCollection)
			{
				return ((RibbonTab)this.a).k();
			}
			return !(this.a is RibbonContextualTabCollection) || ((RibbonContextualTab)this.a).i();
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00054D8E File Offset: 0x00052F8E
		bool JNSZ.CommitChanges()
		{
			return true;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00054D91 File Offset: 0x00052F91
		void JNSZ.SetSite(ISite site)
		{
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x00054D93 File Offset: 0x00052F93
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x00054D96 File Offset: 0x00052F96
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

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06000D03 RID: 3331 RVA: 0x00054D98 File Offset: 0x00052F98
		// (remove) Token: 0x06000D04 RID: 3332 RVA: 0x00054DB1 File Offset: 0x00052FB1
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

		// Token: 0x06000D05 RID: 3333 RVA: 0x00054DCA File Offset: 0x00052FCA
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00054DE1 File Offset: 0x00052FE1
		bool JNSZ.Support(ToolbarOptions option)
		{
			return (this.a & option) != ToolbarOptions.None;
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06000D07 RID: 3335 RVA: 0x00054DF1 File Offset: 0x00052FF1
		// (remove) Token: 0x06000D08 RID: 3336 RVA: 0x00054E0A File Offset: 0x0005300A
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

		// Token: 0x06000D09 RID: 3337 RVA: 0x00054E23 File Offset: 0x00053023
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00054E3A File Offset: 0x0005303A
		private void d()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000D0B RID: 3339 RVA: 0x00054E47 File Offset: 0x00053047
		// (remove) Token: 0x06000D0C RID: 3340 RVA: 0x00054E5A File Offset: 0x0005305A
		event EventHandler JNSZ.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSBF.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSBF.b, value);
			}
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06000D0D RID: 3341 RVA: 0x00054E6D File Offset: 0x0005306D
		// (remove) Token: 0x06000D0E RID: 3342 RVA: 0x00054E80 File Offset: 0x00053080
		event EventHandler JNSZ.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSBF.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSBF.c, value);
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00054E94 File Offset: 0x00053094
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSBF.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00054EC4 File Offset: 0x000530C4
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
			string displayName = A_2.ChangedItem.PropertyDescriptor.DisplayName;
			if (displayName == global::a.a("ᒴᓎᓢ") || displayName == global::a.a("ᒷᓊᓖᓎ") || displayName == global::a.a("ᒲᓜᒮᓗᓝᓒᓝᓢᒹᓊᓗᓎᓕ") || displayName == global::a.a("ᒼᓒᓝᓎ"))
			{
				this.d();
			}
		}

		// Token: 0x0400069F RID: 1695
		private IContainer a;

		// Token: 0x040006A0 RID: 1696
		private PropertyGrid a;

		// Token: 0x040006A1 RID: 1697
		private ImageList a;

		// Token: 0x040006A2 RID: 1698
		private object a;

		// Token: 0x040006A3 RID: 1699
		private EventHandler a;

		// Token: 0x040006A4 RID: 1700
		private ToolbarOptions a;

		// Token: 0x040006A5 RID: 1701
		private EventHandler b;

		// Token: 0x040006A6 RID: 1702
		private static object b = new object();

		// Token: 0x040006A7 RID: 1703
		private static object c = new object();
	}
}
