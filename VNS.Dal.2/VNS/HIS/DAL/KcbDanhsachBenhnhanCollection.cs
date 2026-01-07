using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CA RID: 202
	[Serializable]
	public class KcbDanhsachBenhnhanCollection : ActiveList<KcbDanhsachBenhnhan, KcbDanhsachBenhnhanCollection>
	{
		// Token: 0x06001AB3 RID: 6835 RVA: 0x00065B9C File Offset: 0x00063D9C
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
