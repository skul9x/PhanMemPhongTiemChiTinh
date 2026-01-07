using System;
using System.Collections.Generic;
using System.Data;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the QueryParameterCollection class
	/// </summary>
	// Token: 0x0200008D RID: 141
	public class QueryParameterCollection : List<QueryParameter>
	{
		/// <summary>
		/// Checks to see if specified parameter exists in the current collection
		/// </summary>
		/// <param name="parameterName"></param>
		/// <returns></returns>
		// Token: 0x060007BB RID: 1979 RVA: 0x000250F0 File Offset: 0x000232F0
		public bool Contains(string parameterName)
		{
			foreach (QueryParameter queryParameter in this)
			{
				if (Utility.IsMatch(queryParameter.ParameterName, parameterName, true))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// returns the specified QueryParameter, if it exists in this collection
		/// </summary>
		/// <param name="parameterName"></param>
		/// <returns></returns>
		// Token: 0x060007BC RID: 1980 RVA: 0x00025150 File Offset: 0x00023350
		public QueryParameter GetParameter(string parameterName)
		{
			foreach (QueryParameter queryParameter in this)
			{
				if (Utility.IsMatch(queryParameter.ParameterName, parameterName, true))
				{
					return queryParameter;
				}
			}
			return null;
		}

		/// <summary>
		/// Adds the specified parameter name.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="value">The value.</param>
		// Token: 0x060007BD RID: 1981 RVA: 0x000251B0 File Offset: 0x000233B0
		public void Add(string parameterName, object value)
		{
			this.Add(parameterName, value, DbType.AnsiString, ParameterDirection.Input);
		}

		/// <summary>
		/// Adds the specified parameter name.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="value">The value.</param>
		/// <param name="dataType">Type of the data.</param>
		// Token: 0x060007BE RID: 1982 RVA: 0x000251BC File Offset: 0x000233BC
		public void Add(string parameterName, object value, DbType dataType)
		{
			this.Add(parameterName, value, dataType, ParameterDirection.Input);
		}

		/// <summary>
		/// Adds the specified parameter name.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="value">The value.</param>
		/// <param name="dataType">Type of the data.</param>
		/// <param name="mode">The mode.</param>
		// Token: 0x060007BF RID: 1983 RVA: 0x000251C8 File Offset: 0x000233C8
		public void Add(string parameterName, object value, DbType dataType, ParameterDirection mode)
		{
			if (this.Contains(parameterName))
			{
				base.Remove(this.GetParameter(parameterName));
			}
			base.Add(new QueryParameter
			{
				ParameterName = parameterName,
				ParameterValue = value,
				DataType = dataType,
				Mode = mode
			});
		}
	}
}
