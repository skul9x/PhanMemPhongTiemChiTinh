using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200006E RID: 110
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataSourceFieldsEditor : UITypeEditor
	{
		// Token: 0x06001047 RID: 4167 RVA: 0x0006A47C File Offset: 0x0006867C
		private void a(MultiColumnCombo A_1, string A_2, ListBox A_3)
		{
			int num = -1;
			if (A_1.DropDownList.e() != null)
			{
				PropertyDescriptorCollection itemProperties = A_1.DropDownList.e().GetItemProperties();
				foreach (object obj in itemProperties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					if (!typeof(IList).IsAssignableFrom(propertyDescriptor.PropertyType))
					{
						A_3.Items.Add(propertyDescriptor.Name);
						if (propertyDescriptor.Name == A_2)
						{
							num = A_3.Items.Count - 1;
						}
					}
				}
			}
			A_3.Items.Add(global::a.a("ᒑᓗᓘᓗᓎᒒ"));
			if (num == -1)
			{
				A_3.SelectedIndex = A_3.Items.Count - 1;
			}
			else
			{
				A_3.SelectedIndex = num;
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x0006A574 File Offset: 0x00068774
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (!(context.Instance is MultiColumnCombo))
					{
						return value;
					}
					MultiColumnCombo a_ = (MultiColumnCombo)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (string)value, listBox);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedIndex == listBox.Items.Count - 1)
					{
						value = global::a.a("");
					}
					else
					{
						value = listBox.SelectedItem;
					}
				}
			}
			return value;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0006A638 File Offset: 0x00068838
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0006A64E File Offset: 0x0006884E
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x0400057A RID: 1402
		private IWindowsFormsEditorService a;
	}
}
