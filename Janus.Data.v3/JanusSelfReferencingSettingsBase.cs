using System;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x02000069 RID: 105
	public class JanusSelfReferencingSettingsBase : IJanusSelfReferencingSettings
	{
		// Token: 0x060007C0 RID: 1984 RVA: 0x000165D0 File Offset: 0x000155D0
		internal static JanusSelfReferencingSettingsBase a(JanusTableBase A_0)
		{
			return new JanusSelfReferencingSettingsBase(A_0);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000165E5 File Offset: 0x000155E5
		protected JanusSelfReferencingSettingsBase(JanusTableBase table)
		{
			this.a = table;
			this.a();
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000165FA File Offset: 0x000155FA
		private void a()
		{
			this.a = HierarchicalGroupMode.ParentRows;
			this.c = string.Empty;
			this.a = ParentRootMode.NullValue;
			this.a = null;
			this.a = string.Empty;
			this.b = string.Empty;
			this.a = SelfReferencingAggregationMode.AllRows;
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00016639 File Offset: 0x00015639
		protected JanusTableBase BaseTable
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00016641 File Offset: 0x00015641
		internal void a(JanusTableBase A_1)
		{
			this.a = A_1;
			this.a(global::a.a(""));
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001665A File Offset: 0x0001565A
		private void a(string A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00016670 File Offset: 0x00015670
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00016678 File Offset: 0x00015678
		protected ParentRootMode BaseParentRootMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ParentRootMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒶᓘᓍᓎ"));
				}
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x000166B7 File Offset: 0x000156B7
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x000166BF File Offset: 0x000156BF
		protected SelfReferencingAggregationMode BaseAggregationMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(SelfReferencingAggregationMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓒᓘᓗᒶᓘᓍᓎ"));
				}
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x000166FE File Offset: 0x000156FE
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x00016706 File Offset: 0x00015706
		protected bool BaseTreatOrphanRowsAsRoot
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
					this.a(global::a.a("ᒽᓛᓎᓊᓝᒸᓛᓙᓑᓊᓗᒻᓘᓠᓜᒪᓜᒻᓘᓘᓝ"));
				}
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x00016728 File Offset: 0x00015728
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00016730 File Offset: 0x00015730
		protected HierarchicalGroupMode BaseHierarchicalGroupMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HierarchicalGroupMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == HierarchicalGroupMode.ParentRows && this.a != null && this.a.k())
				{
					foreach (object obj in ((IJanusTable)this.a).Groups)
					{
						IJanusGroup janusGroup = (IJanusGroup)obj;
						if (janusGroup.Field.MultipleValues)
						{
							throw new InvalidOperationException(global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎᒗᒹᓊᓛᓎᓗᓝᒻᓘᓠᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓒᓜᒉᓐᓛᓘᓞᓙᓎᓍᒉᓋᓢᒉᓊᒉᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒉᓏᓒᓎᓕᓍᒗ"));
						}
					}
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null && this.a.j())
					{
						this.a(global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎ"));
					}
				}
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00016810 File Offset: 0x00015810
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x00016818 File Offset: 0x00015818
		protected string BaseChildListMember
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.c != value)
				{
					this.c = value;
					this.a(global::a.a("ᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛ"));
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00016848 File Offset: 0x00015848
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x00016850 File Offset: 0x00015850
		protected string BaseParentMember
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.a(global::a.a("ᒹᓊᓛᓎᓗᓝᒶᓎᓖᓋᓎᓛ"));
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00016880 File Offset: 0x00015880
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x00016888 File Offset: 0x00015888
		protected string BaseChildMember
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒬᓑᓒᓕᓍᒶᓎᓖᓋᓎᓛ"));
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x000168B8 File Offset: 0x000158B8
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x000168C0 File Offset: 0x000158C0
		protected object BaseParentRootValue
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
					this.a(global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎ"));
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x000168E2 File Offset: 0x000158E2
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x000168EA File Offset: 0x000158EA
		HierarchicalGroupMode IJanusSelfReferencingSettings.HierarchicalGroupMode
		{
			get
			{
				return this.BaseHierarchicalGroupMode;
			}
			set
			{
				this.BaseHierarchicalGroupMode = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x000168F3 File Offset: 0x000158F3
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x000168FB File Offset: 0x000158FB
		string IJanusSelfReferencingSettings.ChildListMember
		{
			get
			{
				return this.BaseChildListMember;
			}
			set
			{
				this.BaseChildListMember = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00016904 File Offset: 0x00015904
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x0001690C File Offset: 0x0001590C
		string IJanusSelfReferencingSettings.ChildMember
		{
			get
			{
				return this.BaseChildMember;
			}
			set
			{
				this.BaseChildMember = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00016915 File Offset: 0x00015915
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0001691D File Offset: 0x0001591D
		string IJanusSelfReferencingSettings.ParentMember
		{
			get
			{
				return this.BaseParentMember;
			}
			set
			{
				this.BaseParentMember = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00016926 File Offset: 0x00015926
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0001692E File Offset: 0x0001592E
		ParentRootMode IJanusSelfReferencingSettings.ParentRootMode
		{
			get
			{
				return this.BaseParentRootMode;
			}
			set
			{
				this.BaseParentRootMode = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00016937 File Offset: 0x00015937
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0001693F File Offset: 0x0001593F
		SelfReferencingAggregationMode IJanusSelfReferencingSettings.AggregationMode
		{
			get
			{
				return this.BaseAggregationMode;
			}
			set
			{
				this.BaseAggregationMode = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00016948 File Offset: 0x00015948
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00016950 File Offset: 0x00015950
		object IJanusSelfReferencingSettings.ParentRootValue
		{
			get
			{
				return this.BaseParentRootValue;
			}
			set
			{
				this.BaseParentRootValue = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00016959 File Offset: 0x00015959
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00016961 File Offset: 0x00015961
		bool IJanusSelfReferencingSettings.TreatOrphanRowsAsRoot
		{
			get
			{
				return this.BaseTreatOrphanRowsAsRoot;
			}
			set
			{
				this.BaseTreatOrphanRowsAsRoot = value;
			}
		}

		// Token: 0x040001D1 RID: 465
		private ParentRootMode a;

		// Token: 0x040001D2 RID: 466
		private JanusTableBase a;

		// Token: 0x040001D3 RID: 467
		private string a;

		// Token: 0x040001D4 RID: 468
		private string b;

		// Token: 0x040001D5 RID: 469
		private string c;

		// Token: 0x040001D6 RID: 470
		private object a;

		// Token: 0x040001D7 RID: 471
		private HierarchicalGroupMode a;

		// Token: 0x040001D8 RID: 472
		private SelfReferencingAggregationMode a;

		// Token: 0x040001D9 RID: 473
		private bool a;
	}
}
