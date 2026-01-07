using System;
using System.Text;

namespace System.Data.Odbc
{
	/// <summary>Provides data for the <see cref="E:System.Data.Odbc.OdbcConnection.InfoMessage" /> event.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002A2 RID: 674
	public sealed class OdbcInfoMessageEventArgs : EventArgs
	{
		// Token: 0x060028F8 RID: 10488 RVA: 0x00110E94 File Offset: 0x00110294
		internal OdbcInfoMessageEventArgs(OdbcErrorCollection errors)
		{
			this._errors = errors;
		}

		/// <summary>Gets the collection of warnings sent from the data source.</summary>
		/// <returns>The collection of warnings sent from the data source.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060028F9 RID: 10489 RVA: 0x00110EB0 File Offset: 0x001102B0
		public OdbcErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		/// <summary>Gets the full text of the error sent from the database.</summary>
		/// <returns>The full text of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060028FA RID: 10490 RVA: 0x00110EC4 File Offset: 0x001102C4
		public string Message
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.Errors)
				{
					OdbcError odbcError = (OdbcError)obj;
					if (0 < stringBuilder.Length)
					{
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(odbcError.Message);
				}
				return stringBuilder.ToString();
			}
		}

		/// <summary>Retrieves a string representation of the <see cref="E:System.Data.Odbc.OdbcConnection.InfoMessage" /> event.</summary>
		/// <returns>A string representing the <see cref="E:System.Data.Odbc.OdbcConnection.InfoMessage" /> event.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060028FB RID: 10491 RVA: 0x00110F50 File Offset: 0x00110350
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001AA4 RID: 6820
		private OdbcErrorCollection _errors;
	}
}
