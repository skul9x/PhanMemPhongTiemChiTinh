using System;
using System.Collections;

namespace Janus.Windows.Common
{
	// Token: 0x02000014 RID: 20
	public class JanusColorSchemeCollection : CollectionBase
	{
		// Token: 0x06000157 RID: 343 RVA: 0x000075C2 File Offset: 0x000065C2
		internal void a(JanusColorScheme A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000075D8 File Offset: 0x000065D8
		internal JanusColorSchemeCollection(VisualStyleManager owner)
		{
			this.a = owner;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000075E7 File Offset: 0x000065E7
		public void Add(JanusColorScheme colorScheme)
		{
			base.List.Add(colorScheme);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000075F8 File Offset: 0x000065F8
		protected override void OnInsert(int index, object value)
		{
			if (!(value is JanusColorScheme))
			{
				throw new ArgumentException();
			}
			JanusColorScheme janusColorScheme = (JanusColorScheme)value;
			if (janusColorScheme.d() != null)
			{
				throw new InvalidOperationException(global::a.a("ᒳᓊᓗᓞᓜᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓠᓘᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓊᓝᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᓝᓒᓖᓎᒗ"));
			}
			if (janusColorScheme.d() == this)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓋᓓᓎᓌᓝᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
			if (janusColorScheme.Name == null || janusColorScheme.Name.Length == 0)
			{
				janusColorScheme.Name = this.a();
			}
			if (this.Contains(janusColorScheme.Name))
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓗᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒷᓊᓖᓎᒉᒦᒉᒐ") + janusColorScheme.Name + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000076A0 File Offset: 0x000066A0
		internal string a()
		{
			int num = 0;
			while (this.Contains(global::a.a("ᒼᓌᓑᓎᓖᓎ") + num))
			{
				num++;
			}
			return global::a.a("ᒼᓌᓑᓎᓖᓎ") + num;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000076E7 File Offset: 0x000066E7
		protected override void OnInsertComplete(int index, object value)
		{
			((JanusColorScheme)value).e(this);
			this.a((JanusColorScheme)value);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007701 File Offset: 0x00006701
		public bool Contains(string colorSchemeName)
		{
			return this.IndexOf(colorSchemeName) != -1;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00007710 File Offset: 0x00006710
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				JanusColorScheme janusColorScheme = (JanusColorScheme)obj;
				janusColorScheme.e(null);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00007764 File Offset: 0x00006764
		protected override void OnClearComplete()
		{
			this.a(null);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000776D File Offset: 0x0000676D
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007774 File Offset: 0x00006774
		protected override void OnRemove(int index, object value)
		{
			((JanusColorScheme)value).e(null);
			this.a(null);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000778C File Offset: 0x0000678C
		public int IndexOf(string colorSchemeName)
		{
			for (int i = 0; i < base.Count; i++)
			{
				JanusColorScheme janusColorScheme = this[i];
				if (string.Compare(janusColorScheme.Name, colorSchemeName, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x17000050 RID: 80
		public JanusColorScheme this[int index]
		{
			get
			{
				return (JanusColorScheme)base.List[index];
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000077D7 File Offset: 0x000067D7
		public void Remove(JanusColorScheme colorScheme)
		{
			base.List.Remove(colorScheme);
		}

		// Token: 0x17000051 RID: 81
		public JanusColorScheme this[string colorSchemeName]
		{
			get
			{
				if (colorSchemeName == null)
				{
					colorSchemeName = this.a.DefaultColorScheme;
					if ((colorSchemeName == null || colorSchemeName.Length == 0) && base.Count > 0)
					{
						return this[0];
					}
				}
				foreach (object obj in this)
				{
					JanusColorScheme janusColorScheme = (JanusColorScheme)obj;
					if (string.Compare(janusColorScheme.Name, colorSchemeName, true) == 0)
					{
						return janusColorScheme;
					}
				}
				return null;
			}
		}

		// Token: 0x04000091 RID: 145
		private VisualStyleManager a;
	}
}
