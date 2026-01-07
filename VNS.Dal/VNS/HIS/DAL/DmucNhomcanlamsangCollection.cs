using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class DmucNhomcanlamsangCollection : ActiveList<DmucNhomcanlamsang, DmucNhomcanlamsangCollection>
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x0001C700 File Offset: 0x0001A900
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
