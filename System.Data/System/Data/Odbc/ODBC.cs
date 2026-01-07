using System;
using System.Data.Common;
using System.Globalization;

namespace System.Data.Odbc
{
	// Token: 0x0200028A RID: 650
	internal static class ODBC
	{
		// Token: 0x06002712 RID: 10002 RVA: 0x001086C8 File Offset: 0x00107AC8
		internal static Exception ConnectionClosed()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_ConnectionClosed"));
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x001086E4 File Offset: 0x00107AE4
		internal static Exception OpenConnectionNoOwner()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_OpenConnectionNoOwner"));
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x00108700 File Offset: 0x00107B00
		internal static Exception UnknownSQLType(ODBC32.SQL_TYPE sqltype)
		{
			return ADP.Argument(Res.GetString("Odbc_UnknownSQLType", new object[]
			{
				sqltype.ToString()
			}));
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x00108734 File Offset: 0x00107B34
		internal static Exception ConnectionStringTooLong()
		{
			return ADP.Argument(Res.GetString("OdbcConnection_ConnectionStringTooLong", new object[]
			{
				1024
			}));
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x00108764 File Offset: 0x00107B64
		internal static ArgumentException GetSchemaRestrictionRequired()
		{
			return ADP.Argument(Res.GetString("ODBC_GetSchemaRestrictionRequired"));
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x00108780 File Offset: 0x00107B80
		internal static ArgumentOutOfRangeException NotSupportedEnumerationValue(Type type, int value)
		{
			return ADP.ArgumentOutOfRange(Res.GetString("ODBC_NotSupportedEnumerationValue", new object[]
			{
				type.Name,
				value.ToString(CultureInfo.InvariantCulture)
			}), type.Name);
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x001087C0 File Offset: 0x00107BC0
		internal static ArgumentOutOfRangeException NotSupportedCommandType(CommandType value)
		{
			return ODBC.NotSupportedEnumerationValue(typeof(CommandType), (int)value);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x001087E0 File Offset: 0x00107BE0
		internal static ArgumentOutOfRangeException NotSupportedIsolationLevel(IsolationLevel value)
		{
			return ODBC.NotSupportedEnumerationValue(typeof(IsolationLevel), (int)value);
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x00108800 File Offset: 0x00107C00
		internal static InvalidOperationException NoMappingForSqlTransactionLevel(int value)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_NoMappingForSqlTransactionLevel", new object[]
			{
				value.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x00108834 File Offset: 0x00107C34
		internal static Exception NegativeArgument()
		{
			return ADP.Argument(Res.GetString("Odbc_NegativeArgument"));
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x00108850 File Offset: 0x00107C50
		internal static Exception CantSetPropertyOnOpenConnection()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_CantSetPropertyOnOpenConnection"));
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x0010886C File Offset: 0x00107C6C
		internal static Exception CantEnableConnectionpooling(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_CantEnableConnectionpooling", new object[]
			{
				ODBC32.RetcodeToString(retcode)
			}));
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x00108898 File Offset: 0x00107C98
		internal static Exception CantAllocateEnvironmentHandle(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_CantAllocateEnvironmentHandle", new object[]
			{
				ODBC32.RetcodeToString(retcode)
			}));
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x001088C4 File Offset: 0x00107CC4
		internal static Exception FailedToGetDescriptorHandle(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_FailedToGetDescriptorHandle", new object[]
			{
				ODBC32.RetcodeToString(retcode)
			}));
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x001088F0 File Offset: 0x00107CF0
		internal static Exception NotInTransaction()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_NotInTransaction"));
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x0010890C File Offset: 0x00107D0C
		internal static Exception UnknownOdbcType(OdbcType odbctype)
		{
			return ADP.InvalidEnumerationValue(typeof(OdbcType), (int)odbctype);
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0010892C File Offset: 0x00107D2C
		internal static void TraceODBC(int level, string method, ODBC32.RetCode retcode)
		{
			Bid.TraceSqlReturn("<odbc|API|ODBC|RET> %08X{SQLRETURN}, method=%ls\n", retcode, method);
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x00108948 File Offset: 0x00107D48
		internal static short ShortStringLength(string inputString)
		{
			return checked((short)ADP.StringLength(inputString));
		}

		// Token: 0x040019F9 RID: 6649
		internal const string Pwd = "pwd";
	}
}
