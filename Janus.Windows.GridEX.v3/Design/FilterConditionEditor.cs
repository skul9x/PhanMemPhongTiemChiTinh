using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Data;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A1 RID: 417
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class FilterConditionEditor : UITypeEditor
	{
		// Token: 0x06001BFD RID: 7165 RVA: 0x000A824C File Offset: 0x000A644C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				try
				{
					GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)value;
					if (gridEXFilterCondition != null)
					{
						gridEXFilterCondition = gridEXFilterCondition.Clone();
					}
					JNSDX jnsdx = new JNSDX();
					jnsdx.a(gridEXFilterCondition);
					GridEXCustomGroupRow gridEXCustomGroupRow = context.Instance as GridEXCustomGroupRow;
					if (gridEXCustomGroupRow != null)
					{
						jnsdx.a(gridEXCustomGroupRow.a());
					}
					else if (context.Instance is GridEXGroupHeaderTotal)
					{
						jnsdx.a(((GridEXGroupHeaderTotal)context.Instance).a());
					}
					else
					{
						GridEXStoredFilter gridEXStoredFilter = context.Instance as GridEXStoredFilter;
						if (gridEXStoredFilter != null)
						{
							jnsdx.a(gridEXStoredFilter.a());
						}
						else
						{
							jnsdx.a((GridEXTable)((IConditionOwner)context.Instance).Table);
						}
					}
					jnsdx.Text = context.PropertyDescriptor.Name;
					jnsdx.ShowDialog();
					if (jnsdx.DialogResult == DialogResult.OK)
					{
						value = jnsdx.a();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
			return value;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000A8358 File Offset: 0x000A6558
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}
	}
}
