using System;
using System.Data;

namespace CommonLibrary
{
	// Token: 0x0200000D RID: 13
	public class TraceController
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x0000B3B8 File Offset: 0x000095B8
		public TraceController()
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000B3C3 File Offset: 0x000095C3
		public TraceController(TraceInfor Infor)
		{
			this.Infor = Infor;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000B3D8 File Offset: 0x000095D8
		public bool Save()
		{
			string text = "INSERT INTO TRACE(BranchID,UserName,CreatedDate,IPAddress,AssemblyName,FunctionID,TableName,[Desc],LO)";
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				" VALUES('",
				this.Infor.BranchID,
				"','",
				this.Infor.UserName,
				"',CONVERT(datetime,'",
				this.Infor.Date,
				"',103),'"
			});
			object obj = text;
			text = string.Concat(new object[]
			{
				obj,
				this.Infor.IPAddress,
				"',N'",
				this.Infor.AssemblyName,
				"',N'",
				this.Infor.FunctionID,
				"','",
				this.Infor.TableName,
				"',N'",
				this.Infor.Desc,
				"',",
				this.Infor.LOT,
				")"
			});
			bool result;
			try
			{
				result = true;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu vết:\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000B540 File Offset: 0x00009740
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
					dataRow["ID"] = Utility.Int16Dbnull(trace.pID, 0);
					dataRow["BranchID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pBranchID));
					dataRow["UserName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pUserName));
					dataRow["CreatedDate"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pCreatedDate, DateTime.Now.ToShortDateString()));
					dataRow["IPAddress"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pIPAddress));
					dataRow["AssemblyName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pAssemblyName));
					dataRow["FunctionID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pFunctionID));
					dataRow["TableName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pTableName));
					dataRow["Desc"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pDesc));
					dataRow["LO"] = Utility.Int16Dbnull(trace.pLO, 0);
					if (!flag)
					{
						Header.Rows.Add(dataRow);
					}
					Header.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo gán thông tin Trace vào Header:\n" + ex.Message);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000B740 File Offset: 0x00009940
		public void GetTraceInfoFromHeader(DataTable Header)
		{
			try
			{
				if (!Header.Equals(null))
				{
					this.Infor.ID = Utility.Int32Dbnull(Header.Rows[0]["ID"], 0);
					this.Infor.BranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["BranchID"]));
					this.Infor.UserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["UserName"]));
					this.Infor.Date = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["CreatedDate"]));
					this.Infor.IPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["IPAddress"]));
					this.Infor.AssemblyName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["AssemblyName"]));
					this.Infor.FunctionID = (int)Utility.Int16Dbnull(Header.Rows[0]["FunctionID"]);
					this.Infor.TableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["TableName"]));
					this.Infor.Desc = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["Desc"]));
					this.Infor.LOT = Utility.Int16Dbnull(Header.Rows[0]["LO"], 0);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy thông tin đối tượng lưu vết từ Header\n" + ex.Message);
			}
		}

		// Token: 0x0400008E RID: 142
		public TraceInfor Infor;
	}
}
