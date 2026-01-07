using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public class DmucNhomcanlamsangChitietCollection : ActiveList<DmucNhomcanlamsangChitiet, DmucNhomcanlamsangChitietCollection>
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x0001D61C File Offset: 0x0001B81C
		public DmucNhomcanlamsangChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucNhomcanlamsangChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucNhomcanlamsangChitiet, null);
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
						base.Remove(dmucNhomcanlamsangChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
