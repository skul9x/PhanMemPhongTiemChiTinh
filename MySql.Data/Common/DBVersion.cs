using System;
using System.Globalization;
using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.Common
{
	// Token: 0x0200004B RID: 75
	internal struct DBVersion
	{
		// Token: 0x0600039B RID: 923 RVA: 0x0001675D File Offset: 0x0001575D
		public DBVersion(string s, int major, int minor, int build)
		{
			this.major = major;
			this.minor = minor;
			this.build = build;
			this.srcString = s;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0001677C File Offset: 0x0001577C
		public int Major
		{
			get
			{
				return this.major;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00016784 File Offset: 0x00015784
		public int Minor
		{
			get
			{
				return this.minor;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0001678C File Offset: 0x0001578C
		public int Build
		{
			get
			{
				return this.build;
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00016794 File Offset: 0x00015794
		public static DBVersion Parse(string versionString)
		{
			int num = 0;
			int num2 = versionString.IndexOf('.', num);
			if (num2 == -1)
			{
				throw new MySqlException(Resources.BadVersionFormat);
			}
			string value = versionString.Substring(num, num2 - num).Trim();
			int num3 = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
			num = num2 + 1;
			num2 = versionString.IndexOf('.', num);
			if (num2 == -1)
			{
				throw new MySqlException(Resources.BadVersionFormat);
			}
			value = versionString.Substring(num, num2 - num).Trim();
			int num4 = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
			num = num2 + 1;
			int num5 = num;
			while (num5 < versionString.Length && char.IsDigit(versionString, num5))
			{
				num5++;
			}
			value = versionString.Substring(num, num5 - num).Trim();
			int num6 = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
			return new DBVersion(versionString, num3, num4, num6);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001685E File Offset: 0x0001585E
		public bool isAtLeast(int majorNum, int minorNum, int buildNum)
		{
			return this.major > majorNum || (this.major == majorNum && this.minor > minorNum) || (this.major == majorNum && this.minor == minorNum && this.build >= buildNum);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001689D File Offset: 0x0001589D
		public override string ToString()
		{
			return this.srcString;
		}

		// Token: 0x0400027C RID: 636
		private int major;

		// Token: 0x0400027D RID: 637
		private int minor;

		// Token: 0x0400027E RID: 638
		private int build;

		// Token: 0x0400027F RID: 639
		private string srcString;
	}
}
