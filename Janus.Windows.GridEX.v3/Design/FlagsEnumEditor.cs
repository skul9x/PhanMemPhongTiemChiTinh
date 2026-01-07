using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001C2 RID: 450
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FlagsEnumEditor : UITypeEditor
	{
		// Token: 0x06001C8D RID: 7309 RVA: 0x000AA7B8 File Offset: 0x000A89B8
		private void a(object A_1, CheckedListBox A_2)
		{
			Type type = A_1.GetType();
			Array values = Enum.GetValues(type);
			for (int i = 0; i < values.Length; i++)
			{
				A_2.Items.Add(values.GetValue(i));
				if ((int)values.GetValue(i) != 0)
				{
					if (((int)A_1 & (int)values.GetValue(i)) == (int)values.GetValue(i))
					{
						A_2.SetItemChecked(i, true);
					}
				}
				else if ((int)A_1 == 0)
				{
					A_2.SetItemChecked(i, true);
				}
			}
			A_2.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x000AA848 File Offset: 0x000A8A48
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (value.GetType() == typeof(ColumnOwnerDrawnMode))
					{
						this.a = ColumnOwnerDrawnMode.None;
						this.b = ColumnOwnerDrawnMode.All;
					}
					else if (value.GetType() == typeof(GridEXOwnerDrawnArea))
					{
						this.a = GridEXOwnerDrawnArea.None;
						this.b = null;
					}
					else if (value.GetType() == typeof(ThemedArea))
					{
						this.a = ThemedArea.None;
						this.b = ThemedArea.All;
					}
					CheckedListBox checkedListBox = new CheckedListBox();
					checkedListBox.CheckOnClick = true;
					this.a(value, checkedListBox);
					checkedListBox.ItemCheck += this.a;
					this.a.DropDownControl(checkedListBox);
					if (value.GetType() == typeof(ColumnOwnerDrawnMode))
					{
						ColumnOwnerDrawnMode columnOwnerDrawnMode = ColumnOwnerDrawnMode.None;
						for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
						{
							columnOwnerDrawnMode |= (ColumnOwnerDrawnMode)checkedListBox.CheckedItems[i];
						}
						value = columnOwnerDrawnMode;
					}
					else if (value.GetType() == typeof(GridEXOwnerDrawnArea))
					{
						GridEXOwnerDrawnArea gridEXOwnerDrawnArea = GridEXOwnerDrawnArea.None;
						for (int j = 0; j < checkedListBox.CheckedItems.Count; j++)
						{
							gridEXOwnerDrawnArea |= (GridEXOwnerDrawnArea)checkedListBox.CheckedItems[j];
						}
						value = gridEXOwnerDrawnArea;
					}
					else if (value.GetType() == typeof(ThemedArea))
					{
						ThemedArea themedArea = ThemedArea.None;
						for (int k = 0; k < checkedListBox.CheckedItems.Count; k++)
						{
							themedArea |= (ThemedArea)checkedListBox.CheckedItems[k];
						}
						value = themedArea;
					}
				}
			}
			return value;
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000AAA32 File Offset: 0x000A8C32
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000AAA48 File Offset: 0x000A8C48
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			CheckedListBox checkedListBox = (CheckedListBox)A_1;
			object obj = checkedListBox.Items[A_2.Index];
			if (JNSDI.a(this.b, obj, null, true) == 0)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					for (int i = 0; i < checkedListBox.Items.Count; i++)
					{
						if (JNSDI.a(checkedListBox.Items[i], this.a, null, true) == 0)
						{
							checkedListBox.SetItemChecked(i, false);
						}
						else if (JNSDI.a(checkedListBox.Items[i], this.b, null, true) != 0)
						{
							checkedListBox.SetItemChecked(i, true);
						}
					}
					return;
				}
			}
			else if (JNSDI.a(obj, this.a, null, true) == 0)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					for (int j = 0; j < checkedListBox.Items.Count; j++)
					{
						if (JNSDI.a(checkedListBox.Items[j], this.a, null, true) != 0)
						{
							checkedListBox.SetItemChecked(j, false);
						}
					}
					return;
				}
			}
			else if (A_2.NewValue == CheckState.Unchecked)
			{
				for (int k = 0; k < checkedListBox.Items.Count; k++)
				{
					if (JNSDI.a(checkedListBox.Items[k], this.b, null, true) == 0)
					{
						checkedListBox.SetItemChecked(k, false);
					}
				}
			}
		}

		// Token: 0x04000C73 RID: 3187
		private object a;

		// Token: 0x04000C74 RID: 3188
		private object b;

		// Token: 0x04000C75 RID: 3189
		private IWindowsFormsEditorService a;
	}
}
