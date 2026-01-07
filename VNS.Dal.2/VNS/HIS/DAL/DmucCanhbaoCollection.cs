using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class DmucCanhbaoCollection : ActiveList<DmucCanhbao, DmucCanhbaoCollection>
	{
		// Token: 0x06000231 RID: 561 RVA: 0x00008168 File Offset: 0x00006368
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
