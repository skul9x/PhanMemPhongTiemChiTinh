using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x0200002A RID: 42
	public class JanusConditionBase : JanusCollectionElement, ICloneable, IJanusCondition, ICollectionOwner, IFilterCondition
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x0001025F File Offset: 0x0000F25F
		public JanusConditionBase() : this(null, ConditionOperator.Equal, null)
		{
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001026A File Offset: 0x0000F26A
		public JanusConditionBase(JanusFieldBase field, ConditionOperator conditionOperator, object value1) : this(field, conditionOperator, value1, null)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00010278 File Offset: 0x0000F278
		public JanusConditionBase(JanusFieldBase field, ConditionOperator conditionOperator, object value1, object value2)
		{
			this.a();
			this.a = field;
			this.a = conditionOperator;
			JanusFieldBase janusFieldBase = value1 as JanusFieldBase;
			JanusFieldBase janusFieldBase2 = value2 as JanusFieldBase;
			if (janusFieldBase != null)
			{
				this.b = janusFieldBase;
			}
			else
			{
				this.a = value1;
			}
			if (janusFieldBase2 != null)
			{
				this.c = janusFieldBase2;
				return;
			}
			this.b = value2;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000102D4 File Offset: 0x0000F2D4
		private new IJanusField a()
		{
			return this.a;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000102E9 File Offset: 0x0000F2E9
		private new void a()
		{
			this.a = true;
			this.a = this.CreateConditions();
			this.a = LogicalOperator.None;
			this.b = false;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001030C File Offset: 0x0000F30C
		protected virtual JanusConditionCollectionBase CreateConditions()
		{
			return JanusConditionCollectionBase.a(this);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00010314 File Offset: 0x0000F314
		protected virtual JanusConditionBase CreateCondition()
		{
			return new JanusConditionBase();
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001031B File Offset: 0x0000F31B
		protected JanusConditionCollectionBase BaseConditions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00010324 File Offset: 0x0000F324
		protected JanusTableBase BaseTable
		{
			get
			{
				if (this.a != null)
				{
					return (JanusTableBase)this.a.Table;
				}
				if (base.a() != null)
				{
					JanusConditionBase janusConditionBase = (JanusConditionBase)base.a().a();
					return janusConditionBase.BaseTable;
				}
				return null;
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001036B File Offset: 0x0000F36B
		internal new IConditionOwner a()
		{
			return this.a;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00010373 File Offset: 0x0000F373
		internal void a(IConditionOwner A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001037C File Offset: 0x0000F37C
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00010384 File Offset: 0x0000F384
		protected IConditionOwner BaseOwner
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00010390 File Offset: 0x0000F390
		internal void a(IJanusTable A_1)
		{
			IJanusTable janusTable = null;
			IJanusField janusField = this.a();
			if (janusField != null)
			{
				janusTable = janusField.Table;
			}
			if (janusField != null && janusTable != A_1 && !((JanusTableBase)A_1).a((JanusTableBase)janusTable))
			{
				throw new InvalidOperationException(global::a.a("ᒯᓒᓎᓕᓍᒉᓒᓗᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓘᓛᒉᓝᓘᒉᓘᓗᓎᒉᓘᓏᒉᓒᓝᓜᒉᓌᓑᓒᓕᓍᒉᓝᓊᓋᓕᓎᓜᒗ"));
			}
			if (this.b != null && ((IJanusField)this.b).Table != janusTable)
			{
				throw new InvalidOperationException(global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒚᒉᓒᓗᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓍᓘᓎᓜᒉᓗᓘᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒗ"));
			}
			if (this.c != null && ((IJanusField)this.c).Table != janusTable)
			{
				throw new InvalidOperationException(global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒛᒉᓒᓗᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓍᓘᓎᓜᒉᓗᓘᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒗ"));
			}
			foreach (object obj in this.a)
			{
				JanusConditionBase janusConditionBase = (JanusConditionBase)obj;
				janusConditionBase.a(A_1);
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00010478 File Offset: 0x0000F478
		protected void BaseValidate(JanusTableBase table)
		{
			this.a(table);
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00010481 File Offset: 0x0000F481
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x00010489 File Offset: 0x0000F489
		protected bool DisableValidation
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00010492 File Offset: 0x0000F492
		private new bool a()
		{
			return this.c || this.a == null;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x000104A9 File Offset: 0x0000F4A9
		private void b()
		{
			if (!this.a())
			{
				throw new InvalidOperationException(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓏᓒᓕᓝᓎᓛᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓝᓘᒉᓊᒉᓝᓊᓋᓕᓎᒗ"));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000104C3 File Offset: 0x0000F4C3
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x000104CB File Offset: 0x0000F4CB
		protected JanusFieldBase BaseField
		{
			get
			{
				return this.a;
			}
			set
			{
				this.b();
				this.a = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x000104DA File Offset: 0x0000F4DA
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x000104E2 File Offset: 0x0000F4E2
		protected bool BaseEnabled
		{
			get
			{
				return this.a;
			}
			set
			{
				this.b();
				this.a = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x000104F1 File Offset: 0x0000F4F1
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x000104F9 File Offset: 0x0000F4F9
		protected object BaseValue1
		{
			get
			{
				return this.a;
			}
			set
			{
				this.b();
				this.a = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00010508 File Offset: 0x0000F508
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00010510 File Offset: 0x0000F510
		protected object BaseValue2
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b();
				this.b = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001051F File Offset: 0x0000F51F
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00010527 File Offset: 0x0000F527
		protected ConditionOperator BaseConditionOperator
		{
			get
			{
				return this.a;
			}
			set
			{
				this.b();
				if (!Enum.IsDefined(typeof(ConditionOperator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00010553 File Offset: 0x0000F553
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0001055B File Offset: 0x0000F55B
		protected bool BaseNegation
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b();
				this.b = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0001056A File Offset: 0x0000F56A
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00010572 File Offset: 0x0000F572
		protected LogicalOperator BaseLogicalOperator
		{
			get
			{
				return this.a;
			}
			set
			{
				this.b();
				if (!Enum.IsDefined(typeof(LogicalOperator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0001059E File Offset: 0x0000F59E
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x000105A6 File Offset: 0x0000F5A6
		protected JanusFieldBase BaseValueField1
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b();
				this.b = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x000105B5 File Offset: 0x0000F5B5
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x000105BD File Offset: 0x0000F5BD
		protected JanusFieldBase BaseValueField2
		{
			get
			{
				return this.c;
			}
			set
			{
				this.b();
				this.c = value;
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000105CC File Offset: 0x0000F5CC
		internal bool a(JanusRow A_1)
		{
			bool flag;
			if (!this.BaseIsComposite)
			{
				flag = this.b(this.a(), A_1);
			}
			else
			{
				flag = this.a(this.a(), A_1);
			}
			if (this.b)
			{
				return !flag;
			}
			return flag;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001060D File Offset: 0x0000F60D
		private bool b()
		{
			return this.a == null;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00010618 File Offset: 0x0000F618
		private bool a(CultureInfo A_1, JanusRow A_2)
		{
			bool flag = this.b(A_1, A_2);
			bool flag2 = this.b();
			foreach (object obj in this.a)
			{
				JanusConditionBase janusConditionBase = (JanusConditionBase)obj;
				if (flag2)
				{
					flag = janusConditionBase.a(A_2);
				}
				else
				{
					switch (janusConditionBase.a)
					{
					case LogicalOperator.Or:
						flag = (flag || janusConditionBase.a(A_2));
						break;
					case LogicalOperator.Xor:
						flag ^= janusConditionBase.a(A_2);
						break;
					default:
						flag = (flag && janusConditionBase.a(A_2));
						break;
					}
				}
				flag2 = false;
			}
			return flag;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000106D4 File Offset: 0x0000F6D4
		protected bool BaseEvaluateRow(JanusRow row)
		{
			return this.a(row);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000106E0 File Offset: 0x0000F6E0
		private bool a(CultureInfo A_1, object A_2, object A_3, object A_4, bool A_5, IComparer A_6)
		{
			if (JanusConditionBase.a(A_1, A_3, A_4, A_6, A_5) <= 0)
			{
				return JanusConditionBase.a(A_1, A_2, A_3, A_6, A_5) >= 0 && JanusConditionBase.a(A_1, A_2, A_4, A_6, A_5) <= 0;
			}
			return JanusConditionBase.a(A_1, A_2, A_4, A_6, A_5) >= 0 && JanusConditionBase.a(A_1, A_2, A_3, A_6, A_5) <= 0;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00010748 File Offset: 0x0000F748
		private bool b(CultureInfo A_1, JanusRow A_2)
		{
			if (this.a == null || !this.a || ((IJanusField)this.a).Table == null)
			{
				return true;
			}
			JanusTableBase janusTableBase = (JanusTableBase)this.a().Table;
			if (janusTableBase != A_2.Table)
			{
				DataHolderRow dataHolderRow = A_2 as DataHolderRow;
				if (dataHolderRow == null)
				{
					JanusDataRow janusDataRow = A_2 as JanusDataRow;
					if (janusDataRow != null)
					{
						dataHolderRow = janusDataRow.DataHolder;
					}
				}
				if (dataHolderRow != null)
				{
					IList list = dataHolderRow.a(janusTableBase);
					foreach (object obj in list)
					{
						JanusRow a_ = (JanusRow)obj;
						if (this.b(A_1, a_))
						{
							return true;
						}
					}
					return false;
				}
			}
			object obj2 = ((JanusFieldBase)this.a()).b(A_2);
			object obj3 = this.a;
			object obj4 = this.b;
			if (this.b != null)
			{
				obj3 = this.b.b(A_2);
			}
			if (this.c != null)
			{
				obj4 = this.c.b(A_2);
			}
			if (obj3 == null)
			{
				obj3 = DBNull.Value;
			}
			if (obj4 == null)
			{
				obj4 = DBNull.Value;
			}
			bool compareIgnoreCase = ((IJanusField)this.a).CompareIgnoreCase;
			IComparer sortComparer = ((IJanusField)this.a).SortComparer;
			if (((IJanusField)this.a).MultipleValues)
			{
				IList list2 = obj2 as IList;
				if (list2 == null)
				{
					switch (this.a)
					{
					case ConditionOperator.IsNull:
					case ConditionOperator.IsEmpty:
						return true;
					}
					return false;
				}
				switch (this.a)
				{
				case ConditionOperator.Equal:
					foreach (object a_2 in list2)
					{
						if (JanusConditionBase.a(A_1, a_2, obj3, sortComparer, compareIgnoreCase) == 0)
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.NotEqual:
					foreach (object a_3 in list2)
					{
						if (JanusConditionBase.a(A_1, a_3, obj3, sortComparer, compareIgnoreCase) == 0)
						{
							return false;
						}
					}
					return true;
				case ConditionOperator.GreaterThan:
					foreach (object a_4 in list2)
					{
						if (JanusConditionBase.a(A_1, a_4, obj3, sortComparer, compareIgnoreCase) > 0)
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.LessThan:
					foreach (object a_5 in list2)
					{
						if (JanusConditionBase.a(A_1, a_5, obj3, sortComparer, compareIgnoreCase) < 0)
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.GreaterThanOrEqualTo:
					foreach (object a_6 in list2)
					{
						if (JanusConditionBase.a(A_1, a_6, obj3, sortComparer, compareIgnoreCase) >= 0)
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.LessThanOrEqualTo:
					foreach (object a_7 in list2)
					{
						if (JanusConditionBase.a(A_1, a_7, obj3, sortComparer, compareIgnoreCase) <= 0)
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.Between:
					foreach (object a_8 in list2)
					{
						if (this.a(A_1, a_8, obj3, obj4, compareIgnoreCase, sortComparer))
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.NotBetween:
					foreach (object obj5 in list2)
					{
						if (this.a(A_1, obj2, obj3, obj4, compareIgnoreCase, sortComparer))
						{
							return false;
						}
					}
					return true;
				case ConditionOperator.Contains:
					foreach (object a_9 in list2)
					{
						if (JanusConditionBase.b(a_9, obj3, compareIgnoreCase))
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.NotContains:
					foreach (object a_10 in list2)
					{
						if (JanusConditionBase.b(a_10, obj3, compareIgnoreCase))
						{
							return false;
						}
					}
					return true;
				case ConditionOperator.BeginsWith:
					foreach (object a_11 in list2)
					{
						if (JanusConditionBase.a(a_11, obj3, compareIgnoreCase))
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.EndsWith:
					foreach (object a_12 in list2)
					{
						if (JanusConditionBase.c(a_12, obj3, compareIgnoreCase))
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.IsNull:
					return false;
				case ConditionOperator.NotIsNull:
					return true;
				case ConditionOperator.IsEmpty:
					foreach (object a_13 in list2)
					{
						if (!JanusConditionBase.a(a_13))
						{
							return false;
						}
					}
					return true;
				case ConditionOperator.NotIsEmpty:
					foreach (object a_14 in list2)
					{
						if (!JanusConditionBase.a(a_14))
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.In:
					foreach (object a_15 in list2)
					{
						if (JanusConditionBase.a(A_1, a_15, obj3, sortComparer, compareIgnoreCase))
						{
							return true;
						}
					}
					return false;
				case ConditionOperator.NotIn:
					foreach (object a_16 in list2)
					{
						if (JanusConditionBase.a(A_1, a_16, obj3, sortComparer, compareIgnoreCase))
						{
							return false;
						}
					}
					return true;
				}
			}
			else
			{
				switch (this.a)
				{
				case ConditionOperator.Equal:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase) == 0;
				case ConditionOperator.NotEqual:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase) != 0;
				case ConditionOperator.GreaterThan:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase) > 0;
				case ConditionOperator.LessThan:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase) < 0;
				case ConditionOperator.GreaterThanOrEqualTo:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase) >= 0;
				case ConditionOperator.LessThanOrEqualTo:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase) <= 0;
				case ConditionOperator.Between:
					return this.a(A_1, obj2, obj3, obj4, compareIgnoreCase, sortComparer);
				case ConditionOperator.NotBetween:
					return !this.a(A_1, obj2, obj3, obj4, compareIgnoreCase, sortComparer);
				case ConditionOperator.Contains:
					return JanusConditionBase.b(obj2, obj3, compareIgnoreCase);
				case ConditionOperator.NotContains:
					return !JanusConditionBase.b(obj2, obj3, compareIgnoreCase);
				case ConditionOperator.BeginsWith:
					return JanusConditionBase.a(obj2, obj3, compareIgnoreCase);
				case ConditionOperator.EndsWith:
					return JanusConditionBase.c(obj2, obj3, compareIgnoreCase);
				case ConditionOperator.IsNull:
					return obj2 == DBNull.Value;
				case ConditionOperator.NotIsNull:
					return obj2 != DBNull.Value;
				case ConditionOperator.IsEmpty:
					return JanusConditionBase.a(obj2);
				case ConditionOperator.NotIsEmpty:
					return !JanusConditionBase.a(obj2);
				case ConditionOperator.In:
					return JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase);
				case ConditionOperator.NotIn:
					return !JanusConditionBase.a(A_1, obj2, obj3, sortComparer, compareIgnoreCase);
				}
			}
			return true;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00011040 File Offset: 0x00010040
		private static bool a(CultureInfo A_0, object A_1, object A_2, IComparer A_3, bool A_4)
		{
			IEnumerable enumerable = A_2 as IEnumerable;
			if (enumerable != null)
			{
				foreach (object a_ in enumerable)
				{
					if (JanusConditionBase.a(A_0, A_1, a_, A_3, A_4) == 0)
					{
						return true;
					}
				}
				return false;
			}
			return JanusConditionBase.a(A_0, A_1, A_2, A_3, A_4) == 0;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000110B8 File Offset: 0x000100B8
		private static bool a(object A_0)
		{
			if (A_0 == DBNull.Value || A_0 == null)
			{
				return true;
			}
			string text = A_0 as string;
			return text != null && text.Length == 0;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000110E8 File Offset: 0x000100E8
		private new CultureInfo a()
		{
			DataSourceManager a_ = null;
			if (this.a != null)
			{
				IJanusTable table = this.a.Table;
				if (table != null)
				{
					a_ = table.DataSourceManager;
				}
			}
			return JNSA.a(a_);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001111B File Offset: 0x0001011B
		private static int a(CultureInfo A_0, object A_1, object A_2, IComparer A_3, bool A_4)
		{
			return JNSA.a(A_0, A_1, A_2, A_3, A_4, true);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001112C File Offset: 0x0001012C
		private static bool a(object A_0, object A_1, bool A_2)
		{
			string text = string.Concat(A_0);
			string text2 = string.Concat(A_1);
			if (A_2)
			{
				text = text.ToUpper();
				text2 = text2.ToUpper();
			}
			return text.StartsWith(text2);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00011160 File Offset: 0x00010160
		private static bool b(object A_0, object A_1, bool A_2)
		{
			string text = string.Concat(A_0);
			string text2 = string.Concat(A_1);
			if (A_2)
			{
				text = text.ToUpper();
				text2 = text2.ToUpper();
			}
			int num = text.IndexOf(text2);
			return num > -1;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001119C File Offset: 0x0001019C
		private static bool c(object A_0, object A_1, bool A_2)
		{
			string text = string.Concat(A_0);
			string text2 = string.Concat(A_1);
			if (A_2)
			{
				text = text.ToUpper();
				text2 = text2.ToUpper();
			}
			return text.EndsWith(text2);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000111D0 File Offset: 0x000101D0
		protected JanusConditionBase BaseAddCondition()
		{
			JanusConditionBase janusConditionBase = this.CreateCondition();
			this.BaseAddCondition(janusConditionBase);
			return janusConditionBase;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000111EC File Offset: 0x000101EC
		protected void BaseAddCondition(JanusConditionBase condition)
		{
			this.a.a(condition);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000111FA File Offset: 0x000101FA
		protected void BaseAddCondition(LogicalOperator logicalOperator, JanusConditionBase condition)
		{
			this.a.a(logicalOperator, condition);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00011209 File Offset: 0x00010209
		protected void BaseRemoveCondition(JanusConditionBase condition)
		{
			this.a.b(condition);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00011217 File Offset: 0x00010217
		protected void BaseRemoveConditionAt(int index)
		{
			((IList)this.a).RemoveAt(index);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00011228 File Offset: 0x00010228
		protected void BaseClear()
		{
			this.b();
			this.a = null;
			this.a = null;
			this.b = null;
			this.b = null;
			this.c = null;
			this.a = ConditionOperator.Equal;
			this.b = false;
			this.a = LogicalOperator.None;
			this.a.Clear();
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001127E File Offset: 0x0001027E
		protected bool BaseIsComposite
		{
			get
			{
				return this.a.Count > 0;
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00011290 File Offset: 0x00010290
		protected JanusConditionBase BaseClone()
		{
			JanusConditionBase janusConditionBase = this.CreateCondition();
			janusConditionBase.a = this.a;
			janusConditionBase.a = this.a;
			janusConditionBase.a = this.a;
			janusConditionBase.b = this.b;
			janusConditionBase.a = this.a;
			janusConditionBase.b = this.b;
			janusConditionBase.b = this.b;
			janusConditionBase.c = this.c;
			janusConditionBase.a = this.a;
			janusConditionBase.BaseConditions.a(this.a);
			return janusConditionBase;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00011322 File Offset: 0x00010322
		object ICloneable.Clone()
		{
			return this.BaseClone();
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001132C File Offset: 0x0001032C
		internal new JanusTableBase a()
		{
			if (this.a != null)
			{
				return (JanusTableBase)((IJanusField)this.a).Table;
			}
			foreach (object obj in this.a)
			{
				JanusConditionBase janusConditionBase = (JanusConditionBase)obj;
				IJanusTable janusTable = janusConditionBase.a();
				if (janusTable != null)
				{
					return (JanusTableBase)janusTable;
				}
			}
			return null;
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000113B0 File Offset: 0x000103B0
		IJanusCondition IFilterCondition.FilterCondition
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x000113B3 File Offset: 0x000103B3
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x000113BB File Offset: 0x000103BB
		bool IJanusCondition.Enabled
		{
			get
			{
				return this.BaseEnabled;
			}
			set
			{
				this.BaseEnabled = value;
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000113C4 File Offset: 0x000103C4
		IJanusCondition IJanusCondition.AddCondition()
		{
			return this.BaseAddCondition();
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000113CC File Offset: 0x000103CC
		void IJanusCondition.AddCondition(IJanusCondition condition)
		{
			this.BaseAddCondition((JanusConditionBase)condition);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000113DA File Offset: 0x000103DA
		void IJanusCondition.AddCondition(LogicalOperator logicalOperator, IJanusCondition condition)
		{
			this.BaseAddCondition(logicalOperator, (JanusConditionBase)condition);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000113E9 File Offset: 0x000103E9
		void IJanusCondition.Clear()
		{
			this.BaseClear();
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x000113F1 File Offset: 0x000103F1
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x000113F9 File Offset: 0x000103F9
		ConditionOperator IJanusCondition.ConditionOperator
		{
			get
			{
				return this.BaseConditionOperator;
			}
			set
			{
				this.BaseConditionOperator = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00011402 File Offset: 0x00010402
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x0001140A File Offset: 0x0001040A
		IJanusField IJanusCondition.Field
		{
			get
			{
				return this.BaseField;
			}
			set
			{
				this.BaseField = (JanusFieldBase)value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00011418 File Offset: 0x00010418
		bool IJanusCondition.IsComposite
		{
			get
			{
				return this.BaseIsComposite;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00011420 File Offset: 0x00010420
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x00011428 File Offset: 0x00010428
		LogicalOperator IJanusCondition.LogicalOperator
		{
			get
			{
				return this.BaseLogicalOperator;
			}
			set
			{
				this.BaseLogicalOperator = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00011431 File Offset: 0x00010431
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00011439 File Offset: 0x00010439
		bool IJanusCondition.Negation
		{
			get
			{
				return this.BaseNegation;
			}
			set
			{
				this.BaseNegation = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00011442 File Offset: 0x00010442
		IJanusConditionCollection IJanusCondition.Conditions
		{
			get
			{
				return this.BaseConditions;
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001144A File Offset: 0x0001044A
		void IJanusCondition.RemoveCondition(IJanusCondition condition)
		{
			this.BaseRemoveCondition((JanusConditionBase)condition);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00011458 File Offset: 0x00010458
		void IJanusCondition.RemoveConditionAt(int index)
		{
			this.BaseRemoveConditionAt(index);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00011461 File Offset: 0x00010461
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00011469 File Offset: 0x00010469
		object IJanusCondition.Value1
		{
			get
			{
				return this.BaseValue1;
			}
			set
			{
				this.BaseValue1 = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00011472 File Offset: 0x00010472
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x0001147A File Offset: 0x0001047A
		object IJanusCondition.Value2
		{
			get
			{
				return this.BaseValue2;
			}
			set
			{
				this.BaseValue2 = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00011483 File Offset: 0x00010483
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001148B File Offset: 0x0001048B
		IJanusField IJanusCondition.ValueField1
		{
			get
			{
				return this.BaseValueField1;
			}
			set
			{
				this.BaseValueField1 = (JanusFieldBase)value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00011499 File Offset: 0x00010499
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x000114A1 File Offset: 0x000104A1
		IJanusField IJanusCondition.ValueField2
		{
			get
			{
				return this.BaseValueField2;
			}
			set
			{
				this.BaseValueField2 = (JanusFieldBase)value;
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000114AF File Offset: 0x000104AF
		CollectionChangingAction ICollectionOwner.OnCollectionChanging(JanusCollectionBase collection, CollectionChangeType change, object item)
		{
			if (!this.a())
			{
				return CollectionChangingAction.Cancel;
			}
			return CollectionChangingAction.Continue;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000114BC File Offset: 0x000104BC
		void ICollectionOwner.OnCollectionChanged(object collection, CollectionChangeType change, object item)
		{
		}

		// Token: 0x04000105 RID: 261
		private new bool a;

		// Token: 0x04000106 RID: 262
		private new IConditionOwner a;

		// Token: 0x04000107 RID: 263
		private new object a;

		// Token: 0x04000108 RID: 264
		private object b;

		// Token: 0x04000109 RID: 265
		private new ConditionOperator a;

		// Token: 0x0400010A RID: 266
		private new JanusFieldBase a;

		// Token: 0x0400010B RID: 267
		private JanusFieldBase b;

		// Token: 0x0400010C RID: 268
		private JanusFieldBase c;

		// Token: 0x0400010D RID: 269
		private bool b;

		// Token: 0x0400010E RID: 270
		private new LogicalOperator a;

		// Token: 0x0400010F RID: 271
		private new JanusConditionCollectionBase a;

		// Token: 0x04000110 RID: 272
		private bool c;
	}
}
