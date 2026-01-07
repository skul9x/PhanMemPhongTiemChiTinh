using System;
using System.Data.Common;
using System.Text;

namespace System.Data.Odbc
{
	// Token: 0x0200028B RID: 651
	internal static class ODBC32
	{
		// Token: 0x06002724 RID: 10020 RVA: 0x0010895C File Offset: 0x00107D5C
		internal static string RetcodeToString(ODBC32.RetCode retcode)
		{
			switch (retcode)
			{
			case ODBC32.RetCode.INVALID_HANDLE:
				return "INVALID_HANDLE";
			case ODBC32.RetCode.ERROR:
				break;
			case ODBC32.RetCode.SUCCESS:
				return "SUCCESS";
			case ODBC32.RetCode.SUCCESS_WITH_INFO:
				return "SUCCESS_WITH_INFO";
			default:
				if (retcode == ODBC32.RetCode.NO_DATA)
				{
					return "NO_DATA";
				}
				break;
			}
			return "ERROR";
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x001089A8 File Offset: 0x00107DA8
		internal static OdbcErrorCollection GetDiagErrors(string source, OdbcHandle hrHandle, ODBC32.RetCode retcode)
		{
			OdbcErrorCollection odbcErrorCollection = new OdbcErrorCollection();
			ODBC32.GetDiagErrors(odbcErrorCollection, source, hrHandle, retcode);
			return odbcErrorCollection;
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x001089C8 File Offset: 0x00107DC8
		internal static void GetDiagErrors(OdbcErrorCollection errors, string source, OdbcHandle hrHandle, ODBC32.RetCode retcode)
		{
			if (retcode != ODBC32.RetCode.SUCCESS)
			{
				short num = 0;
				short num2 = 0;
				StringBuilder stringBuilder = new StringBuilder(1024);
				bool flag = true;
				while (flag)
				{
					num += 1;
					string state;
					int nativeerror;
					retcode = hrHandle.GetDiagnosticRecord(num, out state, stringBuilder, out nativeerror, out num2);
					if (ODBC32.RetCode.SUCCESS_WITH_INFO == retcode && stringBuilder.Capacity - 1 < (int)num2)
					{
						stringBuilder.Capacity = (int)(num2 + 1);
						retcode = hrHandle.GetDiagnosticRecord(num, out state, stringBuilder, out nativeerror, out num2);
					}
					flag = (retcode == ODBC32.RetCode.SUCCESS || retcode == ODBC32.RetCode.SUCCESS_WITH_INFO);
					if (flag)
					{
						errors.Add(new OdbcError(source, stringBuilder.ToString(), state, nativeerror));
					}
				}
			}
		}

		// Token: 0x040019FA RID: 6650
		internal const short SQL_COMMIT = 0;

		// Token: 0x040019FB RID: 6651
		internal const short SQL_ROLLBACK = 1;

		// Token: 0x040019FC RID: 6652
		internal static readonly IntPtr SQL_AUTOCOMMIT_OFF = ADP.PtrZero;

		// Token: 0x040019FD RID: 6653
		internal static readonly IntPtr SQL_AUTOCOMMIT_ON = new IntPtr(1);

		// Token: 0x040019FE RID: 6654
		private const int SIGNED_OFFSET = -20;

		// Token: 0x040019FF RID: 6655
		private const int UNSIGNED_OFFSET = -22;

		// Token: 0x04001A00 RID: 6656
		internal const short SQL_ALL_TYPES = 0;

		// Token: 0x04001A01 RID: 6657
		internal static readonly IntPtr SQL_HANDLE_NULL = ADP.PtrZero;

		// Token: 0x04001A02 RID: 6658
		internal const int SQL_NULL_DATA = -1;

		// Token: 0x04001A03 RID: 6659
		internal const int SQL_NO_TOTAL = -4;

		// Token: 0x04001A04 RID: 6660
		internal const int SQL_DEFAULT_PARAM = -5;

		// Token: 0x04001A05 RID: 6661
		internal const int COLUMN_NAME = 4;

		// Token: 0x04001A06 RID: 6662
		internal const int COLUMN_TYPE = 5;

		// Token: 0x04001A07 RID: 6663
		internal const int DATA_TYPE = 6;

		// Token: 0x04001A08 RID: 6664
		internal const int COLUMN_SIZE = 8;

		// Token: 0x04001A09 RID: 6665
		internal const int DECIMAL_DIGITS = 10;

		// Token: 0x04001A0A RID: 6666
		internal const int NUM_PREC_RADIX = 11;

		// Token: 0x04001A0B RID: 6667
		internal static readonly IntPtr SQL_OV_ODBC3 = new IntPtr(3);

		// Token: 0x04001A0C RID: 6668
		internal const int SQL_NTS = -3;

		// Token: 0x04001A0D RID: 6669
		internal static readonly IntPtr SQL_CP_OFF = new IntPtr(0);

		// Token: 0x04001A0E RID: 6670
		internal static readonly IntPtr SQL_CP_ONE_PER_DRIVER = new IntPtr(1);

		// Token: 0x04001A0F RID: 6671
		internal static readonly IntPtr SQL_CP_ONE_PER_HENV = new IntPtr(2);

		// Token: 0x04001A10 RID: 6672
		internal const int SQL_CD_TRUE = 1;

		// Token: 0x04001A11 RID: 6673
		internal const int SQL_CD_FALSE = 0;

		// Token: 0x04001A12 RID: 6674
		internal const int SQL_DTC_DONE = 0;

		// Token: 0x04001A13 RID: 6675
		internal const int SQL_IS_POINTER = -4;

		// Token: 0x04001A14 RID: 6676
		internal const int SQL_IS_PTR = 1;

		// Token: 0x04001A15 RID: 6677
		internal const int MAX_CONNECTION_STRING_LENGTH = 1024;

		// Token: 0x04001A16 RID: 6678
		internal const short SQL_DIAG_SQLSTATE = 4;

		// Token: 0x04001A17 RID: 6679
		internal const short SQL_RESULT_COL = 3;

		// Token: 0x02000406 RID: 1030
		internal enum SQL_HANDLE : short
		{
			// Token: 0x040021B9 RID: 8633
			ENV = 1,
			// Token: 0x040021BA RID: 8634
			DBC,
			// Token: 0x040021BB RID: 8635
			STMT,
			// Token: 0x040021BC RID: 8636
			DESC
		}

		// Token: 0x02000407 RID: 1031
		[Serializable]
		public enum RETCODE
		{
			// Token: 0x040021BE RID: 8638
			SUCCESS,
			// Token: 0x040021BF RID: 8639
			SUCCESS_WITH_INFO,
			// Token: 0x040021C0 RID: 8640
			ERROR = -1,
			// Token: 0x040021C1 RID: 8641
			INVALID_HANDLE = -2,
			// Token: 0x040021C2 RID: 8642
			NO_DATA = 100
		}

		// Token: 0x02000408 RID: 1032
		internal enum RetCode : short
		{
			// Token: 0x040021C4 RID: 8644
			SUCCESS,
			// Token: 0x040021C5 RID: 8645
			SUCCESS_WITH_INFO,
			// Token: 0x040021C6 RID: 8646
			ERROR = -1,
			// Token: 0x040021C7 RID: 8647
			INVALID_HANDLE = -2,
			// Token: 0x040021C8 RID: 8648
			NO_DATA = 100
		}

		// Token: 0x02000409 RID: 1033
		internal enum SQL_CONVERT : ushort
		{
			// Token: 0x040021CA RID: 8650
			BIGINT = 53,
			// Token: 0x040021CB RID: 8651
			BINARY,
			// Token: 0x040021CC RID: 8652
			BIT,
			// Token: 0x040021CD RID: 8653
			CHAR,
			// Token: 0x040021CE RID: 8654
			DATE,
			// Token: 0x040021CF RID: 8655
			DECIMAL,
			// Token: 0x040021D0 RID: 8656
			DOUBLE,
			// Token: 0x040021D1 RID: 8657
			FLOAT,
			// Token: 0x040021D2 RID: 8658
			INTEGER,
			// Token: 0x040021D3 RID: 8659
			LONGVARCHAR,
			// Token: 0x040021D4 RID: 8660
			NUMERIC,
			// Token: 0x040021D5 RID: 8661
			REAL,
			// Token: 0x040021D6 RID: 8662
			SMALLINT,
			// Token: 0x040021D7 RID: 8663
			TIME,
			// Token: 0x040021D8 RID: 8664
			TIMESTAMP,
			// Token: 0x040021D9 RID: 8665
			TINYINT,
			// Token: 0x040021DA RID: 8666
			VARBINARY,
			// Token: 0x040021DB RID: 8667
			VARCHAR,
			// Token: 0x040021DC RID: 8668
			LONGVARBINARY
		}

		// Token: 0x0200040A RID: 1034
		[Flags]
		internal enum SQL_CVT
		{
			// Token: 0x040021DE RID: 8670
			CHAR = 1,
			// Token: 0x040021DF RID: 8671
			NUMERIC = 2,
			// Token: 0x040021E0 RID: 8672
			DECIMAL = 4,
			// Token: 0x040021E1 RID: 8673
			INTEGER = 8,
			// Token: 0x040021E2 RID: 8674
			SMALLINT = 16,
			// Token: 0x040021E3 RID: 8675
			FLOAT = 32,
			// Token: 0x040021E4 RID: 8676
			REAL = 64,
			// Token: 0x040021E5 RID: 8677
			DOUBLE = 128,
			// Token: 0x040021E6 RID: 8678
			VARCHAR = 256,
			// Token: 0x040021E7 RID: 8679
			LONGVARCHAR = 512,
			// Token: 0x040021E8 RID: 8680
			BINARY = 1024,
			// Token: 0x040021E9 RID: 8681
			VARBINARY = 2048,
			// Token: 0x040021EA RID: 8682
			BIT = 4096,
			// Token: 0x040021EB RID: 8683
			TINYINT = 8192,
			// Token: 0x040021EC RID: 8684
			BIGINT = 16384,
			// Token: 0x040021ED RID: 8685
			DATE = 32768,
			// Token: 0x040021EE RID: 8686
			TIME = 65536,
			// Token: 0x040021EF RID: 8687
			TIMESTAMP = 131072,
			// Token: 0x040021F0 RID: 8688
			LONGVARBINARY = 262144,
			// Token: 0x040021F1 RID: 8689
			INTERVAL_YEAR_MONTH = 524288,
			// Token: 0x040021F2 RID: 8690
			INTERVAL_DAY_TIME = 1048576,
			// Token: 0x040021F3 RID: 8691
			WCHAR = 2097152,
			// Token: 0x040021F4 RID: 8692
			WLONGVARCHAR = 4194304,
			// Token: 0x040021F5 RID: 8693
			WVARCHAR = 8388608,
			// Token: 0x040021F6 RID: 8694
			GUID = 16777216
		}

		// Token: 0x0200040B RID: 1035
		internal enum STMT : short
		{
			// Token: 0x040021F8 RID: 8696
			CLOSE,
			// Token: 0x040021F9 RID: 8697
			DROP,
			// Token: 0x040021FA RID: 8698
			UNBIND,
			// Token: 0x040021FB RID: 8699
			RESET_PARAMS
		}

		// Token: 0x0200040C RID: 1036
		internal enum SQL_IS
		{
			// Token: 0x040021FD RID: 8701
			POINTER = -4,
			// Token: 0x040021FE RID: 8702
			INTEGER = -6,
			// Token: 0x040021FF RID: 8703
			UINTEGER,
			// Token: 0x04002200 RID: 8704
			SMALLINT = -8
		}

		// Token: 0x0200040D RID: 1037
		internal enum SQL_TRANSACTION
		{
			// Token: 0x04002202 RID: 8706
			READ_UNCOMMITTED = 1,
			// Token: 0x04002203 RID: 8707
			READ_COMMITTED,
			// Token: 0x04002204 RID: 8708
			REPEATABLE_READ = 4,
			// Token: 0x04002205 RID: 8709
			SERIALIZABLE = 8,
			// Token: 0x04002206 RID: 8710
			SNAPSHOT = 32
		}

		// Token: 0x0200040E RID: 1038
		internal enum SQL_PARAM
		{
			// Token: 0x04002208 RID: 8712
			INPUT = 1,
			// Token: 0x04002209 RID: 8713
			INPUT_OUTPUT,
			// Token: 0x0400220A RID: 8714
			OUTPUT = 4,
			// Token: 0x0400220B RID: 8715
			RETURN_VALUE
		}

		// Token: 0x0200040F RID: 1039
		internal enum SQL_API : ushort
		{
			// Token: 0x0400220D RID: 8717
			SQLCOLUMNS = 40,
			// Token: 0x0400220E RID: 8718
			SQLEXECDIRECT = 11,
			// Token: 0x0400220F RID: 8719
			SQLGETTYPEINFO = 47,
			// Token: 0x04002210 RID: 8720
			SQLPROCEDURECOLUMNS = 66,
			// Token: 0x04002211 RID: 8721
			SQLPROCEDURES,
			// Token: 0x04002212 RID: 8722
			SQLSTATISTICS = 53,
			// Token: 0x04002213 RID: 8723
			SQLTABLES
		}

		// Token: 0x02000410 RID: 1040
		internal enum SQL_DESC : short
		{
			// Token: 0x04002215 RID: 8725
			COUNT = 1001,
			// Token: 0x04002216 RID: 8726
			TYPE,
			// Token: 0x04002217 RID: 8727
			LENGTH,
			// Token: 0x04002218 RID: 8728
			OCTET_LENGTH_PTR,
			// Token: 0x04002219 RID: 8729
			PRECISION,
			// Token: 0x0400221A RID: 8730
			SCALE,
			// Token: 0x0400221B RID: 8731
			DATETIME_INTERVAL_CODE,
			// Token: 0x0400221C RID: 8732
			NULLABLE,
			// Token: 0x0400221D RID: 8733
			INDICATOR_PTR,
			// Token: 0x0400221E RID: 8734
			DATA_PTR,
			// Token: 0x0400221F RID: 8735
			NAME,
			// Token: 0x04002220 RID: 8736
			UNNAMED,
			// Token: 0x04002221 RID: 8737
			OCTET_LENGTH,
			// Token: 0x04002222 RID: 8738
			ALLOC_TYPE = 1099,
			// Token: 0x04002223 RID: 8739
			CONCISE_TYPE = 2,
			// Token: 0x04002224 RID: 8740
			DISPLAY_SIZE = 6,
			// Token: 0x04002225 RID: 8741
			UNSIGNED = 8,
			// Token: 0x04002226 RID: 8742
			UPDATABLE = 10,
			// Token: 0x04002227 RID: 8743
			AUTO_UNIQUE_VALUE,
			// Token: 0x04002228 RID: 8744
			TYPE_NAME = 14,
			// Token: 0x04002229 RID: 8745
			TABLE_NAME,
			// Token: 0x0400222A RID: 8746
			SCHEMA_NAME,
			// Token: 0x0400222B RID: 8747
			CATALOG_NAME,
			// Token: 0x0400222C RID: 8748
			BASE_COLUMN_NAME = 22,
			// Token: 0x0400222D RID: 8749
			BASE_TABLE_NAME
		}

		// Token: 0x02000411 RID: 1041
		internal enum SQL_COLUMN
		{
			// Token: 0x0400222F RID: 8751
			COUNT,
			// Token: 0x04002230 RID: 8752
			NAME,
			// Token: 0x04002231 RID: 8753
			TYPE,
			// Token: 0x04002232 RID: 8754
			LENGTH,
			// Token: 0x04002233 RID: 8755
			PRECISION,
			// Token: 0x04002234 RID: 8756
			SCALE,
			// Token: 0x04002235 RID: 8757
			DISPLAY_SIZE,
			// Token: 0x04002236 RID: 8758
			NULLABLE,
			// Token: 0x04002237 RID: 8759
			UNSIGNED,
			// Token: 0x04002238 RID: 8760
			MONEY,
			// Token: 0x04002239 RID: 8761
			UPDATABLE,
			// Token: 0x0400223A RID: 8762
			AUTO_INCREMENT,
			// Token: 0x0400223B RID: 8763
			CASE_SENSITIVE,
			// Token: 0x0400223C RID: 8764
			SEARCHABLE,
			// Token: 0x0400223D RID: 8765
			TYPE_NAME,
			// Token: 0x0400223E RID: 8766
			TABLE_NAME,
			// Token: 0x0400223F RID: 8767
			OWNER_NAME,
			// Token: 0x04002240 RID: 8768
			QUALIFIER_NAME,
			// Token: 0x04002241 RID: 8769
			LABEL
		}

		// Token: 0x02000412 RID: 1042
		internal enum SQL_SPECIALCOLS : ushort
		{
			// Token: 0x04002243 RID: 8771
			BEST_ROWID = 1,
			// Token: 0x04002244 RID: 8772
			ROWVER
		}

		// Token: 0x02000413 RID: 1043
		internal enum SQL_SCOPE : ushort
		{
			// Token: 0x04002246 RID: 8774
			CURROW,
			// Token: 0x04002247 RID: 8775
			TRANSACTION,
			// Token: 0x04002248 RID: 8776
			SESSION
		}

		// Token: 0x02000414 RID: 1044
		internal enum SQL_NULLABILITY : ushort
		{
			// Token: 0x0400224A RID: 8778
			NO_NULLS,
			// Token: 0x0400224B RID: 8779
			NULLABLE,
			// Token: 0x0400224C RID: 8780
			UNKNOWN
		}

		// Token: 0x02000415 RID: 1045
		internal enum HANDLER
		{
			// Token: 0x0400224E RID: 8782
			IGNORE,
			// Token: 0x0400224F RID: 8783
			THROW
		}

		// Token: 0x02000416 RID: 1046
		internal enum SQL_C : short
		{
			// Token: 0x04002251 RID: 8785
			CHAR = 1,
			// Token: 0x04002252 RID: 8786
			WCHAR = -8,
			// Token: 0x04002253 RID: 8787
			SLONG = -16,
			// Token: 0x04002254 RID: 8788
			SSHORT,
			// Token: 0x04002255 RID: 8789
			REAL = 7,
			// Token: 0x04002256 RID: 8790
			DOUBLE,
			// Token: 0x04002257 RID: 8791
			BIT = -7,
			// Token: 0x04002258 RID: 8792
			UTINYINT = -28,
			// Token: 0x04002259 RID: 8793
			SBIGINT = -25,
			// Token: 0x0400225A RID: 8794
			UBIGINT = -27,
			// Token: 0x0400225B RID: 8795
			BINARY = -2,
			// Token: 0x0400225C RID: 8796
			TIMESTAMP = 11,
			// Token: 0x0400225D RID: 8797
			TYPE_DATE = 91,
			// Token: 0x0400225E RID: 8798
			TYPE_TIME,
			// Token: 0x0400225F RID: 8799
			TYPE_TIMESTAMP,
			// Token: 0x04002260 RID: 8800
			NUMERIC = 2,
			// Token: 0x04002261 RID: 8801
			GUID = -11,
			// Token: 0x04002262 RID: 8802
			DEFAULT = 99,
			// Token: 0x04002263 RID: 8803
			ARD_TYPE = -99
		}

		// Token: 0x02000417 RID: 1047
		internal enum SQL_TYPE : short
		{
			// Token: 0x04002265 RID: 8805
			CHAR = 1,
			// Token: 0x04002266 RID: 8806
			VARCHAR = 12,
			// Token: 0x04002267 RID: 8807
			LONGVARCHAR = -1,
			// Token: 0x04002268 RID: 8808
			WCHAR = -8,
			// Token: 0x04002269 RID: 8809
			WVARCHAR = -9,
			// Token: 0x0400226A RID: 8810
			WLONGVARCHAR = -10,
			// Token: 0x0400226B RID: 8811
			DECIMAL = 3,
			// Token: 0x0400226C RID: 8812
			NUMERIC = 2,
			// Token: 0x0400226D RID: 8813
			SMALLINT = 5,
			// Token: 0x0400226E RID: 8814
			INTEGER = 4,
			// Token: 0x0400226F RID: 8815
			REAL = 7,
			// Token: 0x04002270 RID: 8816
			FLOAT = 6,
			// Token: 0x04002271 RID: 8817
			DOUBLE = 8,
			// Token: 0x04002272 RID: 8818
			BIT = -7,
			// Token: 0x04002273 RID: 8819
			TINYINT,
			// Token: 0x04002274 RID: 8820
			BIGINT,
			// Token: 0x04002275 RID: 8821
			BINARY = -2,
			// Token: 0x04002276 RID: 8822
			VARBINARY = -3,
			// Token: 0x04002277 RID: 8823
			LONGVARBINARY = -4,
			// Token: 0x04002278 RID: 8824
			TYPE_DATE = 91,
			// Token: 0x04002279 RID: 8825
			TYPE_TIME,
			// Token: 0x0400227A RID: 8826
			TIMESTAMP = 11,
			// Token: 0x0400227B RID: 8827
			TYPE_TIMESTAMP = 93,
			// Token: 0x0400227C RID: 8828
			GUID = -11,
			// Token: 0x0400227D RID: 8829
			SS_VARIANT = -150,
			// Token: 0x0400227E RID: 8830
			SS_UDT = -151,
			// Token: 0x0400227F RID: 8831
			SS_XML = -152,
			// Token: 0x04002280 RID: 8832
			SS_UTCDATETIME = -153,
			// Token: 0x04002281 RID: 8833
			SS_TIME_EX = -154
		}

		// Token: 0x02000418 RID: 1048
		internal enum SQL_ATTR
		{
			// Token: 0x04002283 RID: 8835
			APP_ROW_DESC = 10010,
			// Token: 0x04002284 RID: 8836
			APP_PARAM_DESC,
			// Token: 0x04002285 RID: 8837
			IMP_ROW_DESC,
			// Token: 0x04002286 RID: 8838
			IMP_PARAM_DESC,
			// Token: 0x04002287 RID: 8839
			METADATA_ID,
			// Token: 0x04002288 RID: 8840
			ODBC_VERSION = 200,
			// Token: 0x04002289 RID: 8841
			CONNECTION_POOLING,
			// Token: 0x0400228A RID: 8842
			AUTOCOMMIT = 102,
			// Token: 0x0400228B RID: 8843
			TXN_ISOLATION = 108,
			// Token: 0x0400228C RID: 8844
			CURRENT_CATALOG,
			// Token: 0x0400228D RID: 8845
			LOGIN_TIMEOUT = 103,
			// Token: 0x0400228E RID: 8846
			QUERY_TIMEOUT = 0,
			// Token: 0x0400228F RID: 8847
			CONNECTION_DEAD = 1209,
			// Token: 0x04002290 RID: 8848
			SQL_COPT_SS_BASE = 1200,
			// Token: 0x04002291 RID: 8849
			SQL_COPT_SS_ENLIST_IN_DTC = 1207,
			// Token: 0x04002292 RID: 8850
			SQL_COPT_SS_TXN_ISOLATION = 1227
		}

		// Token: 0x02000419 RID: 1049
		internal enum SQL_INFO : ushort
		{
			// Token: 0x04002294 RID: 8852
			DATA_SOURCE_NAME = 2,
			// Token: 0x04002295 RID: 8853
			SERVER_NAME = 13,
			// Token: 0x04002296 RID: 8854
			DRIVER_NAME = 6,
			// Token: 0x04002297 RID: 8855
			DRIVER_VER,
			// Token: 0x04002298 RID: 8856
			ODBC_VER = 10,
			// Token: 0x04002299 RID: 8857
			SEARCH_PATTERN_ESCAPE = 14,
			// Token: 0x0400229A RID: 8858
			DBMS_VER = 18,
			// Token: 0x0400229B RID: 8859
			DBMS_NAME = 17,
			// Token: 0x0400229C RID: 8860
			IDENTIFIER_CASE = 28,
			// Token: 0x0400229D RID: 8861
			IDENTIFIER_QUOTE_CHAR,
			// Token: 0x0400229E RID: 8862
			CATALOG_NAME_SEPARATOR = 41,
			// Token: 0x0400229F RID: 8863
			DRIVER_ODBC_VER = 77,
			// Token: 0x040022A0 RID: 8864
			GROUP_BY = 88,
			// Token: 0x040022A1 RID: 8865
			KEYWORDS,
			// Token: 0x040022A2 RID: 8866
			ORDER_BY_COLUMNS_IN_SELECT,
			// Token: 0x040022A3 RID: 8867
			QUOTED_IDENTIFIER_CASE = 93,
			// Token: 0x040022A4 RID: 8868
			SQL_OJ_CAPABILITIES_30 = 115,
			// Token: 0x040022A5 RID: 8869
			SQL_OJ_CAPABILITIES_20 = 65003,
			// Token: 0x040022A6 RID: 8870
			SQL_SQL92_RELATIONAL_JOIN_OPERATORS = 161
		}
	}
}
