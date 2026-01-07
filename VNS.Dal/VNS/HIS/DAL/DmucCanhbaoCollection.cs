using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class DmucCanhbaoCollection : ActiveList<DmucCanhbao, DmucCanhbaoCollection>
	{
		// Token: 0x0600019E RID: 414 RVA: 0x000066C4 File Offset: 0x000048C4
		public DmucCanhbaoCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucCanhbao dmucCanhbao = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucCanhbao.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucCanhbao, null);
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
						base.Remove(dmucCanhbao);
						break;
					}
				}
			}
			return this;
		}
	}
}
