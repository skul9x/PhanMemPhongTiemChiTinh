using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000069 RID: 105
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class DropDownEditor : UITypeEditor
	{
		// Token: 0x06001022 RID: 4130 RVA: 0x00069ED0 File Offset: 0x000680D0
		private void a(GridEXColumn A_1, ListBox A_2)
		{
			GridEX gridEX = A_1.GridEX;
			A_2.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			int num = -1;
			if (gridEX != null)
			{
				foreach (object obj in gridEX.DropDowns)
				{
					GridEXDropDown gridEXDropDown = (GridEXDropDown)obj;
					A_2.Items.Add(new GridEXValueListItem(gridEXDropDown, gridEXDropDown.Key));
					if (gridEXDropDown == A_1.DropDown)
					{
						num = A_2.Items.Count - 1;
					}
				}
			}
			A_2.Items.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (num == -1)
			{
				A_2.SelectedIndex = A_2.Items.Count - 1;
			}
			else
			{
				A_2.SelectedIndex = num;
			}
			A_2.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00069FB4 File Offset: 0x000681B4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a((GridEXColumn)context.Instance, listBox);
					this.a.DropDownControl(listBox);
					value = ((GridEXValueListItem)listBox.SelectedItem).Value;
				}
			}
			return value;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0006A03B File Offset: 0x0006823B
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0006A051 File Offset: 0x00068251
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x0400056F RID: 1391
		private IWindowsFormsEditorService a;
	}
}
