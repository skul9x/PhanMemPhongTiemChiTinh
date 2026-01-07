using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Janus.Data
{
	// Token: 0x0200001F RID: 31
	public class JanusTableBase : JanusCollectionElement, IJanusTable, ICollectionOwner, IConditionOwner
	{
		// Token: 0x060002C2 RID: 706 RVA: 0x0000A920 File Offset: 0x00009920
		public JanusTableBase()
		{
			this.SetDefaultFieldValues();
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000A930 File Offset: 0x00009930
		internal JanusTableBase(JanusFieldBase owner)
		{
			this.SetDefaultFieldValues();
			this.Initialize(global::a.a(""));
			this.a = owner;
			this.c = this.a.DataMember;
			if (this.a.MultipleValuesDataMember != null && this.a.MultipleValuesDataMember.Length > 0)
			{
				JanusFieldBase field = new JanusFieldBase(this.a.MultipleValuesDataMember);
				((IJanusFieldCollection)this.BaseFields).Add(field);
				return;
			}
			JanusFieldBase janusFieldBase = new JanusFieldBase();
			janusFieldBase.a = true;
			((IJanusFieldCollection)this.BaseFields).Add(janusFieldBase);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000A9CA File Offset: 0x000099CA
		internal new JanusFieldBase a()
		{
			return (JanusFieldBase)this.a;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000A9D7 File Offset: 0x000099D7
		internal new bool a()
		{
			return this.a != null;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000A9E5 File Offset: 0x000099E5
		protected PropertyDescriptor[] BaseGetProperties(bool includeFields, bool includeChildLists)
		{
			if (this.a() != null)
			{
				return this.a().a(this, includeFields, includeChildLists);
			}
			return null;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000A9FF File Offset: 0x000099FF
		protected virtual JanusConditionBase CreateCondition()
		{
			return new JanusConditionBase();
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000AA08 File Offset: 0x00009A08
		protected void BaseRetrieveFields()
		{
			DataSourceManager dataSourceManager = this.a();
			if (dataSourceManager != null)
			{
				this.BaseFields.Clear();
				JNSV a_ = null;
				if (dataSourceManager.RootList != null)
				{
					a_ = new JNSV(dataSourceManager.RootList, dataSourceManager);
				}
				dataSourceManager.a(a_, this, this.BaseGetProperties(true, false));
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000AA54 File Offset: 0x00009A54
		protected void BaseRetrieveChildTables()
		{
			DataSourceManager dataSourceManager = this.a();
			if (dataSourceManager != null)
			{
				this.BaseChildTables.Clear();
				dataSourceManager.a(this);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000AA80 File Offset: 0x00009A80
		protected virtual void SetDefaultFieldValues()
		{
			this.a = this.CreateFieldCollection();
			if (this.a == null)
			{
				throw new Exception(global::a.a("ᒬᓛᓎᓊᓝᓎᒯᓒᓎᓕᓍᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓌᓊᓗᒉᓗᓘᓝᒉᓛᓎᓝᓞᓛᓗᒉᓗᓞᓕᓕᒗ"));
			}
			this.a = this.CreateCustomGroupCollection();
			this.a = this.CreateStoredFiltersCollection();
			this.a = this.CreateSortFieldCollection();
			this.a = this.CreateGroupsCollection();
			this.a = this.CreateChildTableCollection();
			this.a = this.CreateGroupTotalCollection();
			this.b = global::a.a("");
			this.a = InheritableBoolean.Default;
			this.b = InheritableBoolean.Default;
			this.a = true;
			this.a = GroupTotals.Default;
			this.a = NewRowPosition.Default;
			this.a = this.CreateSelfReferencingSettings();
			this.c = InheritableBoolean.Default;
			this.d = InheritableBoolean.Default;
			this.a = GroupMode.Default;
			this.a = HierarchicalMode.UseChildTables;
			this.a = global::a.a("");
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000AB64 File Offset: 0x00009B64
		protected void Initialize(string dataMember)
		{
			this.a = dataMember;
			this.c = dataMember;
			this.OnInitialize();
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000AB7A File Offset: 0x00009B7A
		protected virtual void OnInitialize()
		{
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000AB7C File Offset: 0x00009B7C
		internal bool b()
		{
			if (this.d == InheritableBoolean.Default)
			{
				if (this.a() != null)
				{
					return this.a().TableTotalRows;
				}
			}
			else if (this.d == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000ABA6 File Offset: 0x00009BA6
		internal bool c()
		{
			if (this.c == InheritableBoolean.Default)
			{
				if (this.a() != null)
				{
					return this.a().AllowAddNew;
				}
			}
			else if (this.c == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000ABD0 File Offset: 0x00009BD0
		internal bool d()
		{
			if (this.b == InheritableBoolean.Default)
			{
				if (this.a() != null)
				{
					return this.a().DynamicFiltering;
				}
			}
			else if (this.b == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000ABFA File Offset: 0x00009BFA
		internal bool e()
		{
			if (this.a == InheritableBoolean.Default)
			{
				return this.a() == null || this.a().AllowChildTableGroups;
			}
			return this.a == InheritableBoolean.True;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000AC26 File Offset: 0x00009C26
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000AC2E File Offset: 0x00009C2E
		protected InheritableBoolean BaseAllowAddNew
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					if (this.a() != null)
					{
						this.a().d();
					}
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000AC53 File Offset: 0x00009C53
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000AC60 File Offset: 0x00009C60
		protected JanusFieldBase BaseOwnerField
		{
			get
			{
				return (JanusFieldBase)this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000AC69 File Offset: 0x00009C69
		protected virtual JanusStoredFilterCollectionBase CreateStoredFiltersCollection()
		{
			return JanusStoredFilterCollectionBase.a(this);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000AC71 File Offset: 0x00009C71
		protected virtual JanusSortFieldCollectionBase CreateSortFieldCollection()
		{
			return JanusSortFieldCollectionBase.a(this);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000AC79 File Offset: 0x00009C79
		protected virtual JanusCustomGroupCollectionBase CreateCustomGroupCollection()
		{
			return JanusCustomGroupCollectionBase.a(this);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000AC81 File Offset: 0x00009C81
		protected virtual JanusChildTableCollectionBase CreateChildTableCollection()
		{
			return JanusChildTableCollectionBase.a(this);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000AC89 File Offset: 0x00009C89
		protected virtual JanusGroupTotalCollectionBase CreateGroupTotalCollection()
		{
			return JanusGroupTotalCollectionBase.a(this);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000AC91 File Offset: 0x00009C91
		protected virtual JanusSelfReferencingSettingsBase CreateSelfReferencingSettings()
		{
			return JanusSelfReferencingSettingsBase.a(this);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000AC99 File Offset: 0x00009C99
		protected virtual JanusGroupCollectionBase CreateGroupsCollection()
		{
			return JanusGroupCollectionBase.a(this);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000ACA1 File Offset: 0x00009CA1
		protected virtual JanusFieldCollectionBase CreateFieldCollection()
		{
			return JanusFieldCollectionBase.a(this);
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000ACA9 File Offset: 0x00009CA9
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000ACB1 File Offset: 0x00009CB1
		protected InheritableBoolean BaseDynamicFiltering
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000ACBA File Offset: 0x00009CBA
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000ACC2 File Offset: 0x00009CC2
		protected GroupMode BaseGroupMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000ACE8 File Offset: 0x00009CE8
		internal new GroupMode a()
		{
			if (this.a != GroupMode.Default)
			{
				return this.a;
			}
			if (this.a() != null)
			{
				return this.a().GroupMode;
			}
			return GroupMode.Expanded;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000AD10 File Offset: 0x00009D10
		protected void BaseResetCollections()
		{
			if (this.a != null)
			{
				((JanusFieldCollectionBase)this.a).b();
			}
			this.a = this.CreateFieldCollection();
			if (this.a != null)
			{
				((JanusSortFieldCollectionBase)this.a).b();
			}
			this.a = this.CreateSortFieldCollection();
			if (this.a != null)
			{
				((JanusGroupCollectionBase)this.a).b();
			}
			this.a = this.CreateGroupsCollection();
			if (this.a != null)
			{
				((JanusChildTableCollectionBase)this.a).b();
			}
			this.a = this.CreateChildTableCollection();
			if (this.a != null)
			{
				((JanusStoredFilterCollectionBase)this.a).b();
			}
			if (this.a != null)
			{
				((JanusGroupTotalCollectionBase)this.a).b();
			}
			this.a = this.CreateGroupTotalCollection();
			this.a = this.CreateStoredFiltersCollection();
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000ADF5 File Offset: 0x00009DF5
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000ADFD File Offset: 0x00009DFD
		protected string BaseKey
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

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000AE06 File Offset: 0x00009E06
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000AE0E File Offset: 0x00009E0E
		protected string BaseTableCaption
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000AE17 File Offset: 0x00009E17
		internal IList a(object A_1)
		{
			return this.GetChildList(A_1);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000AE20 File Offset: 0x00009E20
		protected virtual IList GetChildList(object parentRow)
		{
			if (parentRow is JanusRowCache && this.a != null)
			{
				int index = ((JanusFieldBase)this.a).Index;
				JanusRowCache janusRowCache = parentRow as JanusRowCache;
				if (janusRowCache.FieldValues != null && index < janusRowCache.FieldValues.Length)
				{
					return janusRowCache.a(index) as IList;
				}
			}
			if (parentRow == null)
			{
				return null;
			}
			object obj = JNSA.a(parentRow, null, this.c);
			if (!(obj is IListSource))
			{
				return obj as IList;
			}
			IListSource listSource = obj as IListSource;
			if (!listSource.ContainsListCollection)
			{
				return ((IListSource)obj).GetList();
			}
			return obj as IList;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000AEB8 File Offset: 0x00009EB8
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000AEC0 File Offset: 0x00009EC0
		protected NewRowPosition BaseNewRowPosition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(NewRowPosition), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a() != null)
					{
						this.a().d();
					}
				}
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000AF0D File Offset: 0x00009F0D
		internal new NewRowPosition a()
		{
			if (this.a != NewRowPosition.Default)
			{
				return this.a;
			}
			if (this.a() != null)
			{
				return this.a().NewRowPosition;
			}
			return NewRowPosition.TopRow;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000AF33 File Offset: 0x00009F33
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000AF3C File Offset: 0x00009F3C
		protected IFilterCondition BaseFilterCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null)
				{
					if (value.FilterCondition != null)
					{
						((JanusConditionBase)value.FilterCondition).a(this);
					}
					IJanusStoredFilter janusStoredFilter = value as IJanusStoredFilter;
					if (janusStoredFilter != null && janusStoredFilter.Table != this)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓜᓝᓘᓛᓎᓍᒉᓏᓒᓕᓝᓎᓛᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒗ"));
					}
				}
				if (this.a != value)
				{
					if (this.a != null)
					{
						if (this.a is JanusConditionBase)
						{
							((JanusConditionBase)this.a).a(null);
						}
						else if (this.a is JanusStoredFilterBase)
						{
							((JanusStoredFilterBase)this.a).a(false);
						}
					}
					this.a = value;
					if (this.a != null)
					{
						if (this.a is JanusConditionBase)
						{
							((JanusConditionBase)this.a).a(this);
						}
						else if (this.a is JanusStoredFilterBase)
						{
							((JanusStoredFilterBase)this.a).a(true);
						}
					}
					this.b(EventArgs.Empty);
					if (this.a != null)
					{
						this.a.c(this);
					}
				}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000B048 File Offset: 0x0000A048
		internal bool f()
		{
			if (this.a != null && this.a)
			{
				return true;
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JanusTableBase janusTableBase = (JanusTableBase)obj;
					if (janusTableBase.f())
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000B0C4 File Offset: 0x0000A0C4
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000B0CC File Offset: 0x0000A0CC
		protected string BaseDataMember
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

		// Token: 0x060002F1 RID: 753 RVA: 0x0000B0D8 File Offset: 0x0000A0D8
		internal JanusFieldBase a(string A_1)
		{
			if (!string.IsNullOrEmpty(A_1))
			{
				foreach (object obj in this.a)
				{
					IJanusField janusField = (IJanusField)obj;
					if (janusField.BoundMode == ColumnBoundMode.Bound && string.Compare(A_1, janusField.DataMember, true, CultureInfo.InvariantCulture) == 0)
					{
						return janusField as JanusFieldBase;
					}
				}
			}
			return null;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000B15C File Offset: 0x0000A15C
		internal JanusFieldBase a(string A_1, bool A_2)
		{
			if (!string.IsNullOrEmpty(A_1))
			{
				foreach (object obj in this.a)
				{
					IJanusField janusField = (IJanusField)obj;
					if ((janusField.BoundMode == ColumnBoundMode.Bound || A_2) && string.Compare(A_1, janusField.DataMember, true, CultureInfo.InvariantCulture) == 0)
					{
						return janusField as JanusFieldBase;
					}
				}
			}
			return null;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000B1E4 File Offset: 0x0000A1E4
		protected JanusFieldCollectionBase BaseFields
		{
			get
			{
				return (JanusFieldCollectionBase)this.a;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000B1F1 File Offset: 0x0000A1F1
		protected JanusCustomGroupCollectionBase BaseCustomGroups
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000B1F9 File Offset: 0x0000A1F9
		protected JanusChildTableCollectionBase BaseChildTables
		{
			get
			{
				return (JanusChildTableCollectionBase)this.a;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000B206 File Offset: 0x0000A206
		protected JanusSortFieldCollectionBase BaseSortFields
		{
			get
			{
				return (JanusSortFieldCollectionBase)this.a;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000B213 File Offset: 0x0000A213
		protected JanusStoredFilterCollectionBase BaseStoredFilters
		{
			get
			{
				return (JanusStoredFilterCollectionBase)this.a;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000B220 File Offset: 0x0000A220
		protected JanusGroupCollectionBase BaseGroups
		{
			get
			{
				return (JanusGroupCollectionBase)this.a;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000B22D File Offset: 0x0000A22D
		protected JanusGroupTotalCollectionBase BaseGroupTotals
		{
			get
			{
				return (JanusGroupTotalCollectionBase)this.a;
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000B23C File Offset: 0x0000A23C
		internal void a(JanusFieldBase A_1)
		{
			IJanusGroupCollection janusGroupCollection = this.a;
			for (int i = janusGroupCollection.Count - 1; i >= 0; i--)
			{
				IJanusGroup janusGroup = janusGroupCollection[i];
				if (A_1 == null || janusGroup.Field == A_1)
				{
					janusGroupCollection.RemoveAt(i);
				}
			}
			for (int j = this.a.Count - 1; j >= 0; j--)
			{
				IJanusSortField janusSortField = this.a[j];
				if (A_1 == null || janusSortField.Field == A_1)
				{
					this.a.RemoveAt(j);
				}
			}
			this.OnFieldRemoved(A_1);
			this.a(EventArgs.Empty);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000B2CF File Offset: 0x0000A2CF
		internal void b(JanusFieldBase A_1)
		{
			this.OnFieldAdded(A_1);
			this.a(EventArgs.Empty);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000B2E3 File Offset: 0x0000A2E3
		protected virtual void OnFieldRemoved(JanusFieldBase field)
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000B2E5 File Offset: 0x0000A2E5
		protected virtual void OnFieldAdded(JanusFieldBase field)
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000B2E7 File Offset: 0x0000A2E7
		protected virtual CollectionChangingAction OnSortSettingsChanging(CollectionChangeType change, JanusSortFieldBase sortField)
		{
			return CollectionChangingAction.Continue;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000B2EA File Offset: 0x0000A2EA
		protected void BaseSuspendSort()
		{
			this.b = true;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000B2F3 File Offset: 0x0000A2F3
		protected void BaseResumeSort()
		{
			this.b = false;
			this.BaseRefreshSort();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000B302 File Offset: 0x0000A302
		protected virtual void OnSortSettingsChanged(CollectionChangeType change, JanusSortFieldBase sortField)
		{
			if (this.b)
			{
				return;
			}
			this.BaseRefreshSort();
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000B313 File Offset: 0x0000A313
		protected void BaseRefreshSort()
		{
			if (this.a() != null)
			{
				this.a().b(this);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000B329 File Offset: 0x0000A329
		protected virtual CollectionChangingAction OnGroupSettingsChanging(CollectionChangeType change, JanusGroupBase group)
		{
			return CollectionChangingAction.Continue;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000B32C File Offset: 0x0000A32C
		protected virtual void OnGroupSettingsChanged(CollectionChangeType change, JanusGroupBase group)
		{
			if (this.a() != null)
			{
				this.a().a(this);
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000B344 File Offset: 0x0000A344
		protected virtual void OnChildTablesChanged(CollectionChangeType change, JanusTableBase table)
		{
			if (change != CollectionChangeType.Insert)
			{
				return;
			}
			table.a(this.a());
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000B364 File Offset: 0x0000A364
		void ICollectionOwner.OnCollectionChanged(object collection, CollectionChangeType change, object item)
		{
			if (this.c)
			{
				return;
			}
			if (collection == this.a)
			{
				this.OnSortSettingsChanged(change, (JanusSortFieldBase)item);
				return;
			}
			if (collection == this.a)
			{
				this.OnGroupSettingsChanged(change, (JanusGroupBase)item);
				return;
			}
			if (collection == this.a)
			{
				this.OnChildTablesChanged(change, (JanusTableBase)item);
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000B3BE File Offset: 0x0000A3BE
		CollectionChangingAction ICollectionOwner.OnCollectionChanging(JanusCollectionBase collection, CollectionChangeType change, object item)
		{
			if (collection == this.a)
			{
				return this.OnSortSettingsChanging(change, (JanusSortFieldBase)item);
			}
			if (collection == this.a)
			{
				return this.OnGroupSettingsChanging(change, (JanusGroupBase)item);
			}
			return CollectionChangingAction.Continue;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000B3EF File Offset: 0x0000A3EF
		protected JanusTableBase BaseParentTable
		{
			get
			{
				if (this.a != null)
				{
					return (JanusTableBase)this.a.Table;
				}
				return (JanusTableBase)base.CollectionOwner;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000B415 File Offset: 0x0000A415
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000B420 File Offset: 0x0000A420
		protected InheritableBoolean BaseTotalRow
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new NotImplementedException();
				}
				if (this.d != value)
				{
					this.d = value;
					if (this.a() != null)
					{
						this.a().d();
					}
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000B46D File Offset: 0x0000A46D
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000B475 File Offset: 0x0000A475
		protected InheritableBoolean BaseAllowChildTableGroups
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000B49B File Offset: 0x0000A49B
		internal bool a(JanusFieldBase A_1)
		{
			return this.CanGroupByField(A_1);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000B4A4 File Offset: 0x0000A4A4
		protected bool CanGroupByField(JanusFieldBase field)
		{
			if (((IJanusField)field).Table == this)
			{
				if (((IJanusField)field).MultipleValues)
				{
					if (this.k() && ((IJanusSelfReferencingSettings)this.a).HierarchicalGroupMode == HierarchicalGroupMode.ParentRows)
					{
						return false;
					}
					foreach (object obj in this.BaseGroups)
					{
						IJanusGroup janusGroup = (IJanusGroup)obj;
						if (janusGroup.Field != null && janusGroup.Field.MultipleValues)
						{
							return false;
						}
					}
				}
				return true;
			}
			if (!this.e())
			{
				return false;
			}
			if (!this.a((JanusTableBase)((IJanusField)field).Table))
			{
				return false;
			}
			for (JanusTableBase janusTableBase = (JanusTableBase)((IJanusField)field).Table; janusTableBase != this.BaseParentTable; janusTableBase = janusTableBase.BaseParentTable)
			{
				if (janusTableBase.k())
				{
					return false;
				}
			}
			foreach (object obj2 in this.a)
			{
				IJanusGroup janusGroup2 = (IJanusGroup)obj2;
				IJanusField field2 = janusGroup2.Field;
				JanusTableBase janusTableBase2 = (JanusTableBase)field2.Table;
				JanusTableBase janusTableBase3 = (JanusTableBase)((IJanusField)field).Table;
				if (janusTableBase2 != janusTableBase3 && !janusTableBase2.a(janusTableBase3) && !janusTableBase3.a(janusTableBase2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000B620 File Offset: 0x0000A620
		internal bool a(IJanusGroup A_1)
		{
			if (A_1.Fields != null && A_1.Fields.Length > 1)
			{
				for (int i = 0; i < A_1.Fields.Length; i++)
				{
					if (!this.CanGroupByField((JanusFieldBase)A_1.Fields[i]))
					{
						return false;
					}
				}
				return true;
			}
			if (A_1.Field == null)
			{
				return A_1.CustomGroup != null;
			}
			return this.CanGroupByField((JanusFieldBase)A_1.Field);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000B691 File Offset: 0x0000A691
		internal bool a(JanusTableBase A_1)
		{
			for (A_1 = A_1.BaseParentTable; A_1 != null; A_1 = A_1.BaseParentTable)
			{
				if (A_1 == this)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000B6AF File Offset: 0x0000A6AF
		private new DataSourceManager a()
		{
			if (this.a != null)
			{
				return this.a.Table.DataSourceManager;
			}
			return this.a;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000B6D0 File Offset: 0x0000A6D0
		private void a(DataSourceManager A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				foreach (object obj in this.a)
				{
					IJanusTable janusTable = (IJanusTable)obj;
					janusTable.DataSourceManager = A_1;
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000B73C File Offset: 0x0000A73C
		protected PropertyDescriptor PropertyDescriptor
		{
			get
			{
				if (this.a == null && this.BaseParentTable != null && this.c != null && this.c.Length > 0)
				{
					this.a = this.BaseParentTable.a(this.c);
				}
				return this.a;
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000B78C File Offset: 0x0000A78C
		internal PropertyDescriptor a(string A_1)
		{
			if (this.a() != null)
			{
				return this.a().a(A_1, this.a());
			}
			return null;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000B7AC File Offset: 0x0000A7AC
		internal new PropertyDescriptor[] a()
		{
			if (this.a != null && this.a.RootTable == this)
			{
				return null;
			}
			if (this.BaseParentTable == null || this.c == null)
			{
				return null;
			}
			PropertyDescriptor[] array = this.BaseParentTable.a();
			if (array != null)
			{
				PropertyDescriptor[] array2 = new PropertyDescriptor[array.Length + 1];
				array.CopyTo(array2, 0);
				array2[array2.Length - 1] = this.PropertyDescriptor;
				return array2;
			}
			if (this.PropertyDescriptor != null)
			{
				return new PropertyDescriptor[]
				{
					this.PropertyDescriptor
				};
			}
			return null;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000B82F File Offset: 0x0000A82F
		IJanusTable IConditionOwner.Table
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000B832 File Offset: 0x0000A832
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000B83A File Offset: 0x0000A83A
		protected bool BaseFilterParentRows
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null && this.a() != null)
					{
						this.a().c(this);
					}
				}
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000B868 File Offset: 0x0000A868
		private bool g()
		{
			if (this.a != null)
			{
				return true;
			}
			foreach (object obj in this.a)
			{
				JanusTableBase janusTableBase = (JanusTableBase)obj;
				if (janusTableBase.g() && janusTableBase.a)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000B8DC File Offset: 0x0000A8DC
		// (set) Token: 0x0600031B RID: 795 RVA: 0x0000B8E4 File Offset: 0x0000A8E4
		protected JanusSelfReferencingSettingsBase BaseSelfReferencingSettings
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					if (this.a != value)
					{
						this.a.a(null);
					}
					this.a = value;
					this.a.a(this);
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000B917 File Offset: 0x0000A917
		protected bool BaseIsSelfReferencingTable
		{
			get
			{
				return this.a != HierarchicalMode.UseChildTables;
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000B925 File Offset: 0x0000A925
		private bool h()
		{
			return this.a != null;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000B934 File Offset: 0x0000A934
		private bool i()
		{
			if (this.a != HierarchicalMode.UseChildTables)
			{
				return true;
			}
			if (this.a.Count > 0)
			{
				return true;
			}
			foreach (object obj in this.a)
			{
				IJanusField janusField = (IJanusField)obj;
				if (janusField.MultipleValues)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000B9B0 File Offset: 0x0000A9B0
		internal bool j()
		{
			if (this.a.Count > 0)
			{
				return true;
			}
			for (IJanusTable janusTable = this.BaseParentTable; janusTable != null; janusTable = janusTable.ParentTable)
			{
				foreach (object obj in janusTable.Groups)
				{
					IJanusGroup janusGroup = (IJanusGroup)obj;
					IJanusField field = janusGroup.Field;
					if (field != null && field.Table == this)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000BA48 File Offset: 0x0000AA48
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0000BA50 File Offset: 0x0000AA50
		protected GroupTotals BaseGroupTotalRows
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupTotals), value))
				{
					throw new NotImplementedException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a() != null)
					{
						this.a().d();
					}
				}
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000BA9D File Offset: 0x0000AA9D
		internal new GroupTotals a()
		{
			if (this.a != GroupTotals.Default)
			{
				return this.a;
			}
			if (this.a() != null)
			{
				return this.a().GroupTotalRows;
			}
			return GroupTotals.Never;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000BAC4 File Offset: 0x0000AAC4
		internal new void a()
		{
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			if (this.a() != null)
			{
				propertyDescriptorCollection = this.a().a(this.a());
			}
			if (propertyDescriptorCollection != null)
			{
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						IJanusField janusField = (IJanusField)obj;
						JanusFieldBase janusFieldBase = janusField as JanusFieldBase;
						if (janusField.BoundMode == ColumnBoundMode.Bound && janusField.DataMember.Length > 0)
						{
							janusFieldBase.b(propertyDescriptorCollection.Find(janusField.DataMember, true));
						}
						else
						{
							janusFieldBase.b(null);
						}
					}
					goto IL_D7;
				}
			}
			foreach (object obj2 in this.a)
			{
				JanusFieldBase janusFieldBase2 = (JanusFieldBase)obj2;
				janusFieldBase2.b(null);
			}
			IL_D7:
			if (this.a != null)
			{
				foreach (object obj3 in this.a)
				{
					JanusTableBase janusTableBase = (JanusTableBase)obj3;
					janusTableBase.a();
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000BC1C File Offset: 0x0000AC1C
		internal bool k()
		{
			return this.BaseIsSelfReferencingTable;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000BC24 File Offset: 0x0000AC24
		internal bool l()
		{
			return this.BaseActAsSelfReferencingTable;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000BC2C File Offset: 0x0000AC2C
		protected bool BaseActAsSelfReferencingTable
		{
			get
			{
				return !this.k() || this.a.Count <= 0 || ((IJanusSelfReferencingSettings)this.a).HierarchicalGroupMode != HierarchicalGroupMode.AllRows;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000BC58 File Offset: 0x0000AC58
		internal void a(string A_1)
		{
			if (A_1 == global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎ"))
			{
				if (this.a.Count > 0 && this.a() != null)
				{
					this.a().a(this);
					return;
				}
			}
			else if (this.a() != null)
			{
				this.a().Refresh(true);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000BCAE File Offset: 0x0000ACAE
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000BCB8 File Offset: 0x0000ACB8
		protected HierarchicalMode BaseHierarchicalMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HierarchicalMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a() != null)
					{
						this.a().Refresh(true);
					}
				}
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000BD06 File Offset: 0x0000AD06
		void IJanusTable.Initialize()
		{
			this.Initialize(global::a.a(""));
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000BD18 File Offset: 0x0000AD18
		void IJanusTable.Initialize(string dataMember)
		{
			this.Initialize(dataMember);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000BD21 File Offset: 0x0000AD21
		IJanusChildTableCollection IJanusTable.ChildTables
		{
			get
			{
				return this.BaseChildTables;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000BD29 File Offset: 0x0000AD29
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000BD31 File Offset: 0x0000AD31
		GroupMode IJanusTable.GroupMode
		{
			get
			{
				return this.BaseGroupMode;
			}
			set
			{
				this.BaseGroupMode = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000BD3A File Offset: 0x0000AD3A
		IJanusSortFieldCollection IJanusTable.SortFields
		{
			get
			{
				return this.BaseSortFields;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000BD42 File Offset: 0x0000AD42
		IJanusGroupCollection IJanusTable.Groups
		{
			get
			{
				return this.BaseGroups;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000BD4A File Offset: 0x0000AD4A
		IJanusFieldCollection IJanusTable.Fields
		{
			get
			{
				return this.BaseFields;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000BD52 File Offset: 0x0000AD52
		IJanusStoredFilterCollection IJanusTable.StoredFilters
		{
			get
			{
				return this.BaseStoredFilters;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000BD5A File Offset: 0x0000AD5A
		IJanusGroupTotalCollection IJanusTable.GroupTotals
		{
			get
			{
				return this.BaseGroupTotals;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000BD62 File Offset: 0x0000AD62
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000BD6A File Offset: 0x0000AD6A
		bool IJanusTable.FilterParentRows
		{
			get
			{
				return this.BaseFilterParentRows;
			}
			set
			{
				this.BaseFilterParentRows = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0000BD73 File Offset: 0x0000AD73
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0000BD7B File Offset: 0x0000AD7B
		string IJanusTable.Key
		{
			get
			{
				return this.BaseKey;
			}
			set
			{
				this.BaseKey = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000BD84 File Offset: 0x0000AD84
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000BD8C File Offset: 0x0000AD8C
		string IJanusTable.DataMember
		{
			get
			{
				return this.BaseDataMember;
			}
			set
			{
				this.BaseDataMember = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000BD95 File Offset: 0x0000AD95
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000BD9D File Offset: 0x0000AD9D
		string IJanusTable.TableCaption
		{
			get
			{
				return this.BaseTableCaption;
			}
			set
			{
				this.BaseTableCaption = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000BDA6 File Offset: 0x0000ADA6
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000BDAE File Offset: 0x0000ADAE
		InheritableBoolean IJanusTable.TotalRow
		{
			get
			{
				return this.BaseTotalRow;
			}
			set
			{
				this.BaseTotalRow = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000BDB7 File Offset: 0x0000ADB7
		IJanusTable IJanusTable.ParentTable
		{
			get
			{
				return this.BaseParentTable;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000BDBF File Offset: 0x0000ADBF
		IJanusSelfReferencingSettings IJanusTable.SelfReferencingSettings
		{
			get
			{
				return this.BaseSelfReferencingSettings;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000BDC7 File Offset: 0x0000ADC7
		bool IJanusTable.IsAuxiliaryTable
		{
			get
			{
				return this.h();
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000BDCF File Offset: 0x0000ADCF
		bool IJanusTable.IsFiltered
		{
			get
			{
				return this.g();
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000BDD7 File Offset: 0x0000ADD7
		bool IJanusTable.HasChildTables
		{
			get
			{
				return this.i();
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000BDDF File Offset: 0x0000ADDF
		// (set) Token: 0x06000344 RID: 836 RVA: 0x0000BDE7 File Offset: 0x0000ADE7
		HierarchicalMode IJanusTable.HierarchicalMode
		{
			get
			{
				return this.BaseHierarchicalMode;
			}
			set
			{
				this.BaseHierarchicalMode = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000BDF0 File Offset: 0x0000ADF0
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0000BDF8 File Offset: 0x0000ADF8
		DataSourceManager IJanusTable.DataSourceManager
		{
			get
			{
				return this.a();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000BE01 File Offset: 0x0000AE01
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0000BE09 File Offset: 0x0000AE09
		InheritableBoolean IJanusTable.DynamicFiltering
		{
			get
			{
				return this.BaseDynamicFiltering;
			}
			set
			{
				this.BaseDynamicFiltering = value;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000BE12 File Offset: 0x0000AE12
		IJanusCondition IJanusTable.CreateCondition()
		{
			return this.CreateCondition();
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000BE1A File Offset: 0x0000AE1A
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000BE22 File Offset: 0x0000AE22
		InheritableBoolean IJanusTable.AllowChildTableGroups
		{
			get
			{
				return this.BaseAllowChildTableGroups;
			}
			set
			{
				this.BaseAllowChildTableGroups = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000BE2B File Offset: 0x0000AE2B
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000BE33 File Offset: 0x0000AE33
		IFilterCondition IJanusTable.FilterCondition
		{
			get
			{
				return this.BaseFilterCondition;
			}
			set
			{
				this.BaseFilterCondition = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000BE3C File Offset: 0x0000AE3C
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000BE44 File Offset: 0x0000AE44
		GroupTotals IJanusTable.GroupTotalRows
		{
			get
			{
				return this.BaseGroupTotalRows;
			}
			set
			{
				this.BaseGroupTotalRows = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000BE4D File Offset: 0x0000AE4D
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000BE55 File Offset: 0x0000AE55
		NewRowPosition IJanusTable.NewRowPosition
		{
			get
			{
				return this.BaseNewRowPosition;
			}
			set
			{
				this.BaseNewRowPosition = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0000BE5E File Offset: 0x0000AE5E
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0000BE66 File Offset: 0x0000AE66
		InheritableBoolean IJanusTable.AllowAddNew
		{
			get
			{
				return this.BaseAllowAddNew;
			}
			set
			{
				this.BaseAllowAddNew = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000BE6F File Offset: 0x0000AE6F
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0000BE77 File Offset: 0x0000AE77
		string[] IJanusTable.DataKeyMembers
		{
			get
			{
				return this.BaseDataKeyMembers;
			}
			set
			{
				this.BaseDataKeyMembers = value;
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000BE80 File Offset: 0x0000AE80
		internal int a(JanusDataRow A_1, JanusDataRow A_2)
		{
			return this.CompareDataRows(A_1, A_2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000BE8C File Offset: 0x0000AE8C
		protected virtual int CompareDataRows(JanusDataRow drx, JanusDataRow dry)
		{
			if (drx == null)
			{
				if (dry == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (dry == null)
				{
					return 1;
				}
				return drx.DataHolder.DataRowIndex.CompareTo(dry.DataHolder.DataRowIndex);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000BEC6 File Offset: 0x0000AEC6
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000BECE File Offset: 0x0000AECE
		protected string[] BaseDataKeyMembers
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

		// Token: 0x0600035A RID: 858 RVA: 0x0000BED8 File Offset: 0x0000AED8
		internal JanusFieldBase b(string A_1)
		{
			if (A_1 == null || A_1.Length == 0)
			{
				return null;
			}
			foreach (object obj in this.a)
			{
				IJanusField janusField = (IJanusField)obj;
				if (string.Compare(janusField.DataMember, A_1, true, CultureInfo.InvariantCulture) == 0)
				{
					return (JanusFieldBase)janusField;
				}
			}
			return null;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000BF58 File Offset: 0x0000AF58
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000BF71 File Offset: 0x0000AF71
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600035D RID: 861 RVA: 0x0000BF8A File Offset: 0x0000AF8A
		// (remove) Token: 0x0600035E RID: 862 RVA: 0x0000BFA3 File Offset: 0x0000AFA3
		event EventHandler IJanusTable.ColumnsChanged
		{
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000BFBC File Offset: 0x0000AFBC
		private void a(EventArgs A_1)
		{
			if (this.a != null)
			{
				this.a(this, A_1);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000BFD3 File Offset: 0x0000AFD3
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000BFEC File Offset: 0x0000AFEC
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000362 RID: 866 RVA: 0x0000C005 File Offset: 0x0000B005
		// (remove) Token: 0x06000363 RID: 867 RVA: 0x0000C01E File Offset: 0x0000B01E
		event EventHandler IJanusTable.FilterConditionChanged
		{
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000C037 File Offset: 0x0000B037
		private void b(EventArgs A_1)
		{
			if (this.b != null)
			{
				this.b(this, A_1);
			}
		}

		// Token: 0x0400007E RID: 126
		private new string a;

		// Token: 0x0400007F RID: 127
		private string b;

		// Token: 0x04000080 RID: 128
		private new GroupMode a;

		// Token: 0x04000081 RID: 129
		private new IJanusFieldCollection a;

		// Token: 0x04000082 RID: 130
		private new IJanusSortFieldCollection a;

		// Token: 0x04000083 RID: 131
		private new IJanusGroupCollection a;

		// Token: 0x04000084 RID: 132
		private new IJanusChildTableCollection a;

		// Token: 0x04000085 RID: 133
		private new IJanusGroupTotalCollection a;

		// Token: 0x04000086 RID: 134
		private string c;

		// Token: 0x04000087 RID: 135
		private new InheritableBoolean a;

		// Token: 0x04000088 RID: 136
		private new IFilterCondition a;

		// Token: 0x04000089 RID: 137
		private InheritableBoolean b;

		// Token: 0x0400008A RID: 138
		private new bool a;

		// Token: 0x0400008B RID: 139
		private new JanusSelfReferencingSettingsBase a;

		// Token: 0x0400008C RID: 140
		private new IJanusField a;

		// Token: 0x0400008D RID: 141
		private new GroupTotals a;

		// Token: 0x0400008E RID: 142
		private new NewRowPosition a;

		// Token: 0x0400008F RID: 143
		private InheritableBoolean c;

		// Token: 0x04000090 RID: 144
		private new IJanusStoredFilterCollection a;

		// Token: 0x04000091 RID: 145
		private InheritableBoolean d;

		// Token: 0x04000092 RID: 146
		private new HierarchicalMode a;

		// Token: 0x04000093 RID: 147
		private new JanusCustomGroupCollectionBase a;

		// Token: 0x04000094 RID: 148
		private bool b;

		// Token: 0x04000095 RID: 149
		internal bool c;

		// Token: 0x04000096 RID: 150
		private new DataSourceManager a;

		// Token: 0x04000097 RID: 151
		private new PropertyDescriptor a;

		// Token: 0x04000098 RID: 152
		private new string[] a;

		// Token: 0x04000099 RID: 153
		private new EventHandler a;

		// Token: 0x0400009A RID: 154
		private EventHandler b;
	}
}
