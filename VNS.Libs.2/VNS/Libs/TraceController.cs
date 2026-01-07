using System;
using System.Data;
using System.Data.SqlClient;

namespace VNS.Libs
{
	// Token: 0x02000064 RID: 100
	public class TraceController
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x00019DCC File Offset: 0x00017FCC
		public TraceController()
		{
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00019DD7 File Offset: 0x00017FD7
		public TraceController(TraceInfor Infor)
		{
			this.Infor = Infor;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00019DEC File Offset: 0x00017FEC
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
				result = ActionResult.Success;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu vết:\n" + ex.Message);
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00019FBC File Offset: 0x000181BC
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

		// Token: 0x0600059B RID: 1435 RVA: 0x0001A23C File Offset: 0x0001843C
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

		// Token: 0x040002EC RID: 748
		public TraceInfor Infor;
	}
}
