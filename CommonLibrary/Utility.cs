using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace CommonLibrary
{
	// Token: 0x0200000A RID: 10
	public class Utility
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00008CBC File Offset: 0x00006EBC
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataTable Entity)
		{
			try
			{
				if (Entity != null && ObjectInfo != null && Entity.Rows.Count > 0)
				{
					foreach (object obj in Entity.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (Entity.Rows[0][dataColumn.ColumnName] == DBNull.Value || Entity.Rows[0][dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, Entity.Rows[0][dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008E48 File Offset: 0x00007048
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataRowView DRV)
		{
			try
			{
				if (DRV != null && ObjectInfo != null)
				{
					foreach (object obj in DRV.DataView.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (DRV[dataColumn.ColumnName] == DBNull.Value || DRV[dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, DRV[dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00008FB0 File Offset: 0x000071B0
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataRow Entity)
		{
			try
			{
				if (Entity != null && ObjectInfo != null)
				{
					foreach (object obj in Entity.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (Entity[dataColumn.ColumnName] == DBNull.Value || Entity[dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, Entity[dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00009114 File Offset: 0x00007314
		public static string GetIPAddress()
		{
			string result;
			try
			{
				result = Dns.Resolve(Dns.GetHostName()).AddressList[0].ToString();
			}
			catch (Exception ex)
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00009158 File Offset: 0x00007358
		public static bool SaveTrace(TraceInfor trace)
		{
			bool result;
			if (trace == null)
			{
				Utility.ShowMsg("Bạn phải khởi tạo đối tượng trace=new TraceInfor() trước khi sử dụng Method này");
				result = false;
			}
			else
			{
				result = new TraceController(trace).Save();
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00009190 File Offset: 0x00007390
		public static TraceInfor GetTraceObjectFromHeader(DataTable Header)
		{
			TraceInfor traceInfor = new TraceInfor();
			TraceInfor result;
			try
			{
				if (Header.Equals(null))
				{
					Utility.ShowMsg("Header bạn đưa vào chưa được khởi tạo nên chưa có thông tin về Trace. Đề nghị bạn xem lại...");
					result = null;
				}
				else
				{
					traceInfor.pID = Utility.Int32Dbnull(Header.Rows[0]["ID"], 0);
					traceInfor.pBranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["BranchID"]));
					traceInfor.pUserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["UserName"]));
					traceInfor.pCreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["CreatedDate"]));
					traceInfor.pIPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["IPAddress"]));
					traceInfor.pAssemblyName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["AssemblyName"]));
					traceInfor.pFunctionID = (int)Utility.Int16Dbnull(Header.Rows[0]["FunctionID"]);
					traceInfor.pTableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["TableName"]));
					traceInfor.pDesc = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["Desc"]));
					traceInfor.pLO = Utility.Int16Dbnull(Header.Rows[0]["LO"], 0);
					result = traceInfor;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy đối tượng vết từ Header:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00009388 File Offset: 0x00007588
		public static TraceInfor GetTraceObjectFromHeader(DataSet Header)
		{
			TraceInfor traceInfor = new TraceInfor();
			TraceInfor result;
			try
			{
				if (Header.Equals(null) || Header.Tables.Count <= 0 || Header.Tables["Header"].Rows.Count <= 0)
				{
					Utility.ShowMsg("Header bạn đưa vào chưa được khởi tạo nên chưa có thông tin về Trace. Đề nghị bạn xem lại...");
					result = null;
				}
				else
				{
					traceInfor.pID = Utility.Int32Dbnull(Header.Tables["Header"].Rows[0]["ID"], 0);
					traceInfor.pBranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["BranchID"]));
					traceInfor.pUserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["UserName"]));
					traceInfor.pCreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["CreatedDate"]));
					traceInfor.pIPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["IPAddress"]));
					traceInfor.pAssemblyName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["AssemblyName"]));
					traceInfor.pFunctionID = (int)Utility.Int16Dbnull(Header.Tables["Header"].Rows[0]["FunctionID"]);
					traceInfor.pTableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["TableName"]));
					traceInfor.pDesc = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["Desc"]));
					traceInfor.pLO = Utility.Int16Dbnull(Header.Tables["Header"].Rows[0]["LO"], 0);
					result = traceInfor;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy đối tượng vết từ Header:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00009644 File Offset: 0x00007844
		public static object DateTimeToNUll(DateTime dt)
		{
			object result;
			if (dt.ToShortDateString() == DateTime.MinValue.ToShortDateString())
			{
				result = null;
			}
			else
			{
				result = dt;
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00009680 File Offset: 0x00007880
		public static bool IsNumeric(object Value)
		{
			return Information.IsNumeric(Value);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00009698 File Offset: 0x00007898
		public static bool NumbersOnly(char newChar, string CurrentString)
		{
			return newChar.ToString() != "\b" && (!Utility.IsNumeric(newChar.ToString()) && !Utility.IsNumeric(newChar.ToString() + CurrentString));
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000096F0 File Offset: 0x000078F0
		public static void SetDataSourceForDataGridView(DataGridView DataGridView, DataTable DataSource, bool AutogeneratedColumns, bool UseDefaultViewAsDataSource)
		{
			try
			{
				DataGridView.AutoGenerateColumns = AutogeneratedColumns;
				if (UseDefaultViewAsDataSource)
				{
					DataGridView.DataSource = DataSource.DefaultView;
				}
				else
				{
					DataGridView.DataSource = DataSource;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00009744 File Offset: 0x00007944
		public static void SetValue(ref object obj, string EqualValue, string WantedValue)
		{
			if (obj == null)
			{
				obj = EqualValue;
			}
			if (obj.ToString() == EqualValue)
			{
				obj = WantedValue;
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000977C File Offset: 0x0000797C
		public static void SetValue(object Compareobj, string EqualValue, ref object ObjectValueChanged, string ChangedValue)
		{
			if (Compareobj == null)
			{
				Compareobj = EqualValue;
			}
			if (Compareobj.ToString() == EqualValue)
			{
				ObjectValueChanged = ChangedValue;
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000097B4 File Offset: 0x000079B4
		public static void CopyData(DataTable SourceTable, DataTable DesTable, bool ClearAllRowsBeforeCopy)
		{
			try
			{
				if (SourceTable == null || DesTable == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo bảng nguồn và bảng đích! Một trong 2 bảng này đang có giá trị null.");
				}
				else
				{
					if (ClearAllRowsBeforeCopy)
					{
						DesTable.Rows.Clear();
					}
					foreach (object obj in SourceTable.Rows)
					{
						DataRow row = (DataRow)obj;
						DesTable.ImportRow(row);
					}
					DesTable.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000986C File Offset: 0x00007A6C
		public static void CopyData(DataRow SourceRow, ref DataRow DesRow)
		{
			try
			{
				if (SourceRow == null || DesRow == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo Datarow nguồn và Datarow đích! Một trong 2 Datarow này đang có giá trị null.");
				}
				foreach (object obj in SourceRow.Table.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					DesRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
				}
				DesRow.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00009928 File Offset: 0x00007B28
		public static DataRow CopyData(DataRow SourceRow, DataTable DesTable)
		{
			DataRow dataRow = DesTable.NewRow();
			DataRow result;
			try
			{
				if (SourceRow == null || dataRow == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo Datarow nguồn và Datarow đích! Một trong 2 Datarow này đang có giá trị null.");
					result = null;
				}
				else
				{
					foreach (object obj in SourceRow.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						dataRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
					}
					dataRow.AcceptChanges();
					result = dataRow;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000099F4 File Offset: 0x00007BF4
		public static DataRow GetDataRow(DataTable SourceTable, string[] fieldName, object[] Value)
		{
			DataRow result;
			try
			{
				foreach (object obj in SourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag = true;
					for (int i = 0; i <= fieldName.Length - 1; i++)
					{
						flag = (flag && dataRow[fieldName[i]] == Value[i]);
					}
					if (flag)
					{
						return dataRow;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00009AB8 File Offset: 0x00007CB8
		public static DataRow GetDataRow(DataTable SourceTable, string fieldName, object Value)
		{
			DataRow result;
			try
			{
				foreach (object obj in SourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[fieldName] == Value)
					{
						return dataRow;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00009B48 File Offset: 0x00007D48
		public static Exception NewException(string ExMsg)
		{
			return new Exception(ExMsg);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00009B60 File Offset: 0x00007D60
		public static string GetValue(string OriginVal, bool RevalCanbeNull)
		{
			string result;
			if (RevalCanbeNull && string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = null;
			}
			else
			{
				result = Utility.NotEmptyStrValue(Utility.CorrectStringValue(OriginVal), " ");
			}
			return result;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00009BA0 File Offset: 0x00007DA0
		public static object FromDBNullToNull(object value)
		{
			object result;
			if (value == DBNull.Value)
			{
				result = null;
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00009BC8 File Offset: 0x00007DC8
		public static object FromNullToDBNull(object value)
		{
			object result;
			if (value == null)
			{
				result = DBNull.Value;
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00009BF0 File Offset: 0x00007DF0
		public static string ChangeEmptyStringToNull(string OriginVal)
		{
			string result;
			if (string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = null;
			}
			else
			{
				result = OriginVal;
			}
			return result;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00009C1C File Offset: 0x00007E1C
		public static string NotEmptyStrValue(string OriginVal, string ReplaceVal)
		{
			string result;
			if (string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = ReplaceVal;
			}
			else
			{
				result = OriginVal;
			}
			return result;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00009C48 File Offset: 0x00007E48
		public static string CorrectStringValue(string obj)
		{
			return obj.Replace("'", "''");
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00009C6C File Offset: 0x00007E6C
		public static bool AcceptQuestion(string msg, string title, bool YesNoOrOKCancel)
		{
			return MessageBox.Show(msg, title, YesNoOrOKCancel ? MessageBoxButtons.YesNo : MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00009C9D File Offset: 0x00007E9D
		public static void ShowMsg(string Message)
		{
			MessageBox.Show(Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00009CB5 File Offset: 0x00007EB5
		public static void ShowMsg(string Message, string Title)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00009CCC File Offset: 0x00007ECC
		public static string sDbnull(object obj, bool NotAllowedEmptyString)
		{
			string result;
			if (obj == null)
			{
				if (NotAllowedEmptyString)
				{
					result = " ";
				}
				else
				{
					result = "";
				}
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00009D0C File Offset: 0x00007F0C
		public static string sDbnull(object obj, object DefaultVal)
		{
			string result;
			if (obj == null)
			{
				result = DefaultVal.ToString();
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00009D3C File Offset: 0x00007F3C
		public static string sDbnull(object obj)
		{
			string result;
			if (obj == null)
			{
				result = string.Empty;
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00009D6C File Offset: 0x00007F6C
		public static void CreateHeader(ref DataTable Header, DMLType DMLType, TraceInfor trace)
		{
			try
			{
				if (Header == null)
				{
					Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
				}
				else if (trace == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo đối tượng trace. Đề nghị bạn khởi tạo trace trước khi sử dụng hàm này!");
				}
				else
				{
					DataRow dataRow = Header.NewRow();
					dataRow["DMLType"] = DMLType;
					dataRow["ID"] = trace.pID;
					dataRow["BranchID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pBranchID));
					dataRow["UserName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pUserName));
					dataRow["CreatedDate"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pCreatedDate));
					dataRow["IPAddress"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pIPAddress));
					dataRow["AssemblyName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pAssemblyName));
					dataRow["FunctionID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pFunctionID));
					dataRow["TableName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pTableName));
					dataRow["Desc"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pDesc));
					dataRow["LO"] = Utility.Int32Dbnull(trace.pLO, 0);
					Header.Rows.Add(dataRow);
					Header.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Header từ Trace:\n" + ex.Message);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00009F44 File Offset: 0x00008144
		public static void CreateHeader(ref DataTable Header, DMLType DMLType, string BranchID, string UserName, string CreatedDate, string IPAddress, string AssemblyName, string FunctionID)
		{
			if (Header == null)
			{
				Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
			}
			else
			{
				Header.Rows.Clear();
				DataRow dataRow = Header.NewRow();
				dataRow["DMLType"] = DMLType;
				dataRow["BranchID"] = BranchID;
				dataRow["UserName"] = UserName;
				dataRow["CreatedDate"] = CreatedDate;
				dataRow["IPAddress"] = IPAddress;
				dataRow["AssemblyName"] = AssemblyName;
				dataRow["FunctionID"] = FunctionID;
				Header.Rows.Add(dataRow);
				Header.AcceptChanges();
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000A000 File Offset: 0x00008200
		public static void CreateHeader(ref DataTable Header, DMLType DMLType, string BranchID, string UserName, string CreatedDate, string IPAddress, string AssemblyName, string FunctionID, string TableName, string Desc, short LO)
		{
			if (Header == null)
			{
				Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
			}
			else
			{
				Header.Rows.Clear();
				DataRow dataRow = Header.NewRow();
				dataRow["DMLType"] = DMLType;
				dataRow["BranchID"] = BranchID;
				dataRow["UserName"] = UserName;
				dataRow["CreatedDate"] = CreatedDate;
				dataRow["IPAddress"] = IPAddress;
				dataRow["AssemblyName"] = AssemblyName;
				dataRow["FunctionID"] = FunctionID;
				dataRow["TableName"] = TableName;
				dataRow["Desc"] = Desc;
				dataRow["LO"] = LO;
				Header.Rows.Add(dataRow);
				Header.AcceptChanges();
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000A0EC File Offset: 0x000082EC
		public static void MergeHeader(ref DataSet Entity, DataTable Header)
		{
			try
			{
				if (Entity.Equals(null))
				{
					Utility.ShowMsg("Bạn phải khởi tạo Entity trước khi thực hiện hàm này");
				}
				else if (Header.Equals(null))
				{
					Utility.ShowMsg("Bạn phải khởi tạo Header trước khi thực hiện hàm này");
				}
				else if (Entity.Tables.Contains(Header.TableName))
				{
					Entity.Tables.Remove(Header.TableName);
					Entity.AcceptChanges();
					Entity.Merge(Header);
					Entity.AcceptChanges();
				}
				else
				{
					Entity.Merge(Header);
					Entity.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi gắn Header vào Entity:\n" + ex.Message);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000A1C4 File Offset: 0x000083C4
		public static void ResetEntity(ref DataTable Entity)
		{
			if (Entity != null)
			{
				Entity.Rows.Clear();
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000A1EC File Offset: 0x000083EC
		public static void ResetEntity(ref DataSet Entity)
		{
			if (Entity != null)
			{
				Entity.Tables.Clear();
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000A214 File Offset: 0x00008414
		public static DMLType GetDMLType(DataTable DT)
		{
			DMLType result;
			try
			{
				if (DT.Rows.Count > 0)
				{
					if (DT.Rows[0]["DMLType"].ToString() == "-1" || DT.Rows[0]["DMLType"] == null)
					{
						result = DMLType.Error;
					}
					else
					{
						string text = DT.Rows[0]["DMLType"].ToString();
						if (text != null)
						{
							if (text == "0")
							{
								return DMLType.Insert;
							}
							if (text == "1")
							{
								return DMLType.Update;
							}
							if (text == "2")
							{
								return DMLType.Delete;
							}
							if (text == "3")
							{
								return DMLType.Select;
							}
						}
						result = DMLType.Error;
					}
				}
				else
				{
					result = DMLType.Error;
				}
			}
			catch (Exception ex)
			{
				result = DMLType.Error;
			}
			return result;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000A314 File Offset: 0x00008514
		public static string CorrectParameterNameOfSQLServer(string ParameterName)
		{
			string result;
			if (ParameterName.Substring(0, 1) != "@")
			{
				ParameterName = (result = "@" + ParameterName);
			}
			else
			{
				result = ParameterName;
			}
			return result;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000A354 File Offset: 0x00008554
		public static string CorrectParameterNameOfOracleServer(string ParameterName)
		{
			string result;
			if (ParameterName.Substring(0, 1) == "@")
			{
				result = ParameterName.Substring(1);
			}
			else
			{
				result = ParameterName;
			}
			return result;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000A38C File Offset: 0x0000858C
		public static void StartMSDTC()
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = "sc.exe";
			processStartInfo.Arguments = "start msdtc";
			processStartInfo.CreateNoWindow = true;
			processStartInfo.UseShellExecute = false;
			try
			{
				Utility.ExecuteProcess(processStartInfo);
			}
			catch (TimeoutException ex)
			{
				throw new Exception("Could not start MSDTC");
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000A3F4 File Offset: 0x000085F4
		private static void ExecuteProcess(ProcessStartInfo startInfo)
		{
			using (Process process = new Process())
			{
				process.StartInfo = startInfo;
				process.Start();
				if (!process.WaitForExit(60000))
				{
					Utility.ShowMsg("Quá trình khởi tạo MSDTC không thành công. Các giao dịch của bạn không được theo dõi bởi Transaction và không được đảm bảo tính toàn vẹn dữ liệu");
				}
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000A45C File Offset: 0x0000865C
		public static void DisabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = false;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000A46F File Offset: 0x0000866F
		public static void EnabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = true;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000A482 File Offset: 0x00008682
		public static void DisabledTextBox(TextBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000A499 File Offset: 0x00008699
		public static void EnabledTextBox(TextBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000A4B0 File Offset: 0x000086B0
		public static short Int16Dbnull(object obj)
		{
			short result;
			if (obj == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt16(obj);
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000A4DC File Offset: 0x000086DC
		public static short Int16Dbnull(object obj, object DefaultVal)
		{
			short result;
			if (obj == null)
			{
				result = Convert.ToInt16(DefaultVal);
			}
			else
			{
				result = Convert.ToInt16(obj);
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000A50C File Offset: 0x0000870C
		public static int Int32Dbnull(object obj, object DefaultVal)
		{
			int result;
			if (obj == null)
			{
				result = Convert.ToInt32(DefaultVal);
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000A53C File Offset: 0x0000873C
		public static int Int32Dbnull(object obj)
		{
			int result;
			if (obj == null)
			{
				result = Convert.ToInt32("0");
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A570 File Offset: 0x00008770
		public static int GetMinute(DateTime _time)
		{
			return _time.Hour * 60 + _time.Minute;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000A594 File Offset: 0x00008794
		public static string sGetCurrentDay()
		{
			return string.Concat(new object[]
			{
				"Ngày ",
				Strings.Right("0" + DateTime.Now.Day, 2),
				" tháng ",
				Strings.Right("0" + DateTime.Now.Month, 2),
				" năm ",
				DateTime.Now.Year
			});
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000A62C File Offset: 0x0000882C
		public static string GetValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return Utility.sDbnull(grdList[ColumnName, RowIndex].Value);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000A650 File Offset: 0x00008850
		public static int GetSelectedIndex(ComboBox cbo, string Value)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A6C0 File Offset: 0x000088C0
		public static int GetSelectedIndex(ComboBox cbo, string Value, char Seperator)
		{
			int result;
			if (Value == "-1")
			{
				result = -1;
			}
			else if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					if (cbo.Items[i].ToString().Split(new char[]
					{
						Seperator
					})[0] == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000A755 File Offset: 0x00008955
		public static void CreateText(Label obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000A768 File Offset: 0x00008968
		public static void GotoNewRow(DataGridView grdList, string ColumnName, string Value)
		{
			for (int i = 0; i <= grdList.RowCount - 1; i++)
			{
				if (Utility.sDbnull(grdList[ColumnName, i].Value).Trim() == Value.Trim())
				{
					grdList.CurrentCell = grdList[0, i];
					break;
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000A7D0 File Offset: 0x000089D0
		public static bool CompareDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Parse(pv_sDate2, new CultureInfo("vi-VN")) >= DateTime.Parse(pv_sDate1, new CultureInfo("vi-VN"));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000A818 File Offset: 0x00008A18
		public static bool CompareDateUsingDateTimePicker(string pv_sDate1, string pv_sDate2)
		{
			DateTimePicker dateTimePicker = new DateTimePicker();
			DateTimePicker dateTimePicker2 = new DateTimePicker();
			bool result;
			try
			{
				dateTimePicker.Text = pv_sDate1;
				dateTimePicker2.Text = pv_sDate2;
				if (dateTimePicker.Value > dateTimePicker2.Value)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000A880 File Offset: 0x00008A80
		public static string ToShortDateString(DateTime _Date)
		{
			if (_Date.ToString().Contains("AM"))
			{
			}
			return string.Concat(new string[]
			{
				Strings.Right("0" + _Date.Day.ToString(), 2),
				"/",
				Strings.Right("0" + _Date.Month.ToString(), 2),
				"/",
				_Date.Year.ToString(),
				" ",
				_Date.ToLongTimeString()
			});
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000A950 File Offset: 0x00008B50
		public static DateTime ConvertDate(string pv_sDate)
		{
			return DateTime.ParseExact(pv_sDate, "dd/MM/yyyy", new CultureInfo("vi-VN", false));
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000A978 File Offset: 0x00008B78
		public static void WaitNow(Form _me)
		{
			_me.Cursor = Cursors.WaitCursor;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000A987 File Offset: 0x00008B87
		public static void DefaultNow(Form _me)
		{
			_me.Cursor = Cursors.Default;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000A998 File Offset: 0x00008B98
		public static string GetYYYYMMDD(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000A9FC File Offset: 0x00008BFC
		public static string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000AA68 File Offset: 0x00008C68
		public static string GetHHMM(DateTime tDate)
		{
			return Strings.Right("0" + tDate.Hour.ToString(), 2) + ":" + Strings.Right("0" + tDate.Minute.ToString(), 2);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000AAC4 File Offset: 0x00008CC4
		public static byte[] bytGetImage(string pv_sImgPath)
		{
			byte[] result;
			try
			{
				if (File.Exists(pv_sImgPath))
				{
					FileStream fileStream = new FileStream(pv_sImgPath, FileMode.Open);
					BinaryReader binaryReader = new BinaryReader(fileStream);
					byte[] array = binaryReader.ReadBytes((int)fileStream.Length);
					fileStream.Flush();
					fileStream.Close();
					result = array;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000AB38 File Offset: 0x00008D38
		private static void objGetCurrentDataGridView(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					globalModule.CurrDtGridView = (DataGridView)control;
				}
				else
				{
					Utility.objGetCurrentDataGridView(control, pv_sName);
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		public static void ResetProgressBar(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000ABF0 File Offset: 0x00008DF0
		public static string TranslateSex(string Sex)
		{
			string result;
			if (Sex.ToUpper() == "M")
			{
				result = "Nam";
			}
			else
			{
				result = "Nữ";
			}
			return result;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000AC28 File Offset: 0x00008E28
		public static int intGetCoboVal(ComboBox cbo)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else if (cbo.Text.Trim().ToUpper() == "Tất cả".ToUpper())
			{
				result = -1;
			}
			else
			{
				result = Utility.Int32Dbnull(cbo.Text.Split(new char[]
				{
					'-'
				})[0]);
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000AC9C File Offset: 0x00008E9C
		public static void SetField(Type t, string FieldName, object FieldValue)
		{
			try
			{
				t.InvokeMember(FieldName.Trim(), BindingFlags.SetField, null, t, new object[]
				{
					FieldValue
				});
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000ACE4 File Offset: 0x00008EE4
		public static void LoadParamsValues(Assembly pv_objAss)
		{
			try
			{
				foreach (Type type in pv_objAss.GetTypes())
				{
					Type type2 = type;
					FieldInfo[] fields = type2.GetFields(BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
					int j = 0;
					while (j <= fields.Length - 1)
					{
						FieldInfo fieldInfo = fields[j];
						string name = fieldInfo.Name;
						switch (name)
						{
						case "Branch_Name":
							Utility.SetField(type2, "Branch_Name", globalModule.Branch_Name);
							break;
						case "gv_StaffID":
							Utility.SetField(type2, "gv_StaffID", globalModule.gv_StaffID);
							break;
						case "Branch_Address":
							Utility.SetField(type2, "Branch_Address", globalModule.Branch_Address);
							break;
						case "IsAdmin":
							Utility.SetField(type2, "IsAdmin", globalModule.IsAdminLogin);
							break;
						case "gv_sStaffName":
							Utility.SetField(type2, "gv_sStaffName", globalModule.gv_sStaffName);
							break;
						case "gv_intServiceType_ID":
							Utility.SetField(type2, "gv_intServiceType_ID", globalModule.gv_intServiceType_ID);
							break;
						case "Branch_Phone":
							Utility.SetField(type2, "Branch_Phone", globalModule.Branch_Phone);
							break;
						case "Branch_Email":
							Utility.SetField(type2, "Branch_Email", globalModule.Branch_Email);
							break;
						case "Branch_Website":
							Utility.SetField(type2, "Branch_Website", globalModule.Branch_Website);
							break;
						case "SqlConn":
							Utility.SetField(type2, "SqlConn", globalModule.SqlConn);
							break;
						case "Branch_ID":
							Utility.SetField(type2, "Branch_ID", globalModule.Branch_ID);
							break;
						case "gv_intCurrMonth":
							Utility.SetField(type2, "gv_intCurrMonth", globalModule.gv_intCurrMonth);
							break;
						case "gv_intCurrYear":
							Utility.SetField(type2, "gv_intCurrYear", globalModule.gv_intCurrYear);
							break;
						case "UserName":
							Utility.SetField(type2, "UserName", globalModule.UserName);
							break;
						case "ParentBranch_Name":
							Utility.SetField(type2, "ParentBranch_Name", globalModule.ParentBranch_Name);
							break;
						case "DisplayLanguage":
							Utility.SetField(type2, "DisplayLanguage", globalModule.DisplayLanguage);
							break;
						}
						IL_2F3:
						j++;
						continue;
						goto IL_2F3;
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.ToString(), MsgBoxStyle.Exclamation, "DVC");
			}
		}

		// Token: 0x0200000B RID: 11
		public enum LoadingStatus
		{
			// Token: 0x0400007E RID: 126
			PreparingSearchCondition,
			// Token: 0x0400007F RID: 127
			RequestingData,
			// Token: 0x04000080 RID: 128
			PustDataIntoDataGrid,
			// Token: 0x04000081 RID: 129
			ProcessingDataBeforeUsing,
			// Token: 0x04000082 RID: 130
			PustDataIntoCrystalReport,
			// Token: 0x04000083 RID: 131
			WritetoFile
		}
	}
}
