using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009E RID: 158
	[Serializable]
	public class KcbDanhsachBenhnhanCollection : ActiveList<KcbDanhsachBenhnhan, KcbDanhsachBenhnhanCollection>
	{
		// Token: 0x06001375 RID: 4981 RVA: 0x00048F04 File Offset: 0x00047104
		public KcbDanhsachBenhnhanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbDanhsachBenhnhan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbDanhsachBenhnhan, null);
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
						base.Remove(kcbDanhsachBenhnhan);
						break;
					}
				}
			}
			return this;
		}
	}
}
