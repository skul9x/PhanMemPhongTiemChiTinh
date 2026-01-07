using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design.Designer;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001C7 RID: 455
	public class MultiColumnComboDesigner : EditBaseDesigner
	{
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x000AAD58 File Offset: 0x000A8F58
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), new EventHandler(this.b)),
					new DesignerVerb(global::a.a("ᒬᓘᓗᓏᓒᓐᓞᓛᓎᒉᒶᓞᓕᓝᓒᒬᓘᓕᓞᓖᓗᒬᓘᓖᓋᓘ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000AADB0 File Offset: 0x000A8FB0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.Control is MultiColumnCombo)
			{
				MultiColumnCombo multiColumnCombo = (MultiColumnCombo)this.Control;
				JNSG jnsg = new JNSG();
				if (jnsg.a(multiColumnCombo.DropDownList, this.Control.Container) == DialogResult.OK)
				{
					IComponentChangeService componentChangeService = (IComponentChangeService)this.Control.Site.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						componentChangeService.OnComponentChanged(this.Control, null, null, null);
					}
				}
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000AAE28 File Offset: 0x000A9028
		private void b(object A_1, EventArgs A_2)
		{
			JNSCA jnsca = new JNSCA();
			MultiColumnCombo a_ = (MultiColumnCombo)this.Control;
			jnsca.a(a_);
			if (jnsca.DialogResult == DialogResult.OK)
			{
				this.a();
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x000AAE60 File Offset: 0x000A9060
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒭᓎᓜᓒᓐᓗᒽᓒᓖᓎᒵᓊᓢᓘᓞᓝ")];
			base.RaiseComponentChanging(member);
			base.RaiseComponentChanged(member, null, global::a.a(""));
		}
	}
}
