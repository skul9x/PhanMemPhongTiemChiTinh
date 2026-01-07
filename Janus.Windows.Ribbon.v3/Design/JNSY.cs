using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000078 RID: 120
	internal class JNSY : ComponentDesigner
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0004C1B0 File Offset: 0x0004A3B0
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒰᓛᓘᓞᓙ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0004C1EA File Offset: 0x0004A3EA
		private RibbonTab a()
		{
			return base.Component as RibbonTab;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0004C1F8 File Offset: 0x0004A3F8
		private void a(object A_1, EventArgs A_2)
		{
			this.a();
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			RibbonGroup ribbonGroup = designerHost.CreateComponent(typeof(RibbonGroup)) as RibbonGroup;
			ribbonGroup.Text = global::a.a("ᒰᓛᓘᓞᓙᒉ") + this.a().Groups.Count;
			this.a().Groups.Add(ribbonGroup);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0004C274 File Offset: 0x0004A474
		private void a()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒽᓎᓡᓝ")]);
				componentChangeService.OnComponentChanged(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒽᓎᓡᓝ")], null, null);
			}
		}
	}
}
