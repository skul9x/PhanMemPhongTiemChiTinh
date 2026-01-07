using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200021B RID: 539
	[Serializable]
	public class SysSystemParameterCollection : ActiveList<SysSystemParameter, SysSystemParameterCollection>
	{
		// Token: 0x06004459 RID: 17497 RVA: 0x00117570 File Offset: 0x00115770
		public SysSystemParameterCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysSystemParameter sysSystemParameter = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysSystemParameter.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysSystemParameter, null);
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
						base.Remove(sysSystemParameter);
						break;
					}
				}
			}
			return this;
		}
	}
}
