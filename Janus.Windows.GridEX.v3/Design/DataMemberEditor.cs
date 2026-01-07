using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A4 RID: 420
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataMemberEditor : UITypeEditor
	{
		// Token: 0x06001C09 RID: 7177 RVA: 0x000A86D0 File Offset: 0x000A68D0
		private void a(GridEXTable A_1, string A_2, ListBox A_3, bool A_4, bool A_5)
		{
			int num = -1;
			if (A_1 != null)
			{
				PropertyDescriptor[] array = A_1.a(A_4, A_5);
				if (array != null)
				{
					foreach (PropertyDescriptor propertyDescriptor in array)
					{
						A_3.Items.Add(propertyDescriptor.Name);
						if (string.Compare(A_2, propertyDescriptor.Name, true) == 0)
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

		// Token: 0x06001C0A RID: 7178 RVA: 0x000A8778 File Offset: 0x000A6978
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					GridEXTable gridEXTable = null;
					bool a_ = true;
					bool a_2 = false;
					if (context.Instance is GridEXColumn)
					{
						GridEXColumn gridEXColumn = (GridEXColumn)context.Instance;
						gridEXTable = gridEXColumn.Table;
						if (gridEXColumn.MultipleValues)
						{
							a_2 = true;
							a_ = false;
						}
					}
					else if (context.Instance is GridEXSelfReferencingSettings)
					{
						gridEXTable = ((GridEXSelfReferencingSettings)context.Instance).a();
						if (string.Compare(context.PropertyDescriptor.Name, global::a.a("ᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛ"), true) == 0)
						{
							a_ = false;
							a_2 = true;
						}
					}
					else if (context.Instance is GridEXTable)
					{
						gridEXTable = (GridEXTable)context.Instance;
						if (context.PropertyDescriptor.Name == global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"))
						{
							a_ = false;
							a_2 = true;
							gridEXTable = gridEXTable.ParentTable;
						}
					}
					else if (context.Instance is GridEXDropDown)
					{
						gridEXTable = ((GridEX)context.Instance).RootTable;
					}
					this.a(gridEXTable, (string)value, listBox, a_, a_2);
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

		// Token: 0x06001C0B RID: 7179 RVA: 0x000A8900 File Offset: 0x000A6B00
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000A8916 File Offset: 0x000A6B16
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000BEA RID: 3050
		private IWindowsFormsEditorService a;
	}
}
