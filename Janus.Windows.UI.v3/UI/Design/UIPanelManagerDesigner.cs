using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000005 RID: 5
	public class UIPanelManagerDesigner : ComponentDesigner
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x0000AC64 File Offset: 0x00008E64
		private void a(object A_1, PanelDragDropEventArgs A_2)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				this.a = designerHost.CreateTransaction(global::a.a("ᒭᓛᓊᓐᒉᒹᓊᓗᓎᓕᒉ") + A_2.Panel.Name);
			}
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				this.a(componentChangeService, false);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000ACD4 File Offset: 0x00008ED4
		private void a(object A_1, PanelActionCancelEventArgs A_2)
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SetSelectedComponents(new ArrayList
				{
					base.Component
				});
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000AD14 File Offset: 0x00008F14
		internal DesignerTransaction a(string A_1)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				return designerHost.CreateTransaction(A_1);
			}
			return null;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000AD43 File Offset: 0x00008F43
		internal void a(UIPanelBase A_1, UIPanelBase A_2)
		{
			if (this.a != null)
			{
				this.a(true);
				this.a.Commit();
				this.a = null;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000AD68 File Offset: 0x00008F68
		internal void a(bool A_1)
		{
			try
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					this.a(componentChangeService, A_1);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), global::a.a("ᒮᓛᓛᓘᓛᒉᓒᓗᒉᒷᓘᓝᓒᓏᓢᒬᓑᓊᓗᓐᓎ"));
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000ADC4 File Offset: 0x00008FC4
		private void a(IComponentChangeService A_1, bool A_2)
		{
			if (!A_2)
			{
				A_1.OnComponentChanging(this.a, null);
				return;
			}
			A_1.OnComponentChanged(this.a, null, null, null);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		internal void a(string A_1, UIPanelBase A_2)
		{
			if (A_1.Length > 0 && this.a == null)
			{
				this.a = this.a(A_1);
			}
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(A_2, null);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000AE34 File Offset: 0x00009034
		internal void b(string A_1, UIPanelBase A_2)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanged(A_2, null, null, null);
			}
			if (this.a != null && this.a.Description == A_1)
			{
				this.a.Commit();
				this.a = null;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000AE94 File Offset: 0x00009094
		internal void a()
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SetSelectedComponents(new ArrayList
				{
					this.a
				});
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000AED4 File Offset: 0x000090D4
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a = (UIPanelManager)base.Component;
			this.a.a(this);
			this.a.PanelStartDrag += this.a;
			this.a.PanelDrop += this.a;
			this.a.PanelAutoHideChanging += this.b;
			this.a.PanelAutoHideChanged += this.a;
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				designerHost.LoadComplete += this.b;
				if (!designerHost.Loading)
				{
					this.b(true);
				}
				foreach (object obj in base.Component.Site.Container.Components)
				{
					IComponent component2 = (IComponent)obj;
					if (component2 != this.a && component2 is UIPanelManager)
					{
						throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓘᓗᓎᒉᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᓌᓊᓗᒉᓋᓎᒉᓞᓜᓎᓍᒉᓒᓗᒉᓊᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
					}
				}
				if (this.a.ContainerControl == null && designerHost.RootComponent is Control)
				{
					this.a.ContainerControl = (Control)designerHost.RootComponent;
				}
				designerHost.Deactivated += this.c;
				designerHost.Activated += this.d;
				ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
				if (selectionService != null)
				{
					selectionService.SelectionChanging += this.a;
				}
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000B098 File Offset: 0x00009298
		private void b(object A_1, PanelActionCancelEventArgs A_2)
		{
			this.a();
			if (this.b == null)
			{
				this.a = A_2.Panel;
				this.b = this.a(global::a.a("ᒹᓊᓗᓎᓕᒉᒪᓞᓝᓘᒱᓒᓍᓎ"));
			}
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_2.Panel).Find(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎ"), true);
				if (propertyDescriptor != null)
				{
					componentChangeService.OnComponentChanging(A_2.Panel, propertyDescriptor);
				}
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000B11C File Offset: 0x0000931C
		private void a(object A_1, PanelActionEventArgs A_2)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_2.Panel).Find(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎ"), true);
				if (propertyDescriptor != null)
				{
					componentChangeService.OnComponentChanged(A_2.Panel, propertyDescriptor, !A_2.Panel.AutoHide, A_2.Panel.AutoHide);
				}
			}
			if (this.b != null && A_2.Panel == this.a)
			{
				this.b.Commit();
				this.b = null;
				this.a = null;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000B1C0 File Offset: 0x000093C0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.D() != null)
			{
				this.a.D().EndDrag(true);
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000B1E0 File Offset: 0x000093E0
		internal bool a()
		{
			if (!this.a)
			{
				return false;
			}
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			return designerHost != null && (!(designerHost.RootComponent is Control) || !((Control)designerHost.RootComponent).Disposing);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000B234 File Offset: 0x00009434
		internal void b(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000B23D File Offset: 0x0000943D
		private void b(object A_1, EventArgs A_2)
		{
			this.b(true);
			if (this.a.c())
			{
				this.a.N();
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000B260 File Offset: 0x00009460
		private void c(object A_1, EventArgs A_2)
		{
			UIPanelBase[] floatingPanels = this.a.FloatingPanels;
			foreach (UIPanelBase uipanelBase in floatingPanels)
			{
				if (uipanelBase.a != null)
				{
					uipanelBase.a.Visible = false;
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000B2A4 File Offset: 0x000094A4
		private void d(object A_1, EventArgs A_2)
		{
			UIPanelBase[] floatingPanels = this.a.FloatingPanels;
			foreach (UIPanelBase uipanelBase in floatingPanels)
			{
				if (!uipanelBase.Closed && uipanelBase.a != null)
				{
					uipanelBase.a.Visible = true;
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B2F0 File Offset: 0x000094F0
		public override DesignerVerbCollection Verbs
		{
			get
			{
				return new DesignerVerbCollection
				{
					new DesignerVerb(global::a.a("ᒹᓊᓗᓎᓕᒉᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.h)),
					new DesignerVerb(global::a.a("ᒪᓍᓍᒉᒹᓊᓗᓎᓕᒉᓀᓒᓣᓊᓛᓍᒗᒗᒗ"), new EventHandler(this.i)),
					new DesignerVerb(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒉᒹᓊᓗᓎᓕᓜᒗᒗᒗ"), new EventHandler(this.f)),
					new DesignerVerb(global::a.a("ᒬᓕᓘᓜᓎᓍᒉᒹᓊᓗᓎᓕᓜᒗᒗᒗ"), new EventHandler(this.g)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.e))
				};
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000B3AE File Offset: 0x000095AE
		private void e(object A_1, EventArgs A_2)
		{
			new JNSBT().a((UIPanelManager)base.Component);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000B3C8 File Offset: 0x000095C8
		private void f(object A_1, EventArgs A_2)
		{
			if (base.Component is UIPanelManager)
			{
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				DesignerTransaction designerTransaction = null;
				if (designerHost != null)
				{
					designerTransaction = designerHost.CreateTransaction(global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒉᒹᓊᓗᓎᓕᓜ"));
					this.a(false);
				}
				JNSO jnso = new JNSO();
				jnso.a((UIPanelManager)base.Component);
				if (jnso.DialogResult == DialogResult.OK)
				{
					this.a(true);
					if (designerTransaction != null)
					{
						designerTransaction.Commit();
						return;
					}
				}
				else if (designerTransaction != null)
				{
					designerTransaction.Cancel();
				}
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B450 File Offset: 0x00009650
		private void g(object A_1, EventArgs A_2)
		{
			if (base.Component is UIPanelManager)
			{
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				DesignerTransaction designerTransaction = null;
				if (designerHost != null)
				{
					designerTransaction = designerHost.CreateTransaction(global::a.a("ᒬᓕᓘᓜᓎᓍᒉᒹᓊᓗᓎᓕᓜ"));
					this.a(false);
				}
				JNSO jnso = new JNSO();
				jnso.b((UIPanelManager)base.Component);
				if (jnso.DialogResult == DialogResult.OK)
				{
					this.a(true);
					if (designerTransaction != null)
					{
						designerTransaction.Commit();
						return;
					}
				}
				else if (designerTransaction != null)
				{
					designerTransaction.Cancel();
				}
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000B4D8 File Offset: 0x000096D8
		private void h(object A_1, EventArgs A_2)
		{
			try
			{
				if (base.Component is UIPanelManager)
				{
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					DesignerTransaction designerTransaction = null;
					if (designerHost != null)
					{
						designerTransaction = designerHost.CreateTransaction(global::a.a("ᒹᓊᓗᓎᓕᒉᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ"));
						this.a(false);
					}
					JNSCS jnscs = new JNSCS();
					jnscs.a((UIPanelManager)base.Component);
					if (jnscs.DialogResult == DialogResult.OK)
					{
						this.a(true);
						if (designerTransaction != null)
						{
							designerTransaction.Commit();
						}
					}
					else if (designerTransaction != null)
					{
						designerTransaction.Cancel();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), global::a.a("ᒸᓗᒬᓞᓜᓝᓘᓖᓒᓣᓎ"));
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000B58C File Offset: 0x0000978C
		private void i(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				try
				{
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					DesignerTransaction designerTransaction = null;
					if (designerHost != null)
					{
						designerTransaction = designerHost.CreateTransaction(global::a.a("ᒪᓍᓍᒉᒹᓊᓗᓎᓕ"));
						this.a(false);
					}
					AddPanelWizard addPanelWizard = new AddPanelWizard();
					UIPanelBase uipanelBase = addPanelWizard.a(this.a);
					if (uipanelBase != null)
					{
						if (uipanelBase.Container == null)
						{
							this.a.Container.Add(uipanelBase, uipanelBase.Name);
							if (uipanelBase is UIPanel)
							{
								this.a.Container.Add(((UIPanel)uipanelBase).InnerContainer, uipanelBase.Name + global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
							}
						}
						if (uipanelBase.ContainerCaptionControl != null && uipanelBase.ContainerCaptionControl.Container == null)
						{
							this.a.Container.Add(uipanelBase.ContainerCaptionControl, uipanelBase.Name + global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
						}
						this.a(true);
						if (designerTransaction != null)
						{
							designerTransaction.Commit();
						}
					}
					else if (designerTransaction != null)
					{
						designerTransaction.Cancel();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
		}

		// Token: 0x0400006B RID: 107
		private UIPanelManager a;

		// Token: 0x0400006C RID: 108
		private DesignerTransaction a;

		// Token: 0x0400006D RID: 109
		private DesignerTransaction b;

		// Token: 0x0400006E RID: 110
		private UIPanelBase a;

		// Token: 0x0400006F RID: 111
		private bool a;
	}
}
