using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000035 RID: 53
	public class TraceInfor
	{
		// Token: 0x06000198 RID: 408 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		public TraceInfor()
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000D798 File Offset: 0x0000B998
		public TraceInfor(string BranchID, string UserName, string Date, string IPAddress, string DLLName, string SubSystemName, int FunctionID, string FunctionName, string ComputerName, string AccountName)
		{
			this.BranchID = BranchID;
			this.UserName = UserName;
			this.CreatedDate = Date;
			this.IPAddress = IPAddress;
			this.SubSystemName = SubSystemName;
			this.FunctionID = FunctionID;
			this.DLLName = DLLName;
			this.FunctionID = FunctionID;
			this.FunctionName = FunctionName;
			this.ComputerName = ComputerName;
			this.AccountName = AccountName;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000D89C File Offset: 0x0000BA9C
		public TraceInfor(string BranchID, string UserName, string Date, string IPAddress, string DLLName, string SubSystemName, int FunctionID, string FunctionName, string ComputerName, string AccountName, string Table_Name, string Desc, short LOT)
		{
			this.BranchID = BranchID;
			this.UserName = UserName;
			this.CreatedDate = Date;
			this.IPAddress = IPAddress;
			this.SubSystemName = SubSystemName;
			this.DLLName = DLLName;
			this.FunctionID = FunctionID;
			this.FunctionName = FunctionName;
			this.ComputerName = ComputerName;
			this.AccountName = AccountName;
			this.TableName = Table_Name;
			this.Desc = Desc;
			this.LOT = LOT;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
		// (set) Token: 0x0600019B RID: 411 RVA: 0x0000D9AD File Offset: 0x0000BBAD
		public int pID
		{
			get
			{
				return this.ID;
			}
			set
			{
				this.ID = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000D9DC File Offset: 0x0000BBDC
		// (set) Token: 0x0600019D RID: 413 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		public string pBranchID
		{
			get
			{
				return this.BranchID;
			}
			set
			{
				this.BranchID = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000DA00 File Offset: 0x0000BC00
		// (set) Token: 0x0600019F RID: 415 RVA: 0x0000D9F4 File Offset: 0x0000BBF4
		public string pUserName
		{
			get
			{
				return this.UserName;
			}
			set
			{
				this.UserName = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000DA24 File Offset: 0x0000BC24
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x0000DA18 File Offset: 0x0000BC18
		public string pCreatedDate
		{
			get
			{
				return this.CreatedDate;
			}
			set
			{
				this.CreatedDate = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000DA48 File Offset: 0x0000BC48
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000DA3C File Offset: 0x0000BC3C
		public string pIPAddress
		{
			get
			{
				return this.IPAddress;
			}
			set
			{
				this.IPAddress = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000DA60 File Offset: 0x0000BC60
		public string pSubSystemName
		{
			get
			{
				return this.SubSystemName;
			}
			set
			{
				this.SubSystemName = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000DA90 File Offset: 0x0000BC90
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000DA84 File Offset: 0x0000BC84
		public int pFunctionID
		{
			get
			{
				return this.FunctionID;
			}
			set
			{
				this.FunctionID = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000DAA8 File Offset: 0x0000BCA8
		public string pTableName
		{
			get
			{
				return this.TableName;
			}
			set
			{
				this.TableName = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		// (set) Token: 0x060001AB RID: 427 RVA: 0x0000DACC File Offset: 0x0000BCCC
		public string pDesc
		{
			get
			{
				return this.Desc;
			}
			set
			{
				this.Desc = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
		public short pLO
		{
			get
			{
				return this.LOT;
			}
			set
			{
				this.LOT = value;
			}
		}

		// Token: 0x04000097 RID: 151
		public string AccountName = "";

		// Token: 0x04000098 RID: 152
		public string BranchID = "Unknown";

		// Token: 0x04000099 RID: 153
		public string ComputerName = "";

		// Token: 0x0400009A RID: 154
		public string CreatedDate = DateTime.Now.ToShortDateString();

		// Token: 0x0400009B RID: 155
		public string DLLName = "";

		// Token: 0x0400009C RID: 156
		public string Desc = "Unknown";

		// Token: 0x0400009D RID: 157
		public int FunctionID = -1;

		// Token: 0x0400009E RID: 158
		public string FunctionName = "";

		// Token: 0x0400009F RID: 159
		public int ID = -1;

		// Token: 0x040000A0 RID: 160
		public string IPAddress = "127.0.0.1";

		// Token: 0x040000A1 RID: 161
		public short LOT = 0;

		// Token: 0x040000A2 RID: 162
		public string SubSystemName = "Unknown";

		// Token: 0x040000A3 RID: 163
		public string TableName = "Unknown";

		// Token: 0x040000A4 RID: 164
		public string UserName = "Unknown";
	}
}
