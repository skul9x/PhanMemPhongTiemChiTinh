using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x0200004C RID: 76
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	internal class JNSM : UITypeEditor
	{
		// Token: 0x06000478 RID: 1144 RVA: 0x00020D88 File Offset: 0x0001EF88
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

		// Token: 0x06000479 RID: 1145 RVA: 0x00020E18 File Offset: 0x0001F018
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
					if (value.GetType() == typeof(ThemedArea))
					{
						ThemedArea themedArea = ThemedArea.None;
						for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
						{
							themedArea |= (ThemedArea)checkedListBox.CheckedItems[i];
						}
						value = themedArea;
					}
					else if (value.GetType() == typeof(OwnerDrawnArea))
					{
						OwnerDrawnArea ownerDrawnArea = OwnerDrawnArea.None;
						for (int j = 0; j < checkedListBox.CheckedItems.Count; j++)
						{
							ownerDrawnArea |= (OwnerDrawnArea)checkedListBox.CheckedItems[j];
						}
						value = ownerDrawnArea;
					}
				}
			}
			return value;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00020F87 File Offset: 0x0001F187
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00020FA0 File Offset: 0x0001F1A0
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			CheckedListBox checkedListBox = (CheckedListBox)A_1;
			object obj = checkedListBox.Items[A_2.Index];
			if (JNSJ.a(this.b, obj, null) == 0)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					for (int i = 0; i < checkedListBox.Items.Count; i++)
					{
						if (JNSJ.a(checkedListBox.Items[i], this.a, null) == 0)
						{
							checkedListBox.SetItemChecked(i, false);
						}
						else if (JNSJ.a(checkedListBox.Items[i], this.b, null) != 0)
						{
							checkedListBox.SetItemChecked(i, true);
						}
					}
					return;
				}
			}
			else if (JNSJ.a(obj, this.a, null) == 0)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					for (int j = 0; j < checkedListBox.Items.Count; j++)
					{
						if (JNSJ.a(checkedListBox.Items[j], this.a, null) != 0)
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

		// Token: 0x040002B5 RID: 693
		private object a;

		// Token: 0x040002B6 RID: 694
		private object b;

		// Token: 0x040002B7 RID: 695
		private IWindowsFormsEditorService a;
	}
}
