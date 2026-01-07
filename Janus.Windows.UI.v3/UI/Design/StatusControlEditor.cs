using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.StatusBar;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200011C RID: 284
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class StatusControlEditor : UITypeEditor
	{
		// Token: 0x06001C21 RID: 7201 RVA: 0x000B2C68 File Offset: 0x000B0E68
		private void a(Control A_1, Control A_2, ListBox A_3)
		{
			foreach (object obj in A_2.Controls)
			{
				Control control = (Control)obj;
				A_3.Items.Add(new ON(control, control.Name));
				if (A_1 == control)
				{
					A_3.SelectedIndex = A_3.Items.Count - 1;
				}
				this.a(A_1, control, A_3);
			}
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x000B2CF4 File Offset: 0x000B0EF4
		private void a(UIStatusBarPanel A_1, ListBox A_2)
		{
			A_2.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			Control control = JNSBD.b(A_1.a.a);
			if (A_1.a != null && control != null)
			{
				this.a(A_1.Control, control, A_2);
				if (A_1.Control == null)
				{
					A_2.SelectedIndex = 0;
				}
				else if (A_2.SelectedItem == null)
				{
					string name = A_1.Control.Name;
					if (name != null && name.Length > 0)
					{
						A_2.Items.Add(new ON(A_1.Control, name));
						A_2.SelectedIndex = A_2.Items.Count - 1;
					}
				}
			}
			A_2.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x000B2DAC File Offset: 0x000B0FAC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					UIStatusBarPanel a_ = (UIStatusBarPanel)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x000B2E35 File Offset: 0x000B1035
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x000B2E4B File Offset: 0x000B104B
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000B9B RID: 2971
		private IWindowsFormsEditorService a;
	}
}
