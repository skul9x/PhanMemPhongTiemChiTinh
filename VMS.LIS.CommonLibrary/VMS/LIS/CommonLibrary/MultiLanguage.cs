using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000060 RID: 96
	public class MultiLanguage
	{
		// Token: 0x060003BC RID: 956 RVA: 0x0001EF78 File Offset: 0x0001D178
		public static string GetText(string Language, string VnText, string EnText)
		{
			string result;
			if (Language.ToUpper() == "VN")
			{
				result = VnText;
			}
			else
			{
				result = EnText;
			}
			return result;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001EFA8 File Offset: 0x0001D1A8
		public static void SetLanguage(string Language, Control ctrMain, string sDLLName, SqlConnection gv_oSqlCnn)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
			{
				"SELECT * FROM Sys_MULTILANGUAGE WHERE sFormName=N'",
				ctrMain.Name,
				"' AND sDLLName=N'",
				sDLLName,
				"'"
			}), GlobalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			string text = null;
			string text2 = null;
			text = "";
			text2 = "";
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!Information.IsDBNull(dataRow["sVnText"]) & string.IsNullOrEmpty(text))
						{
							text = Utility.sDbnull(dataRow["sVnText"]);
						}
						if (!Information.IsDBNull(dataRow["sEnText"]))
						{
							text2 = Utility.sDbnull(dataRow["sEnText"]);
						}
						if (!string.IsNullOrEmpty(text) & !string.IsNullOrEmpty(text2))
						{
							break;
						}
					}
					if (Language.ToUpper() == "VN")
					{
						ctrMain.Text = text;
					}
					else
					{
						ctrMain.Text = text2;
					}
					UserControl userControl = new UserControl();
					foreach (object obj2 in ctrMain.Controls)
					{
						Control control = (Control)obj2;
						if (control is TextBox || control is UserControl || (control is Label | control is Button | control is GroupBox | control is CheckBox | control is RadioButton | control is Panel | control is ComboBox))
						{
							string text3;
							if (control.Parent != null && control.Parent.GetType().BaseType.FullName == userControl.GetType().FullName)
							{
								text3 = control.Parent.Name + "." + control.Name;
							}
							else
							{
								text3 = control.Name;
							}
							DataRow[] array = dataTable.Select(string.Concat(new string[]
							{
								"sFormName='",
								ctrMain.Name,
								"' AND sControlName='",
								text3,
								"'"
							}));
							if (array.GetLength(0) > 0)
							{
								if (Language.ToUpper() == "VN")
								{
									if (control is ComboBox)
									{
										string[] array2 = Utility.sDbnull(array[0]["sVn"]).Split(new char[]
										{
											','
										});
										ComboBox comboBox = (ComboBox)control;
										comboBox.Items.Clear();
										for (int i = 0; i <= array2.GetLength(0) - 1; i++)
										{
											comboBox.Items.Add(array2[i]);
										}
									}
									else
									{
										control.Text = Utility.sDbnull(array[0]["sVn"]);
									}
								}
								else if (control is ComboBox)
								{
									string[] array2 = Utility.sDbnull(array[0]["sEn"]).Split(new char[]
									{
										','
									});
									ComboBox comboBox = (ComboBox)control;
									comboBox.Items.Clear();
									for (int i = 0; i <= array2.GetLength(0) - 1; i++)
									{
										comboBox.Items.Add(array2[i]);
									}
								}
								else
								{
									control.Text = Utility.sDbnull(array[0]["sEn"]);
								}
							}
							MultiLanguage.LoopControl(ctrMain, dataTable, control, Language);
						}
						else if (control is StatusStrip && control.GetType().FullName != "System.Windows.Forms.ToolStrip")
						{
							MultiLanguage.objGetCurrentStatusBar((Form)ctrMain, control.Name);
							for (int i = 0; i <= MultiLanguage.CurrStatusBar.Items.Count - 1; i++)
							{
								DataRow[] array = dataTable.Select(string.Concat(new string[]
								{
									"sFormName='",
									ctrMain.Name,
									"' AND sControlName='",
									MultiLanguage.CurrStatusBar.Items[i].Name,
									"'"
								}));
								if (array.GetLength(0) > 0)
								{
									if (Language.ToUpper() == "VN")
									{
										MultiLanguage.CurrStatusBar.Items[i].Text = Utility.sDbnull(array[0]["sVn"]);
									}
									else
									{
										MultiLanguage.CurrStatusBar.Items[i].Text = Utility.sDbnull(array[0]["sEn"]);
									}
								}
							}
						}
						else if (control is ToolStrip && control.GetType().FullName == "System.Windows.Forms.ToolStrip")
						{
							MultiLanguage.objGetCurrentToolbar((Form)ctrMain, control.Name);
							for (int i = 0; i <= MultiLanguage.CurrToolBar.Items.Count - 1; i++)
							{
								DataRow[] array = dataTable.Select(string.Concat(new string[]
								{
									"sFormName='",
									ctrMain.Name,
									"' AND sControlName='",
									MultiLanguage.CurrToolBar.Items[i].Name,
									"'"
								}));
								if (array.GetLength(0) > 0)
								{
									if (Language.ToUpper() == "VN")
									{
										MultiLanguage.CurrToolBar.Items[i].ToolTipText = Utility.sDbnull(array[0]["sVn"]);
									}
									else
									{
										MultiLanguage.CurrToolBar.Items[i].ToolTipText = Utility.sDbnull(array[0]["sEn"]);
									}
								}
							}
						}
						else if (control is DataGridView)
						{
							MultiLanguage.objGetCurrentDataGridView((Form)ctrMain, control.Name);
							foreach (object obj3 in MultiLanguage.CurrDtGridView.Columns)
							{
								DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj3;
								DataRow[] array = dataTable.Select(string.Concat(new string[]
								{
									"sFormName='",
									ctrMain.Name,
									"' AND sControlName='",
									dataGridViewColumn.Name,
									"'"
								}));
								if (array.GetLength(0) > 0)
								{
									if (Language.ToUpper() == "VN")
									{
										dataGridViewColumn.HeaderText = Utility.sDbnull(array[0]["sVn"]);
									}
									else
									{
										dataGridViewColumn.HeaderText = Utility.sDbnull(array[0]["sEn"]);
									}
								}
							}
							MultiLanguage.LoopControl(ctrMain, dataTable, control, Language);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001F8E4 File Offset: 0x0001DAE4
		private static void LoopControl(Control mainForm, DataTable dt1, Control objCtr, string pv_sLang)
		{
			UserControl userControl = new UserControl();
			foreach (object obj in objCtr.Controls)
			{
				Control control = (Control)obj;
				if (control is TextBox || control is UserControl || (control is Label | control is Button | control is GroupBox | control is CheckBox | control is RadioButton | control is Panel | control is ComboBox))
				{
					string text;
					if (control.Parent != null && control.Parent.GetType().BaseType.FullName == userControl.GetType().FullName)
					{
						text = control.Parent.Name + "." + control.Name;
					}
					else
					{
						text = control.Name;
					}
					DataRow[] array = dt1.Select(string.Concat(new string[]
					{
						"sFormName='",
						mainForm.Name,
						"' AND sControlName='",
						text,
						"'"
					}));
					if (array.GetLength(0) > 0)
					{
						if (pv_sLang.ToUpper() == "VN")
						{
							if (control is ComboBox)
							{
								string[] array2 = Utility.sDbnull(array[0]["sVn"]).Split(new char[]
								{
									','
								});
								ComboBox comboBox = (ComboBox)control;
								comboBox.Items.Clear();
								for (int i = 0; i <= array2.GetLength(0) - 1; i++)
								{
									comboBox.Items.Add(array2[i]);
								}
							}
							else
							{
								control.Text = Utility.sDbnull(array[0]["sVn"]);
							}
						}
						else if (control is ComboBox)
						{
							string[] array2 = Utility.sDbnull(array[0]["sEn"]).Split(new char[]
							{
								','
							});
							ComboBox comboBox = (ComboBox)control;
							comboBox.Items.Clear();
							for (int i = 0; i <= array2.GetLength(0) - 1; i++)
							{
								comboBox.Items.Add(array2[i]);
							}
						}
						else
						{
							control.Text = Utility.sDbnull(array[0]["sEn"]);
						}
					}
					MultiLanguage.LoopControl(mainForm, dt1, control, pv_sLang);
				}
				else if (!(control is StatusStrip))
				{
					if (!(control is ToolStrip))
					{
						if (control is DataGridView)
						{
							MultiLanguage.objGetCurrentDataGridView((Form)mainForm, control.Name);
							foreach (object obj2 in MultiLanguage.CurrDtGridView.Columns)
							{
								DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj2;
								DataRow[] array = dt1.Select(string.Concat(new string[]
								{
									"sFormName='",
									mainForm.Name,
									"' AND sControlName='",
									dataGridViewColumn.Name,
									"'"
								}));
								if (array.GetLength(0) > 0)
								{
									if (pv_sLang.ToUpper() == "VN")
									{
										dataGridViewColumn.HeaderText = Utility.sDbnull(array[0]["sVn"]);
									}
									else
									{
										dataGridViewColumn.HeaderText = Utility.sDbnull(array[0]["sEn"]);
									}
								}
							}
							MultiLanguage.LoopControl(mainForm, dt1, control, pv_sLang);
						}
					}
				}
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001FD9C File Offset: 0x0001DF9C
		private static void objGetCurrentDataGridView(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					MultiLanguage.CurrDtGridView = (DataGridView)control;
				}
				else
				{
					MultiLanguage.objGetCurrentDataGridView(control, pv_sName);
				}
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001FE28 File Offset: 0x0001E028
		private static void objGetCurrentStatusBar(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					MultiLanguage.CurrStatusBar = (StatusStrip)control;
				}
				else
				{
					MultiLanguage.objGetCurrentStatusBar(control, pv_sName);
				}
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0001FEB4 File Offset: 0x0001E0B4
		private static void objGetCurrentToolbar(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					MultiLanguage.CurrToolBar = (ToolStrip)control;
				}
				else
				{
					MultiLanguage.objGetCurrentToolbar(control, pv_sName);
				}
			}
		}

		// Token: 0x04000244 RID: 580
		private static DataGridView CurrDtGridView;

		// Token: 0x04000245 RID: 581
		private static StatusStrip CurrStatusBar;

		// Token: 0x04000246 RID: 582
		private static ToolStrip CurrToolBar;

		// Token: 0x04000247 RID: 583
		private static string gv_sAnnouce = "Thông báo";
	}
}
