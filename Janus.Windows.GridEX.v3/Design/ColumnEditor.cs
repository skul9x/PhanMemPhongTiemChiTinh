using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A6 RID: 422
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColumnEditor : UITypeEditor
	{
		// Token: 0x06001C11 RID: 7185 RVA: 0x000A89C4 File Offset: 0x000A6BC4
		private void a(ArrayList A_1, GridEXTable A_2, bool A_3, int A_4)
		{
			string text = new string(' ', A_4 * 4);
			if (A_3)
			{
				A_1.Add(new GridEXValueListItem(null, new string(' ', A_4 * 4 - 2) + global::a.a("ᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓄ") + A_2.Key + global::a.a("ᓆ")));
			}
			foreach (object obj in A_2.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				A_1.Add(new GridEXValueListItem(gridEXColumn, string.Concat(new object[]
				{
					text,
					global::a.a("ᓄ"),
					gridEXColumn.Index,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					gridEXColumn.Key,
					global::a.a("ᒐ")
				})));
			}
			if (this.a)
			{
				foreach (object obj2 in A_2.ChildTables)
				{
					GridEXTable a_ = (GridEXTable)obj2;
					this.a(A_1, a_, true, A_4 + 1);
				}
			}
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x000A8B24 File Offset: 0x000A6D24
		private void a(GridEXTable A_1, GridEXColumn A_2, ListBox A_3, bool A_4)
		{
			int num = -1;
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			ArrayList arrayList = new ArrayList();
			if (A_4)
			{
				arrayList.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			}
			if (A_1 != null)
			{
				this.a(arrayList, A_1, false, 0);
				if (this.a)
				{
					foreach (object obj in A_1.ChildTables)
					{
						GridEXTable gridEXTable = (GridEXTable)obj;
					}
				}
				A_3.DataSource = arrayList;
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

		// Token: 0x06001C13 RID: 7187 RVA: 0x000A8BF0 File Offset: 0x000A6DF0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					bool a_ = false;
					GridEXTable gridEXTable;
					if (context.Instance is GridEX)
					{
						a_ = true;
						gridEXTable = ((GridEX)context.Instance).RootTable;
					}
					else if (context.Instance is GridEXFormatCondition)
					{
						if (context.PropertyDescriptor.Name == global::a.a("ᒽᓊᓛᓐᓎᓝᒬᓘᓕᓞᓖᓗ"))
						{
							a_ = true;
						}
						gridEXTable = ((GridEXFormatCondition)context.Instance).Table;
					}
					else if (context.Instance is GridEXGroup)
					{
						gridEXTable = ((GridEXGroup)context.Instance).a();
						if (gridEXTable.AllowChildTableGroups == InheritableBoolean.Default && gridEXTable.GridEX.AllowChildTableGroups)
						{
							this.a = true;
						}
						else if (gridEXTable.AllowChildTableGroups == InheritableBoolean.True)
						{
							this.a = true;
						}
					}
					else if (context.Instance is GridEXSortKey)
					{
						gridEXTable = ((GridEXSortKey)context.Instance).a().a();
					}
					else if (context.Instance is GridEXGroupHeaderTotal)
					{
						a_ = true;
						gridEXTable = ((GridEXGroupHeaderTotal)context.Instance).a();
					}
					else
					{
						if (!(context.Instance is GridEXSelfReferencingSettings))
						{
							return value;
						}
						gridEXTable = ((GridEXSelfReferencingSettings)context.Instance).a();
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(gridEXTable, (GridEXColumn)value, listBox, a_);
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

		// Token: 0x06001C14 RID: 7188 RVA: 0x000A8DAF File Offset: 0x000A6FAF
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x000A8DC5 File Offset: 0x000A6FC5
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000BEB RID: 3051
		private IWindowsFormsEditorService a;

		// Token: 0x04000BEC RID: 3052
		private bool a;
	}
}
