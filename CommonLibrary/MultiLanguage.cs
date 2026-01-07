using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace CommonLibrary
{
	// Token: 0x02000007 RID: 7
	public class MultiLanguage
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00007980 File Offset: 0x00005B80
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

		// Token: 0x06000057 RID: 87 RVA: 0x000079B0 File Offset: 0x00005BB0
		public static void SetLanguage(string Language, Control ctrMain, string sDLLName, SqlConnection SqlConn)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
			{
				"SELECT * FROM TBL_MULTILANGUAGE WHERE sFormName=N'",
				ctrMain.Name,
				"' AND (upper(sDLLName)=N'",
				sDLLName.ToUpper(),
				"' OR upper(sDLLName)=N'",
				(sDLLName + ".DLL").ToUpper(),
				"')"
			}), SqlConn);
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
					foreach (object obj2 in ctrMain.Controls)
					{
						Control control = (Control)obj2;
						if (control is Label | control is Button | control is GroupBox | control is CheckBox | control is RadioButton | control is Panel | control is ComboBox)
						{
							DataRow[] array = dataTable.Select(string.Concat(new string[]
							{
								"sFormName='",
								ctrMain.Name,
								"' AND sControlName='",
								control.Name,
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
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007FB8 File Offset: 0x000061B8
		private static void LoopControl(Control mainForm, DataTable dt1, Control objCtr, string pv_sLang)
		{
			foreach (object obj in objCtr.Controls)
			{
				Control control = (Control)obj;
				if (control is Label | control is Button | control is GroupBox | control is CheckBox | control is RadioButton | control is Panel | control is ComboBox)
				{
					DataRow[] array = dt1.Select(string.Concat(new string[]
					{
						"sFormName='",
						mainForm.Name,
						"' AND sControlName='",
						control.Name,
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
				else if (control is DataGridView)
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

		// Token: 0x06000059 RID: 89 RVA: 0x000083B8 File Offset: 0x000065B8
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

		// Token: 0x04000068 RID: 104
		private static DataGridView CurrDtGridView;
	}
}
