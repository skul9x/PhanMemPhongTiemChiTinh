using System;
using System.Text;
using C1.C1Excel;
using C1.C1Excel.Tokens;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200007E RID: 126
	internal abstract class \u0017\u0001\u0005 : \u0091\u009F\u0004
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x0002DCC0 File Offset: 0x0002A4C0
		public \u0017\u0001\u0005(C1XLBook book) : base(book)
		{
			this.\u0001 = FuncItemType.UNKNOWN;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0002DCD0 File Offset: 0x0002A4D0
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0002DCD8 File Offset: 0x0002A4D8
		public FuncItemType Index
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0002DCE4 File Offset: 0x0002A4E4
		public string Name
		{
			get
			{
				return this.\u0001.ToString();
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0002DCF8 File Offset: 0x0002A4F8
		public bool IsSpecial
		{
			get
			{
				return this.\u0001 == FuncItemType.SPECIAL;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0002DD04 File Offset: 0x0002A504
		public bool IsDirect
		{
			get
			{
				return this.\u0001 == FuncItemType.OFFSET || this.\u0001 == FuncItemType.INDIRECT;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0002DD20 File Offset: 0x0002A520
		public bool IsExternal
		{
			get
			{
				return this.\u0001 == FuncItemType.EXTERNAL;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0002DD30 File Offset: 0x0002A530
		public virtual int NumArguments
		{
			get
			{
				return \u0017\u0001\u0005.\u0084\u008C(this.\u0001).\u0003;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0002DD44 File Offset: 0x0002A544
		internal \u0016\u0001\u0005 Item
		{
			get
			{
				if (this.Index != FuncItemType.UNKNOWN)
				{
					return \u0017\u0001\u0005.\u0084\u008C(this.Index);
				}
				return \u0016\u0001\u0005.Empty;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0002DD70 File Offset: 0x0002A570
		public override int OperandCount
		{
			get
			{
				return this.NumArguments;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0002DD78 File Offset: 0x0002A578
		public override string \u008A\u0003\u0005(string[] operands)
		{
			int num = 0;
			string value = this.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			if (this.IsExternal && operands.Length > 0)
			{
				stringBuilder.Append(operands[0]);
				num++;
			}
			else
			{
				stringBuilder.Append(value);
			}
			stringBuilder.Append('(');
			for (int i = num; i < operands.Length; i++)
			{
				if (i > num)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(operands[i]);
			}
			stringBuilder.Append(')');
			return stringBuilder.ToString();
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0002DDF8 File Offset: 0x0002A5F8
		public override string ToString()
		{
			return this.\u0001.ToString();
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002DE0C File Offset: 0x0002A60C
		internal static \u0016\u0001\u0005 \u0084\u008C(FuncItemType fi)
		{
			switch (fi)
			{
			case FuncItemType.COUNT:
				return new \u0016\u0001\u0005(fi, "COUNT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.SPECIAL:
				return \u0016\u0001\u0005.Special;
			case FuncItemType.ISNA:
				return new \u0016\u0001\u0005(fi, "ISNA", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ISERROR:
				return new \u0016\u0001\u0005(fi, "ISERROR", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SUM:
				return new \u0016\u0001\u0005(fi, "SUM", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.AVERAGE:
				return new \u0016\u0001\u0005(fi, "AVERAGE", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.MIN:
				return new \u0016\u0001\u0005(fi, "MIN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.MAX:
				return new \u0016\u0001\u0005(fi, "MAX", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.ROW:
				return new \u0016\u0001\u0005(fi, "ROW", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.COLUMN:
				return new \u0016\u0001\u0005(fi, "COLUMN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.NA:
				return new \u0016\u0001\u0005(fi, "NA", true, \u008E\u0001\u0005.\u0003, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.NPV:
				return new \u0016\u0001\u0005(fi, "NPV", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.STDEV:
				return new \u0016\u0001\u0005(fi, "STDEV", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DOLLAR:
				return new \u0016\u0001\u0005(fi, "DOLLAR", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FIXED:
				return new \u0016\u0001\u0005(fi, "FIXED", true, \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SIN:
				return new \u0016\u0001\u0005(fi, "SIN", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.COS:
				return new \u0016\u0001\u0005(fi, "COS", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TAN:
				return new \u0016\u0001\u0005(fi, "TAN", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ATAN:
				return new \u0016\u0001\u0005(fi, "ATAN", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PI:
				return new \u0016\u0001\u0005(fi, "PI", true, \u008E\u0001\u0005.\u0003, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.SQRT:
				return new \u0016\u0001\u0005(fi, "SQRT", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EXP:
				return new \u0016\u0001\u0005(fi, "EXP", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LN:
				return new \u0016\u0001\u0005(fi, "LN", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LOG10:
				return new \u0016\u0001\u0005(fi, "LOG10", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ABS:
				return new \u0016\u0001\u0005(fi, "ABS", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.INT:
				return new \u0016\u0001\u0005(fi, "INT", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SIGN:
				return new \u0016\u0001\u0005(fi, "SIGN", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ROUND:
				return new \u0016\u0001\u0005(fi, "ROUND", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LOOKUP:
				return new \u0016\u0001\u0005(fi, "LOOKUP", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.INDEX:
				return new \u0016\u0001\u0005(fi, "INDEX", \u008E\u0001\u0005.\u0003, -1, new \u008E\u0001\u0005[]
				{
					\u008E\u0001\u0005.\u0002,
					\u008E\u0001\u0005.\u0003
				});
			case FuncItemType.REPT:
				return new \u0016\u0001\u0005(fi, "REPT", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MID:
				return new \u0016\u0001\u0005(fi, "MID", true, \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LEN:
				return new \u0016\u0001\u0005(fi, "LEN", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.VALUE:
				return new \u0016\u0001\u0005(fi, "VALUE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TRUE:
				return new \u0016\u0001\u0005(fi, "TRUE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FALSE:
				return new \u0016\u0001\u0005(fi, "FALSE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.AND:
				return new \u0016\u0001\u0005(fi, "AND", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.OR:
				return new \u0016\u0001\u0005(fi, "OR", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.NOT:
				return new \u0016\u0001\u0005(fi, "NOT", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MOD:
				return new \u0016\u0001\u0005(fi, "MOD", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DCOUNT:
				return new \u0016\u0001\u0005(fi, "DCOUNT", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DSUM:
				return new \u0016\u0001\u0005(fi, "DSUM", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DAVERAGE:
				return new \u0016\u0001\u0005(fi, "DAVERAGE", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DMIN:
				return new \u0016\u0001\u0005(fi, "DMIN", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DMAX:
				return new \u0016\u0001\u0005(fi, "DMAX", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DSTDEV:
				return new \u0016\u0001\u0005(fi, "DSTDEV", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.VAR:
				return new \u0016\u0001\u0005(fi, "VAR", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DVAR:
				return new \u0016\u0001\u0005(fi, "DVAR", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.TEXT:
				return new \u0016\u0001\u0005(fi, "TEXT", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LINEST:
				return new \u0016\u0001\u0005(fi, "LINEST", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.TREND:
				return new \u0016\u0001\u0005(fi, "TREND", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.LOGEST:
				return new \u0016\u0001\u0005(fi, "LOGEST", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.GROWTH:
				return new \u0016\u0001\u0005(fi, "GROWTH", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.GOTO:
				return new \u0016\u0001\u0005(fi, "GOTO", \u008E\u0001\u0005.\u0001, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.HALT:
				return new \u0016\u0001\u0005(fi, "HALT", \u008E\u0001\u0005.\u0001, 0, \u008E\u0001\u0005.\u0001);
			case (FuncItemType)55:
			case (FuncItemType)171:
			case (FuncItemType)172:
			case (FuncItemType)173:
			case (FuncItemType)174:
			case (FuncItemType)202:
			case (FuncItemType)203:
			case (FuncItemType)217:
			case (FuncItemType)218:
			case (FuncItemType)223:
			case (FuncItemType)224:
			case (FuncItemType)225:
			case (FuncItemType)226:
			case (FuncItemType)249:
			case (FuncItemType)333:
				break;
			case FuncItemType.PV:
				return new \u0016\u0001\u0005(fi, "PV", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FV:
				return new \u0016\u0001\u0005(fi, "FV", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NPER:
				return new \u0016\u0001\u0005(fi, "NPER", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PMT:
				return new \u0016\u0001\u0005(fi, "PMT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RATE:
				return new \u0016\u0001\u0005(fi, "RATE", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MIRR:
				return new \u0016\u0001\u0005(fi, "MIRR", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.IRR:
				return new \u0016\u0001\u0005(fi, "IRR", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.RAND:
				return new \u0016\u0001\u0005(fi, "RAND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.MATCH:
				return new \u0016\u0001\u0005(fi, "MATCH", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DATE:
				return new \u0016\u0001\u0005(fi, "DATE", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TIME:
				return new \u0016\u0001\u0005(fi, "TIME", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DAY:
				return new \u0016\u0001\u0005(fi, "DAY", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MONTH:
				return new \u0016\u0001\u0005(fi, "MONTH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.YEAR:
				return new \u0016\u0001\u0005(fi, "YEAR", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.WEEKDAY:
				return new \u0016\u0001\u0005(fi, "WEEKDAY", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.HOUR:
				return new \u0016\u0001\u0005(fi, "HOUR", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MINUTE:
				return new \u0016\u0001\u0005(fi, "MINUTE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SECOND:
				return new \u0016\u0001\u0005(fi, "SECOND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NOW:
				return new \u0016\u0001\u0005(fi, "NOW", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.AREAS:
				return new \u0016\u0001\u0005(fi, "AREAS", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.ROWS:
				return new \u0016\u0001\u0005(fi, "ROWS", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.COLUMNS:
				return new \u0016\u0001\u0005(fi, "COLUMNS", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.OFFSET:
				return new \u0016\u0001\u0005(fi, "OFFSET", \u008E\u0001\u0005.\u0002, -1, new \u008E\u0001\u0005[]
				{
					\u008E\u0001\u0005.\u0002,
					\u008E\u0001\u0005.\u0003,
					\u008E\u0001\u0005.\u0002
				});
			case FuncItemType.ABSREF:
				return new \u0016\u0001\u0005(fi, "ABSREF", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.RELREF:
				return new \u0016\u0001\u0005(fi, "RELREF", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.ARGUMENT:
				return new \u0016\u0001\u0005(fi, "ARGUMENT", true, \u008E\u0001\u0005.\u0003, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.SEARCH:
				return new \u0016\u0001\u0005(fi, "SEARCH", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TRANSPOSE:
				return new \u0016\u0001\u0005(fi, "TRANSPOSE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ERROR:
				return new \u0016\u0001\u0005(fi, "ERROR", \u008E\u0001\u0005.\u0001, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.STEP:
				return new \u0016\u0001\u0005(fi, "STEP", \u008E\u0001\u0005.\u0001, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.TYPE:
				return new \u0016\u0001\u0005(fi, "TYPE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ECHO:
				return new \u0016\u0001\u0005(fi, "ECHO", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SETNAME:
				return new \u0016\u0001\u0005(fi, "SETNAME", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CALLER:
				return new \u0016\u0001\u0005(fi, "CALLER", true, \u008E\u0001\u0005.\u0003, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.DEREF:
				return new \u0016\u0001\u0005(fi, "DEREF", true, \u008E\u0001\u0005.\u0003, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.WINDOWS:
				return new \u0016\u0001\u0005(fi, "WINDOWS", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.SERIES:
				return new \u0016\u0001\u0005(fi, "SERIES", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.DOCUMENTS:
				return new \u0016\u0001\u0005(fi, "DOCUMENTS", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.ACTIVECELL:
				return new \u0016\u0001\u0005(fi, "ACTIVECELL", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.SELECTION:
				return new \u0016\u0001\u0005(fi, "SELECTION", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.RESULT:
				return new \u0016\u0001\u0005(fi, "RESULT", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.ATAN2:
				return new \u0016\u0001\u0005(fi, "ATAN2", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ASIN:
				return new \u0016\u0001\u0005(fi, "ASIN", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ACOS:
				return new \u0016\u0001\u0005(fi, "ACOS", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CHOOSE:
				return new \u0016\u0001\u0005(fi, "CHOOSE", \u008E\u0001\u0005.\u0002, -1, \u008E\u0001\u0005.\u0001);
			case FuncItemType.HLOOKUP:
				return new \u0016\u0001\u0005(fi, "HLOOKUP", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.VLOOKUP:
				return new \u0016\u0001\u0005(fi, "VLOOKUP", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.LINKS:
				return new \u0016\u0001\u0005(fi, "LINKS", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.INPUT:
				return new \u0016\u0001\u0005(fi, "INPUT", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.ISREF:
				return new \u0016\u0001\u0005(fi, "ISREF", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.GETFORMULA:
				return new \u0016\u0001\u0005(fi, "GETFORMULA", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.GETNAME:
				return new \u0016\u0001\u0005(fi, "GETNAME", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.ETVALUE:
				return new \u0016\u0001\u0005(fi, "SETVALUE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LOG:
				return new \u0016\u0001\u0005(fi, "LOG", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EXEC:
				return new \u0016\u0001\u0005(fi, "EXEC", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CHAR:
				return new \u0016\u0001\u0005(fi, "CHAR", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LOWER:
				return new \u0016\u0001\u0005(fi, "LOWER", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.UPPER:
				return new \u0016\u0001\u0005(fi, "UPPER", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PROPER:
				return new \u0016\u0001\u0005(fi, "PROPER", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LEFT:
				return new \u0016\u0001\u0005(fi, "LEFT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RIGHT:
				return new \u0016\u0001\u0005(fi, "RIGHT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EXACT:
				return new \u0016\u0001\u0005(fi, "EXACT", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TRIM:
				return new \u0016\u0001\u0005(fi, "TRIM", true, \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REPLACE:
				return new \u0016\u0001\u0005(fi, "REPLACE", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SUBSTITUTE:
				return new \u0016\u0001\u0005(fi, "SUBSTITUTE", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CODE:
				return new \u0016\u0001\u0005(fi, "CODE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NAMES:
				return new \u0016\u0001\u0005(fi, "NAMES", \u008E\u0001\u0005.\u0002, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.DIRECTORY:
				return new \u0016\u0001\u0005(fi, "DIRECTORY", true, \u008E\u0001\u0005.\u0003, 0, \u008E\u0001\u0005.\u0001);
			case FuncItemType.FIND:
				return new \u0016\u0001\u0005(fi, "FIND", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CELL:
				return new \u0016\u0001\u0005(fi, "CELL", \u008E\u0001\u0005.\u0003, 2, new \u008E\u0001\u0005[]
				{
					\u008E\u0001\u0005.\u0003,
					\u008E\u0001\u0005.\u0002
				});
			case FuncItemType.ISERR:
				return new \u0016\u0001\u0005(fi, "ISERR", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ISTEXT:
				return new \u0016\u0001\u0005(fi, "ISTEXT", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ISNUMBER:
				return new \u0016\u0001\u0005(fi, "ISNUMBER", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ISBLANK:
				return new \u0016\u0001\u0005(fi, "ISBLANK", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.T:
				return new \u0016\u0001\u0005(fi, "T", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.N:
				return new \u0016\u0001\u0005(fi, "N", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.FOPEN:
				return new \u0016\u0001\u0005(fi, "FOPEN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FCLOSE:
				return new \u0016\u0001\u0005(fi, "FCLOSE", \u008E\u0001\u0005.\u0001, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FSIZE:
				return new \u0016\u0001\u0005(fi, "FSIZE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FREADLN:
				return new \u0016\u0001\u0005(fi, "FREADLN", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FREAD:
				return new \u0016\u0001\u0005(fi, "FREAD", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FWRITELN:
				return new \u0016\u0001\u0005(fi, "FWRITELN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FWRITE:
				return new \u0016\u0001\u0005(fi, "FWRITE", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FPOS:
				return new \u0016\u0001\u0005(fi, "FPOS", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DATEVALUE:
				return new \u0016\u0001\u0005(fi, "DATEVALUE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TIMEVALUE:
				return new \u0016\u0001\u0005(fi, "TIMEVALUE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SLN:
				return new \u0016\u0001\u0005(fi, "SLN", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SYD:
				return new \u0016\u0001\u0005(fi, "SYD", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DDB:
				return new \u0016\u0001\u0005(fi, "DDB", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETDEF:
				return new \u0016\u0001\u0005(fi, "GETDEF", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REFTEXT:
				return new \u0016\u0001\u0005(fi, "REFTEXT", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TEXTREF:
				return new \u0016\u0001\u0005(fi, "TEXTREF", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.INDIRECT:
				return new \u0016\u0001\u0005(fi, "INDIRECT", \u008E\u0001\u0005.\u0002, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REGISTER:
				return new \u0016\u0001\u0005(fi, "REGISTER", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CALL:
				return new \u0016\u0001\u0005(fi, "CALL", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ADDBAR:
				return new \u0016\u0001\u0005(fi, "ADDBAR", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ADDMENU:
				return new \u0016\u0001\u0005(fi, "ADDMENU", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ADDCOMMAND:
				return new \u0016\u0001\u0005(fi, "ADDCOMMAND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ENABLECOMMAND:
				return new \u0016\u0001\u0005(fi, "ENABLECOMMAND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CHECKCOMMAND:
				return new \u0016\u0001\u0005(fi, "CHECKCOMMAND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RENAMECOMMAND:
				return new \u0016\u0001\u0005(fi, "RENAMECOMMAND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SHOWBAR:
				return new \u0016\u0001\u0005(fi, "SHOWBAR", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DELETEMENU:
				return new \u0016\u0001\u0005(fi, "DELETEMENU", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DELETECOMMAND:
				return new \u0016\u0001\u0005(fi, "DELETECOMMAND", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETCHARTITEM:
				return new \u0016\u0001\u0005(fi, "GETCHARTITEM", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DIALOGBOX:
				return new \u0016\u0001\u0005(fi, "DIALOGBOX", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CLEAN:
				return new \u0016\u0001\u0005(fi, "CLEAN", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MDETERM:
				return new \u0016\u0001\u0005(fi, "MDETERM", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0004);
			case FuncItemType.MINVERSE:
				return new \u0016\u0001\u0005(fi, "MINVERSE", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0004);
			case FuncItemType.MMULT:
				return new \u0016\u0001\u0005(fi, "MMULT", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.FILES:
				return new \u0016\u0001\u0005(fi, "FILES", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.IPMT:
				return new \u0016\u0001\u0005(fi, "IPMT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PPMT:
				return new \u0016\u0001\u0005(fi, "PPMT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.COUNTA:
				return new \u0016\u0001\u0005(fi, "COUNTA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.CANCELKEY:
				return new \u0016\u0001\u0005(fi, "CANCELKEY", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.INITIATE:
				return new \u0016\u0001\u0005(fi, "INITIATE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REQUEST:
				return new \u0016\u0001\u0005(fi, "REQUEST", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.POKE:
				return new \u0016\u0001\u0005(fi, "POKE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EXECUTE:
				return new \u0016\u0001\u0005(fi, "EXECUTE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TERMINATE:
				return new \u0016\u0001\u0005(fi, "TERMINATE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RESTART:
				return new \u0016\u0001\u0005(fi, "RESTART", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.HELP:
				return new \u0016\u0001\u0005(fi, "HELP", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETBAR:
				return new \u0016\u0001\u0005(fi, "GETBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PRODUCT:
				return new \u0016\u0001\u0005(fi, "PRODUCT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.FACT:
				return new \u0016\u0001\u0005(fi, "FACT", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETCELL:
				return new \u0016\u0001\u0005(fi, "GETCELL", \u008E\u0001\u0005.\u0002, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETWORKSPACE:
				return new \u0016\u0001\u0005(fi, "GETWORKSPACE", \u008E\u0001\u0005.\u0002, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETWINDOW:
				return new \u0016\u0001\u0005(fi, "GETWINDOW", \u008E\u0001\u0005.\u0002, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETDOCUMENT:
				return new \u0016\u0001\u0005(fi, "GETDOCUMENT", \u008E\u0001\u0005.\u0002, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DPRODUCT:
				return new \u0016\u0001\u0005(fi, "DPRODUCT", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.ISNONTEXT:
				return new \u0016\u0001\u0005(fi, "ISNONTEXT", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETNOTE:
				return new \u0016\u0001\u0005(fi, "GETNOTE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NOTE:
				return new \u0016\u0001\u0005(fi, "NOTE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.STDEVP:
				return new \u0016\u0001\u0005(fi, "STDEVP", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.VARP:
				return new \u0016\u0001\u0005(fi, "VARP", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DSTDEVP:
				return new \u0016\u0001\u0005(fi, "DSTDEVP", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DVARP:
				return new \u0016\u0001\u0005(fi, "DVARP", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.TRUNC:
				return new \u0016\u0001\u0005(fi, "TRUNC", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ISLOGICAL:
				return new \u0016\u0001\u0005(fi, "ISLOGICAL", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DCOUNTA:
				return new \u0016\u0001\u0005(fi, "DCOUNTA", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DELETEBAR:
				return new \u0016\u0001\u0005(fi, "DELETEBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.UNREGISTER:
				return new \u0016\u0001\u0005(fi, "UNREGISTER", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.USDOLLAR:
				return new \u0016\u0001\u0005(fi, "USDOLLAR", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FINDB:
				return new \u0016\u0001\u0005(fi, "FINDB", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SEARCHB:
				return new \u0016\u0001\u0005(fi, "SEARCHB", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REPLACEB:
				return new \u0016\u0001\u0005(fi, "REPLACEB", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LEFTB:
				return new \u0016\u0001\u0005(fi, "LEFTB", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RIGHTB:
				return new \u0016\u0001\u0005(fi, "RIGHTB", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MIDB:
				return new \u0016\u0001\u0005(fi, "MIDB", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LENB:
				return new \u0016\u0001\u0005(fi, "LENB", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ROUNDUP:
				return new \u0016\u0001\u0005(fi, "ROUNDUP", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ROUNDDOWN:
				return new \u0016\u0001\u0005(fi, "ROUNDDOWN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.ASC:
				return new \u0016\u0001\u0005(fi, "ASC", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DBCS:
				return new \u0016\u0001\u0005(fi, "DBCS", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RANK:
				return new \u0016\u0001\u0005(fi, "RANK", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ADDRESS:
				return new \u0016\u0001\u0005(fi, "ADDRESS", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DAYS360:
				return new \u0016\u0001\u0005(fi, "DAYS360", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TODAY:
				return new \u0016\u0001\u0005(fi, "TODAY", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.VDB:
				return new \u0016\u0001\u0005(fi, "VDB", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MEDIAN:
				return new \u0016\u0001\u0005(fi, "MEDIAN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.SUMPRODUCT:
				return new \u0016\u0001\u0005(fi, "SUMPRODUCT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0004);
			case FuncItemType.SINH:
				return new \u0016\u0001\u0005(fi, "SINH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.COSH:
				return new \u0016\u0001\u0005(fi, "COSH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TANH:
				return new \u0016\u0001\u0005(fi, "TANH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ASINH:
				return new \u0016\u0001\u0005(fi, "ASINH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ACOSH:
				return new \u0016\u0001\u0005(fi, "ACOSH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ATANH:
				return new \u0016\u0001\u0005(fi, "ATANH", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DGET:
				return new \u0016\u0001\u0005(fi, "DGET", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0002);
			case FuncItemType.CREATEOBJECT:
				return new \u0016\u0001\u0005(fi, "CREATEOBJECT", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.VOLATILE:
				return new \u0016\u0001\u0005(fi, "VOLATILE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LASTERROR:
				return new \u0016\u0001\u0005(fi, "LASTERROR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CUSTOMUNDO:
				return new \u0016\u0001\u0005(fi, "CUSTOMUNDO", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CUSTOMREPEAT:
				return new \u0016\u0001\u0005(fi, "CUSTOMREPEAT", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FORMULACONVERT:
				return new \u0016\u0001\u0005(fi, "FORMULACONVERT", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETLINKINFO:
				return new \u0016\u0001\u0005(fi, "GETLINKINFO", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TEXTBOX:
				return new \u0016\u0001\u0005(fi, "TEXTBOX", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.INFO:
				return new \u0016\u0001\u0005(fi, "INFO", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GROUP:
				return new \u0016\u0001\u0005(fi, "GROUP", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETOBJECT:
				return new \u0016\u0001\u0005(fi, "GETOBJECT", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DB:
				return new \u0016\u0001\u0005(fi, "DB", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PAUSE:
				return new \u0016\u0001\u0005(fi, "PAUSE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RESUME:
				return new \u0016\u0001\u0005(fi, "RESUME", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REQUENCY:
				return new \u0016\u0001\u0005(fi, "REQUENCY", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ADDTOOLBAR:
				return new \u0016\u0001\u0005(fi, "FREQUENCY", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0002);
			case FuncItemType.DELETETOOLBAR:
				return new \u0016\u0001\u0005(fi, "ADDTOOLBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case (FuncItemType)254:
				return new \u0016\u0001\u0005(fi, "DELETETOOLBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EXTERNAL:
				return new \u0016\u0001\u0005(fi, "EXTERNAL", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RESETTOOLBAR:
				return new \u0016\u0001\u0005(fi, "RESETTOOLBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EVALUATE:
				return new \u0016\u0001\u0005(fi, "EVALUATE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETTOOLBAR:
				return new \u0016\u0001\u0005(fi, "GETTOOLBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETTOOL:
				return new \u0016\u0001\u0005(fi, "GETTOOL", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SPELLINGCHECK:
				return new \u0016\u0001\u0005(fi, "SPELLINGCHECK", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ERRORTYPE:
				return new \u0016\u0001\u0005(fi, "ERRORTYPE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.APPTITLE:
				return new \u0016\u0001\u0005(fi, "APPTITLE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.WINDOWTITLE:
				return new \u0016\u0001\u0005(fi, "WINDOWTITLE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SAVETOOLBAR:
				return new \u0016\u0001\u0005(fi, "SAVETOOLBAR", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ENABLETOOL:
				return new \u0016\u0001\u0005(fi, "ENABLETOOL", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PRESSTOOL:
				return new \u0016\u0001\u0005(fi, "PRESSTOOL", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.REGISTERID:
				return new \u0016\u0001\u0005(fi, "REGISTERID", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETWORKBOOK:
				return new \u0016\u0001\u0005(fi, "GETWORKBOOK", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.AVEDEV:
				return new \u0016\u0001\u0005(fi, "AVEDEV", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.BETADIST:
				return new \u0016\u0001\u0005(fi, "BETADIST", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GAMMALN:
				return new \u0016\u0001\u0005(fi, "GAMMALN", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.BETAINV:
				return new \u0016\u0001\u0005(fi, "BETAINV", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.BINOMDIST:
				return new \u0016\u0001\u0005(fi, "BINOMDIST", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CHIDIST:
				return new \u0016\u0001\u0005(fi, "CHIDIST", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CHIINV:
				return new \u0016\u0001\u0005(fi, "CHIINV", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.COMBIN:
				return new \u0016\u0001\u0005(fi, "COMBIN", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CONFIDENCE:
				return new \u0016\u0001\u0005(fi, "CONFIDENCE", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CRITBINOM:
				return new \u0016\u0001\u0005(fi, "CRITBINOM", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EVEN:
				return new \u0016\u0001\u0005(fi, "EVEN", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.EXPONDIST:
				return new \u0016\u0001\u0005(fi, "EXPONDIST", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FDIST:
				return new \u0016\u0001\u0005(fi, "FDIST", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FINV:
				return new \u0016\u0001\u0005(fi, "FINV", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FISHER:
				return new \u0016\u0001\u0005(fi, "FISHER", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FISHERINV:
				return new \u0016\u0001\u0005(fi, "FISHERINV", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.FLOOR:
				return new \u0016\u0001\u0005(fi, "FLOOR", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GAMMADIST:
				return new \u0016\u0001\u0005(fi, "GAMMADIST", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GAMMAINV:
				return new \u0016\u0001\u0005(fi, "GAMMAINV", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CEILING:
				return new \u0016\u0001\u0005(fi, "CEILING", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.HYPGEOMDIST:
				return new \u0016\u0001\u0005(fi, "HYPGEOMDIST", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LOGNORMDIST:
				return new \u0016\u0001\u0005(fi, "LOGNORMDIST", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LOGINV:
				return new \u0016\u0001\u0005(fi, "LOGINV", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NEGBINOMDIST:
				return new \u0016\u0001\u0005(fi, "NEGBINOMDIST", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NORMDIST:
				return new \u0016\u0001\u0005(fi, "NORMDIST", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NORMSDIST:
				return new \u0016\u0001\u0005(fi, "NORMSDIST", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NORMINV:
				return new \u0016\u0001\u0005(fi, "NORMINV", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NORMSINV:
				return new \u0016\u0001\u0005(fi, "NORMSINV", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.STANDARDIZE:
				return new \u0016\u0001\u0005(fi, "STANDARDIZE", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ODD:
				return new \u0016\u0001\u0005(fi, "ODD", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PERMUT:
				return new \u0016\u0001\u0005(fi, "PERMUT", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.POISSON:
				return new \u0016\u0001\u0005(fi, "POISSON", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TDIST:
				return new \u0016\u0001\u0005(fi, "TDIST", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0003);
			case FuncItemType.WEIBULL:
				return new \u0016\u0001\u0005(fi, "WEIBULL", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SUMXMY2:
				return new \u0016\u0001\u0005(fi, "SUMXMY2", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.SUMX2MY2:
				return new \u0016\u0001\u0005(fi, "SUMX2MY2", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.SUMX2PY2:
				return new \u0016\u0001\u0005(fi, "SUMX2PY2", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.CHITEST:
				return new \u0016\u0001\u0005(fi, "CHITEST", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.CORREL:
				return new \u0016\u0001\u0005(fi, "CORREL", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.COVAR:
				return new \u0016\u0001\u0005(fi, "COVAR", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.FORECAST:
				return new \u0016\u0001\u0005(fi, "FORECAST", \u008E\u0001\u0005.\u0003, 3, \u008E\u0001\u0005.\u0004);
			case FuncItemType.FTEST:
				return new \u0016\u0001\u0005(fi, "FTEST", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.INTERCEPT:
				return new \u0016\u0001\u0005(fi, "INTERCEPT", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.PEARSON:
				return new \u0016\u0001\u0005(fi, "PEARSON", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.RSQ:
				return new \u0016\u0001\u0005(fi, "RSQ", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.STEYX:
				return new \u0016\u0001\u0005(fi, "STEYX", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.SLOPE:
				return new \u0016\u0001\u0005(fi, "SLOPE", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0004);
			case FuncItemType.TTEST:
				return new \u0016\u0001\u0005(fi, "TTEST", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PROB:
				return new \u0016\u0001\u0005(fi, "PROB", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DEVSQ:
				return new \u0016\u0001\u0005(fi, "DEVSQ", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.GEOMEAN:
				return new \u0016\u0001\u0005(fi, "GEOMEAN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.HARMEAN:
				return new \u0016\u0001\u0005(fi, "HARMEAN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.SUMSQ:
				return new \u0016\u0001\u0005(fi, "SUMSQ", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.KURT:
				return new \u0016\u0001\u0005(fi, "KURT", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.SKEW:
				return new \u0016\u0001\u0005(fi, "SKEW", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.ZTEST:
				return new \u0016\u0001\u0005(fi, "ZTEST", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.LARGE:
				return new \u0016\u0001\u0005(fi, "LARGE", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SMALL:
				return new \u0016\u0001\u0005(fi, "SMALL", true, \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.QUARTILE:
				return new \u0016\u0001\u0005(fi, "QUARTILE", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PERCENTILE:
				return new \u0016\u0001\u0005(fi, "PERCENTILE", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PERCENTRANK:
				return new \u0016\u0001\u0005(fi, "PERCENTRANK", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MODE:
				return new \u0016\u0001\u0005(fi, "MODE", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0004);
			case FuncItemType.TRIMMEAN:
				return new \u0016\u0001\u0005(fi, "TRIMMEAN", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.TINV:
				return new \u0016\u0001\u0005(fi, "TINV", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.MOVIECOMMAND:
				return new \u0016\u0001\u0005(fi, "MOVIECOMMAND", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETMOVIE:
				return new \u0016\u0001\u0005(fi, "GETMOVIE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.CONCATENATE:
				return new \u0016\u0001\u0005(fi, "CONCATENATE", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.POWER:
				return new \u0016\u0001\u0005(fi, "POWER", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PIVOTADDDATA:
				return new \u0016\u0001\u0005(fi, "PIVOTADDDATA", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETPIVOTTABLE:
				return new \u0016\u0001\u0005(fi, "GETPIVOTTABLE", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETPIVOTFIELD:
				return new \u0016\u0001\u0005(fi, "GETPIVOTFIELD", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETPIVOTITEM:
				return new \u0016\u0001\u0005(fi, "GETPIVOTITEM", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.RADIANS:
				return new \u0016\u0001\u0005(fi, "RADIANS", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DEGREES:
				return new \u0016\u0001\u0005(fi, "DEGREES", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SUBTOTAL:
				return new \u0016\u0001\u0005(fi, "SUBTOTAL", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.SUMIF:
				return new \u0016\u0001\u0005(fi, "SUMIF", false, \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.COUNTIF:
				return new \u0016\u0001\u0005(fi, "COUNTIF", true, \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.COUNTBLANK:
				return new \u0016\u0001\u0005(fi, "COUNTBLANK", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.SCENARIOGET:
				return new \u0016\u0001\u0005(fi, "SCENARIOGET", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.OPTIONSLISTSGET:
				return new \u0016\u0001\u0005(fi, "OPTIONSLISTSGET", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ISPMT:
				return new \u0016\u0001\u0005(fi, "ISPMT", \u008E\u0001\u0005.\u0003, 4, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DATEDIF:
				return new \u0016\u0001\u0005(fi, "DATEDIF", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.DATESTRING:
				return new \u0016\u0001\u0005(fi, "DATESTRING", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.NUMBERSTRING:
				return new \u0016\u0001\u0005(fi, "NUMBERSTRING", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.ROMAN:
				return new \u0016\u0001\u0005(fi, "ROMAN", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.OPENDIALOG:
				return new \u0016\u0001\u0005(fi, "OPENDIALOG", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.SAVEDIALOG:
				return new \u0016\u0001\u0005(fi, "SAVEDIALOG", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.VIEWGET:
				return new \u0016\u0001\u0005(fi, "VIEWGET", \u008E\u0001\u0005.\u0003, -2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.GETPIVOTDATA:
				return new \u0016\u0001\u0005(fi, "GETPIVOTDATA", \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
			case FuncItemType.HYPERLINK:
				return new \u0016\u0001\u0005(fi, "HYPERLINK", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
			case FuncItemType.PHONETIC:
				return new \u0016\u0001\u0005(fi, "PHONETIC", \u008E\u0001\u0005.\u0003, 1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.AVERAGEA:
				return new \u0016\u0001\u0005(fi, "AVERAGEA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.MAXA:
				return new \u0016\u0001\u0005(fi, "MAXA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.MINA:
				return new \u0016\u0001\u0005(fi, "MINA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.STDEVPA:
				return new \u0016\u0001\u0005(fi, "STDEVPA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.VARPA:
				return new \u0016\u0001\u0005(fi, "VARPA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.STDEVA:
				return new \u0016\u0001\u0005(fi, "STDEVA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			case FuncItemType.VARA:
				return new \u0016\u0001\u0005(fi, "VARA", \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0002);
			default:
				switch (fi)
				{
				case FuncItemType.IFERROR:
					return new \u0016\u0001\u0005(fi, "IFERROR", true, \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
				case FuncItemType.AVERAGEIF:
					return new \u0016\u0001\u0005(fi, "AVERAGEIF", true, \u008E\u0001\u0005.\u0003, -3, \u008E\u0001\u0005.\u0003);
				case FuncItemType.AVERAGEIFS:
					return new \u0016\u0001\u0005(fi, "AVERAGEIFS", true, \u008E\u0001\u0005.\u0003, -3, \u008E\u0001\u0005.\u0003);
				case FuncItemType.SUMIFS:
					return new \u0016\u0001\u0005(fi, "SUMIFS", true, \u008E\u0001\u0005.\u0003, -1, \u008E\u0001\u0005.\u0003);
				case FuncItemType.COUNTIFS:
					return new \u0016\u0001\u0005(fi, "COUNTIFS", true, \u008E\u0001\u0005.\u0003, 2, \u008E\u0001\u0005.\u0003);
				}
				break;
			}
			return \u0016\u0001\u0005.Empty;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002F994 File Offset: 0x0002C194
		internal static FuncItemType \u0090\u0003\u0005(string name)
		{
			for (int i = 0; i <= 367; i++)
			{
				FuncItemType funcItemType = (FuncItemType)i;
				if (name == funcItemType.ToString())
				{
					return funcItemType;
				}
			}
			for (int j = 9000; j <= 9100; j++)
			{
				FuncItemType funcItemType2 = (FuncItemType)j;
				if (name == funcItemType2.ToString())
				{
					return funcItemType2;
				}
			}
			return FuncItemType.UNKNOWN;
		}

		// Token: 0x04000417 RID: 1047
		private FuncItemType \u0001;
	}
}
