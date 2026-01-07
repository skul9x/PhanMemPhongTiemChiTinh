using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BA RID: 186
	[Serializable]
	public class KcbChidinhclCollection : ActiveList<KcbChidinhcl, KcbChidinhclCollection>
	{
		// Token: 0x06001771 RID: 6001 RVA: 0x00057AFC File Offset: 0x00055CFC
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
