using System;

namespace VNS.Libs
{
	// Token: 0x0200002E RID: 46
	public class TraceInfor
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
		public TraceInfor()
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000DF9C File Offset: 0x0000C19C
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

		// Token: 0x06000176 RID: 374 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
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
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000E1BC File Offset: 0x0000C3BC
		// (set) Token: 0x06000177 RID: 375 RVA: 0x0000E1B1 File Offset: 0x0000C3B1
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
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000E1E0 File Offset: 0x0000C3E0
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000E1D4 File Offset: 0x0000C3D4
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
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000E204 File Offset: 0x0000C404
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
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
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000E228 File Offset: 0x0000C428
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0000E21C File Offset: 0x0000C41C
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
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000E24C File Offset: 0x0000C44C
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0000E240 File Offset: 0x0000C440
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
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000E270 File Offset: 0x0000C470
		// (set) Token: 0x06000181 RID: 385 RVA: 0x0000E264 File Offset: 0x0000C464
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
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000E294 File Offset: 0x0000C494
		// (set) Token: 0x06000183 RID: 387 RVA: 0x0000E288 File Offset: 0x0000C488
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
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0000E2AC File Offset: 0x0000C4AC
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
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000E2DC File Offset: 0x0000C4DC
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0000E2D0 File Offset: 0x0000C4D0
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
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000E300 File Offset: 0x0000C500
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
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

		// Token: 0x040000C0 RID: 192
		public int ID = -1;

		// Token: 0x040000C1 RID: 193
		public string BranchID = "Unknown";

		// Token: 0x040000C2 RID: 194
		public string UserName = "Unknown";

		// Token: 0x040000C3 RID: 195
		public string CreatedDate = DateTime.Now.ToShortDateString();

		// Token: 0x040000C4 RID: 196
		public string IPAddress = "127.0.0.1";

		// Token: 0x040000C5 RID: 197
		public string SubSystemName = "Unknown";

		// Token: 0x040000C6 RID: 198
		public int FunctionID = -1;

		// Token: 0x040000C7 RID: 199
		public string TableName = "Unknown";

		// Token: 0x040000C8 RID: 200
		public string Desc = "Unknown";

		// Token: 0x040000C9 RID: 201
		public short LOT = 0;

		// Token: 0x040000CA RID: 202
		public string FunctionName = "";

		// Token: 0x040000CB RID: 203
		public string ComputerName = "";

		// Token: 0x040000CC RID: 204
		public string DLLName = "";

		// Token: 0x040000CD RID: 205
		public string AccountName = "";
	}
}
