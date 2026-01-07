using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.EditControls;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200012F RID: 303
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class AssociatedCommandEditor : UITypeEditor
	{
		// Token: 0x06001C91 RID: 7313 RVA: 0x000B5980 File Offset: 0x000B3B80
		private void a(UIContextMenu A_1, string A_2, ListBox A_3)
		{
			int num = -1;
			A_3.Items.Add(new ON(global::a.a(""), global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in A_1.Commands)
				{
					UICommand uicommand = (UICommand)obj;
					A_3.Items.Add(new ON(uicommand.Key, uicommand.Key));
					foreach (object obj2 in A_1.Commands)
					{
						UICommand uicommand2 = (UICommand)obj2;
						if (string.Compare(A_2, uicommand2.Key, true, invariantCulture) == 0)
						{
							num = A_3.Items.Count - 1;
						}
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

		// Token: 0x06001C92 RID: 7314 RVA: 0x000B5AB0 File Offset: 0x000B3CB0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					UIContextMenu a_ = null;
					object obj;
					if (context.Instance is ICustomTypeDescriptor)
					{
						obj = ((ICustomTypeDescriptor)context.Instance).GetPropertyOwner(context.PropertyDescriptor);
					}
					else
					{
						obj = context.Instance;
					}
					if (obj is UIButton)
					{
						a_ = ((UIButton)obj).DropDownContextMenu;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (string)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000B5B84 File Offset: 0x000B3D84
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000B5B9A File Offset: 0x000B3D9A
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000BF4 RID: 3060
		private IWindowsFormsEditorService a;
	}
}
