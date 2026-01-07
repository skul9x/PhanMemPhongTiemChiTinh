using System;

namespace VNS.Libs
{
	// Token: 0x02000063 RID: 99
	public class TraceInfor
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x000199A4 File Offset: 0x00017BA4
		public TraceInfor()
		{
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00019A50 File Offset: 0x00017C50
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

		// Token: 0x06000582 RID: 1410 RVA: 0x00019B54 File Offset: 0x00017D54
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00019C70 File Offset: 0x00017E70
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x00019C65 File Offset: 0x00017E65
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00019C94 File Offset: 0x00017E94
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00019C88 File Offset: 0x00017E88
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

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00019CB8 File Offset: 0x00017EB8
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00019CAC File Offset: 0x00017EAC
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

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x00019CDC File Offset: 0x00017EDC
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00019CD0 File Offset: 0x00017ED0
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

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x00019D00 File Offset: 0x00017F00
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x00019CF4 File Offset: 0x00017EF4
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

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00019D24 File Offset: 0x00017F24
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00019D18 File Offset: 0x00017F18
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

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00019D48 File Offset: 0x00017F48
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00019D3C File Offset: 0x00017F3C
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

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00019D6C File Offset: 0x00017F6C
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00019D60 File Offset: 0x00017F60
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

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00019D90 File Offset: 0x00017F90
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00019D84 File Offset: 0x00017F84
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

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00019DB4 File Offset: 0x00017FB4
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x00019DA8 File Offset: 0x00017FA8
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

		// Token: 0x040002DE RID: 734
		public int ID = -1;

		// Token: 0x040002DF RID: 735
		public string BranchID = "Unknown";

		// Token: 0x040002E0 RID: 736
		public string UserName = "Unknown";

		// Token: 0x040002E1 RID: 737
		public string CreatedDate = DateTime.Now.ToShortDateString();

		// Token: 0x040002E2 RID: 738
		public string IPAddress = "127.0.0.1";

		// Token: 0x040002E3 RID: 739
		public string SubSystemName = "Unknown";

		// Token: 0x040002E4 RID: 740
		public int FunctionID = -1;

		// Token: 0x040002E5 RID: 741
		public string TableName = "Unknown";

		// Token: 0x040002E6 RID: 742
		public string Desc = "Unknown";

		// Token: 0x040002E7 RID: 743
		public short LOT = 0;

		// Token: 0x040002E8 RID: 744
		public string FunctionName = "";

		// Token: 0x040002E9 RID: 745
		public string ComputerName = "";

		// Token: 0x040002EA RID: 746
		public string DLLName = "";

		// Token: 0x040002EB RID: 747
		public string AccountName = "";
	}
}
