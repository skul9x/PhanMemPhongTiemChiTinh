using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public class DmucDichvuclsChitietCollection : ActiveList<DmucDichvuclsChitiet, DmucDichvuclsChitietCollection>
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
		public DmucDichvuclsChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDichvuclsChitiet dmucDichvuclsChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDichvuclsChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDichvuclsChitiet, null);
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
						base.Remove(dmucDichvuclsChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
