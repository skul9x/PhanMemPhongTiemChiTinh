using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200011D RID: 285
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ContextMenuEditor : UITypeEditor
	{
		// Token: 0x06001C27 RID: 7207 RVA: 0x000B2E68 File Offset: 0x000B1068
		private void a(UICommandManager A_1, ListBox A_2, Component A_3)
		{
			A_2.Items.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null && A_1.ContextMenus.Count > 0)
			{
				int num = -1;
				UIContextMenu contextMenu = A_1.GetContextMenu(A_3);
				string text = null;
				if (contextMenu != null && contextMenu.Key.Length > 0)
				{
					text = contextMenu.Key;
				}
				foreach (object obj in A_1.ContextMenus)
				{
					UIContextMenu uicontextMenu = (UIContextMenu)obj;
					if (uicontextMenu.Key.Length > 0)
					{
						A_2.Items.Add(new ON(uicontextMenu, uicontextMenu.Key));
						if (text != null && string.Compare(text, uicontextMenu.Key) == 0)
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

		// Token: 0x06001C28 RID: 7208 RVA: 0x000B2F78 File Offset: 0x000B1178
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.PropertyDescriptor != null && context.Container != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					string text = context.PropertyDescriptor.DisplayName;
					char[] array = new char[1];
					array.SetValue(' ', 0);
					int num = text.LastIndexOfAny(array);
					text = text.Substring(num + 1);
					bool flag = false;
					if (context.PropertyDescriptor.DisplayName == global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞ"))
					{
						flag = true;
					}
					foreach (object obj in context.Container.Components)
					{
						IComponent component = (IComponent)obj;
						if (component != null && component is UICommandManager)
						{
							UICommandManager uicommandManager = (UICommandManager)component;
							if (uicommandManager != null && (flag || string.Compare(uicommandManager.Site.Name, text) == 0))
							{
								ListBox listBox = new ListBox();
								listBox.MouseUp += this.a;
								this.a(uicommandManager, listBox, (Component)context.Instance);
								this.a.DropDownControl(listBox);
								if (listBox.SelectedItem != null)
								{
									value = ((ON)listBox.SelectedItem).Object;
								}
							}
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x000B3104 File Offset: 0x000B1304
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x000B311A File Offset: 0x000B131A
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000B9C RID: 2972
		private IWindowsFormsEditorService a;
	}
}
