using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200008A RID: 138
	public class ScheduleDesigner : ControlDesigner
	{
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0005F03C File Offset: 0x0005D23C
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.c)),
					new DesignerVerb(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒯᓒᓎᓕᓍᓜ"), new EventHandler(this.a)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.b))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0005F0B4 File Offset: 0x0005D2B4
		private void a(object A_1, EventArgs A_2)
		{
			if (this.Control is Schedule)
			{
				Schedule schedule = (Schedule)this.Control;
				if (schedule.Fields.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓏᓒᓎᓕᓍᓜᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᑳᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
				{
					return;
				}
				schedule.RetrieveFields();
				this.a();
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0005F114 File Offset: 0x0005D314
		private void b(object A_1, EventArgs A_2)
		{
			new JNSE().a((Schedule)this.Control);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0005F12C File Offset: 0x0005D32C
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				JNSD jnsd = new JNSD();
				jnsd.a((Schedule)this.Control);
				if (jnsd.DialogResult == DialogResult.OK)
				{
					this.a();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0005F180 File Offset: 0x0005D380
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this.Control)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")];
			base.RaiseComponentChanging(member);
			base.RaiseComponentChanged(member, Color.Empty, this.Control.BackColor);
		}
	}
}
