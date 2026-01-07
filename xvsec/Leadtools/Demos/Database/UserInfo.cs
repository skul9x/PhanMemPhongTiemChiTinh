using System;

namespace Leadtools.Demos.Database
{
	// Token: 0x02000003 RID: 3
	public class UserInfo
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002B70 File Offset: 0x00000D70
		public string Id
		{
			get
			{
				return this._Id;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002B88 File Offset: 0x00000D88
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public string CusName
		{
			get
			{
				return this._CusName;
			}
			set
			{
				this._CusName = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002BAC File Offset: 0x00000DAC
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002BC4 File Offset: 0x00000DC4
		public string HardwareID
		{
			get
			{
				return this._HardwareID;
			}
			set
			{
				this._HardwareID = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002BD0 File Offset: 0x00000DD0
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002BE8 File Offset: 0x00000DE8
		public string CusKey
		{
			get
			{
				return this._CusKey;
			}
			set
			{
				this._CusKey = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002BF4 File Offset: 0x00000DF4
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002C0C File Offset: 0x00000E0C
		public string AppName
		{
			get
			{
				return this._AppName;
			}
			set
			{
				this._AppName = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002C18 File Offset: 0x00000E18
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002C30 File Offset: 0x00000E30
		public string Exp
		{
			get
			{
				return this._Exp;
			}
			set
			{
				this._Exp = value;
			}
		}

		// Token: 0x04000011 RID: 17
		public string _Id;

		// Token: 0x04000012 RID: 18
		private string _CusName;

		// Token: 0x04000013 RID: 19
		private string _HardwareID;

		// Token: 0x04000014 RID: 20
		internal string _CusKey;

		// Token: 0x04000015 RID: 21
		private string _AppName;

		// Token: 0x04000016 RID: 22
		private string _Exp;
	}
}
