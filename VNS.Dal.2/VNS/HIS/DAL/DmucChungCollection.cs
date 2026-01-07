using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class DmucChungCollection : ActiveList<DmucChung, DmucChungCollection>
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00009E38 File Offset: 0x00008038
		public DmucChungCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucChung dmucChung = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucChung.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucChung, null);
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
						base.Remove(dmucChung);
						break;
					}
				}
			}
			return this;
		}
	}
}
