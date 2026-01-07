using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class DmucGoikhamChitietCollection : ActiveList<DmucGoikhamChitiet, DmucGoikhamChitietCollection>
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x00014D14 File Offset: 0x00012F14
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
