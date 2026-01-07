using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000E5 RID: 229
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FlagsEnumEditor : UITypeEditor
	{
		// Token: 0x06000F09 RID: 3849 RVA: 0x0006F7D0 File Offset: 0x0006D9D0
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

		// Token: 0x06000F0A RID: 3850 RVA: 0x0006F880 File Offset: 0x0006DA80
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
						else if (value.GetType() == typeof(AllowAppointmentDrag))
						{
							this.a = AllowAppointmentDrag.None;
							this.b = AllowAppointmentDrag.All;
						}
						else if (value.GetType() == typeof(OwnerDrawnArea))
						{
							this.a = OwnerDrawnArea.None;
							this.b = OwnerDrawnArea.All;
						}
						CheckedListBox checkedListBox = new CheckedListBox();
						checkedListBox.CheckOnClick = true;
						checkedListBox.ItemCheck += this.a;
						this.a(value, checkedListBox);
						this.a.DropDownControl(checkedListBox);
						if (value.GetType() == typeof(ScheduleDayOfWeek))
						{
							ScheduleDayOfWeek scheduleDayOfWeek = (ScheduleDayOfWeek)0;
							if (checkedListBox.CheckedItems.Count == 0)
							{
								scheduleDayOfWeek = ScheduleDayOfWeek.Monday;
							}
							for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
							{
								scheduleDayOfWeek |= (ScheduleDayOfWeek)checkedListBox.CheckedItems[i];
							}
							value = scheduleDayOfWeek;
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
						else if (value.GetType() == typeof(AllowAppointmentDrag))
						{
							AllowAppointmentDrag allowAppointmentDrag = AllowAppointmentDrag.None;
							for (int k = 0; k < checkedListBox.CheckedItems.Count; k++)
							{
								allowAppointmentDrag |= (AllowAppointmentDrag)checkedListBox.CheckedItems[k];
							}
							value = allowAppointmentDrag;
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

		// Token: 0x06000F0B RID: 3851 RVA: 0x0006FB0C File Offset: 0x0006DD0C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0006FB24 File Offset: 0x0006DD24
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			CheckedListBox checkedListBox = (CheckedListBox)A_1;
			object obj = checkedListBox.Items[A_2.Index];
			if (obj.GetType() == typeof(ThemedArea) || obj.GetType() == typeof(AllowAppointmentDrag) || obj.GetType() == typeof(OwnerDrawnArea))
			{
				if (JNSW.a(this.b, obj, null) == 0)
				{
					if (A_2.NewValue == CheckState.Checked)
					{
						for (int i = 0; i < checkedListBox.Items.Count; i++)
						{
							if (JNSW.a(checkedListBox.Items[i], this.a, null) == 0)
							{
								checkedListBox.SetItemChecked(i, false);
							}
							else if (JNSW.a(checkedListBox.Items[i], this.b, null) != 0)
							{
								checkedListBox.SetItemChecked(i, true);
							}
						}
						return;
					}
				}
				else if (JNSW.a(obj, this.a, null) == 0)
				{
					if (A_2.NewValue == CheckState.Checked)
					{
						for (int j = 0; j < checkedListBox.Items.Count; j++)
						{
							if (JNSW.a(checkedListBox.Items[j], this.a, null) != 0)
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

		// Token: 0x0400074A RID: 1866
		private object a;

		// Token: 0x0400074B RID: 1867
		private object b;

		// Token: 0x0400074C RID: 1868
		private IWindowsFormsEditorService a;
	}
}
