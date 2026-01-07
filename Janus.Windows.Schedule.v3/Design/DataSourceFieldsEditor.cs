using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000093 RID: 147
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataSourceFieldsEditor : UITypeEditor
	{
		// Token: 0x06000D49 RID: 3401 RVA: 0x00061E34 File Offset: 0x00060034
		private void a(Schedule A_1, string A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			if (A_4 && A_1.P() != null)
			{
				PropertyDescriptorCollection itemProperties = A_1.P().GetItemProperties();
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

		// Token: 0x06000D4A RID: 3402 RVA: 0x00061F28 File Offset: 0x00060128
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (!(context.Instance is Schedule))
					{
						return value;
					}
					Schedule schedule = (Schedule)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(schedule, (string)value, listBox, !schedule.T());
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

		// Token: 0x06000D4B RID: 3403 RVA: 0x00061FF8 File Offset: 0x000601F8
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0006200E File Offset: 0x0006020E
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x0400061C RID: 1564
		private IWindowsFormsEditorService a;
	}
}
