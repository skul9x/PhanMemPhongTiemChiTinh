using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D3 RID: 467
	[Serializable]
	public class SysAdministratorCollection : ActiveList<SysAdministrator, SysAdministratorCollection>
	{
		// Token: 0x06003E4F RID: 15951 RVA: 0x0010673C File Offset: 0x0010493C
		public SysAdministratorCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysAdministrator sysAdministrator = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysAdministrator.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysAdministrator, null);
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
						base.Remove(sysAdministrator);
						break;
					}
				}
			}
			return this;
		}
	}
}
