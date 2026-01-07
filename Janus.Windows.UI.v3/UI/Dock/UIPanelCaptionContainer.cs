using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.Design;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000055 RID: 85
	[Designer(typeof(CaptionContainerDesigner))]
	[ToolboxItem(false)]
	public class UIPanelCaptionContainer : ContainerControl
	{
		// Token: 0x06000F07 RID: 3847 RVA: 0x00055160 File Offset: 0x00053360
		public UIPanelCaptionContainer()
		{
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserMouse, true);
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.c();
			this.a(this);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x000551C1 File Offset: 0x000533C1
		internal UIPanelCaptionContainer(UIPanelBase panelOwner) : this()
		{
			this.a = panelOwner;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x000551D0 File Offset: 0x000533D0
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x000551D8 File Offset: 0x000533D8
		[Browsable(false)]
		public UIPanelBase Panel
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

		// Token: 0x06000F0B RID: 3851 RVA: 0x000551E1 File Offset: 0x000533E1
		internal UIPanelManager a()
		{
			if (this.a != null)
			{
				return this.a.PanelManager;
			}
			return null;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x000551F8 File Offset: 0x000533F8
		internal UIPanelGroup b()
		{
			if (this.a != null)
			{
				return this.a.ParentGroup;
			}
			return null;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0005520F File Offset: 0x0005340F
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.a != null)
			{
				this.a.Activate();
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0005522B File Offset: 0x0005342B
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0005523A File Offset: 0x0005343A
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a(e.Graphics);
			base.OnPaint(e);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00055250 File Offset: 0x00053450
		private void a(Graphics A_1)
		{
			if (this.a.a != null && this.a() != null)
			{
				if (this.b() != null && this.b().a(A_1, this.a.a))
				{
					return;
				}
				this.a.a.a(A_1, false, -base.Bounds.X, -base.Bounds.Y);
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x000552C4 File Offset: 0x000534C4
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (!this.a && this.a != null && !this.a.aj())
			{
				this.a.CaptionHeight = base.Height;
			}
			base.Invalidate();
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00055301 File Offset: 0x00053501
		// (set) Token: 0x06000F13 RID: 3859 RVA: 0x00055309 File Offset: 0x00053509
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x00055312 File Offset: 0x00053512
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x0005531A File Offset: 0x0005351A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x00055323 File Offset: 0x00053523
		// (set) Token: 0x06000F17 RID: 3863 RVA: 0x0005532B File Offset: 0x0005352B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x00055334 File Offset: 0x00053534
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0005533C File Offset: 0x0005353C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x00055345 File Offset: 0x00053545
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0005534D File Offset: 0x0005354D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00055358 File Offset: 0x00053558
		private void a(Control A_1)
		{
			A_1.GotFocus += this.a;
			A_1.LostFocus += this.b;
			A_1.ControlAdded += this.a;
			A_1.ControlRemoved += this.b;
			foreach (object obj in A_1.Controls)
			{
				Control a_ = (Control)obj;
				this.a(a_);
			}
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x000553FC File Offset: 0x000535FC
		private void b(Control A_1)
		{
			foreach (object obj in A_1.Controls)
			{
				Control a_ = (Control)obj;
				this.b(a_);
			}
			A_1.GotFocus -= this.a;
			A_1.LostFocus -= this.b;
			A_1.ControlAdded -= this.a;
			A_1.ControlRemoved -= this.b;
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x000554A0 File Offset: 0x000536A0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.c(true);
			}
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x000554B6 File Offset: 0x000536B6
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.c(base.ContainsFocus);
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x000554D1 File Offset: 0x000536D1
		private void a(object A_1, ControlEventArgs A_2)
		{
			this.a(A_2.Control);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x000554DF File Offset: 0x000536DF
		private void b(object A_1, ControlEventArgs A_2)
		{
			this.b(A_2.Control);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x000554F0 File Offset: 0x000536F0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			foreach (object obj in base.Controls)
			{
				Control a_ = (Control)obj;
				this.b(a_);
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00055568 File Offset: 0x00053768
		private void c()
		{
			this.a = new Container();
		}

		// Token: 0x04000550 RID: 1360
		internal bool a;

		// Token: 0x04000551 RID: 1361
		private UIPanelBase a;

		// Token: 0x04000552 RID: 1362
		private IContainer a;
	}
}
