using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000203 RID: 515
	[Serializable]
	public class SysNghiomMauCollection : ActiveList<SysNghiomMau, SysNghiomMauCollection>
	{
		// Token: 0x06004256 RID: 16982 RVA: 0x00111B50 File Offset: 0x0010FD50
		public SysNghiomMauCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysNghiomMau sysNghiomMau = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysNghiomMau.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysNghiomMau, null);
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
						base.Remove(sysNghiomMau);
						break;
					}
				}
			}
			return this;
		}
	}
}
