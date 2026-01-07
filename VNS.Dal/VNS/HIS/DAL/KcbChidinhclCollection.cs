using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008E RID: 142
	[Serializable]
	public class KcbChidinhclCollection : ActiveList<KcbChidinhcl, KcbChidinhclCollection>
	{
		// Token: 0x06001030 RID: 4144 RVA: 0x0003AD60 File Offset: 0x00038F60
		public KcbChidinhclCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbChidinhcl kcbChidinhcl = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbChidinhcl.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbChidinhcl, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(kcbChidinhcl);
						break;
					}
				}
			}
			return this;
		}
	}
}
