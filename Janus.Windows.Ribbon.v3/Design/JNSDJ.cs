using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000C6 RID: 198
	internal class JNSDJ : ComponentDesigner
	{
		// Token: 0x06000EAA RID: 3754 RVA: 0x0006296F File Offset: 0x00060B6F
		internal RibbonContextMenu a()
		{
			return base.Component as RibbonContextMenu;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x0006297C File Offset: 0x00060B7C
		internal Control a()
		{
			if (this.a != null && this.a.RootComponent is Control)
			{
				return this.a.RootComponent as Control;
			}
			return null;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000629AC File Offset: 0x00060BAC
		protected override void Dispose(bool disposing)
		{
			if (this.a() != null)
			{
				if (this.a().c() != null)
				{
					this.a().c().k();
				}
				this.a().Closed -= this.a;
			}
			this.b();
			if (this.a != null)
			{
				this.a.SelectionChanged -= this.d;
			}
			if (this.a != null)
			{
				this.a.Activated -= this.c;
				this.a.Deactivated -= this.b;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00062A58 File Offset: 0x00060C58
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a = (ISelectionService)this.GetService(typeof(ISelectionService));
			this.a = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			this.a.SelectionChanged += this.d;
			this.a.Activated += this.c;
			this.a.Deactivated += this.b;
			if (this.a() != null)
			{
				this.a().Closed += this.a;
				this.a().a = this;
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00062B12 File Offset: 0x00060D12
		private void a(object A_1, EventArgs A_2)
		{
			this.b();
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00062B1A File Offset: 0x00060D1A
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a().c() != null)
			{
				this.a().c().k();
			}
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00062B39 File Offset: 0x00060D39
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a().c() != null)
			{
				this.a().c().j();
			}
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00062B58 File Offset: 0x00060D58
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a() != null)
			{
				if (this.a.PrimarySelection == base.Component && this.a.SelectionCount == 1)
				{
					this.a();
					return;
				}
				if (this.a().c() != null && this.a().c().OnComponentSelected(this.a))
				{
					return;
				}
			}
			this.b();
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00062BC4 File Offset: 0x00060DC4
		private void a()
		{
			if (this.a == null)
			{
				this.a = new JNSAB(this.a().Site.Name, this.a().a);
				this.a.Height = ((JNSAG)this.a()).SmallItemHeight;
				if (this.a() != null)
				{
					this.a().Controls.Add(this.a);
					this.a().Controls.SetChildIndex(this.a, 0);
					this.a.Dock = DockStyle.Top;
					this.a().Show(this.a, new Point(5, this.a.Height));
				}
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00062C7B File Offset: 0x00060E7B
		private void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00062C98 File Offset: 0x00060E98
		internal void a(Component A_1, string A_2)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(A_1, TypeDescriptor.GetProperties(A_1)[A_2]);
				componentChangeService.OnComponentChanged(A_1, TypeDescriptor.GetProperties(A_1)[A_2], null, null);
			}
		}

		// Token: 0x040007C5 RID: 1989
		private ISelectionService a;

		// Token: 0x040007C6 RID: 1990
		private IDesignerHost a;

		// Token: 0x040007C7 RID: 1991
		private JNSAB a;
	}
}
