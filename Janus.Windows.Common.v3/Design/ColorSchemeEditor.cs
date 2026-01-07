using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Common.Design
{
	// Token: 0x0200003B RID: 59
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeEditor : UITypeEditor
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0001C754 File Offset: 0x0001B754
		private void a(VisualStyleManager A_1, ListBox A_2, object A_3)
		{
			A_2.Items.Add(new DictionaryEntry(global::a.a("ᒑᓗᓘᓗᓎᒒ"), null));
			if (A_1 != null && A_1.ColorSchemes.Count > 0)
			{
				int num = -1;
				foreach (object obj in A_1.ColorSchemes)
				{
					JanusColorScheme janusColorScheme = (JanusColorScheme)obj;
					if (janusColorScheme.Name.Length > 0)
					{
						A_2.Items.Add(new DictionaryEntry(janusColorScheme.Name, janusColorScheme.Name));
						if (A_3 != null && string.Compare((string)A_3, janusColorScheme.Name) == 0)
						{
							num = A_2.Items.Count - 1;
						}
					}
				}
				if (num != -1)
				{
					A_2.SelectedIndex = num;
				}
				else
				{
					A_2.SelectedIndex = 0;
				}
			}
			A_2.BorderStyle = BorderStyle.None;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0001C850 File Offset: 0x0001B850
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.PropertyDescriptor != null && context.Container != null)
			{
				try
				{
					this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
					if (this.a != null)
					{
						if (!(context.Instance is VisualStyleManager))
						{
							return value;
						}
						VisualStyleManager a_ = (VisualStyleManager)context.Instance;
						ListBox listBox = new ListBox();
						listBox.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
						listBox.DisplayMember = global::a.a("ᒴᓎᓢ");
						listBox.MouseUp += this.a;
						this.a(a_, listBox, value);
						this.a.DropDownControl(listBox);
						if (listBox.SelectedItem != null)
						{
							value = ((DictionaryEntry)listBox.SelectedItem).Value;
						}
						else
						{
							value = global::a.a("");
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
				return value;
			}
			return value;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0001C960 File Offset: 0x0001B960
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0001C976 File Offset: 0x0001B976
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x040002B4 RID: 692
		private IWindowsFormsEditorService a;
	}
}
