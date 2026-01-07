using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000189 RID: 393
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class TableFilterConditionEditor : UITypeEditor
	{
		// Token: 0x06001B4B RID: 6987 RVA: 0x000A2050 File Offset: 0x000A0250
		private void a(GridEXTable A_1, IFilterCondition A_2, ListBox A_3)
		{
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			A_3.Items.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			A_3.Items.Add(new GridEXValueListItem(new object(), global::a.a("ᒬᓞᓜᓝᓘᓖᒗᒗᒗ")));
			if (A_1.FilterCondition is GridEXFilterCondition)
			{
				A_3.SelectedIndex = 1;
			}
			else if (A_1.FilterCondition == null)
			{
				A_3.SelectedIndex = 0;
			}
			foreach (object obj in A_1.StoredFilters)
			{
				GridEXStoredFilter gridEXStoredFilter = (GridEXStoredFilter)obj;
				A_3.Items.Add(new GridEXValueListItem(gridEXStoredFilter, string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1.StoredFilters.IndexOf(gridEXStoredFilter),
					global::a.a("ᓆᒉᒖᒉᒐ"),
					gridEXStoredFilter.Key,
					global::a.a("ᒐ")
				})));
				if (A_1.FilterCondition == gridEXStoredFilter)
				{
					A_3.SelectedIndex = A_3.Items.Count - 1;
				}
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000A21A0 File Offset: 0x000A03A0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				try
				{
					this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
					if (this.a != null)
					{
						GridEXTable gridEXTable = (GridEXTable)context.Instance;
						ListBox listBox = new ListBox();
						listBox.MouseUp += this.a;
						this.a(gridEXTable, gridEXTable.FilterCondition, listBox);
						this.a.DropDownControl(listBox);
						if (listBox.SelectedIndex == 1)
						{
							JNSDX jnsdx = new JNSDX();
							jnsdx.Text = global::a.a("ᒽᓊᓋᓕᓎᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
							jnsdx.a(gridEXTable);
							if (gridEXTable.FilterCondition is GridEXFilterCondition)
							{
								jnsdx.a(((GridEXFilterCondition)gridEXTable.FilterCondition).Clone());
							}
							else
							{
								jnsdx.a(new GridEXFilterCondition());
							}
							if (this.a.ShowDialog(jnsdx) == DialogResult.OK)
							{
								value = jnsdx.a();
							}
						}
						else
						{
							value = ((GridEXValueListItem)listBox.SelectedItem).Value;
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
			return value;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000A22CC File Offset: 0x000A04CC
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000A22E2 File Offset: 0x000A04E2
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000B61 RID: 2913
		private IWindowsFormsEditorService a;
	}
}
