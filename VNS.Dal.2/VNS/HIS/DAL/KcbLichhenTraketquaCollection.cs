using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E2 RID: 226
	[Serializable]
	public class KcbLichhenTraketquaCollection : ActiveList<KcbLichhenTraketqua, KcbLichhenTraketquaCollection>
	{
		// Token: 0x06001ECE RID: 7886 RVA: 0x000767E0 File Offset: 0x000749E0
		public KcbLichhenTraketquaCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbLichhenTraketqua kcbLichhenTraketqua = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbLichhenTraketqua.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbLichhenTraketqua, null);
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
						base.Remove(kcbLichhenTraketqua);
						break;
					}
				}
			}
			return this;
		}
	}
}
