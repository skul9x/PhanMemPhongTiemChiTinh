using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000BB RID: 187
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class JNSX : UITypeEditor
	{
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x000805AA File Offset: 0x0007E7AA
		public override bool IsDropDownResizable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x000805B0 File Offset: 0x0007E7B0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					JNSJ jnsj = new JNSJ();
					jnsj.Width = 200;
					jnsj.a(true);
					jnsj.a(context.Container);
					if (!(context.Instance is CheckedComboBox))
					{
						return value;
					}
					CheckedComboBox checkedComboBox = (CheckedComboBox)context.Instance;
					if (string.Compare(context.PropertyDescriptor.Name, global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), true) == 0)
					{
						jnsj.a(checkedComboBox.DropDownDataSource);
						jnsj.c(checkedComboBox.DropDownDataMember);
					}
					else
					{
						if (string.Compare(context.PropertyDescriptor.Name, global::a.a("ᒿᓊᓕᓞᓎᓜᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), true) != 0)
						{
							return value;
						}
						jnsj.a(checkedComboBox.ValuesDataSource);
						jnsj.c(checkedComboBox.ValuesDataMember);
					}
					jnsj.a(new EventHandler(this.a));
					this.a.DropDownControl(jnsj);
					value = jnsj.k();
				}
			}
			return value;
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x000806D0 File Offset: 0x0007E8D0
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x000806E6 File Offset: 0x0007E8E6
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000764 RID: 1892
		private IWindowsFormsEditorService a;
	}
}
