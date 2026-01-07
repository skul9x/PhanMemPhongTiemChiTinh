using System;
using System.ComponentModel.Design;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000025 RID: 37
	public class VisualStyleManagerDesigner : ComponentDesigner
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0001A8E0 File Offset: 0x000198E0
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒬᓘᓗᓏᓒᓐᓞᓛᓎᒉᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒶᓊᓗᓊᓐᓎᓛᒗᒗᒗ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0001A91C File Offset: 0x0001991C
		private void a(object A_1, EventArgs A_2)
		{
			VisualStyleManager visualStyleManager = base.Component as VisualStyleManager;
			if (visualStyleManager != null)
			{
				JNSD jnsd = new JNSD();
				if (jnsd.a(visualStyleManager, (IDesignerHost)this.GetService(typeof(IDesignerHost))) == DialogResult.OK)
				{
					base.RaiseComponentChanged(null, null, null);
				}
				jnsd.Dispose();
			}
		}
	}
}
