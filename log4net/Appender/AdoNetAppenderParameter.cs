using System;
using System.Data;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x020000CA RID: 202
	public class AdoNetAppenderParameter
	{
		// Token: 0x060005FA RID: 1530 RVA: 0x000121F8 File Offset: 0x000111F8
		public AdoNetAppenderParameter()
		{
			this.m_precision = 0;
			this.m_scale = 0;
			this.m_size = 0;
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001221C File Offset: 0x0001121C
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00012224 File Offset: 0x00011224
		public string ParameterName
		{
			get
			{
				return this.m_parameterName;
			}
			set
			{
				this.m_parameterName = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001222D File Offset: 0x0001122D
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00012235 File Offset: 0x00011235
		public DbType DbType
		{
			get
			{
				return this.m_dbType;
			}
			set
			{
				this.m_dbType = value;
				this.m_inferType = false;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00012245 File Offset: 0x00011245
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0001224D File Offset: 0x0001124D
		public byte Precision
		{
			get
			{
				return this.m_precision;
			}
			set
			{
				this.m_precision = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00012256 File Offset: 0x00011256
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0001225E File Offset: 0x0001125E
		public byte Scale
		{
			get
			{
				return this.m_scale;
			}
			set
			{
				this.m_scale = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00012267 File Offset: 0x00011267
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0001226F File Offset: 0x0001126F
		public int Size
		{
			get
			{
				return this.m_size;
			}
			set
			{
				this.m_size = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00012278 File Offset: 0x00011278
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x00012280 File Offset: 0x00011280
		public IRawLayout Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001228C File Offset: 0x0001128C
		public virtual void Prepare(IDbCommand command)
		{
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = this.m_parameterName;
			if (!this.m_inferType)
			{
				dbDataParameter.DbType = this.m_dbType;
			}
			if (this.m_precision != 0)
			{
				dbDataParameter.Precision = this.m_precision;
			}
			if (this.m_scale != 0)
			{
				dbDataParameter.Scale = this.m_scale;
			}
			if (this.m_size != 0)
			{
				dbDataParameter.Size = this.m_size;
			}
			command.Parameters.Add(dbDataParameter);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001230C File Offset: 0x0001130C
		public virtual void FormatValue(IDbCommand command, LoggingEvent loggingEvent)
		{
			IDbDataParameter dbDataParameter = (IDbDataParameter)command.Parameters[this.m_parameterName];
			object obj = this.Layout.Format(loggingEvent);
			if (obj == null)
			{
				obj = DBNull.Value;
			}
			dbDataParameter.Value = obj;
		}

		// Token: 0x0400021E RID: 542
		private string m_parameterName;

		// Token: 0x0400021F RID: 543
		private DbType m_dbType;

		// Token: 0x04000220 RID: 544
		private bool m_inferType = true;

		// Token: 0x04000221 RID: 545
		private byte m_precision;

		// Token: 0x04000222 RID: 546
		private byte m_scale;

		// Token: 0x04000223 RID: 547
		private int m_size;

		// Token: 0x04000224 RID: 548
		private IRawLayout m_layout;
	}
}
