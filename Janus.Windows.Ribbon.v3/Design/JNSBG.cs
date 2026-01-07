using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000D1 RID: 209
	internal class JNSBG : ComponentDesigner, ITreeDesigner, IDesigner, IDisposable
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x00063D18 File Offset: 0x00061F18
		private DesignerVerb a()
		{
			string text = null;
			Component component = this.a();
			if (component != null && component.Site != null)
			{
				text = component.Site.Name;
			}
			if (text != null)
			{
				return new DesignerVerb(global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒐ") + text + global::a.a("ᒐ"), new EventHandler(this.a));
			}
			return null;
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00063D78 File Offset: 0x00061F78
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb designerVerb = this.a();
				if (designerVerb != null)
				{
					DesignerVerb[] value = new DesignerVerb[]
					{
						designerVerb
					};
					return new DesignerVerbCollection(value);
				}
				return base.Verbs;
			}
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00063DAC File Offset: 0x00061FAC
		private void a(object A_1, EventArgs A_2)
		{
			Component component = this.a();
			if (component != null)
			{
				ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
				selectionService.SetSelectedComponents(new ArrayList
				{
					component
				});
			}
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00063DF0 File Offset: 0x00061FF0
		private Component a()
		{
			if (base.Component is CommandBase)
			{
				CommandBase commandBase = base.Component as CommandBase;
				if (commandBase.j() != null && commandBase.j() is Component)
				{
					Component component = commandBase.j() as Component;
					if (component.Site != null)
					{
						return component;
					}
				}
			}
			return null;
		}
	}
}
