using System;
using System.Collections;
using System.Text;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000DC RID: 220
	[CLSCompliant(true)]
	[XmlRoot]
	public class NameValuePairs : ArrayList, ICacheKeyBuilder
	{
		// Token: 0x06000293 RID: 659 RVA: 0x000087A2 File Offset: 0x000077A2
		public NameValuePairs()
		{
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000087AD File Offset: 0x000077AD
		public NameValuePairs(ICollection coll) : base(coll)
		{
		}

		// Token: 0x17000076 RID: 118
		public override object this[int i]
		{
			get
			{
				return base[i];
			}
			set
			{
				base[i] = value;
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x000087E4 File Offset: 0x000077E4
		public int Add(string sName, string sValue)
		{
			NameValuePair value = new NameValuePair(sName, sValue);
			return base.Add(value);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00008808 File Offset: 0x00007808
		public void AddFrom(NameValuePairs pairs)
		{
			int count = pairs.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(pairs[i]);
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00008840 File Offset: 0x00007840
		public void AddUniqueFrom(NameValuePairs pairs)
		{
			Hashtable hashtable = new Hashtable();
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				NameValuePair nameValuePair = (NameValuePair)this[i];
				hashtable.Add(nameValuePair.Name, nameValuePair.Value);
			}
			count = pairs.Count;
			for (int i = 0; i < count; i++)
			{
				NameValuePair nameValuePair = (NameValuePair)pairs[i];
				if (!hashtable.ContainsKey(nameValuePair.Name))
				{
					this.Add(nameValuePair.Name, nameValuePair.Value);
				}
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000088E4 File Offset: 0x000078E4
		public NameValuePair Lookup(string sKey)
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				NameValuePair nameValuePair = (NameValuePair)this[i];
				if (nameValuePair.Name.Equals(sKey))
				{
					return nameValuePair;
				}
			}
			return null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000893C File Offset: 0x0000793C
		public virtual string BuildCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				NameValuePair nameValuePair = (NameValuePair)this[i];
				if (i > 0)
				{
					stringBuilder.Append(NameValuePairs.sm_chAnd);
				}
				stringBuilder.Append(nameValuePair.Name);
				stringBuilder.Append(NameValuePairs.sm_chEquals);
				stringBuilder.Append(nameValuePair.Value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000089CC File Offset: 0x000079CC
		public override object Clone()
		{
			return new NameValuePairs(this);
		}

		// Token: 0x04000BC5 RID: 3013
		protected static char sm_chEquals = '=';

		// Token: 0x04000BC6 RID: 3014
		protected static char sm_chAnd = '&';
	}
}
