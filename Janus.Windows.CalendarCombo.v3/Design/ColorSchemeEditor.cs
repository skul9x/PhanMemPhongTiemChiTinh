using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo.Design
{
	// Token: 0x02000002 RID: 2
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ColorSchemeEditor : UITypeEditor
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002148 File Offset: 0x00000348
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

		// Token: 0x06000003 RID: 3 RVA: 0x00002244 File Offset: 0x00000444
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

		// Token: 0x06000004 RID: 4 RVA: 0x00002348 File Offset: 0x00000548
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000235E File Offset: 0x0000055E
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000001 RID: 1
		private IWindowsFormsEditorService a;
	}
}
