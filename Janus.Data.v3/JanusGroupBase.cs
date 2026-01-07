using System;
using System.Collections;
using System.ComponentModel;
using Janus.Data.Internal;

namespace Janus.Data
{
	// Token: 0x02000026 RID: 38
	public class JanusGroupBase : JanusCollectionElement, IJanusGroup
	{
		// Token: 0x060003AF RID: 943 RVA: 0x0000DD24 File Offset: 0x0000CD24
		internal static JanusGroupBase a(JNSL A_0)
		{
			return new JanusGroupBase();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000DD38 File Offset: 0x0000CD38
		protected JanusGroupBase() : this(null)
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000DD41 File Offset: 0x0000CD41
		protected JanusGroupBase(JanusFieldBase field) : this(field, SortOrder.Ascending)
		{
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000DD4B File Offset: 0x0000CD4B
		protected JanusGroupBase(JanusFieldBase field, SortOrder sortOrder)
		{
			this.a = sortOrder;
			this.a = field;
			this.a = GroupInterval.Default;
			this.a = FormatMode.UseDefault;
			this.a = global::a.a("ᒖ");
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000DD80 File Offset: 0x0000CD80
		private new IJanusField a()
		{
			IJanusCustomGroup janusCustomGroup = this.a;
			if (janusCustomGroup != null && janusCustomGroup.CustomGroupType == CustomGroupType.CompositeColumns && janusCustomGroup.CompositeFields != null && janusCustomGroup.CompositeFields.Length == 1)
			{
				return janusCustomGroup.CompositeFields[0];
			}
			return this.a;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000DDC4 File Offset: 0x0000CDC4
		internal new JanusTableBase a()
		{
			if (this.a() != null)
			{
				if (this.a().MultipleValues)
				{
					return (JanusTableBase)((JanusFieldBase)this.a()).a();
				}
				return (JanusTableBase)this.a().Table;
			}
			else
			{
				if (this.BaseFields != null && this.BaseFields.Length > 0)
				{
					return (JanusTableBase)((IJanusField)this.BaseFields[0]).Table;
				}
				return null;
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000DE34 File Offset: 0x0000CE34
		internal new JanusFieldBase a()
		{
			return this.a(this.a());
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000DE44 File Offset: 0x0000CE44
		internal JanusFieldBase a(IJanusField A_1)
		{
			if (A_1 == null || !A_1.MultipleValues)
			{
				return (JanusFieldBase)A_1;
			}
			IJanusTable janusTable = ((JanusFieldBase)A_1).a();
			if (janusTable.Fields.Count > 0)
			{
				return (JanusFieldBase)janusTable.Fields[0];
			}
			return null;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000DE90 File Offset: 0x0000CE90
		protected JanusFieldBase[] BaseFields
		{
			get
			{
				IJanusCustomGroup janusCustomGroup = this.a;
				if (janusCustomGroup != null)
				{
					if (janusCustomGroup.CustomGroupType == CustomGroupType.CompositeColumns)
					{
						return this.a.a();
					}
				}
				else if (this.a() != null)
				{
					return new JanusFieldBase[]
					{
						(JanusFieldBase)this.a()
					};
				}
				return null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000DEDC File Offset: 0x0000CEDC
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000DEEC File Offset: 0x0000CEEC
		protected JanusFieldBase BaseField
		{
			get
			{
				return (JanusFieldBase)this.a();
			}
			set
			{
				if (value == null && base.CollectionOwner != null)
				{
					throw new ArgumentNullException(this.GetErrorMessage(12));
				}
				if (this.a() != value)
				{
					if (!this.IsValidField(value))
					{
						throw new ArgumentException(this.GetErrorMessage(11));
					}
					if (!this.OnSettingsChanging())
					{
						return;
					}
					this.a = value;
					this.a = null;
					this.OnSettingsChanged();
				}
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000DF4F File Offset: 0x0000CF4F
		protected bool ShouldSerializeBaseGroupInterval()
		{
			return this.a != GroupInterval.Default;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000DF5D File Offset: 0x0000CF5D
		// (set) Token: 0x060003BC RID: 956 RVA: 0x0000DF65 File Offset: 0x0000CF65
		protected string BaseMultipleFieldSeparator
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000DF8B File Offset: 0x0000CF8B
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0000DFAF File Offset: 0x0000CFAF
		protected GroupInterval BaseGroupInterval
		{
			get
			{
				if (this.a == GroupInterval.Default && this.a() != null)
				{
					return this.a().GroupInterval;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupInterval), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000DFD5 File Offset: 0x0000CFD5
		protected virtual bool IsValidField(JanusFieldBase field)
		{
			return this.BaseTable == null || this.BaseTable.a(field);
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000DFED File Offset: 0x0000CFED
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000DFF5 File Offset: 0x0000CFF5
		protected SortOrder BaseSortOrder
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(SortOrder), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					if (!this.OnSettingsChanging())
					{
						return;
					}
					this.a = value;
					this.OnSettingsChanged();
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000E033 File Offset: 0x0000D033
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000E057 File Offset: 0x0000D057
		protected FormatMode BaseGroupFormatMode
		{
			get
			{
				if (this.a == FormatMode.UseDefault && this.a() != null)
				{
					return this.a().GroupFormatMode;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FormatMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.OnSettingsChanging();
				}
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000E08D File Offset: 0x0000D08D
		protected bool BaseShouldSerializeGroupFormatMode()
		{
			return this.a != FormatMode.UseDefault;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000E09B File Offset: 0x0000D09B
		protected void BaseResetGroupFormatMode()
		{
			this.BaseGroupFormatMode = FormatMode.UseDefault;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000E0A4 File Offset: 0x0000D0A4
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000E0D3 File Offset: 0x0000D0D3
		protected string BaseGroupFormatString
		{
			get
			{
				if (this.b != null)
				{
					return this.b;
				}
				if (this.a() != null)
				{
					return this.a().GroupFormatString;
				}
				return global::a.a("");
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.OnSettingsChanged();
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000E0F0 File Offset: 0x0000D0F0
		protected bool BaseShouldSerializeGroupFormatString()
		{
			return this.b != null;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000E0FE File Offset: 0x0000D0FE
		protected void BaseResetGroupFormatString()
		{
			this.BaseGroupFormatString = null;
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000E107 File Offset: 0x0000D107
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.CollectionOwner;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000E114 File Offset: 0x0000D114
		protected override string GetErrorMessage(int errorCode)
		{
			switch (errorCode)
			{
			case 11:
				return global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓐᓛᓘᓞᓙᒉᓋᓢᒉᓝᓑᓒᓜᒉᓏᓒᓎᓕᓍᒗ");
			case 12:
				return global::a.a("ᒯᓒᓎᓕᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒉᒑᒷᓘᓝᓑᓒᓗᓐᒒᒉᓒᓗᒉᓊᒉᒰᓛᓘᓞᓙᒉᓝᓑᓊᓝᒉᓒᓜᒉᓙᓊᓛᓝᒉᓘᓏᒉᓊᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			default:
				return base.GetErrorMessage(errorCode);
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000E154 File Offset: 0x0000D154
		internal object a(DataHolderRow A_1)
		{
			JanusFieldBase[] array = null;
			if (this.a != null && ((IJanusCustomGroup)this.a).CustomGroupType == CustomGroupType.CompositeColumns)
			{
				array = this.a.a();
			}
			if (array == null)
			{
				JanusFieldBase janusFieldBase = this.a();
				IJanusTable table = ((IJanusField)janusFieldBase).Table;
				JanusTableBase janusTableBase = (JanusTableBase)table;
				DataHolderRow dataHolderRow;
				if (janusTableBase.k() && table.SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.ParentRows)
				{
					dataHolderRow = A_1.a(janusTableBase);
					dataHolderRow = dataHolderRow.a();
				}
				else
				{
					dataHolderRow = A_1.a(janusTableBase);
				}
				return janusFieldBase.a(dataHolderRow);
			}
			object[] array2 = new object[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				JanusFieldBase janusFieldBase2 = this.a(array[i]);
				IJanusTable table2 = ((IJanusField)janusFieldBase2).Table;
				JanusTableBase janusTableBase2 = (JanusTableBase)table2;
				DataHolderRow dataHolderRow2;
				if (janusTableBase2.k() && table2.SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.ParentRows)
				{
					dataHolderRow2 = A_1.a(janusTableBase2);
					dataHolderRow2 = dataHolderRow2.a();
				}
				else
				{
					dataHolderRow2 = A_1.a(janusTableBase2);
				}
				array2[i] = janusFieldBase2.a(dataHolderRow2);
			}
			return array2;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000E25C File Offset: 0x0000D25C
		private new JanusFieldBase[] a()
		{
			IJanusCustomGroup janusCustomGroup = this.a;
			if (janusCustomGroup != null && janusCustomGroup.CustomGroupType == CustomGroupType.CompositeColumns)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000E28C File Offset: 0x0000D28C
		private object a(JanusFieldBase A_1, DataHolderRow A_2)
		{
			if (A_2 == null)
			{
				return DBNull.Value;
			}
			A_1 = this.a(A_1);
			GroupInterval groupInterval = this.BaseGroupInterval;
			if (this.a() != null)
			{
				groupInterval = ((IJanusField)A_1).GroupInterval;
			}
			switch (groupInterval)
			{
			case GroupInterval.Value:
				return A_1.a(A_2);
			case GroupInterval.Text:
			{
				object obj = A_1.a(A_2);
				if (obj == null || obj == DBNull.Value || (obj is string && ((string)obj).Length == 0))
				{
					return ((IJanusField)A_1).GroupEmptyString;
				}
				return A_1.a(A_2);
			}
			case GroupInterval.Alphabetical:
			{
				string text = A_1.a(A_2);
				if (text.Length > 0)
				{
					return text.Substring(0, 1).ToUpper();
				}
				return global::a.a("");
			}
			case GroupInterval.Date:
				return this.b(A_1, A_2);
			case GroupInterval.Month:
				return this.g(A_1, A_2);
			case GroupInterval.Quarter:
				return this.h(A_1, A_2);
			case GroupInterval.Year:
				return this.f(A_1, A_2);
			case GroupInterval.Hour:
				return this.c(A_1, A_2);
			case GroupInterval.Minute:
				return this.d(A_1, A_2);
			case GroupInterval.Second:
				return this.e(A_1, A_2);
			case GroupInterval.OutlookDates:
				return this.a(A_1, A_2);
			default:
				return DBNull.Value;
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000E3B8 File Offset: 0x0000D3B8
		internal object b(DataHolderRow A_1)
		{
			JanusFieldBase[] baseFields = this.BaseFields;
			JanusTableBase janusTableBase = this.a();
			DataHolderRow dataHolderRow;
			if (janusTableBase.k() && ((IJanusTable)janusTableBase).SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.ParentRows)
			{
				dataHolderRow = A_1.a(janusTableBase);
				dataHolderRow = dataHolderRow.a();
			}
			else
			{
				dataHolderRow = A_1.a(janusTableBase);
			}
			object[] array = new object[baseFields.Length];
			for (int i = 0; i < baseFields.Length; i++)
			{
				array[i] = this.a(baseFields[i], dataHolderRow);
			}
			if (array.Length == 1)
			{
				return array[0];
			}
			return array;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000E438 File Offset: 0x0000D438
		private object a(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = A_1.a(A_2);
			if (obj == null || obj == DBNull.Value)
			{
				return DBNull.Value;
			}
			if (obj is DateTime)
			{
				return obj;
			}
			object result;
			try
			{
				DateTime dateTime = Convert.ToDateTime(obj);
				result = dateTime;
			}
			catch
			{
				result = DBNull.Value;
			}
			return result;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000E494 File Offset: 0x0000D494
		private object b(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
			}
			return DBNull.Value;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000E4DE File Offset: 0x0000D4DE
		private new JNSW a()
		{
			if (this.a == null)
			{
				this.a = new JNSW(this.a().Table.DataSourceManager);
			}
			return this.a;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000E50C File Offset: 0x0000D50C
		private OutlookDateRange a(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				return this.a().a(dateTime);
			}
			return OutlookDateRange.NullDate;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000E544 File Offset: 0x0000D544
		internal string a(object A_1)
		{
			if (this.a() != null)
			{
				IList list = A_1 as IList;
				if (list != null && list.Count == this.a().Length)
				{
					string text = global::a.a("");
					for (int i = 0; i < this.a().Length; i++)
					{
						IJanusField janusField = this.a()[i];
						if (i > 0)
						{
							text = text + global::a.a("ᒉ") + this.a + global::a.a("ᒉ");
						}
						text += this.a(janusField, list[i], janusField.GroupInterval, janusField.GroupFormatMode, janusField.GroupFormatString);
					}
					return text;
				}
			}
			return this.a(this.a(), A_1, this.BaseGroupInterval, this.BaseGroupFormatMode, this.BaseGroupFormatString);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000E610 File Offset: 0x0000D610
		private string a(IJanusField A_1, object A_2, GroupInterval A_3, FormatMode A_4, string A_5)
		{
			if (A_2 is OutlookDateRange)
			{
				return this.a().b((OutlookDateRange)A_2);
			}
			if (A_3 == GroupInterval.Quarter)
			{
				int num = 0;
				int num2 = 0;
				try
				{
					num = (((DateTime)A_2).Month - 1) / 3 + 1;
				}
				catch
				{
				}
				try
				{
					num2 = ((DateTime)A_2).Year;
				}
				catch
				{
				}
				if (num2 != 0 && num != 0)
				{
					if (A_4 == FormatMode.UseStringFormat)
					{
						return string.Format(A_5, num, num2);
					}
					return string.Format(global::a.a("ᓤᒙᓦᒉᓤᒚᓦ"), num, num2);
				}
			}
			else if (A_3 == GroupInterval.Alphabetical && A_2 != DBNull.Value)
			{
				string text = ((JanusFieldBase)A_1).a(A_2, A_4, A_5, A_1.GroupEmptyString);
				if (text.Length > 0)
				{
					return text.Substring(0, 1).ToUpper();
				}
			}
			return ((JanusFieldBase)A_1).a(A_2, A_4, A_5, A_1.GroupEmptyString);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000E718 File Offset: 0x0000D718
		private object c(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				return new DateTime(DateTime.MinValue.Year, DateTime.MinValue.Month, DateTime.MinValue.Day, dateTime.Hour, 0, 0);
			}
			return DBNull.Value;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000E780 File Offset: 0x0000D780
		private object d(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				return new DateTime(DateTime.MinValue.Year, DateTime.MinValue.Month, DateTime.MinValue.Day, dateTime.Hour, dateTime.Minute, 0);
			}
			return DBNull.Value;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000E7EC File Offset: 0x0000D7EC
		private object e(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				return new DateTime(DateTime.MinValue.Year, DateTime.MinValue.Month, DateTime.MinValue.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
			}
			return DBNull.Value;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000E860 File Offset: 0x0000D860
		private object f(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				return new DateTime(((DateTime)obj).Year, 1, 1);
			}
			return DBNull.Value;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000E8A0 File Offset: 0x0000D8A0
		private object g(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				return new DateTime(dateTime.Year, dateTime.Month, 1);
			}
			return DBNull.Value;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000E8E4 File Offset: 0x0000D8E4
		private object h(JanusFieldBase A_1, JanusRow A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				int num = (dateTime.Month - 1) / 3;
				return new DateTime(dateTime.Year, num * 3 + 1, 1);
			}
			return DBNull.Value;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000E932 File Offset: 0x0000D932
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000E93C File Offset: 0x0000D93C
		protected JanusCustomGroupBase BaseCustomGroup
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null && base.CollectionOwner != null)
				{
					throw new ArgumentException(this.GetErrorMessage(12));
				}
				if (this.a != value)
				{
					if (!this.OnSettingsChanging())
					{
						return;
					}
					if (value != null)
					{
						this.a = null;
					}
					this.a = value;
					this.OnSettingsChanged();
				}
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000E98B File Offset: 0x0000D98B
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000E993 File Offset: 0x0000D993
		IJanusField IJanusGroup.Field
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000E9A1 File Offset: 0x0000D9A1
		IJanusField[] IJanusGroup.Fields
		{
			get
			{
				return this.BaseFields;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000E9A9 File Offset: 0x0000D9A9
		IJanusTable IJanusGroup.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000E9B1 File Offset: 0x0000D9B1
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000E9B9 File Offset: 0x0000D9B9
		SortOrder IJanusGroup.SortOrder
		{
			get
			{
				return this.BaseSortOrder;
			}
			set
			{
				this.BaseSortOrder = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000E9C2 File Offset: 0x0000D9C2
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0000E9CA File Offset: 0x0000D9CA
		GroupInterval IJanusGroup.GroupInterval
		{
			get
			{
				return this.BaseGroupInterval;
			}
			set
			{
				this.BaseGroupInterval = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000E9D3 File Offset: 0x0000D9D3
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000E9DB File Offset: 0x0000D9DB
		FormatMode IJanusGroup.GroupFormatMode
		{
			get
			{
				return this.BaseGroupFormatMode;
			}
			set
			{
				this.BaseGroupFormatMode = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000E9E4 File Offset: 0x0000D9E4
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000E9EC File Offset: 0x0000D9EC
		string IJanusGroup.GroupFormatString
		{
			get
			{
				return this.BaseGroupFormatString;
			}
			set
			{
				this.BaseGroupFormatString = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000E9F5 File Offset: 0x0000D9F5
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000E9FD File Offset: 0x0000D9FD
		IJanusCustomGroup IJanusGroup.CustomGroup
		{
			get
			{
				return this.BaseCustomGroup;
			}
			set
			{
				this.BaseCustomGroup = (JanusCustomGroupBase)value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000EA0B File Offset: 0x0000DA0B
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000EA13 File Offset: 0x0000DA13
		string IJanusGroup.MultipleFieldSeparator
		{
			get
			{
				return this.BaseMultipleFieldSeparator;
			}
			set
			{
				this.BaseMultipleFieldSeparator = value;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000EA1C File Offset: 0x0000DA1C
		internal new IComparer a()
		{
			IComparer comparer = null;
			if (this.a() != null)
			{
				comparer = this.a().GroupComparer;
				if (comparer == null && this.a().DataTypeCode == TypeCode.Object)
				{
					if (this.a == null)
					{
						this.a = new JNSC(((IJanusTable)this.BaseTable).DataSourceManager);
					}
					comparer = this.a;
				}
			}
			else if (this.a() != null)
			{
				if (this.a == null)
				{
					this.a = new JNSD(((IJanusTable)this.BaseTable).DataSourceManager, this);
				}
				comparer = this.a;
			}
			return comparer;
		}

		// Token: 0x040000D4 RID: 212
		protected const int ErrorCodeFieldNotInTable = 11;

		// Token: 0x040000D5 RID: 213
		protected const int ErrorCodeFieldNull = 12;

		// Token: 0x040000D6 RID: 214
		protected const int ErrorCodeGroupCustom = 20;

		// Token: 0x040000D7 RID: 215
		private new string a;

		// Token: 0x040000D8 RID: 216
		private new IJanusField a;

		// Token: 0x040000D9 RID: 217
		private new SortOrder a;

		// Token: 0x040000DA RID: 218
		private new GroupInterval a;

		// Token: 0x040000DB RID: 219
		private new FormatMode a;

		// Token: 0x040000DC RID: 220
		private string b;

		// Token: 0x040000DD RID: 221
		private new JanusCustomGroupBase a;

		// Token: 0x040000DE RID: 222
		private new JNSW a;

		// Token: 0x040000DF RID: 223
		private new JNSD a;

		// Token: 0x040000E0 RID: 224
		private new JNSC a;
	}
}
