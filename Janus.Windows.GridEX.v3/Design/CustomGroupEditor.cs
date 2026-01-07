using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001C9 RID: 457
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class CustomGroupEditor : UITypeEditor
	{
		// Token: 0x06001CA4 RID: 7332 RVA: 0x000AAF34 File Offset: 0x000A9134
		private void a(ArrayList A_1, GridEXTable A_2)
		{
			foreach (object obj in A_2.CustomGroups)
			{
				GridEXCustomGroup gridEXCustomGroup = (GridEXCustomGroup)obj;
				A_1.Add(new GridEXValueListItem(gridEXCustomGroup, string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					gridEXCustomGroup.Index,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					gridEXCustomGroup.Key,
					global::a.a("ᒐ")
				})));
			}
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x000AAFE0 File Offset: 0x000A91E0
		private void a(GridEXTable A_1, GridEXCustomGroup A_2, ListBox A_3)
		{
			int selectedIndex = -1;
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null)
			{
				this.a(arrayList, A_1);
			}
			A_3.DataSource = arrayList;
			A_3.BindingContext = new BindingContext();
			if (A_2 != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					if (((GridEXValueListItem)arrayList[i]).Value == A_2)
					{
						selectedIndex = i;
						break;
					}
				}
			}
			A_3.SelectedIndex = selectedIndex;
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x000AB074 File Offset: 0x000A9274
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					GridEXTable a_;
					if (context.Instance is GridEXGroup)
					{
						a_ = ((GridEXGroup)context.Instance).a();
					}
					else
					{
						if (!(context.Instance is GridEXColumn))
						{
							return value;
						}
						a_ = ((GridEXColumn)context.Instance).Table;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (GridEXCustomGroup)value, listBox);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedIndex == -1)
					{
						value = null;
					}
					else
					{
						value = ((GridEXValueListItem)listBox.SelectedItem).Value;
					}
				}
			}
			return value;
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000AB155 File Offset: 0x000A9355
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x000AB16B File Offset: 0x000A936B
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000C83 RID: 3203
		private IWindowsFormsEditorService a;
	}
}
