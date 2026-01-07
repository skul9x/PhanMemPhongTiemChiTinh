using System;

namespace System.Data.Odbc
{
	/// <summary>Collects information relevant to a warning or error returned by the data source.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200029B RID: 667
	[Serializable]
	public sealed class OdbcError
	{
		// Token: 0x060028C9 RID: 10441 RVA: 0x0011066C File Offset: 0x0010FA6C
		internal OdbcError(string source, string message, string state, int nativeerror)
		{
			this._source = source;
			this._message = message;
			this._state = state;
			this._nativeerror = nativeerror;
		}

		/// <summary>Gets a short description of the error.</summary>
		/// <returns>A description of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060028CA RID: 10442 RVA: 0x0011069C File Offset: 0x0010FA9C
		public string Message
		{
			get
			{
				if (this._message == null)
				{
					return string.Empty;
				}
				return this._message;
			}
		}

		/// <summary>Gets the five-character error code that follows the ANSI SQL standard for the database.</summary>
		/// <returns>The five-character error code, which identifies the source of the error if the error can be issued from more than one place.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060028CB RID: 10443 RVA: 0x001106C0 File Offset: 0x0010FAC0
		public string SQLState
		{
			get
			{
				return this._state;
			}
		}

		/// <summary>Gets the data source-specific error information.</summary>
		/// <returns>The data source-specific error information.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x001106D4 File Offset: 0x0010FAD4
		public int NativeError
		{
			get
			{
				return this._nativeerror;
			}
		}

		/// <summary>Gets the name of the driver that generated the error.</summary>
		/// <returns>The name of the driver that generated the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x001106E8 File Offset: 0x0010FAE8
		public string Source
		{
			get
			{
				if (this._source == null)
				{
					return string.Empty;
				}
				return this._source;
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x0011070C File Offset: 0x0010FB0C
		internal void SetSource(string Source)
		{
			this._source = Source;
		}

		/// <summary>Gets the complete text of the error message.</summary>
		/// <returns>The complete text of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060028CF RID: 10447 RVA: 0x00110720 File Offset: 0x0010FB20
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001A9A RID: 6810
		internal string _message;

		// Token: 0x04001A9B RID: 6811
		internal string _state;

		// Token: 0x04001A9C RID: 6812
		internal int _nativeerror;

		// Token: 0x04001A9D RID: 6813
		internal string _source;
	}
}
