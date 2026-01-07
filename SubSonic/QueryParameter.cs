using System;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// This set of classes abstracts out commands and their parameters so that
	/// the DataProviders can work their magic regardless of the client type. The
	/// System.Data.Common class was supposed to do this, but sort of fell flat
	/// when it came to MySQL and other DB Providers that don't implement the Data
	/// Factory pattern. Abstracts out the assignment of parameters, etc
	/// </summary>
	// Token: 0x0200008C RID: 140
	public class QueryParameter
	{
		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		/// <value>The size.</value>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00025062 File Offset: 0x00023262
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x0002506A File Offset: 0x0002326A
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		/// <summary>
		/// Gets or sets the mode.
		/// </summary>
		/// <value>The mode.</value>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00025073 File Offset: 0x00023273
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x0002507B File Offset: 0x0002327B
		public ParameterDirection Mode
		{
			get
			{
				return this._mode;
			}
			set
			{
				this._mode = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the parameter.
		/// </summary>
		/// <value>The name of the parameter.</value>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00025084 File Offset: 0x00023284
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0002508C File Offset: 0x0002328C
		public string ParameterName
		{
			get
			{
				return this.parameterName;
			}
			set
			{
				this.parameterName = value;
			}
		}

		/// <summary>
		/// Gets or sets the parameter value.
		/// </summary>
		/// <value>The parameter value.</value>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00025095 File Offset: 0x00023295
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0002509D File Offset: 0x0002329D
		public object ParameterValue
		{
			get
			{
				return this.parameterValue;
			}
			set
			{
				this.parameterValue = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the data.
		/// </summary>
		/// <value>The type of the data.</value>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x000250A6 File Offset: 0x000232A6
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x000250AE File Offset: 0x000232AE
		public DbType DataType
		{
			get
			{
				return this.dataType;
			}
			set
			{
				this.dataType = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x000250B7 File Offset: 0x000232B7
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x000250BF File Offset: 0x000232BF
		public int? Scale
		{
			get
			{
				return this._scale;
			}
			set
			{
				this._scale = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000250C8 File Offset: 0x000232C8
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x000250D0 File Offset: 0x000232D0
		public int? Precision
		{
			get
			{
				return this._precision;
			}
			set
			{
				this._precision = value;
			}
		}

		// Token: 0x04000363 RID: 867
		internal const ParameterDirection DefaultParameterDirection = ParameterDirection.Input;

		// Token: 0x04000364 RID: 868
		internal const int DefaultSize = 50;

		// Token: 0x04000365 RID: 869
		private ParameterDirection _mode = ParameterDirection.Input;

		// Token: 0x04000366 RID: 870
		private int? _precision;

		// Token: 0x04000367 RID: 871
		private int? _scale;

		// Token: 0x04000368 RID: 872
		private int _size = 50;

		// Token: 0x04000369 RID: 873
		private DbType dataType;

		// Token: 0x0400036A RID: 874
		private string parameterName;

		// Token: 0x0400036B RID: 875
		private object parameterValue;
	}
}
