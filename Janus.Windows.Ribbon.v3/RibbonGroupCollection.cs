using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200003E RID: 62
	public class RibbonGroupCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x060007BE RID: 1982 RVA: 0x000369B2 File Offset: 0x00034BB2
		internal RibbonGroupCollection(RibbonTab ribbonTab)
		{
			this.a = ribbonTab;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x000369C1 File Offset: 0x00034BC1
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x000369C4 File Offset: 0x00034BC4
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x000369C7 File Offset: 0x00034BC7
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒻᓒᓋᓋᓘᓗᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000369D4 File Offset: 0x00034BD4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒻᓒᓋᓋᓘᓗᒰᓛᓘᓞᓙ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				RibbonGroup ribbonGroup = this.a(text);
				if (ribbonGroup == null)
				{
					ribbonGroup = new RibbonGroup();
				}
				if (ribbonGroup.Container == null)
				{
					if (this.a.Ribbon != null)
					{
						this.a.Ribbon.a(this.a, global::a.a("ᒴᓎᓢ"));
					}
					this.a(ribbonGroup, text);
					ribbonGroup.a(this.a);
				}
				propertyValue.DeserializeObject(ribbonGroup);
				arrayList.Add(ribbonGroup);
				ribbonGroup.a(num);
				num++;
				propertyValue = reader[global::a.a("ᒻᓒᓋᓋᓘᓗᒰᓛᓘᓞᓙ") + num];
			}
			for (int i = 0; i < base.Count; i++)
			{
				RibbonGroup ribbonGroup2 = (RibbonGroup)base.List[i];
				if (!arrayList.Contains(ribbonGroup2))
				{
					ribbonGroup2.Dispose();
					i--;
				}
			}
			this.a();
			foreach (object obj in arrayList)
			{
				RibbonGroup a_ = (RibbonGroup)obj;
				this.a(a_);
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00036B74 File Offset: 0x00034D74
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				RibbonGroup value = (RibbonGroup)obj;
				info.AddValue(global::a.a("ᒻᓒᓋᓋᓘᓗᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00036BE4 File Offset: 0x00034DE4
		private void a(Component A_1, string A_2)
		{
			if (this.a != null)
			{
				Ribbon ribbon = this.a.Ribbon;
				if (ribbon != null && ribbon.p() && ribbon.Container != null)
				{
					if (A_2 != null && A_2.Length > 0 && ribbon.Site != null)
					{
						INameCreationService nameCreationService = (INameCreationService)ribbon.Site.GetService(typeof(INameCreationService));
						if (nameCreationService == null || nameCreationService.IsValidName(A_2))
						{
							ribbon.Container.Add(A_1, A_2);
							return;
						}
						ribbon.Container.Add(A_1);
						return;
					}
					else
					{
						ribbon.Container.Add(A_1);
					}
				}
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00036C7D File Offset: 0x00034E7D
		public void Add(RibbonGroup group)
		{
			base.List.Add(group);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00036C8C File Offset: 0x00034E8C
		public void AddRange(RibbonGroup[] groups)
		{
			foreach (RibbonGroup group in groups)
			{
				this.Add(group);
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00036CB4 File Offset: 0x00034EB4
		public void Insert(int index, RibbonGroup group)
		{
			base.List.Insert(index, group);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00036CC3 File Offset: 0x00034EC3
		public void Remove(RibbonGroup group)
		{
			base.List.Remove(group);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00036CD1 File Offset: 0x00034ED1
		internal void a(CommandBase A_1)
		{
			if (base.List.Contains(A_1))
			{
				base.InnerList.Remove(A_1);
				A_1.a(null);
				A_1.a = null;
				this.b();
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00036D01 File Offset: 0x00034F01
		internal void a(RibbonGroup A_1)
		{
			base.InnerList.Add(A_1);
			this.b();
			if (!A_1.g())
			{
				A_1.a(this.a);
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00036D2C File Offset: 0x00034F2C
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonGroup group = (RibbonGroup)base.List[i];
				this.Remove(group);
				i--;
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00036D6C File Offset: 0x00034F6C
		internal void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonGroup a_ = (RibbonGroup)base.List[i];
				this.a(a_);
				i--;
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00036DAC File Offset: 0x00034FAC
		internal RibbonGroup a(string A_1)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				if (string.Compare(A_1, ribbonGroup.Name, true, invariantCulture) == 0)
				{
					return ribbonGroup;
				}
			}
			return null;
		}

		// Token: 0x17000171 RID: 369
		public RibbonGroup this[int index]
		{
			get
			{
				return (RibbonGroup)base.List[index];
			}
		}

		// Token: 0x17000172 RID: 370
		public RibbonGroup this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					RibbonGroup ribbonGroup = (RibbonGroup)obj;
					if (ribbonGroup.Key != null && string.Compare(key, ribbonGroup.Key, true, invariantCulture) == 0)
					{
						return ribbonGroup;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00036ED4 File Offset: 0x000350D4
		public bool Contains(RibbonGroup group)
		{
			return base.List.Contains(group);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00036EE4 File Offset: 0x000350E4
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Key != null && string.Compare(key, commandBase.Key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00036F60 File Offset: 0x00035160
		public int IndexOf(RibbonGroup group)
		{
			return base.List.IndexOf(group);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00036F70 File Offset: 0x00035170
		protected override void OnInsertComplete(int index, object value)
		{
			this.b();
			RibbonGroup ribbonGroup = (RibbonGroup)value;
			if (!ribbonGroup.g())
			{
				ribbonGroup.a(this.a);
			}
			((JNSQ)this.a).CommandAdded(ribbonGroup);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00036FAC File Offset: 0x000351AC
		protected override void OnRemoveComplete(int index, object value)
		{
			this.b();
			RibbonGroup ribbonGroup = (RibbonGroup)value;
			if (!ribbonGroup.g())
			{
				ribbonGroup.a(null);
			}
			((JNSQ)this.a).CommandRemoved(ribbonGroup);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00036FE4 File Offset: 0x000351E4
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((RibbonGroup)base.List[i]).a(i);
			}
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0003701C File Offset: 0x0003521C
		internal RibbonGroupCollection a(RibbonTab A_1)
		{
			RibbonGroupCollection ribbonGroupCollection = new RibbonGroupCollection(A_1);
			foreach (object obj in base.List)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				RibbonGroup group = (RibbonGroup)ribbonGroup.Clone();
				ribbonGroupCollection.Add(group);
			}
			return ribbonGroupCollection;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0003708C File Offset: 0x0003528C
		internal RibbonGroup b(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				if (ribbonGroup.Key != null && string.Compare(ribbonGroup.Key, A_1, true, invariantCulture) == 0)
				{
					return ribbonGroup;
				}
			}
			return null;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00037108 File Offset: 0x00035308
		private void c()
		{
			foreach (object obj in this)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				ribbonGroup.b(this.IndexOf(ribbonGroup));
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00037164 File Offset: 0x00035364
		internal void a(RibbonGroupCollection A_1)
		{
			this.c();
			A_1.c();
			foreach (object obj in A_1)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj;
				CommandMergeType mergeType = ribbonGroup.MergeType;
				RibbonGroup ribbonGroup2 = this.b(ribbonGroup.Key);
				if (this.a != null)
				{
					ribbonGroup.a(this.a.Ribbon, true);
				}
				else
				{
					ribbonGroup.b(true);
				}
				ribbonGroup.a = this.a.Ribbon;
				switch (mergeType)
				{
				case CommandMergeType.Add:
					base.List.Add(ribbonGroup);
					continue;
				case CommandMergeType.MergeItems:
					if (ribbonGroup2 != null)
					{
						ribbonGroup2.Commands.a(ribbonGroup.Commands);
						ribbonGroup2.a = ribbonGroup;
						continue;
					}
					base.List.Add(ribbonGroup);
					continue;
				case CommandMergeType.Hide:
					if (ribbonGroup2 != null && !this.Contains(ribbonGroup))
					{
						ribbonGroup2.a(true);
						ribbonGroup.a = ribbonGroup2;
						continue;
					}
					continue;
				}
				if (ribbonGroup2 != null)
				{
					if (!this.Contains(ribbonGroup))
					{
						ribbonGroup.a = ribbonGroup2;
						this.a(ribbonGroup2, ribbonGroup);
					}
				}
				else
				{
					base.List.Add(ribbonGroup);
				}
			}
			JNSBU comparer = new JNSBU(this);
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000372D4 File Offset: 0x000354D4
		internal void d()
		{
			for (int i = 0; i < base.Count; i++)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)base.List[i];
				if (!ribbonGroup.g())
				{
					ribbonGroup.a(false);
					ribbonGroup.Commands.d();
				}
				else if (ribbonGroup.a != null)
				{
					if (ribbonGroup.MergeType == CommandMergeType.Hide)
					{
						ribbonGroup.a.a(false);
					}
					else
					{
						this.a(ribbonGroup, ribbonGroup.a as RibbonGroup);
					}
					ribbonGroup.a = null;
					if (this.a != null)
					{
						ribbonGroup.a(this.a.Ribbon, false);
					}
					else
					{
						ribbonGroup.b(false);
					}
					ribbonGroup.a = null;
				}
				else
				{
					this.Remove(ribbonGroup);
					i--;
					if (this.a != null)
					{
						ribbonGroup.a(this.a.Ribbon, false);
					}
					else
					{
						ribbonGroup.b(false);
					}
					ribbonGroup.a = null;
				}
			}
			JNSBX comparer = new JNSBX(this);
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000373DC File Offset: 0x000355DC
		internal void a(RibbonGroup A_1, RibbonGroup A_2)
		{
			int num = base.List.IndexOf(A_1);
			base.List[num] = A_2;
			A_2.a(num);
		}

		// Token: 0x040004C0 RID: 1216
		private RibbonTab a;
	}
}
