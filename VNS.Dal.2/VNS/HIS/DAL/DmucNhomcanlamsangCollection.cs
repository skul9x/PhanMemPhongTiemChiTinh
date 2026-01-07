using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006E RID: 110
	[Serializable]
	public class DmucNhomcanlamsangCollection : ActiveList<DmucNhomcanlamsang, DmucNhomcanlamsangCollection>
	{
		// Token: 0x06000ACC RID: 2764 RVA: 0x0002428C File Offset: 0x0002248C
		public DmucNhomcanlamsangCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucNhomcanlamsang dmucNhomcanlamsang = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucNhomcanlamsang.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucNhomcanlamsang, null);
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
						base.Remove(dmucNhomcanlamsang);
						break;
					}
				}
			}
			return this;
		}
	}
}
