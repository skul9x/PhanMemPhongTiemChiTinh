using System;
using System.Globalization;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000025 RID: 37
	public class ConnectionString
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00003A84 File Offset: 0x00002A84
		public ConnectionString(string connectionString, string userIdTokens, string passwordTokens)
		{
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "connectionString");
			}
			if (string.IsNullOrEmpty(userIdTokens))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "userIdTokens");
			}
			if (string.IsNullOrEmpty(passwordTokens))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "passwordTokens");
			}
			this.connectionString = connectionString;
			this.userIdTokens = userIdTokens;
			this.passwordTokens = passwordTokens;
			this.connectionStringWithoutCredentials = null;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003AFC File Offset: 0x00002AFC
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00003B50 File Offset: 0x00002B50
		public string UserName
		{
			get
			{
				string text = this.connectionString.ToLower(CultureInfo.CurrentCulture);
				int num;
				int num2;
				this.GetTokenPositions(this.userIdTokens, out num, out num2);
				if (0 <= num)
				{
					int num3 = text.IndexOf(';', num2);
					return this.connectionString.Substring(num2, num3 - num2);
				}
				return string.Empty;
			}
			set
			{
				string text = this.connectionString.ToLower(CultureInfo.CurrentCulture);
				int num;
				int num2;
				this.GetTokenPositions(this.userIdTokens, out num, out num2);
				if (0 <= num)
				{
					int startIndex = text.IndexOf(';', num2);
					this.connectionString = this.connectionString.Substring(0, num2) + value + this.connectionString.Substring(startIndex);
					return;
				}
				string[] array = this.userIdTokens.Split(new char[]
				{
					','
				});
				object obj = this.connectionString;
				this.connectionString = string.Concat(new object[]
				{
					obj,
					array[0],
					value,
					';'
				});
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003C0C File Offset: 0x00002C0C
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00003C60 File Offset: 0x00002C60
		public string Password
		{
			get
			{
				string text = this.connectionString.ToLower(CultureInfo.CurrentCulture);
				int num;
				int num2;
				this.GetTokenPositions(this.passwordTokens, out num, out num2);
				if (0 <= num)
				{
					int num3 = text.IndexOf(';', num2);
					return this.connectionString.Substring(num2, num3 - num2);
				}
				return string.Empty;
			}
			set
			{
				string text = this.connectionString.ToLower(CultureInfo.CurrentCulture);
				int num;
				int num2;
				this.GetTokenPositions(this.passwordTokens, out num, out num2);
				if (0 <= num)
				{
					int startIndex = text.IndexOf(';', num2);
					this.connectionString = this.connectionString.Substring(0, num2) + value + this.connectionString.Substring(startIndex);
					return;
				}
				string[] array = this.passwordTokens.Split(new char[]
				{
					','
				});
				object obj = this.connectionString;
				this.connectionString = string.Concat(new object[]
				{
					obj,
					array[0],
					value,
					';'
				});
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003D1A File Offset: 0x00002D1A
		public override string ToString()
		{
			return this.connectionString;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003D22 File Offset: 0x00002D22
		public string ToStringNoCredentials()
		{
			if (this.connectionStringWithoutCredentials == null)
			{
				this.connectionStringWithoutCredentials = this.RemoveCredentials(this.connectionString);
			}
			return this.connectionStringWithoutCredentials;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003D44 File Offset: 0x00002D44
		public ConnectionString CreateNewConnectionString(string connectionStringToFormat)
		{
			return new ConnectionString(connectionStringToFormat, this.userIdTokens, this.passwordTokens);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003D58 File Offset: 0x00002D58
		private void GetTokenPositions(string tokenString, out int tokenPos, out int tokenMPos)
		{
			string[] array = tokenString.Split(new char[]
			{
				','
			});
			int num = -1;
			string text = this.connectionString.ToLower(CultureInfo.CurrentCulture);
			tokenPos = -1;
			tokenMPos = -1;
			foreach (string text2 in array)
			{
				int num2 = text.IndexOf(text2);
				if (num2 > num)
				{
					tokenPos = num2;
					tokenMPos = num2 + text2.Length;
					num = num2;
				}
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003DD4 File Offset: 0x00002DD4
		private string RemoveCredentials(string connectionStringToModify)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = connectionStringToModify.ToLower(CultureInfo.CurrentCulture).Split(new char[]
			{
				';'
			});
			string text = this.userIdTokens + "," + this.passwordTokens;
			string[] array2 = text.ToLower(CultureInfo.CurrentCulture).Split(new char[]
			{
				','
			});
			foreach (string text2 in array)
			{
				bool flag = false;
				string text3 = text2.Trim();
				if (text3.Length != 0)
				{
					foreach (string value in array2)
					{
						if (text3.StartsWith(value))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						stringBuilder.Append(text3 + ';');
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400002C RID: 44
		private const char CONNSTRING_DELIM = ';';

		// Token: 0x0400002D RID: 45
		private string connectionString;

		// Token: 0x0400002E RID: 46
		private string connectionStringWithoutCredentials;

		// Token: 0x0400002F RID: 47
		private string userIdTokens;

		// Token: 0x04000030 RID: 48
		private string passwordTokens;
	}
}
