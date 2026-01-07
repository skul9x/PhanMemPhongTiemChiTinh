using System;
using System.Text;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000193 RID: 403
	public class NumericFieldObjectInstance : FieldObjectInstance
	{
		// Token: 0x060007BD RID: 1981 RVA: 0x0001CB40 File Offset: 0x0001BB40
		public NumericFieldObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.NumericFieldObjectInstance;
			this.m_FieldIsNumeric = true;
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0001CBAC File Offset: 0x0001BBAC
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x0001CBC4 File Offset: 0x0001BBC4
		public string FixedLeft
		{
			get
			{
				return this.m_FixedLeft;
			}
			set
			{
				this.m_FixedLeft = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0001CBD0 File Offset: 0x0001BBD0
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x0001CBE8 File Offset: 0x0001BBE8
		public string FixedLeftReserve
		{
			get
			{
				return this.m_FixedLeftReserve;
			}
			set
			{
				this.m_FixedLeftReserve = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0001CBF4 File Offset: 0x0001BBF4
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x0001CC0C File Offset: 0x0001BC0C
		public string FixedRight
		{
			get
			{
				return this.m_FixedRight;
			}
			set
			{
				this.m_FixedRight = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0001CC18 File Offset: 0x0001BC18
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x0001CC30 File Offset: 0x0001BC30
		public string FixedRightReserve
		{
			get
			{
				return this.m_FixedRightReserve;
			}
			set
			{
				this.m_FixedRightReserve = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0001CC3C File Offset: 0x0001BC3C
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x0001CC54 File Offset: 0x0001BC54
		public string LeftFill
		{
			get
			{
				return this.m_LeftFill;
			}
			set
			{
				this.m_LeftFill = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0001CC60 File Offset: 0x0001BC60
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0001CC78 File Offset: 0x0001BC78
		public string RightFill
		{
			get
			{
				return this.m_RightFill;
			}
			set
			{
				this.m_RightFill = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0001CC84 File Offset: 0x0001BC84
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0001CC9C File Offset: 0x0001BC9C
		public string Prefix
		{
			get
			{
				return this.m_Prefix;
			}
			set
			{
				this.m_Prefix = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0001CCA8 File Offset: 0x0001BCA8
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x0001CCC0 File Offset: 0x0001BCC0
		public string PrefixReserve
		{
			get
			{
				return this.m_PrefixReserve;
			}
			set
			{
				this.m_PrefixReserve = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0001CCCC File Offset: 0x0001BCCC
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0001CCE4 File Offset: 0x0001BCE4
		public string Suffix
		{
			get
			{
				return this.m_Suffix;
			}
			set
			{
				this.m_Suffix = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0001CCF0 File Offset: 0x0001BCF0
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0001CD08 File Offset: 0x0001BD08
		public string SuffixReserve
		{
			get
			{
				return this.m_SuffixReserve;
			}
			set
			{
				this.m_SuffixReserve = value;
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0001CD14 File Offset: 0x0001BD14
		public override string getObjectText()
		{
			string result;
			if (this.m_TextLines.Count <= 0)
			{
				result = "";
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (((string)this.m_TextLines[0]).Length > 0)
				{
					if (this.m_FixedLeft.Length > 0)
					{
						stringBuilder.Append(this.m_FixedLeft);
					}
					if (this.m_LeftFill.Length > 0)
					{
						stringBuilder.Append(this.m_LeftFill);
					}
					if (this.m_Prefix.Length > 0)
					{
						stringBuilder.Append(this.m_Prefix);
					}
					stringBuilder.Append((string)this.m_TextLines[0]);
					if (this.m_Suffix.Length > 0)
					{
						stringBuilder.Append(this.m_Suffix);
					}
					if (this.m_RightFill.Length > 0)
					{
						stringBuilder.Append(this.m_RightFill);
					}
					if (this.m_FixedRight.Length > 0)
					{
						stringBuilder.Append(this.m_FixedRight);
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x04000FEC RID: 4076
		private string m_FixedLeft = null;

		// Token: 0x04000FED RID: 4077
		private string m_FixedLeftReserve = null;

		// Token: 0x04000FEE RID: 4078
		private string m_FixedRight = null;

		// Token: 0x04000FEF RID: 4079
		private string m_FixedRightReserve = null;

		// Token: 0x04000FF0 RID: 4080
		private string m_LeftFill = null;

		// Token: 0x04000FF1 RID: 4081
		private string m_RightFill = null;

		// Token: 0x04000FF2 RID: 4082
		private string m_Prefix = null;

		// Token: 0x04000FF3 RID: 4083
		private string m_PrefixReserve = null;

		// Token: 0x04000FF4 RID: 4084
		private string m_Suffix = null;

		// Token: 0x04000FF5 RID: 4085
		private string m_SuffixReserve = null;
	}
}
