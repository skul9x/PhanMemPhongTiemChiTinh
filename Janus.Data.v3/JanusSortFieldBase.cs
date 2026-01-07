using System;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x02000055 RID: 85
	public class JanusSortFieldBase : JanusCollectionElement, IJanusSortField
	{
		// Token: 0x060006A4 RID: 1700 RVA: 0x00013B02 File Offset: 0x00012B02
		public JanusSortFieldBase() : this(null)
		{
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00013B0B File Offset: 0x00012B0B
		public JanusSortFieldBase(JanusFieldBase field) : this(field, SortOrder.Ascending)
		{
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00013B15 File Offset: 0x00012B15
		public JanusSortFieldBase(JanusFieldBase field, SortOrder sortOrder)
		{
			this.a = sortOrder;
			this.a = field;
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00013B2B File Offset: 0x00012B2B
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x00013B38 File Offset: 0x00012B38
		protected JanusFieldBase BaseField
		{
			get
			{
				return (JanusFieldBase)this.a;
			}
			set
			{
				if (value == null && base.CollectionOwner != null)
				{
					throw new ArgumentException(this.GetErrorMessage(12));
				}
				if (this.a != value)
				{
					if (!this.IsValidField(value))
					{
						throw new InvalidOperationException(this.GetErrorMessage(11));
					}
					if (!this.OnSettingsChanging())
					{
						return;
					}
					this.a = value;
					this.OnSettingsChanged();
				}
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00013B94 File Offset: 0x00012B94
		protected virtual bool IsValidField(JanusFieldBase field)
		{
			return this.BaseTable == null || ((IJanusField)field).Table == this.BaseTable;
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00013BAF File Offset: 0x00012BAF
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00013BB7 File Offset: 0x00012BB7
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

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00013BF5 File Offset: 0x00012BF5
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.CollectionOwner;
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00013C04 File Offset: 0x00012C04
		protected override string GetErrorMessage(int errorCode)
		{
			switch (errorCode)
			{
			case 11:
				return global::a.a("ᒽᓑᓎᒉᒯᓒᓎᓕᓍᒉᓢᓘᓞᒉᓊᓛᓎᒉᓝᓛᓢᓒᓗᓐᒉᓝᓘᒉᓜᓘᓛᓝᒉᓒᓜᒉᓗᓘᓝᒉᓙᓊᓛᓝᒉᓘᓏᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒗ");
			case 12:
				return global::a.a("ᒯᓒᓎᓕᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒉᒑᒷᓘᓝᓑᓒᓗᓐᒒᒉᓒᓗᒉᓊᒉᒼᓘᓛᓝᒯᓒᓎᓕᓍᒉᓝᓑᓊᓝᒉᓒᓜᒉᓙᓊᓛᓝᒉᓘᓏᒉᓊᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			default:
				return base.GetErrorMessage(errorCode);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00013C44 File Offset: 0x00012C44
		internal int a(object A_1, object A_2)
		{
			int num = this.BaseField.b(A_1, A_2);
			if (this.a == SortOrder.Descending)
			{
				return -num;
			}
			return num;
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00013C6C File Offset: 0x00012C6C
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00013C74 File Offset: 0x00012C74
		IJanusField IJanusSortField.Field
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

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00013C82 File Offset: 0x00012C82
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00013C8A File Offset: 0x00012C8A
		SortOrder IJanusSortField.SortOrder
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

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00013C93 File Offset: 0x00012C93
		IJanusTable IJanusSortField.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x0400018E RID: 398
		protected const int ErrorCodeFieldNotInTable = 11;

		// Token: 0x0400018F RID: 399
		protected const int ErrorCodeFieldNull = 12;

		// Token: 0x04000190 RID: 400
		protected const int ErrorCodeSortFieldCustom = 20;

		// Token: 0x04000191 RID: 401
		private new IJanusField a;

		// Token: 0x04000192 RID: 402
		private new SortOrder a;
	}
}
