using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.TimeLine.Design.Designer;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000CC RID: 204
	public class TimeLineDesigner : ControlDesigner
	{
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00049518 File Offset: 0x00047718
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.c)),
					new DesignerVerb(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒯᓒᓎᓕᓍᓜ"), new EventHandler(this.b)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0004958E File Offset: 0x0004778E
		private void a(object A_1, EventArgs A_2)
		{
			new JNSAS().a((TimeLine)this.Control);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x000495A8 File Offset: 0x000477A8
		private void b(object A_1, EventArgs A_2)
		{
			if (this.Control is TimeLine)
			{
				TimeLine timeLine = (TimeLine)this.Control;
				if (timeLine.Fields.Count > 0 && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᓏᓒᓎᓕᓍᓜᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
				{
					return;
				}
				timeLine.RetrieveFields();
				this.a();
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00049608 File Offset: 0x00047808
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TimeLineDesignerDialog timeLineDesignerDialog = new TimeLineDesignerDialog();
				timeLineDesignerDialog.a((TimeLine)this.Control);
				if (timeLineDesignerDialog.DialogResult == DialogResult.OK)
				{
					this.a();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0004965C File Offset: 0x0004785C
		private void a()
		{
			if (this.Control != null)
			{
				PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
				IComponentChangeService componentChangeService = (IComponentChangeService)this.Control.Site.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanged(this.Control, member, null, ((TimeLine)this.Control).LayoutData);
				}
			}
		}
	}
}
