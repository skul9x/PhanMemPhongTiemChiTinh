using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000099 RID: 153
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FlagsEnumEditor : UITypeEditor
	{
		// Token: 0x06000B23 RID: 2851 RVA: 0x00044C64 File Offset: 0x00042E64
		private void a(object A_1, CheckedListBox A_2)
		{
			try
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
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00044D14 File Offset: 0x00042F14
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			object result;
			try
			{
				if (context != null && context.Instance != null && provider != null)
				{
					this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
					if (this.a != null)
					{
						if (value.GetType() == typeof(ThemedArea))
						{
							this.a = ThemedArea.None;
							this.b = ThemedArea.All;
						}
						else if (value.GetType() == typeof(OwnerDrawnArea))
						{
							this.a = OwnerDrawnArea.None;
							this.b = OwnerDrawnArea.All;
						}
						else if (value.GetType() == typeof(AllowItemDrag))
						{
							this.a = AllowItemDrag.None;
							this.b = AllowItemDrag.All;
						}
						CheckedListBox checkedListBox = new CheckedListBox();
						checkedListBox.CheckOnClick = true;
						checkedListBox.ItemCheck += this.a;
						this.a(value, checkedListBox);
						this.a.DropDownControl(checkedListBox);
						if (value.GetType() == typeof(DayOfWeek))
						{
							DayOfWeek dayOfWeek = (DayOfWeek)0;
							if (checkedListBox.CheckedItems.Count == 0)
							{
								dayOfWeek = DayOfWeek.Monday;
							}
							for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
							{
								dayOfWeek |= (DayOfWeek)checkedListBox.CheckedItems[i];
							}
							value = dayOfWeek;
						}
						else if (value.GetType() == typeof(ThemedArea))
						{
							ThemedArea themedArea = ThemedArea.None;
							for (int j = 0; j < checkedListBox.CheckedItems.Count; j++)
							{
								themedArea |= (ThemedArea)checkedListBox.CheckedItems[j];
							}
							value = themedArea;
						}
						else if (value.GetType() == typeof(AllowItemDrag))
						{
							AllowItemDrag allowItemDrag = AllowItemDrag.None;
							for (int k = 0; k < checkedListBox.CheckedItems.Count; k++)
							{
								allowItemDrag |= (AllowItemDrag)checkedListBox.CheckedItems[k];
							}
							value = allowItemDrag;
						}
						else if (value.GetType() == typeof(OwnerDrawnArea))
						{
							OwnerDrawnArea ownerDrawnArea = OwnerDrawnArea.None;
							for (int l = 0; l < checkedListBox.CheckedItems.Count; l++)
							{
								ownerDrawnArea |= (OwnerDrawnArea)checkedListBox.CheckedItems[l];
							}
							value = ownerDrawnArea;
						}
					}
				}
				result = value;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00044F9C File Offset: 0x0004319C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00044FB4 File Offset: 0x000431B4
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			CheckedListBox checkedListBox = (CheckedListBox)A_1;
			object obj = checkedListBox.Items[A_2.Index];
			if (obj.GetType() == typeof(ThemedArea) || obj.GetType() == typeof(AllowItemDrag) || obj.GetType() == typeof(OwnerDrawnArea))
			{
				if (JNSAP.a(this.b, obj, null) == 0)
				{
					if (A_2.NewValue == CheckState.Checked)
					{
						for (int i = 0; i < checkedListBox.Items.Count; i++)
						{
							if (JNSAP.a(checkedListBox.Items[i], this.a, null) == 0)
							{
								checkedListBox.SetItemChecked(i, false);
							}
							else if (JNSAP.a(checkedListBox.Items[i], this.b, null) != 0)
							{
								checkedListBox.SetItemChecked(i, true);
							}
						}
						return;
					}
				}
				else if (JNSAP.a(obj, this.a, null) == 0)
				{
					if (A_2.NewValue == CheckState.Checked)
					{
						for (int j = 0; j < checkedListBox.Items.Count; j++)
						{
							if (JNSAP.a(checkedListBox.Items[j], this.a, null) != 0)
							{
								checkedListBox.SetItemChecked(j, false);
							}
						}
						return;
					}
				}
				else
				{
					checkedListBox.SetItemChecked(0, false);
					checkedListBox.SetItemChecked(checkedListBox.Items.Count - 1, false);
				}
			}
		}

		// Token: 0x04000531 RID: 1329
		private object a;

		// Token: 0x04000532 RID: 1330
		private object b;

		// Token: 0x04000533 RID: 1331
		private IWindowsFormsEditorService a;
	}
}
