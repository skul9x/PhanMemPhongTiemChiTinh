using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design.Designer;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000C0 RID: 192
	public class CheckedComboBoxDesigner : EditBaseDesigner
	{
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00081A30 File Offset: 0x0007FC30
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), new EventHandler(this.b)),
					new DesignerVerb(global::a.a("ᒬᓘᓗᓏᓒᓐᓞᓛᓎᒉᒬᓑᓎᓌᓔᓎᓍᒬᓘᓖᓋᓘᒫᓘᓡ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x00081A88 File Offset: 0x0007FC88
		private void a(object A_1, EventArgs A_2)
		{
			if (this.Control is CheckedComboBox)
			{
				CheckedComboBox checkedComboBox = (CheckedComboBox)this.Control;
				JNSG jnsg = new JNSG();
				if (jnsg.a(checkedComboBox.DropDownList, this.Control.Container) == DialogResult.OK)
				{
					IComponentChangeService componentChangeService = (IComponentChangeService)this.Control.Site.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						componentChangeService.OnComponentChanged(this.Control, null, null, null);
					}
				}
			}
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x00081B00 File Offset: 0x0007FD00
		private void b(object A_1, EventArgs A_2)
		{
			JNSCA jnsca = new JNSCA();
			CheckedComboBox a_ = (CheckedComboBox)this.Control;
			jnsca.a(a_);
			if (jnsca.DialogResult == DialogResult.OK)
			{
				this.a();
			}
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00081B38 File Offset: 0x0007FD38
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒭᓎᓜᓒᓐᓗᒽᓒᓖᓎᒵᓊᓢᓘᓞᓝ")];
			base.RaiseComponentChanging(member);
			base.RaiseComponentChanged(member, null, global::a.a(""));
		}
	}
}
