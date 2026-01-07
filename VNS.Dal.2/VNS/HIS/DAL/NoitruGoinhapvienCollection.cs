using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000182 RID: 386
	[Serializable]
	public class NoitruGoinhapvienCollection : ActiveList<NoitruGoinhapvien, NoitruGoinhapvienCollection>
	{
		// Token: 0x06003401 RID: 13313 RVA: 0x000C5C30 File Offset: 0x000C3E30
		public NoitruGoinhapvienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruGoinhapvien noitruGoinhapvien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruGoinhapvien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruGoinhapvien, null);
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
						base.Remove(noitruGoinhapvien);
						break;
					}
				}
			}
			return this;
		}
	}
}
