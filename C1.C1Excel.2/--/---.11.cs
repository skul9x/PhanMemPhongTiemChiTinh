using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace \u0017\u0004\u0002
{
	// Token: 0x020000AE RID: 174
	internal class \u0019\u0004\u0002
	{
		// Token: 0x0600069A RID: 1690 RVA: 0x00034CB4 File Offset: 0x000314B4
		private static void \u0082\u0005\u0002()
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			\u0019\u0004\u0002.\u0001 = new Hashtable();
			\u0019\u0004\u0002.\u0002 = new Hashtable();
			\u0019\u0004\u0002.\u0003 = new Hashtable();
			\u0019\u0004\u0002.\u0004 = new Hashtable();
			\u0088\u0004\u0002.\u0082\u0005\u0002(\u0019\u0004\u0002.\u0001, \u0019\u0004\u0002.\u0002, \u0019\u0004\u0002.\u0003, \u0019\u0004\u0002.\u0004, currentCulture.Name);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00034D10 File Offset: 0x00031510
		internal static string \u0083\u0005\u0002(string key)
		{
			if (\u0019\u0004\u0002.\u0001 == null)
			{
				\u0019\u0004\u0002.\u0082\u0005\u0002();
			}
			return (string)\u0019\u0004\u0002.\u0001[key];
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00034D30 File Offset: 0x00031530
		internal static string \u0084\u0005\u0002(string key)
		{
			if (\u0019\u0004\u0002.\u0002 == null)
			{
				\u0019\u0004\u0002.\u0082\u0005\u0002();
			}
			return (string)\u0019\u0004\u0002.\u0002[key];
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00034D50 File Offset: 0x00031550
		internal static string \u0086\u0005\u0002(string key)
		{
			if (\u0019\u0004\u0002.\u0003 == null)
			{
				\u0019\u0004\u0002.\u0082\u0005\u0002();
			}
			string text = (string)\u0019\u0004\u0002.\u0003[key];
			if (text == null)
			{
				return key;
			}
			return text;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00034D80 File Offset: 0x00031580
		internal static void \u0087\u0005\u0002(Control frm, IContainer components)
		{
			if (\u0019\u0004\u0002.\u0004 == null)
			{
				\u0019\u0004\u0002.\u0082\u0005\u0002();
			}
			if (\u0019\u0004\u0002.\u0004 != null && \u0019\u0004\u0002.\u0004.Contains(frm.Name))
			{
				Hashtable ht = (Hashtable)\u0019\u0004\u0002.\u0004[frm.Name];
				\u0019\u0004\u0002.\u0089\u0005\u0002(frm, components, ht);
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00034DD0 File Offset: 0x000315D0
		internal static void \u0088\u0005\u0002(Control frm, IContainer components, object[] miscObjects)
		{
			if (\u0019\u0004\u0002.\u0004 == null)
			{
				\u0019\u0004\u0002.\u0082\u0005\u0002();
			}
			if (\u0019\u0004\u0002.\u0004 != null)
			{
				Type type = frm.GetType();
				string key = frm.Name;
				for (;;)
				{
					if (\u0019\u0004\u0002.\u0004.Contains(key))
					{
						Hashtable ht = (Hashtable)\u0019\u0004\u0002.\u0004[key];
						\u0019\u0004\u0002.\u0089\u0005\u0002(frm, components, ht);
						if (miscObjects != null)
						{
							foreach (object obj in miscObjects)
							{
								\u0019\u0004\u0002.\u008B\u0005\u0002(obj, ht);
							}
						}
					}
					type = type.BaseType;
					if (!typeof(Control).IsAssignableFrom(type))
					{
						break;
					}
					key = type.FullName.Replace(type.Namespace + ".", string.Empty);
				}
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00034E8C File Offset: 0x0003168C
		internal static void \u0088\u0005\u0002(Control frm, IContainer components)
		{
			\u0019\u0004\u0002.\u0088\u0005\u0002(frm, components, null);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00034E98 File Offset: 0x00031698
		internal static void \u0089\u0005\u0002(Control ctl, IContainer components, Hashtable ht)
		{
			string text = \u0019\u0004\u0002.\u0091\u0005\u0002(ctl.Text, ht);
			if (text != null)
			{
				ctl.Text = text;
			}
			if (ctl.ContextMenu != null)
			{
				\u0019\u0004\u0002.\u008A\u0005\u0002(ctl.ContextMenu.MenuItems, ht);
			}
			if (ctl is UserControl && components == null)
			{
				foreach (FieldInfo fieldInfo in ctl.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
				{
					if (fieldInfo.FieldType == typeof(ToolTip))
					{
						ToolTip component = fieldInfo.GetValue(ctl) as ToolTip;
						if (components == null)
						{
							components = new Container();
						}
						components.Add(component);
					}
				}
			}
			if (components != null)
			{
				foreach (object obj in components.Components)
				{
					IComponent component2 = (IComponent)obj;
					ToolTip toolTip = component2 as ToolTip;
					if (toolTip != null)
					{
						text = toolTip.GetToolTip(ctl);
						text = \u0019\u0004\u0002.\u0091\u0005\u0002(text, ht);
						if (text != null)
						{
							toolTip.SetToolTip(ctl, text);
						}
					}
				}
			}
			if (ctl is LinkLabel)
			{
				text = ctl.Text;
				LinkLabel linkLabel = null;
				if (ctl is LinkLabel)
				{
					linkLabel = (LinkLabel)ctl;
				}
				int num = text.IndexOf('<');
				int num2 = text.IndexOf('>');
				if (num > -1 && num2 > -1 && num2 > num)
				{
					text = text.Replace("<", "");
					text = text.Replace(">", "");
					linkLabel.Text = text;
					linkLabel.LinkArea = new LinkArea(num, num2 - num - 1);
				}
				else
				{
					linkLabel.LinkArea = new LinkArea(0, text.Length);
				}
			}
			if (ctl is ToolBar)
			{
				foreach (object obj2 in ((ToolBar)ctl).Buttons)
				{
					ToolBarButton toolBarButton = (ToolBarButton)obj2;
					text = \u0019\u0004\u0002.\u0091\u0005\u0002(toolBarButton.Text, ht);
					if (text != null)
					{
						toolBarButton.Text = text;
					}
					text = \u0019\u0004\u0002.\u0091\u0005\u0002(toolBarButton.ToolTipText, ht);
					if (text != null)
					{
						toolBarButton.ToolTipText = text;
					}
					if (toolBarButton.DropDownMenu != null && toolBarButton.DropDownMenu.MenuItems != null)
					{
						\u0019\u0004\u0002.\u008A\u0005\u0002(toolBarButton.DropDownMenu.MenuItems, ht);
					}
				}
			}
			if (ctl is ToolStrip)
			{
				\u0019\u0004\u0002.\u0090\u0005\u0002(((ToolStrip)ctl).Items, ht);
			}
			if (ctl is StatusStrip)
			{
				\u0019\u0004\u0002.\u0090\u0005\u0002(((StatusStrip)ctl).Items, ht);
			}
			if (ctl is TabPage)
			{
				TabPage tabPage = (TabPage)ctl;
				text = \u0019\u0004\u0002.\u0091\u0005\u0002(tabPage.ToolTipText, ht);
				if (text != null)
				{
					tabPage.ToolTipText = text;
				}
			}
			Form form = ctl as Form;
			if (form != null && form.Menu != null)
			{
				\u0019\u0004\u0002.\u008A\u0005\u0002(form.Menu.MenuItems, ht);
			}
			DataGrid dataGrid = ctl as DataGrid;
			if (dataGrid != null)
			{
				\u0019\u0004\u0002.\u008E\u0005\u0002(dataGrid.TableStyles, ht);
			}
			foreach (object obj3 in ctl.Controls)
			{
				Control ctl2 = (Control)obj3;
				\u0019\u0004\u0002.\u0089\u0005\u0002(ctl2, components, ht);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000351F0 File Offset: 0x000319F0
		internal static void \u008A\u0005\u0002(Menu.MenuItemCollection items, Hashtable ht)
		{
			foreach (object obj in items)
			{
				MenuItem menuItem = (MenuItem)obj;
				string text = \u0019\u0004\u0002.\u0091\u0005\u0002(menuItem.Text, ht);
				if (text != null)
				{
					menuItem.Text = text;
				}
				if (menuItem.MenuItems != null)
				{
					\u0019\u0004\u0002.\u008A\u0005\u0002(menuItem.MenuItems, ht);
				}
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00035268 File Offset: 0x00031A68
		private static void \u008B\u0005\u0002(object obj, Hashtable ht)
		{
			if (obj is ContextMenu)
			{
				\u0019\u0004\u0002.\u008A\u0005\u0002(((ContextMenu)obj).MenuItems, ht);
				return;
			}
			if (obj is ListView.ColumnHeaderCollection)
			{
				\u0019\u0004\u0002.\u008C\u0005\u0002((ListView.ColumnHeaderCollection)obj, ht);
				return;
			}
			if (obj is FileDialog)
			{
				\u0019\u0004\u0002.\u008D\u0005\u0002((FileDialog)obj, ht);
				return;
			}
			if (obj is IList)
			{
				\u0019\u0004\u0002.\u0092\u0005\u0002((IList)obj, ht);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000352D0 File Offset: 0x00031AD0
		private static void \u008C\u0005\u0002(ListView.ColumnHeaderCollection headers, Hashtable ht)
		{
			if (headers != null)
			{
				foreach (object obj in headers)
				{
					ColumnHeader columnHeader = (ColumnHeader)obj;
					string text = \u0019\u0004\u0002.\u0091\u0005\u0002(columnHeader.Text, ht);
					if (text != null)
					{
						columnHeader.Text = text;
					}
				}
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00035338 File Offset: 0x00031B38
		private static void \u008D\u0005\u0002(FileDialog dialog, Hashtable ht)
		{
			if (dialog != null)
			{
				string text = \u0019\u0004\u0002.\u0091\u0005\u0002(dialog.Title, ht);
				if (text != null)
				{
					dialog.Title = text;
				}
				text = \u0019\u0004\u0002.\u0091\u0005\u0002(dialog.Filter, ht);
				if (text != null)
				{
					dialog.Filter = text;
				}
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00035378 File Offset: 0x00031B78
		private static void \u008E\u0005\u0002(GridTableStylesCollection styles, Hashtable ht)
		{
			if (styles != null)
			{
				foreach (object obj in styles)
				{
					DataGridTableStyle dataGridTableStyle = (DataGridTableStyle)obj;
					\u0019\u0004\u0002.\u008F\u0005\u0002(dataGridTableStyle.GridColumnStyles, ht);
				}
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000353D4 File Offset: 0x00031BD4
		private static void \u008F\u0005\u0002(GridColumnStylesCollection styles, Hashtable ht)
		{
			if (styles != null)
			{
				foreach (object obj in styles)
				{
					DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)obj;
					string text = \u0019\u0004\u0002.\u0091\u0005\u0002(dataGridColumnStyle.HeaderText, ht);
					if (text != null)
					{
						dataGridColumnStyle.HeaderText = text;
					}
				}
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0003543C File Offset: 0x00031C3C
		private static void \u0090\u0005\u0002(ToolStripItemCollection tsic, Hashtable ht)
		{
			if (tsic != null)
			{
				foreach (object obj in tsic)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					string text = \u0019\u0004\u0002.\u0091\u0005\u0002(toolStripItem.Text, ht);
					if (text != null)
					{
						toolStripItem.Text = text;
					}
					text = \u0019\u0004\u0002.\u0091\u0005\u0002(toolStripItem.ToolTipText, ht);
					if (text != null)
					{
						toolStripItem.ToolTipText = text;
					}
					if (toolStripItem is ToolStripDropDownItem)
					{
						\u0019\u0004\u0002.\u0090\u0005\u0002(((ToolStripDropDownItem)toolStripItem).DropDownItems, ht);
					}
					else if (toolStripItem is ToolStripComboBox)
					{
						\u0019\u0004\u0002.\u0092\u0005\u0002(((ToolStripComboBox)toolStripItem).Items, ht);
					}
				}
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000354F4 File Offset: 0x00031CF4
		internal static string \u0091\u0005\u0002(string key, Hashtable ht)
		{
			if (!string.IsNullOrEmpty(key))
			{
				return (string)ht[key];
			}
			return null;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0003550C File Offset: 0x00031D0C
		private static void \u0092\u0005\u0002(IList list, Hashtable ht)
		{
			if (list != null && !list.IsReadOnly)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string text = list[i] as string;
					if (text != null)
					{
						text = \u0019\u0004\u0002.\u0091\u0005\u0002(text, ht);
						if (text != null)
						{
							list[i] = text;
						}
					}
				}
			}
		}

		// Token: 0x04000636 RID: 1590
		private static Hashtable \u0001;

		// Token: 0x04000637 RID: 1591
		private static Hashtable \u0002;

		// Token: 0x04000638 RID: 1592
		private static Hashtable \u0003;

		// Token: 0x04000639 RID: 1593
		private static Hashtable \u0004;
	}
}
