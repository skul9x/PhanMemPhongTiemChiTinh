using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200011A RID: 282
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ControlEditor : UITypeEditor
	{
		// Token: 0x06001BC3 RID: 7107 RVA: 0x000B12C4 File Offset: 0x000AF4C4
		private void a(Control A_1, Control A_2, ListBox A_3, Control A_4)
		{
			foreach (object obj in A_2.Controls)
			{
				Control control = (Control)obj;
				if (control.GetType() != typeof(UIRebar) && control.GetType() != typeof(UICommandBar) && control != A_4)
				{
					string name = control.Name;
					if (name != null && name.Length > 0)
					{
						A_3.Items.Add(new ON(control, name));
						if (A_1 == control)
						{
							A_3.SelectedIndex = A_3.Items.Count - 1;
						}
						this.a(A_1, control, A_3, A_4);
					}
				}
			}
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000B138C File Offset: 0x000AF58C
		private void a(UICommand A_1, ListBox A_2)
		{
			A_2.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1.CommandManager != null)
			{
				Control control = A_1.CommandManager.z();
				if (control == null)
				{
					control = A_1.CommandManager.ContainerControl;
				}
				this.a(A_1.Control, control, A_2, null);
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

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000B1450 File Offset: 0x000AF650
		private void a(UIPager A_1, ListBox A_2)
		{
			A_2.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			Control control = A_1.FindForm();
			if (control == null)
			{
				control = JNSBD.b(A_1);
			}
			if (A_1.FindForm() != null)
			{
				this.a(A_1.ChildControl, control, A_2, A_1);
				if (A_1.ChildControl == null)
				{
					A_2.SelectedIndex = 0;
				}
				else if (A_2.SelectedItem == null)
				{
					string name = A_1.ChildControl.Name;
					if (name != null && name.Length > 0)
					{
						A_2.Items.Add(new ON(A_1.ChildControl, name));
						A_2.SelectedIndex = A_2.Items.Count - 1;
					}
				}
			}
			A_2.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000B1504 File Offset: 0x000AF704
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					if (context.Instance is UICommand)
					{
						UICommand uicommand = (UICommand)context.Instance;
						if (uicommand.CommandType != CommandType.ControlContainer && uicommand.CommandType != CommandType.ControlPopup)
						{
							return null;
						}
						this.a(uicommand, listBox);
					}
					else
					{
						if (!(context.Instance is UIPager))
						{
							throw new InvalidOperationException();
						}
						UIPager a_ = (UIPager)context.Instance;
						this.a(a_, listBox);
					}
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000B15E6 File Offset: 0x000AF7E6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000B15FC File Offset: 0x000AF7FC
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000B7D RID: 2941
		private IWindowsFormsEditorService a;
	}
}
