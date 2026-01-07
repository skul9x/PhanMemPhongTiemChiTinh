using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.EditControls;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200015E RID: 350
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataSourceFieldsEditor : UITypeEditor
	{
		// Token: 0x06001D72 RID: 7538 RVA: 0x000B8DD8 File Offset: 0x000B6FD8
		private void a(UIComboBox A_1, string A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			if (A_4 && A_1.d() != null)
			{
				PropertyDescriptorCollection itemProperties = A_1.d().GetItemProperties();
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

		// Token: 0x06001D73 RID: 7539 RVA: 0x000B8ECC File Offset: 0x000B70CC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (!(context.Instance is UIComboBox))
					{
						return value;
					}
					UIComboBox uicomboBox = (UIComboBox)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(uicomboBox, (string)value, listBox, !uicomboBox.e());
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

		// Token: 0x06001D74 RID: 7540 RVA: 0x000B8F9C File Offset: 0x000B719C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x000B8FB2 File Offset: 0x000B71B2
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000C97 RID: 3223
		private IWindowsFormsEditorService a;
	}
}
