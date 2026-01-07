using System;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer.DAL;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000036 RID: 54
	public class TraceController
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0000DB14 File Offset: 0x0000BD14
		public TraceController()
		{
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000DB1F File Offset: 0x0000BD1F
		public TraceController(TraceInfor Infor)
		{
			this.Infor = Infor;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000DB34 File Offset: 0x0000BD34
		public ActionResult Save(SqlTransaction Trans)
		{
			string text = "INSERT INTO Sys_TRACE(BranchID,UserName,CreatedDate,IPAddress,ComputerName,AccountName,DLLName,SubSystemName,FunctionID,FunctionName,TableName,[Desc],LOT)";
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				" VALUES('",
				this.Infor.BranchID,
				"','",
				this.Infor.UserName,
				"',CONVERT(datetime,'",
				this.Infor.CreatedDate,
				"',103),'"
			});
			object obj = text;
			text = string.Concat(new object[]
			{
				obj,
				this.Infor.IPAddress,
				"',N'",
				this.Infor.ComputerName,
				"',N'",
				this.Infor.AccountName,
				"',N'",
				this.Infor.DLLName,
				"',N'",
				this.Infor.SubSystemName,
				"',",
				this.Infor.FunctionID,
				",N'",
				this.Infor.FunctionName,
				"',N'",
				this.Infor.TableName,
				"',N'",
				this.Infor.Desc,
				"',",
				this.Infor.LOT,
				")"
			});
			ActionResult result;
			try
			{
				result = ((DataAccess.ExecuteNonQuery(Trans, CommandType.Text, text) > 0) ? ActionResult.Success : ActionResult.Error);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu vết:\n" + ex.Message);
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000DD14 File Offset: 0x0000BF14
		public void MergeTraceIntoHeader(ref DataTable Header, TraceInfor trace)
		{
			try
			{
				if (Header.Equals(null))
				{
					Utility.ShowMsg("Không thể gắn Trace vào Header vì đối tượng Header bạn truyền vào chưa được khởi tạo. Đề nghị bạn xem lại...");
				}
				else
				{
					DataRow dataRow;
					bool flag;
					if (Header.Rows.Count > 0)
					{
						dataRow = Header.Rows[0];
						flag = true;
					}
					else
					{
						flag = false;
						dataRow = Header.NewRow();
					}
					if (trace != null)
					{
						dataRow["ID"] = Utility.Int16Dbnull(trace.pID, 0);
						dataRow["BranchID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pBranchID));
						dataRow["UserName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pUserName));
						dataRow["CreatedDate"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pCreatedDate, DateTime.Now.ToShortDateString()));
						dataRow["IPAddress"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pIPAddress));
						dataRow["ComputerName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.ComputerName));
						dataRow["AccountName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.AccountName));
						dataRow["DLLName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.DLLName));
						dataRow["SubSystemName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pSubSystemName));
						dataRow["FunctionID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pFunctionID));
						dataRow["FunctionName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.FunctionName));
						dataRow["TableName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pTableName));
						dataRow["Desc"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pDesc));
						dataRow["LOT"] = Utility.Int16Dbnull(trace.pLO, 0);
						if (!flag)
						{
							Header.Rows.Add(dataRow);
						}
						Header.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo gán thông tin Trace vào Header:\n" + ex.Message);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000DF94 File Offset: 0x0000C194
		public void GetTraceInfoFromHeader(DataTable Header)
		{
			try
			{
				if (!Header.Equals(null))
				{
					this.Infor.ID = Utility.Int32Dbnull(Header.Rows[0]["ID"], 0);
					this.Infor.BranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["BranchID"]));
					this.Infor.UserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["UserName"]));
					this.Infor.CreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["CreatedDate"]));
					this.Infor.IPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["IPAddress"]));
					this.Infor.ComputerName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["ComputerName"]));
					this.Infor.AccountName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["AccountName"]));
					this.Infor.DLLName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["DLLName"]));
					this.Infor.SubSystemName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["SubSystemName"]));
					this.Infor.FunctionID = (int)Utility.Int16Dbnull(Header.Rows[0]["FunctionID"]);
					this.Infor.FunctionName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["FunctionName"]));
					this.Infor.TableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["TableName"]));
					this.Infor.Desc = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["Desc"]));
					this.Infor.LOT = Utility.Int16Dbnull(Header.Rows[0]["LOT"], 0);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy thông tin đối tượng lưu vết từ Header\n" + ex.Message);
			}
		}

		// Token: 0x040000A5 RID: 165
		public TraceInfor Infor;
	}
}
