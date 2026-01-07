using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000126 RID: 294
	[Serializable]
	public class KnDangkyXnCollection : ActiveList<KnDangkyXn, KnDangkyXnCollection>
	{
		// Token: 0x06002859 RID: 10329 RVA: 0x0009B0AC File Offset: 0x000992AC
		public KnDangkyXnCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KnDangkyXn knDangkyXn = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = knDangkyXn.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(knDangkyXn, null);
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
						base.Remove(knDangkyXn);
						break;
					}
				}
			}
			return this;
		}
	}
}
