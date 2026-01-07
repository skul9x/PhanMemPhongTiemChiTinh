using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000CE RID: 206
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FieldEditor : UITypeEditor
	{
		// Token: 0x06000C44 RID: 3140 RVA: 0x00049760 File Offset: 0x00047960
		private void a(TimeLine A_1, TimeLineField A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			if (A_1 != null)
			{
				foreach (object obj in A_1.Fields)
				{
					TimeLineField timeLineField = (TimeLineField)obj;
					A_3.Items.Add(new ObjectName(timeLineField, string.Concat(new object[]
					{
						global::a.a("ᓄ"),
						timeLineField.Index,
						global::a.a("ᓆᒉᒖᒉᒐ"),
						timeLineField.Key,
						global::a.a("ᒐ")
					})));
					if (timeLineField == A_2)
					{
						num = A_3.Items.Count - 1;
					}
				}
			}
			if (A_4)
			{
				A_3.Items.Add(new ObjectName(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			}
			if (num == -1)
			{
				if (A_4)
				{
					A_3.SelectedIndex = A_3.Items.Count - 1;
				}
			}
			else
			{
				A_3.SelectedIndex = num;
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0004987C File Offset: 0x00047A7C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					bool a_ = false;
					TimeLine timeLine;
					if (context.Instance is TimeLineFormatCondition)
					{
						if (context.PropertyDescriptor.Name == global::a.a("ᒽᓊᓛᓐᓎᓝᒯᓒᓎᓕᓍ"))
						{
							a_ = true;
						}
						timeLine = ((TimeLineFormatCondition)context.Instance).TimeLine;
					}
					else if (context.Instance is TimeLineGroup)
					{
						timeLine = ((TimeLineGroup)context.Instance).TimeLine;
					}
					else
					{
						if (!(context.Instance is TimeLineGroupHeaderTotal))
						{
							return value;
						}
						timeLine = ((TimeLineGroupHeaderTotal)context.Instance).TimeLine;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(timeLine, (TimeLineField)value, listBox, a_);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedIndex == -1)
					{
						value = null;
					}
					else
					{
						value = ((ObjectName)listBox.SelectedItem).Object;
					}
				}
			}
			return value;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0004999E File Offset: 0x00047B9E
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x000499B4 File Offset: 0x00047BB4
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x040005CD RID: 1485
		private IWindowsFormsEditorService a;
	}
}
