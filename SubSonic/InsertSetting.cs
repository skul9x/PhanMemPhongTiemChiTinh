using System;
using System.Data;

namespace SubSonic
{
	// Token: 0x02000070 RID: 112
	public class InsertSetting
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0001E100 File Offset: 0x0001C300
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0001E108 File Offset: 0x0001C308
		public string ParameterName
		{
			get
			{
				return this._parameterName;
			}
			internal set
			{
				this._parameterName = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0001E111 File Offset: 0x0001C311
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x0001E119 File Offset: 0x0001C319
		public object Value
		{
			get
			{
				return this._value;
			}
			internal set
			{
				this._value = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0001E122 File Offset: 0x0001C322
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x0001E12A File Offset: 0x0001C32A
		public bool IsExpression
		{
			get
			{
				return this._isExpression;
			}
			internal set
			{
				this._isExpression = value;
			}
		}

		// Token: 0x040002EF RID: 751
		private bool _isExpression;

		// Token: 0x040002F0 RID: 752
		internal string _parameterName = string.Empty;

		// Token: 0x040002F1 RID: 753
		private object _value;

		// Token: 0x040002F2 RID: 754
		internal string ColumnName = string.Empty;

		// Token: 0x040002F3 RID: 755
		internal DbType DataType;
	}
}
