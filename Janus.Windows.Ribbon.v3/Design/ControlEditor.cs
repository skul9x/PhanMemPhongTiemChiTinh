using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000088 RID: 136
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ControlEditor : UITypeEditor
	{
		// Token: 0x06000C43 RID: 3139 RVA: 0x00051208 File Offset: 0x0004F408
		private void a(Control A_1, Control A_2, ListBox A_3, Control A_4)
		{
			foreach (object obj in A_2.Controls)
			{
				Control control = (Control)obj;
				if (control != A_4)
				{
					string name = control.Name;
					if (name != null && name.Length > 0)
					{
						A_3.Items.Add(new DictionaryEntry(name, control));
						if (A_1 == control)
						{
							A_3.SelectedIndex = A_3.Items.Count - 1;
						}
						this.a(A_1, control, A_3, A_4);
					}
				}
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000512AC File Offset: 0x0004F4AC
		private void a(ContainerControlCommand A_1, ListBox A_2)
		{
			A_2.Items.Add(new DictionaryEntry(global::a.a("ᒑᓗᓘᓗᓎᒒ"), null));
			Control control = null;
			if (A_1.Ribbon != null)
			{
				control = A_1.Ribbon.Parent;
			}
			else if (A_1.c() != null)
			{
				control = A_1.c().FindForm();
				if (control == null)
				{
					control = A_1.c().Parent;
				}
			}
			else if (A_1.a != null && A_1.a.a is RibbonContextMenu)
			{
				Form form = JNSDL.a(((RibbonContextMenu)A_1.a.a).SourceControl);
				control = form;
			}
			if (control != null)
			{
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
						A_2.Items.Add(new DictionaryEntry(name, A_1.Control));
						A_2.SelectedIndex = A_2.Items.Count - 1;
					}
				}
			}
			A_2.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000513C8 File Offset: 0x0004F5C8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ListBox listBox = new ListBox();
					listBox.DisplayMember = global::a.a("ᒴᓎᓢ");
					listBox.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
					listBox.MouseUp += this.a;
					if (!(context.Instance is ContainerControlCommand))
					{
						throw new InvalidOperationException();
					}
					ContainerControlCommand a_ = (ContainerControlCommand)context.Instance;
					this.a(a_, listBox);
					this.a.DropDownControl(listBox);
					if (listBox.SelectedItem != null)
					{
						value = ((DictionaryEntry)listBox.SelectedItem).Value;
					}
				}
			}
			return value;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0005149D File Offset: 0x0004F69D
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x000514B3 File Offset: 0x0004F6B3
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x0400064E RID: 1614
		private IWindowsFormsEditorService a;
	}
}
