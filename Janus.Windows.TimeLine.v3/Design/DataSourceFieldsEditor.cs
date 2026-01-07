using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000D5 RID: 213
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataSourceFieldsEditor : UITypeEditor
	{
		// Token: 0x06000C61 RID: 3169 RVA: 0x0004A1A0 File Offset: 0x000483A0
		private void a(TimeLine A_1, string A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			if (A_4 && A_1.m() != null)
			{
				PropertyDescriptorCollection itemProperties = A_1.m().GetItemProperties();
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

		// Token: 0x06000C62 RID: 3170 RVA: 0x0004A294 File Offset: 0x00048494
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (!(context.Instance is TimeLine))
					{
						return value;
					}
					TimeLine timeLine = (TimeLine)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(timeLine, (string)value, listBox, !timeLine.s());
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

		// Token: 0x06000C63 RID: 3171 RVA: 0x0004A364 File Offset: 0x00048564
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0004A37A File Offset: 0x0004857A
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x040005D6 RID: 1494
		private IWindowsFormsEditorService a;
	}
}
