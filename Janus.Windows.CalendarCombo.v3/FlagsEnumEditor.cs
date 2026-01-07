using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200003F RID: 63
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FlagsEnumEditor : UITypeEditor
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00015084 File Offset: 0x00013284
		protected virtual void SetEditorProps(object value, CheckedListBox editor)
		{
			Type type = value.GetType();
			Array values = Enum.GetValues(type);
			for (int i = 0; i < values.Length; i++)
			{
				editor.Items.Add(values.GetValue(i));
				if ((int)values.GetValue(i) != 0)
				{
					if (((int)value & (int)values.GetValue(i)) == (int)values.GetValue(i))
					{
						editor.SetItemChecked(i, true);
					}
				}
				else if ((int)value == 0)
				{
					editor.SetItemChecked(i, true);
				}
			}
			editor.BorderStyle = BorderStyle.None;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00015114 File Offset: 0x00013314
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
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
					CheckedListBox checkedListBox = new CheckedListBox();
					checkedListBox.CheckOnClick = true;
					checkedListBox.ItemCheck += this.a;
					this.SetEditorProps(value, checkedListBox);
					this.a.DropDownControl(checkedListBox);
					if (value.GetType() == typeof(ThemedArea))
					{
						ThemedArea themedArea = ThemedArea.None;
						for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
						{
							themedArea |= (ThemedArea)checkedListBox.CheckedItems[i];
						}
						value = themedArea;
					}
				}
			}
			return value;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00015203 File Offset: 0x00013403
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001521C File Offset: 0x0001341C
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			CheckedListBox checkedListBox = (CheckedListBox)A_1;
			object obj = checkedListBox.Items[A_2.Index];
			if (JNSN.a(this.b, obj, null, Application.CurrentCulture) == 0)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					for (int i = 0; i < checkedListBox.Items.Count; i++)
					{
						if (JNSN.a(checkedListBox.Items[i], this.a, null, Application.CurrentCulture) == 0)
						{
							checkedListBox.SetItemChecked(i, false);
						}
						else if (JNSN.a(checkedListBox.Items[i], this.b, null, Application.CurrentCulture) != 0)
						{
							checkedListBox.SetItemChecked(i, true);
						}
					}
					return;
				}
			}
			else if (JNSN.a(obj, this.a, null, Application.CurrentCulture) == 0)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					for (int j = 0; j < checkedListBox.Items.Count; j++)
					{
						if (JNSN.a(checkedListBox.Items[j], this.a, null, Application.CurrentCulture) != 0)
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

		// Token: 0x040001E4 RID: 484
		private object a;

		// Token: 0x040001E5 RID: 485
		private object b;

		// Token: 0x040001E6 RID: 486
		private IWindowsFormsEditorService a;
	}
}
