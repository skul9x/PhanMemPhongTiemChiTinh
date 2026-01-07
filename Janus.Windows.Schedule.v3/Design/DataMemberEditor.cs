using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000090 RID: 144
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataMemberEditor : UITypeEditor
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x000618D0 File Offset: 0x0005FAD0
		private void a(Schedule A_1, string A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			if (A_1 != null)
			{
				string[] array = A_1.az();
				foreach (string text in array)
				{
					A_3.Items.Add(text);
					if (string.Compare(A_2, text, true) == 0)
					{
						num = A_3.Items.Count - 1;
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

		// Token: 0x06000D39 RID: 3385 RVA: 0x00061964 File Offset: 0x0005FB64
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					Schedule a_ = null;
					bool a_2 = true;
					if (context.Instance is ScheduleField)
					{
						a_ = ((ScheduleField)context.Instance).Schedule;
					}
					this.a(a_, (string)value, listBox, a_2);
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

		// Token: 0x06000D3A RID: 3386 RVA: 0x00061A2F File Offset: 0x0005FC2F
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00061A45 File Offset: 0x0005FC45
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000616 RID: 1558
		private IWindowsFormsEditorService a;
	}
}
