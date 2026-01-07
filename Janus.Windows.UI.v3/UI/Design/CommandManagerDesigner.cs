using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000179 RID: 377
	public class CommandManagerDesigner : ComponentDesigner
	{
		// Token: 0x06001ECA RID: 7882 RVA: 0x000C2930 File Offset: 0x000C0B30
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				UICommandManager uicommandManager = (UICommandManager)base.Component;
				uicommandManager.e(new EventHandler(this.e));
				designerHost.Deactivated += this.a;
				designerHost.Activated += this.b;
				if (uicommandManager.ContainerControl == null && designerHost.RootComponent is ContainerControl)
				{
					uicommandManager.ContainerControl = (ContainerControl)designerHost.RootComponent;
				}
			}
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x000C29C8 File Offset: 0x000C0BC8
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			UICommandManager uicommandManager = base.Component as UICommandManager;
			if (uicommandManager != null)
			{
				uicommandManager.l();
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x000C29F4 File Offset: 0x000C0BF4
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.d)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.c))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x000C2A4C File Offset: 0x000C0C4C
		private void a(object A_1, EventArgs A_2)
		{
			if (base.Component != null)
			{
				UICommandManager uicommandManager = (UICommandManager)base.Component;
				foreach (object obj in uicommandManager.D())
				{
					JNSAV jnsav = (JNSAV)obj;
					jnsav.Hide();
				}
			}
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000C2AB8 File Offset: 0x000C0CB8
		private void b(object A_1, EventArgs A_2)
		{
			if (base.Component != null)
			{
				UICommandManager uicommandManager = (UICommandManager)base.Component;
				foreach (object obj in uicommandManager.D())
				{
					JNSAV jnsav = (JNSAV)obj;
					jnsav.Show();
				}
			}
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000C2B24 File Offset: 0x000C0D24
		private void c(object A_1, EventArgs A_2)
		{
			new JNSBT().a((UICommandManager)base.Component);
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000C2B3C File Offset: 0x000C0D3C
		private void d(object A_1, EventArgs A_2)
		{
			if (base.Component is UICommandManager)
			{
				JNSCS jnscs = new JNSCS();
				UICommandManager uicommandManager = (UICommandManager)base.Component;
				uicommandManager.a(true);
				jnscs.a(uicommandManager);
				if (jnscs.DialogResult == DialogResult.OK)
				{
					this.a();
				}
				uicommandManager.a(false);
			}
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000C2B8C File Offset: 0x000C0D8C
		private void a()
		{
			base.RaiseComponentChanging(null);
			base.RaiseComponentChanged(null, null, null);
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000C2B9E File Offset: 0x000C0D9E
		private void e(object A_1, EventArgs A_2)
		{
			this.a();
		}
	}
}
