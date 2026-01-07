using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200010F RID: 271
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class CategoriesEditor : UITypeEditor
	{
		// Token: 0x06001B54 RID: 6996 RVA: 0x000AF730 File Offset: 0x000AD930
		private void a(UICommandManager A_1, UICommandCategory A_2, ListBox A_3)
		{
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			A_3.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null)
			{
				for (int i = 0; i < A_1.Categories.Count; i++)
				{
					UICommandCategory uicommandCategory = A_1.Categories[i];
					A_3.Items.Add(new ON(uicommandCategory, uicommandCategory.CategoryName));
					if (A_2 == uicommandCategory)
					{
						num = A_3.Items.Count - 1;
					}
				}
			}
			if (num == -1)
			{
				A_3.SelectedIndex = 0;
			}
			else
			{
				A_3.SelectedIndex = num;
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x000AF7DC File Offset: 0x000AD9DC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (!(context.Instance is UICommand))
					{
						return value;
					}
					UICommandManager commandManager = ((UICommand)context.Instance).CommandManager;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(commandManager, (UICommandCategory)value, listBox);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedItem == null)
					{
						return null;
					}
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x000AF898 File Offset: 0x000ADA98
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000AF8AE File Offset: 0x000ADAAE
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000B5D RID: 2909
		private IWindowsFormsEditorService a;
	}
}
