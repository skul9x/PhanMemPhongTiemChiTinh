using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.Common;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000053 RID: 83
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ColorSchemeEditor : UITypeEditor
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x00022880 File Offset: 0x00020A80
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

		// Token: 0x06000568 RID: 1384 RVA: 0x0002297C File Offset: 0x00020B7C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.PropertyDescriptor != null && context.Container != null)
			{
				try
				{
					this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
					if (this.a != null)
					{
						VisualStyleManager a_ = null;
						if (context.Instance is ISupportVisualStyles)
						{
							a_ = ((ISupportVisualStyles)context.Instance).VisualStyleManager;
						}
						ListBox listBox = new ListBox();
						listBox.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
						listBox.DisplayMember = global::a.a("ᒴᓎᓢ");
						listBox.MouseUp += this.a;
						this.a(a_, listBox, value);
						this.a.DropDownControl(listBox);
						if (listBox.SelectedItem == null)
						{
							return null;
						}
						value = ((DictionaryEntry)listBox.SelectedItem).Value;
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

		// Token: 0x06000569 RID: 1385 RVA: 0x00022A80 File Offset: 0x00020C80
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00022A96 File Offset: 0x00020C96
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x040002D1 RID: 721
		private IWindowsFormsEditorService a;
	}
}
