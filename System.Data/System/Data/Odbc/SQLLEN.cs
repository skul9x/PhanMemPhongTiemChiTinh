using System;

namespace System.Data.Odbc
{
	// Token: 0x020002AF RID: 687
	internal struct SQLLEN
	{
		// Token: 0x060029B3 RID: 10675 RVA: 0x001148BC File Offset: 0x00113CBC
		internal SQLLEN(int value)
		{
			this._value = new IntPtr(value);
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x001148D8 File Offset: 0x00113CD8
		internal SQLLEN(long value)
		{
			this._value = new IntPtr(value);
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x001148F4 File Offset: 0x00113CF4
		internal SQLLEN(IntPtr value)
		{
			this._value = value;
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x00114908 File Offset: 0x00113D08
		public static implicit operator SQLLEN(int value)
		{
			return new SQLLEN(value);
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x0011491C File Offset: 0x00113D1C
		public static explicit operator SQLLEN(long value)
		{
			return new SQLLEN(value);
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x00114930 File Offset: 0x00113D30
		public static implicit operator int(SQLLEN value)
		{
			long num = value._value.ToInt64();
			return checked((int)num);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x0011494C File Offset: 0x00113D4C
		public static explicit operator long(SQLLEN value)
		{
			return value._value.ToInt64();
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x00114968 File Offset: 0x00113D68
		public long ToInt64()
		{
			return this._value.ToInt64();
		}

		// Token: 0x04001AE1 RID: 6881
		private IntPtr _value;
	}
}
