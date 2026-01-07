using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT
{
	// Token: 0x02000007 RID: 7
	public class MultiLanguage
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000021DC File Offset: 0x000011DC
		[DebuggerNonUserCode]
		public MultiLanguage()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000021E4 File Offset: 0x000011E4
		public static string GetText(string Language, string VnText, string EnText)
		{
			if (Operators.CompareString(Language.ToUpper(), "VN", false) == 0)
			{
				return VnText;
			}
			return EnText;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002208 File Offset: 0x00001208
		public static void SetLanguage(string Language, Control ctrMain, string sDLLName, SqlConnection gv_oSqlCnn)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
			{
				"SELECT * FROM TBL_MULTILANGUAGE WHERE sFormName=N'",
				ctrMain.Name,
				"' AND sDLLName=N'",
				sDLLName,
				"'"
			}), gv_oSqlCnn);
			DataTable dataTable = new DataTable();
			string text = "";
			string text2 = "";
			checked
			{
				try
				{
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count > 0)
					{
						try
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["sVnText"])) & Operators.CompareString(text, "", false) == 0)
								{
									text = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(dataRow["sVnText"]), "");
								}
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["sEnText"])))
								{
									text2 = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(dataRow["sEnText"]), "");
								}
								if (Operators.CompareString(text, "", false) != 0 & Operators.CompareString(text2, "", false) != 0)
								{
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						if (Operators.CompareString(Language.ToUpper(), "VN", false) == 0)
						{
							ctrMain.Text = text;
						}
						else
						{
							ctrMain.Text = text2;
						}
						try
						{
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
										if (Operators.CompareString(Language.ToUpper(), "VN", false) == 0)
										{
											if (control is ComboBox)
											{
												string[] array2 = Strings.Split(MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sVn"]), ""), ",", -1, CompareMethod.Binary);
												ComboBox comboBox = (ComboBox)control;
												comboBox.Items.Clear();
												int num = 0;
												int num2 = array2.GetLength(0) - 1;
												for (int i = num; i <= num2; i++)
												{
													comboBox.Items.Add(array2[i]);
												}
											}
											else
											{
												control.Text = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sVn"]), "");
											}
										}
										else if (control is ComboBox)
										{
											string[] array3 = Strings.Split(MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sEn"]), ""), ",", -1, CompareMethod.Binary);
											ComboBox comboBox2 = (ComboBox)control;
											comboBox2.Items.Clear();
											int num3 = 0;
											int num4 = array3.GetLength(0) - 1;
											for (int j = num3; j <= num4; j++)
											{
												comboBox2.Items.Add(array3[j]);
											}
										}
										else
										{
											control.Text = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sEn"]), "");
										}
									}
									MultiLanguage.LoopControl(ctrMain, dataTable, control, Language);
								}
								else if (control is DataGridView)
								{
									MultiLanguage.objGetCurrentDataGridView((Form)ctrMain, control.Name);
									try
									{
										foreach (object obj3 in MultiLanguage.CurrDtGridView.Columns)
										{
											DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj3;
											DataRow[] array4 = dataTable.Select(string.Concat(new string[]
											{
												"sFormName='",
												ctrMain.Name,
												"' AND sControlName='",
												dataGridViewColumn.Name,
												"'"
											}));
											if (array4.GetLength(0) > 0)
											{
												if (Operators.CompareString(Language.ToUpper(), "VN", false) == 0)
												{
													dataGridViewColumn.HeaderText = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array4[0]["sVn"]), "");
												}
												else
												{
													dataGridViewColumn.HeaderText = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array4[0]["sEn"]), "");
												}
											}
										}
									}
									finally
									{
										IEnumerator enumerator3;
										if (enumerator3 is IDisposable)
										{
											(enumerator3 as IDisposable).Dispose();
										}
									}
									MultiLanguage.LoopControl(ctrMain, dataTable, control, Language);
								}
							}
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
					}
				}
				catch (Exception ex)
				{
					MultiLanguage.ShowErrMsg(ex.Message);
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002784 File Offset: 0x00001784
		private static void LoopControl(Control mainForm, DataTable dt1, Control objCtr, string pv_sLang)
		{
			checked
			{
				try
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
								if (Operators.CompareString(pv_sLang.ToUpper(), "VN", false) == 0)
								{
									if (control is ComboBox)
									{
										string[] array2 = Strings.Split(MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sVn"]), ""), ",", -1, CompareMethod.Binary);
										ComboBox comboBox = (ComboBox)control;
										comboBox.Items.Clear();
										int num = 0;
										int num2 = array2.GetLength(0) - 1;
										for (int i = num; i <= num2; i++)
										{
											comboBox.Items.Add(array2[i]);
										}
									}
									else
									{
										control.Text = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sVn"]), "");
									}
								}
								else if (control is ComboBox)
								{
									string[] array3 = Strings.Split(MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sEn"]), ""), ",", -1, CompareMethod.Binary);
									ComboBox comboBox2 = (ComboBox)control;
									comboBox2.Items.Clear();
									int num3 = 0;
									int num4 = array3.GetLength(0) - 1;
									for (int j = num3; j <= num4; j++)
									{
										comboBox2.Items.Add(array3[j]);
									}
								}
								else
								{
									control.Text = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array[0]["sEn"]), "");
								}
							}
							MultiLanguage.LoopControl(mainForm, dt1, control, pv_sLang);
						}
						else if (control is DataGridView)
						{
							MultiLanguage.objGetCurrentDataGridView((Form)mainForm, control.Name);
							try
							{
								foreach (object obj2 in MultiLanguage.CurrDtGridView.Columns)
								{
									DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj2;
									DataRow[] array4 = dt1.Select(string.Concat(new string[]
									{
										"sFormName='",
										mainForm.Name,
										"' AND sControlName='",
										dataGridViewColumn.Name,
										"'"
									}));
									if (array4.GetLength(0) > 0)
									{
										if (Operators.CompareString(pv_sLang.ToUpper(), "VN", false) == 0)
										{
											dataGridViewColumn.HeaderText = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array4[0]["sVn"]), "");
										}
										else
										{
											dataGridViewColumn.HeaderText = MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(array4[0]["sEn"]), "");
										}
									}
								}
							}
							finally
							{
								IEnumerator enumerator2;
								if (enumerator2 is IDisposable)
								{
									(enumerator2 as IDisposable).Dispose();
								}
							}
							MultiLanguage.LoopControl(mainForm, dt1, control, pv_sLang);
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002B1C File Offset: 0x00001B1C
		private static void objGetCurrentDataGridView(Control objMain, string pv_sName)
		{
			try
			{
				foreach (object obj in objMain.Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, pv_sName, false) == 0)
					{
						MultiLanguage.CurrDtGridView = (DataGridView)control;
					}
					else
					{
						MultiLanguage.objGetCurrentDataGridView(control, pv_sName);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002B98 File Offset: 0x00001B98
		private static string sDBnull(object pv_obj, string Reval = "")
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)) | Information.IsNothing(RuntimeHelpers.GetObjectValue(pv_obj)))
			{
				return Reval;
			}
			return pv_obj.ToString();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002BC8 File Offset: 0x00001BC8
		private static bool IsDBnullOrNothing(object pv_obj)
		{
			return Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)) | Information.IsNothing(RuntimeHelpers.GetObjectValue(pv_obj));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002BF4 File Offset: 0x00001BF4
		private static int intDBnull(object pv_obj, int reval = -1)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)) | Information.IsNothing(RuntimeHelpers.GetObjectValue(pv_obj)))
			{
				return reval;
			}
			return Conversions.ToInteger(pv_obj);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002C24 File Offset: 0x00001C24
		private static double fDBnull(object pv_obj, double Reval = -1.0)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)))
			{
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(pv_obj)))
				{
					if (Operators.CompareString(MultiLanguage.sDBnull(RuntimeHelpers.GetObjectValue(pv_obj), ""), "", false) != 0)
					{
						return Conversions.ToDouble(pv_obj);
					}
				}
			}
			return Reval;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002C74 File Offset: 0x00001C74
		private static void ShowMsg(string VnMsg, string sLanguage = "VN", string EnMsg = "")
		{
			if (Operators.CompareString(sLanguage.ToUpper(), "VN", false) == 0)
			{
				MessageBox.Show(VnMsg, MultiLanguage.gv_sAnnouce, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show(EnMsg, MultiLanguage.gv_sAnnouce, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002CAC File Offset: 0x00001CAC
		private static void ShowErrMsg(string pv_sError)
		{
			MessageBox.Show("Lỗi: " + pv_sError, MultiLanguage.gv_sAnnouce, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x04000006 RID: 6
		private static DataGridView CurrDtGridView;

		// Token: 0x04000007 RID: 7
		private static string gv_sAnnouce = "Thông báo";
	}
}
