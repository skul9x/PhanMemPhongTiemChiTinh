using System;

namespace CommonLibrary
{
	// Token: 0x0200000C RID: 12
	public class TraceInfor
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x0000B05C File Offset: 0x0000925C
		public TraceInfor()
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000B0DC File Offset: 0x000092DC
		public TraceInfor(string BranchID, string UserName, string Date, string IPAddress, string AssemblyName, int FunctionID)
		{
			this.BranchID = BranchID;
			this.UserName = UserName;
			this.Date = Date;
			this.IPAddress = IPAddress;
			this.AssemblyName = AssemblyName;
			this.FunctionID = FunctionID;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000B18C File Offset: 0x0000938C
		public TraceInfor(string BranchID, string UserName, string Date, string IPAddress, string AssemblyName, int FunctionID, string Table_Name, string Desc, short LO)
		{
			this.BranchID = BranchID;
			this.UserName = UserName;
			this.Date = Date;
			this.IPAddress = IPAddress;
			this.AssemblyName = AssemblyName;
			this.FunctionID = FunctionID;
			this.TableName = Table_Name;
			this.Desc = Desc;
			this.LOT = LO;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000B25C File Offset: 0x0000945C
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000B251 File Offset: 0x00009451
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000B280 File Offset: 0x00009480
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000B274 File Offset: 0x00009474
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000B2A4 File Offset: 0x000094A4
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000B298 File Offset: 0x00009498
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0000B2C8 File Offset: 0x000094C8
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000B2BC File Offset: 0x000094BC
		public string pCreatedDate
		{
			get
			{
				return this.Date;
			}
			set
			{
				this.Date = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000B2EC File Offset: 0x000094EC
		// (set) Token: 0x060000BC RID: 188 RVA: 0x0000B2E0 File Offset: 0x000094E0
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000B310 File Offset: 0x00009510
		// (set) Token: 0x060000BE RID: 190 RVA: 0x0000B304 File Offset: 0x00009504
		public string pAssemblyName
		{
			get
			{
				return this.AssemblyName;
			}
			set
			{
				this.AssemblyName = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x0000B334 File Offset: 0x00009534
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000B328 File Offset: 0x00009528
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000B358 File Offset: 0x00009558
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000B34C File Offset: 0x0000954C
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000B37C File Offset: 0x0000957C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000B370 File Offset: 0x00009570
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000B3A0 File Offset: 0x000095A0
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000B394 File Offset: 0x00009594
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

		// Token: 0x04000084 RID: 132
		public int ID = -1;

		// Token: 0x04000085 RID: 133
		public string BranchID = "Unknown";

		// Token: 0x04000086 RID: 134
		public string UserName = "Unknown";

		// Token: 0x04000087 RID: 135
		public string Date = DateTime.Now.ToShortDateString();

		// Token: 0x04000088 RID: 136
		public string IPAddress = "127.0.0.1";

		// Token: 0x04000089 RID: 137
		public string AssemblyName = "Unknown";

		// Token: 0x0400008A RID: 138
		public int FunctionID = -1;

		// Token: 0x0400008B RID: 139
		public string TableName = "Unknown";

		// Token: 0x0400008C RID: 140
		public string Desc = "Unknown";

		// Token: 0x0400008D RID: 141
		public short LOT = 0;
	}
}
