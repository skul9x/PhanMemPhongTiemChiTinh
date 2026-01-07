using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class DmucGoikhamChitietCollection : ActiveList<DmucGoikhamChitiet, DmucGoikhamChitietCollection>
	{
		// Token: 0x06000766 RID: 1894 RVA: 0x00019B80 File Offset: 0x00017D80
		public DmucGoikhamChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucGoikhamChitiet dmucGoikhamChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucGoikhamChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucGoikhamChitiet, null);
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
						base.Remove(dmucGoikhamChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
