using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000194 RID: 404
	public class InputMaskEditor : UITypeEditor
	{
		// Token: 0x06001BD6 RID: 7126 RVA: 0x000A6B34 File Offset: 0x000A4D34
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					JNSBF jnsbf = new JNSBF();
					jnsbf.CreateControl();
					if (context.Instance is GridEXColumn)
					{
						jnsbf.a(true);
						GridEXColumn gridEXColumn = (GridEXColumn)context.Instance;
						jnsbf.b(gridEXColumn.IncludeLiterals);
						jnsbf.a(gridEXColumn.MaskPrompt.ToString());
					}
					else if (context.Instance is MaskEdit)
					{
						jnsbf.a(false);
						MaskEdit maskEdit = (MaskEdit)context.Instance;
						jnsbf.b(maskEdit.IncludeLiterals);
						jnsbf.a(maskEdit.PromptChar.ToString());
					}
					else if (context.Instance is MaskedEditBox)
					{
						jnsbf.a(false);
						MaskedEditBox maskedEditBox = (MaskedEditBox)context.Instance;
						jnsbf.b(maskedEditBox.IncludeLiterals);
						jnsbf.a(maskedEditBox.PromptChar.ToString());
					}
					jnsbf.b((string)value);
					jnsbf.e();
					this.a.ShowDialog(jnsbf);
					if (jnsbf.DialogResult == DialogResult.OK)
					{
						if (context.Instance is GridEXColumn)
						{
							if (!jnsbf.h())
							{
								GridEXColumn gridEXColumn2 = (GridEXColumn)context.Instance;
								gridEXColumn2.IncludeLiterals = jnsbf.c();
								gridEXColumn2.MaskPrompt = char.Parse(jnsbf.d());
							}
						}
						else if (context.Instance is MaskEdit)
						{
							MaskEdit maskEdit2 = (MaskEdit)context.Instance;
							maskEdit2.IncludeLiterals = jnsbf.c();
							maskEdit2.PromptChar = char.Parse(jnsbf.d());
						}
						else if (context.Instance is MaskedEditBox)
						{
							MaskedEditBox maskedEditBox2 = (MaskedEditBox)context.Instance;
							maskedEditBox2.IncludeLiterals = jnsbf.c();
							maskedEditBox2.PromptChar = char.Parse(jnsbf.d());
						}
						return jnsbf.g();
					}
					return global::a.a("");
				}
			}
			return value;
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x000A6D4C File Offset: 0x000A4F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000BB9 RID: 3001
		private IWindowsFormsEditorService a;
	}
}
