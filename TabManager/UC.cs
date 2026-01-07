using System;
using System.Reflection;
using System.Windows.Forms;

namespace TabManager
{
	// Token: 0x02000002 RID: 2
	public class UC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002084 File Offset: 0x00000284
		public static bool RegisterTabManager(object _control)
		{
			try
			{
				Type type = _control.GetType();
				FieldInfo[] fields = type.GetFields(UC.flag);
				foreach (FieldInfo fieldInfo in fields)
				{
					try
					{
						object value = fieldInfo.GetValue(_control);
						if (value != null && value != DBNull.Value && (value.GetType().Equals(typeof(TextBox)) || value.GetType().Equals(typeof(ComboBox)) || value.GetType().Equals(typeof(ListBox)) || value.GetType().Equals(typeof(CheckedListBox)) || value.GetType().Equals(typeof(Button)) || value.GetType().Equals(typeof(RadioButton)) || value.GetType().Equals(typeof(CheckBox)) || value.GetType().Equals(typeof(DateTimePicker)) || value.GetType().Equals(typeof(DataGridView)) || value.GetType().Equals(typeof(DomainUpDown)) || value.GetType().Equals(typeof(ListView)) || value.GetType().Equals(typeof(NumericUpDown)) || value.GetType().Equals(typeof(TreeView))))
						{
							Control control = (Control)value;
							control.KeyDown += delegate(object sender, KeyEventArgs e)
							{
								Control control2 = sender as Control;
								if (e.KeyCode == Keys.Return)
								{
									SendKeys.Send("{tab}");
								}
							};
						}
					}
					catch
					{
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				return false;
			}
			return true;
		}

		// Token: 0x04000001 RID: 1
		private static BindingFlags flag = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField;
	}
}
