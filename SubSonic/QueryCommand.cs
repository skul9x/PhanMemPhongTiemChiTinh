using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the QueryCommand class
	/// </summary>
	// Token: 0x0200008F RID: 143
	public class QueryCommand
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.QueryCommand" /> class.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x060007C2 RID: 1986 RVA: 0x00025228 File Offset: 0x00023428
		public QueryCommand(string sql, string providerName)
		{
			this.ProviderName = providerName;
			this.Provider = DataService.GetInstance(providerName);
			this.commandSql = sql;
			this.CommandType = CommandType.Text;
			this.parameters = new QueryParameterCollection();
			this.OutputValues = new List<object>();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.QueryCommand" /> class.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		// Token: 0x060007C3 RID: 1987 RVA: 0x00025288 File Offset: 0x00023488
		[Obsolete("Deprecated: Use QueryCommand(string sql, string providerName) instead.")]
		public QueryCommand(string sql)
		{
			this.ProviderName = DataService.Provider.Name;
			this.Provider = DataService.Provider;
			this.commandSql = sql;
			this.CommandType = CommandType.Text;
			this.parameters = new QueryParameterCollection();
			this.OutputValues = new List<object>();
		}

		/// <summary>
		/// Gets or sets the command timeout (in seconds).
		/// </summary>
		/// <value>The command timeout.</value>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000252ED File Offset: 0x000234ED
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x000252F5 File Offset: 0x000234F5
		public int CommandTimeout
		{
			get
			{
				return this.commandTimeout;
			}
			set
			{
				this.commandTimeout = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x000252FE File Offset: 0x000234FE
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00025306 File Offset: 0x00023506
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			set
			{
				this._providerName = value;
			}
		}

		/// <summary>
		/// Gets or sets the provider.
		/// </summary>
		/// <value>The provider.</value>
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0002530F File Offset: 0x0002350F
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00025317 File Offset: 0x00023517
		public DataProvider Provider
		{
			get
			{
				return this._provider;
			}
			set
			{
				this._provider = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the command.
		/// </summary>
		/// <value>The type of the command.</value>
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x00025320 File Offset: 0x00023520
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x00025328 File Offset: 0x00023528
		public CommandType CommandType
		{
			get
			{
				return this.commandType;
			}
			set
			{
				this.commandType = value;
			}
		}

		/// <summary>
		/// Gets or sets the command SQL.
		/// </summary>
		/// <value>The command SQL.</value>
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x00025331 File Offset: 0x00023531
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00025339 File Offset: 0x00023539
		public string CommandSql
		{
			get
			{
				return this.commandSql;
			}
			set
			{
				this.commandSql = value;
			}
		}

		/// <summary>
		/// Gets or sets the parameters.
		/// </summary>
		/// <value>The parameters.</value>
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00025342 File Offset: 0x00023542
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0002534A File Offset: 0x0002354A
		public QueryParameterCollection Parameters
		{
			get
			{
				return this.parameters;
			}
			set
			{
				this.parameters = value;
			}
		}

		/// <summary>
		/// Determines whether [has output params].
		/// </summary>
		/// <returns>
		/// 	<c>true</c> if [has output params]; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060007D0 RID: 2000 RVA: 0x00025354 File Offset: 0x00023554
		public bool HasOutputParams()
		{
			bool result = false;
			foreach (QueryParameter queryParameter in this.Parameters)
			{
				if (queryParameter.Mode != ParameterDirection.Input)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		/// <summary>
		/// Adds the parameter. The public AddParameter methods should call this one.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterValue">The parameter value.</param>
		/// <param name="maxSize">Size of the max.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="direction">The direction.</param>
		/// <param name="scale">The scale.</param>
		/// <param name="precision">The precision.</param>
		// Token: 0x060007D1 RID: 2001 RVA: 0x000253B0 File Offset: 0x000235B0
		private void AddParameter(string parameterName, object parameterValue, int maxSize, DbType dbType, ParameterDirection direction, int? scale, int? precision)
		{
			if (this.parameters == null)
			{
				this.parameters = new QueryParameterCollection();
			}
			QueryParameter queryParameter = new QueryParameter();
			if (this.CommandType == CommandType.StoredProcedure)
			{
				queryParameter.ParameterName = parameterName;
			}
			else
			{
				queryParameter.ParameterName = Utility.PrefixParameter(parameterName, this.Provider);
			}
			queryParameter.ParameterValue = (parameterValue ?? DBNull.Value);
			queryParameter.Mode = direction;
			queryParameter.DataType = dbType;
			queryParameter.Scale = scale;
			queryParameter.Precision = precision;
			if (maxSize > -1 && direction != ParameterDirection.Output)
			{
				queryParameter.Size = maxSize;
			}
			this.parameters.Add(queryParameter);
		}

		/// <summary>
		/// Adds the parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterValue">The parameter value.</param>
		/// <param name="dataType">Type of the data.</param>
		/// <param name="parameterDirection">The parameter direction.</param>
		// Token: 0x060007D2 RID: 2002 RVA: 0x00025448 File Offset: 0x00023648
		public void AddParameter(string parameterName, object parameterValue, DbType dataType, ParameterDirection parameterDirection)
		{
			this.AddParameter(parameterName, parameterValue, 50, dataType, parameterDirection, null, null);
		}

		/// <summary>
		/// Adds the parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterValue">The parameter value.</param>
		/// <param name="dataType">Type of the data.</param>
		/// <param name="parameterDirection">The parameter direction.</param>
		/// <param name="scale">The scale.</param>
		/// <param name="precision">The precision.</param>
		// Token: 0x060007D3 RID: 2003 RVA: 0x00025474 File Offset: 0x00023674
		public void AddParameter(string parameterName, object parameterValue, DbType dataType, ParameterDirection parameterDirection, int? scale, int? precision)
		{
			this.AddParameter(parameterName, parameterValue, 50, dataType, parameterDirection, scale, precision);
		}

		/// <summary>
		/// Adds the parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterValue">The parameter value.</param>
		/// <param name="dataType">Type of the data.</param>
		// Token: 0x060007D4 RID: 2004 RVA: 0x00025488 File Offset: 0x00023688
		public void AddParameter(string parameterName, object parameterValue, DbType dataType)
		{
			this.AddParameter(parameterName, parameterValue, 50, dataType, ParameterDirection.Input, null, null);
		}

		/// <summary>
		/// Adds the parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterValue">The parameter value.</param>
		/// <param name="dataType">Type of the data.</param>
		/// <param name="scale">The scale.</param>
		/// <param name="precision">The precision.</param>
		// Token: 0x060007D5 RID: 2005 RVA: 0x000254B3 File Offset: 0x000236B3
		public void AddParameter(string parameterName, object parameterValue, DbType dataType, int? scale, int? precision)
		{
			this.AddParameter(parameterName, parameterValue, 50, dataType, ParameterDirection.Input, scale, precision);
		}

		/// <summary>
		/// Adds the parameter. THIS OVERLOAD DOES NOT ENSURE DATA TYPE SAFETY!
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterValue">The parameter value.</param>
		// Token: 0x060007D6 RID: 2006 RVA: 0x000254C5 File Offset: 0x000236C5
		[Obsolete("Deprecated: Use AddParameter(string parameterName, object parameterValue, DbType dataType) instead.")]
		public void AddParameter(string parameterName, object parameterValue)
		{
			this.AddParameter(parameterName, parameterValue, DbType.AnsiString);
		}

		/// <summary>
		/// Adds the output parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="maxSize">Size of the max.</param>
		/// <param name="dbType">Type of the db.</param>
		// Token: 0x060007D7 RID: 2007 RVA: 0x000254D0 File Offset: 0x000236D0
		public void AddOutputParameter(string parameterName, int maxSize, DbType dbType)
		{
			this.AddOutputParameter(parameterName, maxSize, dbType, null, null);
		}

		/// <summary>
		/// Adds the output parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="maxSize">Size of the max.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="scale">The scale.</param>
		/// <param name="precision">The precision.</param>
		// Token: 0x060007D8 RID: 2008 RVA: 0x000254F8 File Offset: 0x000236F8
		public void AddOutputParameter(string parameterName, int maxSize, DbType dbType, int? scale, int? precision)
		{
			this.AddParameter(parameterName, DBNull.Value, maxSize, dbType, ParameterDirection.Output, scale, precision);
		}

		/// <summary>
		/// Adds the output parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="maxSize">Size of the max.</param>
		// Token: 0x060007D9 RID: 2009 RVA: 0x00025510 File Offset: 0x00023710
		public void AddOutputParameter(string parameterName, int maxSize)
		{
			this.AddOutputParameter(parameterName, maxSize, DbType.AnsiString, null, null);
		}

		/// <summary>
		/// Adds the output parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		// Token: 0x060007DA RID: 2010 RVA: 0x00025538 File Offset: 0x00023738
		public void AddOutputParameter(string parameterName)
		{
			this.AddOutputParameter(parameterName, -1, DbType.AnsiString, null, null);
		}

		/// <summary>
		/// Adds the output parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="dbType">Type of the db.</param>
		// Token: 0x060007DB RID: 2011 RVA: 0x00025560 File Offset: 0x00023760
		public void AddOutputParameter(string parameterName, DbType dbType)
		{
			this.AddOutputParameter(parameterName, -1, dbType, null, null);
		}

		/// <summary>
		/// Adds the output parameter.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="scale">The scale.</param>
		/// <param name="precision">The precision.</param>
		// Token: 0x060007DC RID: 2012 RVA: 0x00025588 File Offset: 0x00023788
		public void AddOutputParameter(string parameterName, DbType dbType, int? scale, int? precision)
		{
			this.AddOutputParameter(parameterName, -1, dbType, scale, precision);
		}

		/// <summary>
		/// Adds a return parameter (RETURN_VALUE) to the command.
		/// </summary>
		// Token: 0x060007DD RID: 2013 RVA: 0x00025596 File Offset: 0x00023796
		public void AddReturnParameter()
		{
			if (this.Provider != null)
			{
				this.AddParameter(this.Provider.GetParameterPrefix() + "RETURN_VALUE", null, DbType.Int32, ParameterDirection.ReturnValue);
				return;
			}
			this.AddParameter("@RETURN_VALUE", null, DbType.Int32, ParameterDirection.ReturnValue);
		}

		/// <summary>
		/// Converts the QueryCommand to an IDbCommand.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007DE RID: 2014 RVA: 0x000255CF File Offset: 0x000237CF
		public IDbCommand ToIDbCommand()
		{
			return DataService.GetIDbCommand(this);
		}

		/// <summary>
		/// Converts the QueryCommand to a DbCommand.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007DF RID: 2015 RVA: 0x000255D7 File Offset: 0x000237D7
		public DbCommand ToDbCommand()
		{
			return DataService.GetDbCommand(this);
		}

		// Token: 0x0400036C RID: 876
		private DataProvider _provider;

		// Token: 0x0400036D RID: 877
		private string _providerName = string.Empty;

		// Token: 0x0400036E RID: 878
		private string commandSql;

		// Token: 0x0400036F RID: 879
		private int commandTimeout = 60;

		// Token: 0x04000370 RID: 880
		private CommandType commandType;

		/// <summary>
		///
		/// </summary>
		// Token: 0x04000371 RID: 881
		public List<object> OutputValues;

		// Token: 0x04000372 RID: 882
		private QueryParameterCollection parameters;
	}
}
