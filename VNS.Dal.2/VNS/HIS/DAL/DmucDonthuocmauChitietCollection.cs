using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class DmucDonthuocmauChitietCollection : ActiveList<DmucDonthuocmauChitiet, DmucDonthuocmauChitietCollection>
	{
		// Token: 0x0600069A RID: 1690 RVA: 0x000172E8 File Offset: 0x000154E8
		public DmucDonthuocmauChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDonthuocmauChitiet dmucDonthuocmauChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDonthuocmauChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDonthuocmauChitiet, null);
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
						base.Remove(dmucDonthuocmauChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
